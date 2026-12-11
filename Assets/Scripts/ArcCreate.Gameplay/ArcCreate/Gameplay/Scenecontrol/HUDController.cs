using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>CanvasController for the HUD canvas that exposes the pause button and info panel controllers to Lua scripts.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	[EmmyDoc("Controller for the HUD canvas")]
	[MoonSharpUserData]
	public class HUDController : CanvasController
	{
		[SerializeField]
		private ImageController pause;
	
		[SerializeField]
		private InfoPanelController infoPanel;
	
		[EmmyDoc("Gets the controller for the pause button image")]
		public ImageController Pause
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(pause);
				return pause;
			}
		}
	
		[EmmyDoc("Gets the controller for the information panel")]
		public InfoPanelController InfoPanel
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(infoPanel);
				return infoPanel;
			}
		}
	
		/// <summary>Applies only anchor and pivot changes to the HUD canvas rect, ignoring the requested width and height.</summary>
		public override void UpdateRect(float width, float height, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
		{
			RectTransform.anchorMin = anchorMin;
			RectTransform.anchorMax = anchorMax;
			RectTransform.pivot = pivot;
		}
	}
	
}