using ArcCreate.Gameplay.Scenecontrol;
using ArcCreate.SceneTransition;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>Mirrors GameplayData value channels (jacket, background, title/composer/illustrator/charter/alias, difficulty name and color) into skin StringSO/SpriteSO assets and UI views whenever they change.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class SkinApplier : MonoBehaviour
	{
		/// <summary>Source of the metadata channels; each channel's OnValueChange is subscribed in Awake and unsubscribed in OnDestroy.</summary>
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private SpriteSO jacketSO;
	
		[SerializeField]
		private Image background;
	
		/// <summary>Renderer for the video-style background, kept in sync with the UI background sprite on every background change.</summary>
		[SerializeField]
		private SpriteRenderer videobackground;
	
		[SerializeField]
		private StringSO titleSO;
	
		[SerializeField]
		private StringSO composerSO;
	
		[SerializeField]
		private StringSO illustratorSO;
	
		[SerializeField]
		private StringSO charterSO;
	
		[SerializeField]
		private StringSO aliasSO;
	
		[SerializeField]
		private StringSO difficultySO;
	
		/// <summary>Exposes the current difficulty color to scene controllers via an SO; the same color is also applied as the difficulty image's default.</summary>
		[SerializeField]
		private ColorSO difficultyColorSO;
	
		/// <summary>Difficulty label controller whose DefaultColor is overwritten by OnDifficultyColor so scripted color channels reset to the new difficulty color.</summary>
		[SerializeField]
		private ImageController difficultyImage;
	
		private void Awake()
		{
			gameplayData.Jacket.OnValueChange += OnJacket;
			gameplayData.Background.OnValueChange += OnBackground;
			gameplayData.DifficultyName.OnValueChange += OnDifficulty;
			gameplayData.DifficultyColor.OnValueChange += OnDifficultyColor;
			gameplayData.Title.OnValueChange += OnTitle;
			gameplayData.Composer.OnValueChange += OnComposer;
			gameplayData.Illustrator.OnValueChange += OnIllustrator;
			gameplayData.Charter.OnValueChange += OnCharter;
			gameplayData.Alias.OnValueChange += OnAlias;
		}
	
		private void OnDestroy()
		{
			gameplayData.Jacket.OnValueChange -= OnJacket;
			gameplayData.Background.OnValueChange -= OnBackground;
			gameplayData.DifficultyName.OnValueChange -= OnDifficulty;
			gameplayData.DifficultyColor.OnValueChange -= OnDifficultyColor;
			gameplayData.Title.OnValueChange -= OnTitle;
			gameplayData.Composer.OnValueChange -= OnComposer;
			gameplayData.Illustrator.OnValueChange -= OnIllustrator;
			gameplayData.Charter.OnValueChange -= OnCharter;
			gameplayData.Alias.OnValueChange -= OnAlias;
		}
	
		private void OnAlias(string value)
		{
			aliasSO.Value = value;
		}
	
		private void OnCharter(string value)
		{
			charterSO.Value = value;
		}
	
		private void OnIllustrator(string value)
		{
			illustratorSO.Value = value;
		}
	
		private void OnComposer(string value)
		{
			composerSO.Value = value;
		}
	
		private void OnTitle(string value)
		{
			titleSO.Value = value;
		}
	
		/// <summary>Writes the new color to the difficulty color SO and updates the label controller's DefaultColor, which is what scripted channels fall back to.</summary>
		private void OnDifficultyColor(Color value)
		{
			difficultyColorSO.Value = value;
			difficultyImage.DefaultColor = value;
		}
	
		private void OnDifficulty(string value)
		{
			difficultySO.Value = value;
		}
	
		private void OnBackground(Sprite value)
		{
			background.sprite = value;
			videobackground.sprite = value;
		}
	
		private void OnJacket(Sprite value)
		{
			jacketSO.Value = value;
		}
	}
	
}