using UnityEngine;

namespace ArcCreate.Compose.Components
{
	/// <summary>Each frame sizes the top and bottom RectTransforms to fractions of this rect's height and anchors the bottom directly beneath the top section.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class VerticalSplitter : MonoBehaviour
	{
		private RectTransform rect;
	
		[SerializeField]
		private RectTransform top;
	
		[SerializeField]
		private RectTransform bottom;
	
		/// <summary>Fraction of the splitter's height allocated to the top section; the bottom section is offset downward by this same amount.</summary>
		[SerializeField]
		private float topRatio;
	
		[SerializeField]
		private float bottomRatio;
	
		private void Update()
		{
			top.sizeDelta = new Vector2(top.sizeDelta.x, rect.rect.height * topRatio);
			bottom.sizeDelta = new Vector2(bottom.sizeDelta.x, rect.rect.height * bottomRatio);
			bottom.anchoredPosition = new Vector2(bottom.anchoredPosition.x, -rect.rect.height * topRatio);
		}
	
		private void Awake()
		{
			rect = GetComponent<RectTransform>();
		}
	}
	
}