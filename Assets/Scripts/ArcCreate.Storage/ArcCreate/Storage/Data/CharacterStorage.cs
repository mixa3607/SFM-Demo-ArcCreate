using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Storage.Data
{
	/// <summary>Storage asset for a selectable character, carrying localized display names plus the icon, image, and render-placement data used to draw the character.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
	public class CharacterStorage : StorageUnit<CharacterStorage>
	{
		public struct CharacterImportInformation
		{
			public Dictionary<string, string> Name { get; set; }
	
			public string IconPath { get; set; }
	
			public string ImagePath { get; set; }
	
			public float X { get; set; }
	
			public float Y { get; set; }
	
			public float Scale { get; set; }
		}
	
		public override string Type => "Character";
	
		/// <summary>Localized character names keyed by locale code; ValidateSelf requires a non-empty "default" entry.</summary>
		public Dictionary<string, string> Name { get; set; }
	
		/// <summary>Path, relative to the asset's storage directory, to the small selection-icon sprite.</summary>
		public string IconPath { get; set; }
	
		/// <summary>Path, relative to the asset's storage directory, to the full character image.</summary>
		public string ImagePath { get; set; }
	
		public float X { get; set; }
	
		public float Y { get; set; }
	
		/// <summary>Render scale for the character image; import treats a value of 0 as 1.</summary>
		public float Scale { get; set; }
	
		/// <summary>Rejects the asset unless a default name, image path, and icon path are all defined.</summary>
		public override bool ValidateSelf(out string reason)
		{
			if (!base.ValidateSelf(out reason))
			{
				return false;
			}
	
			if (Name.Count == 0 || !Name.TryGetValue("default", out string name) || string.IsNullOrEmpty(name))
			{
				reason = "No valid default character name provided";
				return false;
			}
	
			if (string.IsNullOrEmpty(ImagePath))
			{
				reason = "Image path is not defined";
				return false;
			}
	
			if (!string.IsNullOrEmpty(IconPath))
			{
				reason = null;
				return true;
			}
	
			reason = "Icon path is not defined";
			return false;
		}
	
		/// <summary>Returns the name for the current locale, falling back to the "default" entry.</summary>
		public string GetDisplayName()
		{
			if (Name.TryGetValue(I18n.CurrentLocale, out string value))
			{
				return value;
			}
			return Name["default"];
		}
	
		/// <summary>Stores the character and records it in PlayerPrefs as the last selected character.</summary>
		public override void Insert()
		{
			base.Insert();
			PlayerPrefs.SetString("Selection.LastCharacter", base.Identifier);
		}
	}
	
}