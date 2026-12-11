using TMPro;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[RequireComponent(typeof(TMP_Text))]
public class I18nText : MonoBehaviour
{
	[SerializeField]
	private string id;

	[SerializeField]
	private bool readIdFromContent;

	private TMP_Text text;

	public TMP_Text Text => text;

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
