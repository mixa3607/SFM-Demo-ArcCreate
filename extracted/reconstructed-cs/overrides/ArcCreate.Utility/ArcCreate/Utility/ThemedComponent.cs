using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[RequireComponent(typeof(Graphic))]
public class ThemedComponent : MonoBehaviour
{
	[SerializeField]
	private ThemeGroup themeGroup;

	[SerializeField]
	private ThemeColor themeColor;

	private Graphic graphic;

	private void Awake()
	{
		graphic = GetComponent<Graphic>();
		themeGroup.OnValueChange.AddListener(OnThemeChange);
		graphic.color = themeColor.GetColor(themeGroup.Value);
	}

	private void OnDestroy()
	{
		themeGroup.OnValueChange.RemoveListener(OnThemeChange);
	}

	private void OnThemeChange(Theme theme)
	{
		graphic.color = themeColor.GetColor(theme);
	}
}
