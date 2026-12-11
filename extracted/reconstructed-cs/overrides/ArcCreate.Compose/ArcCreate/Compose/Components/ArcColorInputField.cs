using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class ArcColorInputField : MonoBehaviour
{
	[SerializeField]
	private ColorInputField highColor;

	[SerializeField]
	private ColorInputField lowColor;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private Button resetButton;

	public string Label
	{
		get
		{
			return label.text;
		}
		set
		{
			label.text = value;
		}
	}

	public Color DefaultColorHigh { get; set; }

	public Color DefaultColorLow { get; set; }

	public Color High
	{
		get
		{
			return highColor.Value;
		}
	}

	public Color Low
	{
		get
		{
			return lowColor.Value;
		}
	}

	public event Action<(Color high, Color low)> OnValueChange;

	public event Action<ArcColorInputField> OnReset;

	public void SetValueWithoutNotify(Color high, Color low)
	{
		highColor.SetValueWithoutNotify(high);
		lowColor.SetValueWithoutNotify(low);
	}

	public void SetValue(Color high, Color low)
	{
		highColor.SetValueWithoutNotify(high);
		lowColor.SetValueWithoutNotify(low);
		OnValueChange?.Invoke((high, low));
	}

	private void Awake()
	{
		highColor.OnValueChange += OnChange;
		lowColor.OnValueChange += OnChange;
		resetButton.onClick.AddListener(ResetColor);
	}

	private void OnDestroy()
	{
		highColor.OnValueChange -= OnChange;
		lowColor.OnValueChange -= OnChange;
		resetButton.onClick.RemoveListener(ResetColor);
	}

	private void ResetColor()
	{
		highColor.SetValue(DefaultColorHigh);
		lowColor.SetValue(DefaultColorLow);
		OnReset?.Invoke(this);
	}

	private void OnChange(Color obj)
	{
		OnValueChange?.Invoke((highColor.Value, lowColor.Value));
	}
}
