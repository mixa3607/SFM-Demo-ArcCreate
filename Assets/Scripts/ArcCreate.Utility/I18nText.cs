using TMPro;
using UnityEngine;

/// <summary>Binds a TMP_Text to an I18n localization key and re-resolves its content whenever I18n.OnLocaleChanged fires.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[RequireComponent(typeof(TMP_Text))]
public class I18nText : MonoBehaviour
{
	/// <summary>Localization key passed to I18n.S; when readIdFromContent is set it is overwritten by the initial TMP_Text content.</summary>
	[SerializeField]
	private string id;

	/// <summary>When true, the localization key is taken from the text already authored on the TMP_Text instead of the serialized id.</summary>
	[SerializeField]
	private bool readIdFromContent;

	private TMP_Text text;

	public TMP_Text Text => text;

	/// <summary>Resolves the current key for the active locale; subclasses override to reflow layout after the text changes.</summary>
	public virtual void ApplyLocale()
	{
		text.text = I18n.S(id);
	}

	public void LoadComponent()
	{
		text = GetComponent<TMP_Text>();
	}

	private void Start()
	{
		text = GetComponent<TMP_Text>();
		I18n.OnLocaleChanged += ApplyLocale;
		if (readIdFromContent)
		{
			id = text.text;
		}
		ApplyLocale();
	}

	private void OnDestroy()
	{
		I18n.OnLocaleChanged -= ApplyLocale;
	}
}
