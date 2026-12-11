using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>HUD information panel controller bundling the score, predicted grade, jacket, title, composer, and difficulty sub-controllers, each exposed for scripting via referenced-controller registration.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	[MoonSharpUserData]
	[EmmyDoc("Controller for the HUD's information panel")]
	public class InfoPanelController : ImageController
	{
		[SerializeField]
		private TextController scoreTitle;
	
		[SerializeField]
		private TextController score;
	
		[SerializeField]
		private TextController predictedGrade;
	
		[SerializeField]
		private ImageController predictedGradeBackground;
	
		[SerializeField]
		private ImageController jacketBackground;
	
		[SerializeField]
		private ImageController jacket;
	
		[SerializeField]
		private TitleController title;
	
		[SerializeField]
		private ComposerController composer;
	
		[SerializeField]
		private DifficultyController difficultyText;
	
		[SerializeField]
		private ImageController difficultyBackground;
	
		[EmmyDoc("Gets the score title text controller")]
		public TextController ScoreTitle
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(scoreTitle);
				return scoreTitle;
			}
		}
	
		[EmmyDoc("Gets the score text controller")]
		public TextController Score
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(score);
				return score;
			}
		}
	
		[EmmyDoc("Gets the grade text controller, displayed when score mode is Predicitve")]
		public TextController PredictedGrade
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(predictedGrade);
				return predictedGrade;
			}
		}
	
		[EmmyDoc("Gets the background image for grade text controller, displayed when score mode is Predicitve")]
		public ImageController PredictedGradeBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(predictedGradeBackground);
				return predictedGradeBackground;
			}
		}
	
		[EmmyDoc("Gets the jacket background image controller")]
		public ImageController JacketBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(jacketBackground);
				return jacketBackground;
			}
		}
	
		[EmmyDoc("Gets the jacket image controller")]
		public ImageController Jacket
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(jacket);
				return jacket;
			}
		}
	
		[EmmyDoc("Gets the title text controller")]
		public TitleController Title
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(title);
				return title;
			}
		}
	
		[EmmyDoc("Gets the composer text controller")]
		public ComposerController Composer
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(composer);
				return composer;
			}
		}
	
		[EmmyDoc("Gets the difficulty text controller")]
		public DifficultyController DifficultyText
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(difficultyText);
				return difficultyText;
			}
		}
	
		[EmmyDoc("Gets the difficulty image controller")]
		public ImageController DifficultyBackground
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(difficultyBackground);
				return difficultyBackground;
			}
		}
	}
	
}