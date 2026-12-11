namespace ArcCreate.ChartFormat
{
	/// <summary>Specifies which side a timing group's arcs and notes are forced onto, overriding the default side assignment.</summary>
	public enum SideOverride
	{
		/// <summary>No override; the timing group keeps the side determined by normal chart rules.</summary>
		None,
		/// <summary>Forces the timing group onto the light side (serialized as the 'light' timing group flag).</summary>
		Light,
		/// <summary>Forces the timing group onto the conflict side (serialized as the 'conflict' timing group flag).</summary>
		Conflict
	}
	
}