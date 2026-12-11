namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Per-timing-group note skin selection serialized as the chart side override and resolved to a note skin option by SkinService.</summary>
	public enum NoteSkinOverride
	{
		/// <summary>Uses the currently selected note skin, like ordinary timing groups.</summary>
		Default,
		/// <summary>Forces SkinService's first alternate note skin option for this timing group.</summary>
		Light,
		/// <summary>Forces SkinService's second alternate note skin option for this timing group.</summary>
		Conflict
	}
	
}