using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Skin abstraction exposed via IGameplayControl.Skin for reading and overriding the active trace, arc, note, and track appearances.</summary>
	public interface ISkinControl
	{
		Color DefaultTraceColor { get; }
	
		Color DefaultShadowColor { get; }
	
		/// <summary>Default arc body color palette indexed by note color, used until SetArcColors overrides it.</summary>
		List<Color> DefaultArcColors { get; }
	
		List<Color> DefaultArcLowColors { get; }
	
		/// <summary>Fallback arc body color used when a note's color index is outside the active palette.</summary>
		Color UnknownArcColor { get; }
	
		Color UnknownArcLowColor { get; }
	
		/// <summary>Name of the active alignment theme; assigning it re-applies the dependent note, particle, track, single-line, and accent skins.</summary>
		string AlignmentSkin { get; set; }
	
		string NoteSkin { get; set; }
	
		string ParticleSkin { get; set; }
	
		string TrackSkin { get; set; }
	
		string SingleLineSkin { get; set; }
	
		string AccentSkin { get; set; }
	
		void SetTraceColor(Color color);
	
		/// <summary>Overrides the arc body and low color palettes consumed when rendering arcs of each color index.</summary>
		void SetArcColors(List<Color> arcs, List<Color> arcLows);
	
		void SetShadowColor(Color color);
	
		void ResetTraceColors();
	
		void ResetArcColors();
	
		/// <summary>Returns the arc cap texture and body color for the given arc, selecting input-mode-specific sprites.</summary>
		(Texture, Color) GetArcSkin(Arc note);
	
		/// <summary>Returns the accumulated red-arc (judgement) progress value for a note color index.</summary>
		float GetRedArcValue(int color);
	
		/// <summary>Resolves the tap skin sprite, honoring the note's timing group skin override.</summary>
		(Texture, Color) GetTapSkin(Tap note);
	
		Texture GetHoldSkin(Hold note);
	
		Texture GetArcTapSkin(ArcTap note);
	}
	
}