namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Controller module that assigns a render layer, sorting order, and alpha to a scenecontrol element, driven by animation channels while the layer module is enabled.</summary>
	public interface ILayerController : IController
	{
		/// <summary>When true, Controller applies Layer/Sort/Alpha each timing update; otherwise the defaults are used.</summary>
		bool EnableLayerModule { get; set; }
	
		StringChannel Layer { get; set; }
	
		/// <summary>Animation channel whose evaluated value is truncated to an int sorting order.</summary>
		ValueChannel Sort { get; set; }
	
		/// <summary>Animation channel in 0-255 range; Controller divides by 255 before applying.</summary>
		ValueChannel Alpha { get; set; }
	
		string DefaultLayer { get; }
	
		int DefaultSort { get; }
	
		/// <summary>Alpha in 0-1 range used when the layer module is disabled or on reset.</summary>
		float DefaultAlpha { get; }
	
		/// <summary>Applies the effective layer name, sorting order, and 0-1 alpha to the underlying renderer.</summary>
		void UpdateLayer(string layer, int sort, float alpha);
	}
	
}