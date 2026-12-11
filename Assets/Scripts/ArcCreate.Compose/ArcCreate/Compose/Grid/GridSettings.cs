using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Per-slot user configuration for the compose grid, held in 10 slots and persisted under keys of the form CustomGrid.&lt;slot&gt;.*.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class GridSettings
	{
		private static readonly GridSettings[] SettingSlots;
	
		public int Slot { get; private set; }
	
		public BoolSetting UseDefaultSettings { get; private set; }
	
		public IntSetting FromLane { get; private set; }
	
		public IntSetting ToLane { get; private set; }
	
		public BoolSetting ScaleGridToSkyInput { get; private set; }
	
		public StringSetting Script { get; private set; }
	
		public GridSettings(int slot)
		{
			Slot = slot;
			UseDefaultSettings = new BoolSetting(string.Format("CustomGrid.{0}.UseDefault", slot), defaultValue: true);
			FromLane = new IntSetting(string.Format("CustomGrid.{0}.FromLane", slot), 1);
			ToLane = new IntSetting(string.Format("CustomGrid.{0}.ToLane", slot), 4);
			ScaleGridToSkyInput = new BoolSetting(string.Format("CustomGrid.{0}.ScaleGrid", slot), defaultValue: true);
			Script = new StringSetting(string.Format("CustomGrid.{0}.Script", slot), null);
		}
	
		/// <summary>Populates the 10 setting slots; called once from GridService.Awake.</summary>
		public static void Initialize()
		{
			for (int i = 0; i < SettingSlots.Length; i++)
			{
				SettingSlots[i] = new GridSettings(i);
			}
		}
	
		/// <summary>Returns the slot settings, clamping the index into the valid range [0, 9].</summary>
		public static GridSettings GetSlot(int slot)
		{
			if (slot >= 10)
			{
				slot = 9;
			}
			else if (slot < 0)
			{
				slot = 0;
			}
			return SettingSlots[slot];
		}
	
		/// <summary>Builds the vertical grid from the slot's Lua script, using defaultScript when defaults are enabled or the script is empty and falling back to DefaultVerticalGridSettings if the script fails.</summary>
		public IVerticalGridSettings GetVerticalSettings(string defaultScript)
		{
			string settings = defaultScript;
			if (!UseDefaultSettings.Value && !string.IsNullOrEmpty(Script.Value))
			{
				settings = Script.Value;
			}
			try
			{
				return new LuaVerticalGridSettings(settings);
			}
			catch (System.Exception)
			{
				Debug.LogError(settings);
				return new DefaultVerticalGridSettings();
			}
		}
	
		/// <summary>Returns the slot's custom grid script, or fallbackScript when no script is set.</summary>
		public string ScriptWithFallback(string fallbackScript)
		{
			if (string.IsNullOrEmpty(Script.Value))
			{
				return fallbackScript;
			}
			return Script.Value;
		}
	
		static GridSettings()
		{
			SettingSlots = new GridSettings[10];
		}
	}
	
}