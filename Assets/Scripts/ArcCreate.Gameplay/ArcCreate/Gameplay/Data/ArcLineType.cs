namespace ArcCreate.Gameplay.Data
{
	/// <summary>Easing curve of an arc, encoded per axis: the first token drives X and the second (when present) drives Y, with si = sine-in and so = sine-out.</summary>
	public enum ArcLineType
	{
		/// <summary>Sentinel for an unrecognized line type string.</summary>
		Unknown = -1,
		/// <summary>Cubic Bezier easing applied to both the X and Y interpolation.</summary>
		B,
		/// <summary>Straight (linear) easing on both axes; also the fallback for unknown type strings.</summary>
		S,
		/// <summary>Sine-in easing on X with linear Y.</summary>
		Si,
		/// <summary>Sine-out easing on X with linear Y.</summary>
		So,
		/// <summary>Sine-in easing on both X and Y.</summary>
		SiSi,
		/// <summary>Sine-in easing on X and sine-out easing on Y.</summary>
		SiSo,
		/// <summary>Sine-out easing on X and sine-in easing on Y.</summary>
		SoSi,
		/// <summary>Sine-out easing on both X and Y.</summary>
		SoSo
	}
	
}