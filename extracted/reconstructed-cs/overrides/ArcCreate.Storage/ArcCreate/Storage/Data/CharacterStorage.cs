using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Storage.Data;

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

	public Dictionary<string, string> Name { get; set; }

	public string IconPath { get; set; }

	public string ImagePath { get; set; }

	public float X { get; set; }

	public float Y { get; set; }

	public float Scale { get; set; }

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

	public string GetDisplayName()
	{
		if (Name.TryGetValue(I18n.CurrentLocale, out string value))
		{
			return value;
		}
		return Name["default"];
	}

	public override void Insert()
	{
		base.Insert();
		PlayerPrefs.SetString("Selection.LastCharacter", base.Identifier);
	}
}
