using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[CreateAssetMenu(fileName = "Theme", menuName = "ScriptableObject/Theme")]
public class ThemeGroup : ScriptableObject
{
	public class OnChangeEvent : UnityEvent<Theme>
	{
	}

	[SerializeField]
	private string playerPrefKey;

	[SerializeField]
	private Theme defaultTheme;

	private Theme value;

	private Option<Theme> overrideValue;

	public Option<Theme> OverrideValue
	{
		get
		{
			return overrideValue;
		}
		set
		{
			overrideValue = value;
			Update();
		}
	}

	public Theme Value
	{
		get
		{
			if (!overrideValue.HasValue)
			{
				return value;
			}
			return overrideValue.Value;
		}
		set
		{
			this.value = value;
			Update();
		}
	}

	public Theme LastSelectedTheme => (Theme)PlayerPrefs.GetInt(playerPrefKey, (int)defaultTheme);

	public OnChangeEvent OnValueChange { get; set; } = new OnChangeEvent();

	private void Update()
	{
		Theme selectedTheme = overrideValue.HasValue ? overrideValue.Value : value;
		OnValueChange.Invoke(selectedTheme);
		PlayerPrefs.SetInt(playerPrefKey, (int)selectedTheme);
	}
}
