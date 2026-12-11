namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Contract for scene text controllers, driving TMP text channels for content, font size, and line spacing plus their captured defaults.</summary>
	public interface ITextController : IController
	{
		bool EnableTextModule { get; set; }
	
		ValueChannel FontSize { get; set; }
	
		ValueChannel LineSpacing { get; set; }
	
		TextChannel Text { get; set; }
	
		string DefaultText { get; }
	
		float DefaultFontSize { get; }
	
		float DefaultLineSpacing { get; }
	
		string DefaultFont { get; }
	
		string CustomFont { get; set; }
	
		void UpdateProperties(float fontSize, float lineSpacing);
	
		/// <summary>Replaces the displayed text with the given character buffer slice, called by the controller update loop when the text channel changes.</summary>
		void UpdateText(char[] charBuffer, int start, int length);
	
		void ApplyCustomFont(string font);
	}
	
}