using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Editor table listing ScenecontrolEvents of the editing timing group, filtered by the scenecontrol type selected in the dropdown, with a shared Lua environment for argument evaluation.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class ScenecontrolTable : Table<ScenecontrolEvent>
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private TMP_Dropdown typenameDropdown;
	
		[SerializeField]
		private Toggle autoRebuild;
	
		[SerializeField]
		private Button rebuildButton;
	
		[SerializeField]
		private ParametersRow parametersRow;
	
		[SerializeField]
		private Scrollbar horizontalScrollbar;
	
		[SerializeField]
		private Button addButton;
	
		[SerializeField]
		private Button removeButton;
	
		[SerializeField]
		private Button generateEmmyButton;
	
		[SerializeField]
		private Marker marker;
	
		/// <summary>Number of argument columns shown at once before the horizontal scrollbar activates.</summary>
		[SerializeField]
		private int maxNumVisibleFields = 4;
	
		/// <summary>Lua environment that evaluates scenecontrol scripts and generates the EmmyLua annotations.</summary>
		private ScenecontrolLuaEnvironment luaEnvironment;
	
		/// <summary>Scenecontrol type currently displayed, or null when no type is available.</summary>
		private string currentTypename;
	
		/// <summary>Argument name lists keyed by scenecontrol type, populated from the Lua environment and used to build the type dropdown.</summary>
		private readonly SortedDictionary<string, string[]> argNames = new SortedDictionary<string, string[]>();
	
		public int ArgCount
		{
			get
			{
				if (string.IsNullOrEmpty(currentTypename))
				{
					return 0;
				}
				return argNames[currentTypename].Length;
			}
		}
	
		public int MaxNumVisibleFields => maxNumVisibleFields;
	
		public override ScenecontrolEvent Selected
		{
			get
			{
				return base.Selected;
			}
			set
			{
				base.Selected = value;
				marker.gameObject.SetActive(value != null);
				if (Selected != null)
				{
					marker.SetTiming(Selected.Timing);
				}
			}
		}
	
		public void UpdateMarker()
		{
			if (Selected != null)
			{
				marker.SetTiming(Selected.Timing);
			}
		}
	
		public void SetArgument(string name, string[] args)
		{
			if (argNames.ContainsKey(name))
			{
				argNames[name] = args;
			}
			else
			{
				argNames.Add(name, args);
			}
	
			typenameDropdown.options = argNames.Keys
				.Select(typename => new TMP_Dropdown.OptionData(typename))
				.ToList();
		}
	
		public void ClearTypes()
		{
			argNames.Clear();
			typenameDropdown.options.Clear();
			typenameDropdown.value = 0;
		}
	
		public void OnHorizontalScroll(float value)
		{
			if (currentTypename != null)
			{
				_ = argNames[currentTypename];
			}
	
			foreach (ScenecontrolRow row in Rows)
			{
				row.SetFieldOffsetX(value);
			}
	
			parametersRow.SetFieldOffsetX(value);
		}
	
		/// <summary>Sizes the horizontal scrollbar to visibleFields divided by argument count and hides it when all fields fit.</summary>
		public void UpdateHorizontalScrollbar()
		{
			int argCount = currentTypename != null ? argNames[currentTypename].Length : 0;
			float size = Mathf.Min((float)maxNumVisibleFields / (float)argCount, 1f);
			horizontalScrollbar.size = size;
			horizontalScrollbar.gameObject.SetActive(size < 1f);
			OnHorizontalScroll(horizontalScrollbar.value);
		}
	
		/// <summary>Repopulates the table with events of the current type in the editing timing group and re-applies field offsets to every row.</summary>
		public void Rebuild()
		{
			List<ScenecontrolEvent> data;
			if (typenameDropdown.options.Count != 0)
			{
				if (argNames.Count == 0)
				{
					return;
				}
	
				if (currentTypename == null || !argNames.Keys.Contains(currentTypename))
				{
					currentTypename = argNames.Keys.First();
					typenameDropdown.value = 0;
				}
	
				UpdateHorizontalScrollbar();
				parametersRow.SetupFields(argNames[currentTypename], maxNumVisibleFields);
				data = Services.Gameplay.Chart.GetAll<ScenecontrolEvent>()
					.Where(sc => sc.TimingGroup == Values.EditingTimingGroup.Value && sc.Typename == currentTypename)
					.ToList();
			}
			else
			{
				currentTypename = null;
				UpdateHorizontalScrollbar();
				parametersRow.SetupFields(new string[0], maxNumVisibleFields);
				data = new List<ScenecontrolEvent>();
			}
	
			SetData(data);
	
			foreach (ScenecontrolRow row in Rows)
			{
				row.SetReference(row.Reference);
			}
		}
	
		protected override void Awake()
		{
			base.Awake();
	
			luaEnvironment = new ScenecontrolLuaEnvironment(this);
	
			UserData.RegisterAssembly(Assembly.GetAssembly(typeof(ScenecontrolService)));
			LuaArithmetic.SetupForBaseType<ValueChannel>();
	
			gameplayData.OnChartScenecontrolEdit += OnChartEdit;
			gameplayData.OnChartFileLoad += OnChart;
	
			autoRebuild.isOn = Settings.ScenecontrolAutoRebuild.Value;
			autoRebuild.onValueChanged.AddListener(OnAutoRebuildToggle);
			rebuildButton.onClick.AddListener(RebuildLua);
			addButton.onClick.AddListener(OnAddButton);
			removeButton.onClick.AddListener(OnRemoveButton);
			typenameDropdown.onValueChanged.AddListener(OnTypenameChange);
			horizontalScrollbar.onValueChanged.AddListener(OnHorizontalScroll);
			generateEmmyButton.onClick.AddListener(GenerateEmmy);
			Values.EditingTimingGroup.OnValueChange += OnEdittingTimingGroup;
		}
	
		protected override void OnDestroy()
		{
			base.Awake();
	
			gameplayData.OnChartScenecontrolEdit -= OnChartEdit;
			gameplayData.OnChartFileLoad -= OnChart;
	
			autoRebuild.onValueChanged.RemoveListener(OnAutoRebuildToggle);
			rebuildButton.onClick.RemoveListener(RebuildLua);
			addButton.onClick.RemoveListener(OnAddButton);
			removeButton.onClick.RemoveListener(OnRemoveButton);
			typenameDropdown.onValueChanged.RemoveListener(OnTypenameChange);
			horizontalScrollbar.onValueChanged.RemoveListener(OnHorizontalScroll);
			generateEmmyButton.onClick.AddListener(GenerateEmmy);
			Values.EditingTimingGroup.OnValueChange -= OnEdittingTimingGroup;
		}
	
		private void RebuildLua()
		{
			luaEnvironment.Rebuild();
		}
	
		private void OnChartEdit()
		{
			Selected = null;
			if (Settings.ScenecontrolAutoRebuild.Value)
			{
				luaEnvironment.Rebuild();
			}
			Rebuild();
		}
	
		private void OnEdittingTimingGroup(int group)
		{
			Selected = null;
			Rebuild();
		}
	
		private void OnChart()
		{
			Selected = null;
			luaEnvironment.Rebuild();
			Rebuild();
		}
	
		private void OnTypenameChange(int value)
		{
			Selected = null;
			currentTypename = argNames.Keys.ElementAt(value);
			horizontalScrollbar.value = 0f;
			Rebuild();
		}
	
		private void OnAutoRebuildToggle(bool isOn)
		{
			Settings.ScenecontrolAutoRebuild.Value = isOn;
		}
	
		/// <summary>Clones the selected event (shifting timing to avoid collisions) or creates a zero-filled event of the current type, then records it in history.</summary>
		private void OnAddButton()
		{
			ScenecontrolEvent scenecontrolEvent;
			if (Selected != null)
			{
				int timing = Selected.Timing + 1;
				foreach (ScenecontrolEvent datum in Data)
				{
					if (datum.Timing == timing)
					{
						timing++;
					}
				}
	
				ScenecontrolEvent clone = (ScenecontrolEvent)Selected.Clone();
				clone.Timing = timing;
				scenecontrolEvent = clone;
			}
			else
			{
				int timing = Data.Count > 0 ? Data[Data.Count - 1].Timing + 1 : 0;
				int argCount = argNames[currentTypename].Length;
				scenecontrolEvent = new ScenecontrolEvent
				{
					Timing = timing,
					Typename = currentTypename,
					Arguments = Enumerable.Repeat<object>(0f, argCount).ToList(),
					TimingGroup = Values.EditingTimingGroup.Value
				};
			}
	
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.AddScenecontrol"),
				new List<ArcEvent> { scenecontrolEvent }));
	
			Selected = scenecontrolEvent;
			Rebuild();
			JumpTo(IndexOf(scenecontrolEvent));
		}
	
		private void OnRemoveButton()
		{
			if (Selected == null)
			{
				return;
			}
	
			int index = IndexOf(Selected);
	
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.RemoveScenecontrol"),
				null,
				new List<ArcEvent> { Selected }));
	
			Selected = Data.Count == 0 ? null : Data[Math.Max(index - 1, 0)];
			Rebuild();
			JumpTo(index - 1);
		}
	
		private void OnEnable()
		{
			Rebuild();
			if (marker != null)
			{
				marker.gameObject.SetActive(Selected != null);
			}
		}
	
		private void OnDisable()
		{
			if (marker != null)
			{
				marker.gameObject.SetActive(value: false);
			}
		}
	
		private void GenerateEmmy()
		{
			luaEnvironment.GenerateEmmyLua();
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.EmmyLuaGenerated.Scenecontrol"));
		}
	}
	
}