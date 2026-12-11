using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Events editor table that lists the camera events of the current timing group and drives interactive free-camera editing of the selected event.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Camera")]
	public class CameraTable : Table<CameraEvent>
	{
		public class RequireCameraEventSelectedAttribute : ContextRequirementAttribute
		{
			public static bool IsSelected { get; set; }
	
			public override bool CheckRequirement()
			{
				return IsSelected;
			}
		}
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Button addButton;
	
		[SerializeField]
		private Button removeButton;
	
		[SerializeField]
		private Button freeCameraButton;
	
		[SerializeField]
		private Image freeCameraButtonImage;
	
		/// <summary>Tint applied to the free-camera button image while free-camera editing is active.</summary>
		[SerializeField]
		private Color highlightColor;
	
		/// <summary>Base tint restored on the free-camera button image once free-camera editing ends.</summary>
		[SerializeField]
		private Color normalColor;
	
		[SerializeField]
		private MarkerRange marker;
	
		public override CameraEvent Selected
		{
			get
			{
				return base.Selected;
			}
			set
			{
				base.Selected = value;
				marker.gameObject.SetActive(value != null);
				RequireCameraEventSelectedAttribute.IsSelected = value != null;
				UpdateMarker();
			}
		}
	
		public void Rebuild()
		{
			ReloadGroup(Values.EditingTimingGroup.Value);
		}
	
		public void UpdateMarker()
		{
			if (Selected != null)
			{
				marker.SetTiming(Selected.Timing, Selected.Timing + Selected.Duration);
			}
		}
	
		/// <summary>Runs the per-frame free-camera loop, applying move/rotate input to the selected camera event and committing or reverting it on confirm/cancel.</summary>
		[KeybindHint("LookDown", Priority = 4)]
		[KeybindHint("LookLeft", Priority = 3)]
		[KeybindHint("LookUp", Priority = 5)]
		[SubAction("Slower", false, new string[] { "<h-alt>" })]
		[KeybindHint("MoveDown", Priority = 6)]
		[KeybindHint("LookRight", Priority = 2)]
		[KeybindHint("RollLeft", Priority = 1)]
		[KeybindHint("RollRight", Priority = 0)]
		[EditorAction("FreeCamera", true, new string[] { })]
		[KeybindHint("MoveUp", Priority = 7)]
		[KeybindHint("MoveLeft", Priority = 10)]
		[KeybindHint("MoveRight", Priority = 9)]
		[SubAction("MoveRight", false, new string[] { "<h-d>" })]
		[SubAction("MoveDown", false, new string[] { "<h-shift>" })]
		[SubAction("LookUp", false, new string[] { "<h-i>" })]
		[SubAction("LookLeft", false, new string[] { "<h-j>" })]
		[SubAction("LookDown", false, new string[] { "<h-k>" })]
		[SubAction("LookRight", false, new string[] { "<h-l>" })]
		[SubAction("RollLeft", false, new string[] { "<h-u>" })]
		[SubAction("MoveBackward", false, new string[] { "<h-s>" })]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[KeybindHint("MoveBackward", Priority = 8)]
		[SubAction("Confirm", false, new string[] { "<cr>" })]
		[SubAction("RollRight", false, new string[] { "<h-o>" })]
		[KeybindHint("Confirm", Priority = 999999)]
		[SubAction("MoveLeft", false, new string[] { "<h-a>" })]
		[KeybindHint("Cancel", Priority = 999998)]
		[SubAction("MoveForward", false, new string[] { "<h-w>" })]
		[KeybindHint("Faster", Priority = 97)]
		[KeybindHint("Slower", Priority = 96)]
		[KeybindHint("MoveForward", Priority = 11)]
		[SubAction("MoveUp", false, new string[] { "<h-space>" })]
		[RequireCameraEventSelected]
		[SubAction("Faster", false, new string[] { "<h-ctrl>" })]
		public async UniTask BeginFreeCamera(EditorAction action)
		{
			SubAction moveForward = action.GetSubAction("MoveForward");
			SubAction moveLeft = action.GetSubAction("MoveLeft");
			SubAction moveBackward = action.GetSubAction("MoveBackward");
			SubAction moveRight = action.GetSubAction("MoveRight");
			SubAction moveUp = action.GetSubAction("MoveUp");
			SubAction moveDown = action.GetSubAction("MoveDown");
			SubAction lookUp = action.GetSubAction("LookUp");
			SubAction lookLeft = action.GetSubAction("LookLeft");
			SubAction lookDown = action.GetSubAction("LookDown");
			SubAction lookRight = action.GetSubAction("LookRight");
			SubAction rollLeft = action.GetSubAction("RollLeft");
			SubAction rollRight = action.GetSubAction("RollRight");
			SubAction faster = action.GetSubAction("Faster");
			SubAction slower = action.GetSubAction("Slower");
			SubAction cancel = action.GetSubAction("Cancel");
			SubAction confirm = action.GetSubAction("Confirm");
	
			CameraEvent target = Selected;
			int index = IndexOf(target);
			CameraEvent nextToTarget = index >= 0 && index < Data.Count - 1 ? Data[index + 1] : null;
	
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.FreeCameraEditHelp"));
			Camera cam = Services.Gameplay.Camera.GameplayCamera;
			CameraEvent oldValue = target.Clone() as CameraEvent;
			Services.Gameplay.Audio.ChartTiming = target.Timing + target.Duration;
			EventSystem.current.SetSelectedGameObject(null);
			List<CameraEvent> updateList = new List<CameraEvent> { target };
			_ = Quaternion.Euler(0f, 90f, 0f);
			float sensitivity = Settings.CameraSensitivity.Value;
			freeCameraButtonImage.color = highlightColor;
	
			while (true)
			{
				float rotateStep = Time.deltaTime * sensitivity;
				float moveStep = Time.deltaTime * sensitivity * 50f;
				if (faster.WasExecuted)
				{
					rotateStep *= 4f;
					moveStep *= 4f;
				}
				if (slower.WasExecuted)
				{
					rotateStep *= 0.25f;
					moveStep *= 0.25f;
				}
	
				Vector3 forward = cam.transform.forward.normalized;
				Vector3 forwardMove = new Vector3(-forward.x, 0f, forward.z);
				Vector3 leftMove = new Vector3(forward.z, 0f, forward.x);
	
				if (moveForward.WasExecuted)
				{
					target.Move += forwardMove * moveStep;
				}
				if (moveBackward.WasExecuted)
				{
					target.Move -= forwardMove * moveStep;
				}
				if (moveLeft.WasExecuted)
				{
					target.Move += leftMove * moveStep;
				}
				if (moveRight.WasExecuted)
				{
					target.Move -= leftMove * moveStep;
				}
				if (moveUp.WasExecuted)
				{
					target.Move += new Vector3(0f, moveStep, 0f);
				}
				if (moveDown.WasExecuted)
				{
					target.Move -= new Vector3(0f, moveStep, 0f);
				}
				if (lookUp.WasExecuted)
				{
					target.Rotate += new Vector3(0f, rotateStep, 0f);
				}
				if (lookDown.WasExecuted)
				{
					target.Rotate -= new Vector3(0f, rotateStep, 0f);
				}
				if (lookLeft.WasExecuted)
				{
					target.Rotate += new Vector3(rotateStep, 0f, 0f);
				}
				if (lookRight.WasExecuted)
				{
					target.Rotate -= new Vector3(rotateStep, 0f, 0f);
				}
				if (rollLeft.WasExecuted)
				{
					target.Rotate -= new Vector3(0f, 0f, rotateStep);
				}
				if (rollRight.WasExecuted)
				{
					target.Rotate += new Vector3(0f, 0f, rotateStep);
				}
	
				{
					float scaled = target.Move.x * 100f;
					double truncated = Math.Truncate((double)scaled);
					double fraction = scaled - truncated;
					float rounded;
					if (scaled >= 0f)
					{
						if (fraction == 0.5)
						{
							rounded = (float)truncated;
							if (((long)truncated & 1L) != 0L)
							{
								rounded += 1f;
							}
						}
						else
						{
							rounded = Mathf.Floor(scaled + 0.5f);
						}
					}
					else if (fraction == -0.5)
					{
						rounded = (float)truncated;
						if (((long)truncated & 1L) != 0L)
						{
							rounded -= 1f;
						}
					}
					else
					{
						rounded = Mathf.Ceil(scaled - 0.5f);
					}
					target.Move = new Vector3(rounded / 100f, target.Move.y, target.Move.z);
				}
				{
					float scaled = target.Move.y * 100f;
					double truncated = Math.Truncate((double)scaled);
					double fraction = scaled - truncated;
					float rounded;
					if (scaled >= 0f)
					{
						if (fraction == 0.5)
						{
							rounded = (float)truncated;
							if (((long)truncated & 1L) != 0L)
							{
								rounded += 1f;
							}
						}
						else
						{
							rounded = Mathf.Floor(scaled + 0.5f);
						}
					}
					else if (fraction == -0.5)
					{
						rounded = (float)truncated;
						if (((long)truncated & 1L) != 0L)
						{
							rounded -= 1f;
						}
					}
					else
					{
						rounded = Mathf.Ceil(scaled - 0.5f);
					}
					target.Move = new Vector3(target.Move.x, rounded / 100f, target.Move.z);
				}
				{
					float scaled = target.Move.z * 100f;
					double truncated = Math.Truncate((double)scaled);
					double fraction = scaled - truncated;
					float rounded;
					if (scaled >= 0f)
					{
						if (fraction == 0.5)
						{
							rounded = (float)truncated;
							if (((long)truncated & 1L) != 0L)
							{
								rounded += 1f;
							}
						}
						else
						{
							rounded = Mathf.Floor(scaled + 0.5f);
						}
					}
					else if (fraction == -0.5)
					{
						rounded = (float)truncated;
						if (((long)truncated & 1L) != 0L)
						{
							rounded -= 1f;
						}
					}
					else
					{
						rounded = Mathf.Ceil(scaled - 0.5f);
					}
					target.Move = new Vector3(target.Move.x, target.Move.y, rounded / 100f);
				}
				{
					float scaled = target.Rotate.x * 100f;
					double truncated = Math.Truncate((double)scaled);
					double fraction = scaled - truncated;
					float rounded;
					if (scaled >= 0f)
					{
						if (fraction == 0.5)
						{
							rounded = (float)truncated;
							if (((long)truncated & 1L) != 0L)
							{
								rounded += 1f;
							}
						}
						else
						{
							rounded = Mathf.Floor(scaled + 0.5f);
						}
					}
					else if (fraction == -0.5)
					{
						rounded = (float)truncated;
						if (((long)truncated & 1L) != 0L)
						{
							rounded -= 1f;
						}
					}
					else
					{
						rounded = Mathf.Ceil(scaled - 0.5f);
					}
					target.Rotate = new Vector3(rounded / 100f, target.Rotate.y, target.Rotate.z);
				}
				{
					float scaled = target.Rotate.y * 100f;
					double truncated = Math.Truncate((double)scaled);
					double fraction = scaled - truncated;
					float rounded;
					if (scaled >= 0f)
					{
						if (fraction == 0.5)
						{
							rounded = (float)truncated;
							if (((long)truncated & 1L) != 0L)
							{
								rounded += 1f;
							}
						}
						else
						{
							rounded = Mathf.Floor(scaled + 0.5f);
						}
					}
					else if (fraction == -0.5)
					{
						rounded = (float)truncated;
						if (((long)truncated & 1L) != 0L)
						{
							rounded -= 1f;
						}
					}
					else
					{
						rounded = Mathf.Ceil(scaled - 0.5f);
					}
					target.Rotate = new Vector3(target.Rotate.x, rounded / 100f, target.Rotate.z);
				}
				{
					float scaled = target.Rotate.z * 100f;
					double truncated = Math.Truncate((double)scaled);
					double fraction = scaled - truncated;
					float rounded;
					if (scaled >= 0f)
					{
						if (fraction == 0.5)
						{
							rounded = (float)truncated;
							if (((long)truncated & 1L) != 0L)
							{
								rounded += 1f;
							}
						}
						else
						{
							rounded = Mathf.Floor(scaled + 0.5f);
						}
					}
					else if (fraction == -0.5)
					{
						rounded = (float)truncated;
						if (((long)truncated & 1L) != 0L)
						{
							rounded -= 1f;
						}
					}
					else
					{
						rounded = Mathf.Ceil(scaled - 0.5f);
					}
					target.Rotate = new Vector3(target.Rotate.x, target.Rotate.y, rounded / 100f);
				}
	
				Services.Gameplay.Chart.UpdateEvents(updateList);
	
				if (confirm.WasExecuted)
				{
					Rebuild();
					CameraEvent newValue = target.Clone() as CameraEvent;
					target.Assign(oldValue);
					if (nextToTarget != null)
					{
						CameraEvent nextNewValue = nextToTarget.Clone() as CameraEvent;
						nextNewValue.Move -= newValue.Move - oldValue.Move;
						nextNewValue.Rotate -= newValue.Rotate - oldValue.Rotate;
						List<(ArcEvent instance, ArcEvent newValue)> updates = new List<(ArcEvent, ArcEvent)>
						{
							(target, newValue),
							(nextToTarget, nextNewValue)
						};
						Services.History.AddCommand(new EventCommand(
							I18n.S("Compose.Notify.History.EditCamera"),
							update: updates));
					}
					else
					{
						List<(ArcEvent instance, ArcEvent newValue)> updates = new List<(ArcEvent, ArcEvent)>
						{
							(target, newValue)
						};
						Services.History.AddCommand(new EventCommand(
							I18n.S("Compose.Notify.History.EditCamera"),
							update: updates));
					}
					freeCameraButtonImage.color = normalColor;
					break;
				}
	
				if (cancel.WasExecuted)
				{
					target.Assign(oldValue);
					Services.Gameplay.Chart.UpdateEvents(updateList);
					freeCameraButtonImage.color = normalColor;
					break;
				}
	
				await UniTask.NextFrame();
			}
		}
	
		protected override void Update()
		{
			base.Update();
		}
	
		protected override void Awake()
		{
			base.Awake();
			Values.EditingTimingGroup.OnValueChange += OnEdittingTimingGroup;
			gameplayData.OnChartFileLoad += OnChart;
			gameplayData.OnChartCameraEdit += OnChartEdit;
			addButton.onClick.AddListener(OnAddButton);
			removeButton.onClick.AddListener(OnRemoveButton);
			freeCameraButton.onClick.AddListener(OnFreeCameraButton);
		}
	
		protected override void OnDestroy()
		{
			base.OnDestroy();
			Values.EditingTimingGroup.OnValueChange -= OnEdittingTimingGroup;
			gameplayData.OnChartFileLoad -= OnChart;
			gameplayData.OnChartCameraEdit -= OnChartEdit;
			addButton.onClick.RemoveListener(OnAddButton);
			removeButton.onClick.RemoveListener(OnRemoveButton);
			freeCameraButton.onClick.RemoveListener(OnFreeCameraButton);
		}
	
		private void OnChartEdit()
		{
			Rebuild();
			UpdateMarker();
		}
	
		private void OnAddButton()
		{
			int timing;
			if (Selected != null)
			{
				timing = Selected.Timing + 1;
				foreach (CameraEvent cameraEvent in Data)
				{
					if (cameraEvent.Timing == timing)
					{
						timing++;
					}
				}
			}
			else
			{
				timing = Data.Count > 0 ? Data[Data.Count - 1].Timing + 1 : 0;
			}
	
			CameraEvent newEvent = new CameraEvent
			{
				Timing = timing,
				Move = Vector3.zero,
				Rotate = Vector3.zero,
				CameraType = ArcCreate.Gameplay.Data.CameraType.L,
				Duration = 1,
				TimingGroup = Values.EditingTimingGroup.Value
			};
	
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.AddCamera"),
				add: new List<ArcEvent> { newEvent }));
			Selected = newEvent;
			Rebuild();
			JumpTo(IndexOf(newEvent));
		}
	
		private void OnRemoveButton()
		{
			if (Selected == null)
			{
				return;
			}
	
			int index = IndexOf(Selected);
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.RemoveCamera"),
				remove: new List<ArcEvent> { Selected }));
	
			CameraEvent next;
			if (Data.Count == 0)
			{
				next = null;
			}
			else
			{
				int nextIndex = index - 1;
				if (nextIndex <= 0)
				{
					nextIndex = 0;
				}
				next = Data[nextIndex];
			}
			Selected = next;
			Rebuild();
			JumpTo(index - 1);
		}
	
		private void OnEdittingTimingGroup(int group)
		{
			Selected = null;
			ReloadGroup(group);
		}
	
		private void OnChart()
		{
			Selected = null;
			ReloadGroup(0);
		}
	
		/// <summary>Loads every camera event belonging to the given timing group into the table.</summary>
		private void ReloadGroup(int group)
		{
			SetData(Services.Gameplay.Chart.GetAll<CameraEvent>().Where(cameraEvent => cameraEvent.TimingGroup == group).ToList());
		}
	
		private void OnEnable()
		{
			ReloadGroup(Values.EditingTimingGroup.Value);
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
	
		private void OnFreeCameraButton()
		{
			if (Selected != null)
			{
				int index = IndexOf(Selected);
				JumpTo(index);
				Services.Navigation.StartAction("Camera.FreeCamera");
			}
		}
	}
	
}