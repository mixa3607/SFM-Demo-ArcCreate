namespace ArcCreate.Gameplay.Data
{
	/// <summary>Camera interpolation mode of a CameraEvent, converted to/from camel-case strings by CameraTypeConvert and mapped to easing curves in CameraEvent.PercentAt.</summary>
	public enum CameraType
	{
		/// <summary>Linear interpolation; also serialized as "l".</summary>
		L,
		/// <summary>Quadratic ease-in curve, evaluated via ArcFormula.Qi; serialized as "qi".</summary>
		Qi,
		/// <summary>Quadratic ease-out curve, evaluated via ArcFormula.Qo; serialized as "qo".</summary>
		Qo,
		/// <summary>Marks a camera reset event rather than an interpolation (see CameraEvent.IsReset); serialized as "reset".</summary>
		Reset,
		/// <summary>Smoothstep interpolation, evaluated via ArcFormula.B; serialized as "s".</summary>
		S
	}
	
}