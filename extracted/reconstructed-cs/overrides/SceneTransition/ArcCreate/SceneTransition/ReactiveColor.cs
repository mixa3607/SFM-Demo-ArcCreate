using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
[RequireComponent(typeof(Graphic))]
public class ReactiveColor : MonoBehaviour
{
	[SerializeField]
	private ColorSO colorSO;

	private Graphic cachedGraphic;

	private void Awake()
	{
		cachedGraphic = GetComponent<Graphic>();
		if (colorSO != null)
		{
			colorSO.OnValueChange.AddListener(OnColorChange);
			cachedGraphic.color = colorSO.Value;
		}
	}

	private void OnDestroy()
	{
		if (colorSO != null)
		{
			colorSO.OnValueChange.RemoveListener(OnColorChange);
		}
	}

	private void OnColorChange(Color color)
	{
		cachedGraphic.color = color;
	}
}
