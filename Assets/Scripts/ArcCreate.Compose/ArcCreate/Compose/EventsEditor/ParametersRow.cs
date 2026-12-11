using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Header row that builds and lays out one label per scenecontrol argument, sharing its horizontal scroll offset with ScenecontrolTable's rows.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ParametersRow : MonoBehaviour
	{
		[SerializeField]
		private RectTransform nameTransform;
	
		[SerializeField]
		private GameObject namePrefab;
	
		[SerializeField]
		private TMP_Text timingName;
	
		[SerializeField]
		private RectTransform timingRect;
	
		[SerializeField]
		private float timingFieldRatio = 0.2f;
	
		private readonly List<GameObject> nameTexts = new List<GameObject>();
	
		/// <summary>Total width in normalized anchor units of the argument labels, used to map the horizontal scrollbar value to an offset.</summary>
		private float scrollableLength;
	
		/// <summary>Rebuilds the argument labels for the given names, sizing each field so at most maxNumVisibleFields are visible before scrolling.</summary>
		public void SetupFields(string[] names, int maxNumVisibleFields)
		{
			foreach (GameObject nameText in nameTexts)
			{
				Object.Destroy(nameText);
			}
			nameTexts.Clear();
			float timingAnchorMaxX = ((names.Length != 0) ? timingFieldRatio : 1f);
			timingRect.anchorMin = Vector2.zero;
			timingRect.anchorMax = new Vector2(timingAnchorMaxX, 1f);
			timingRect.offsetMin = Vector2.zero;
			timingRect.offsetMax = Vector2.zero;
			if (names.Length == 0)
			{
				return;
			}
			float fieldWidth = Mathf.Max((1f - timingFieldRatio) / maxNumVisibleFields, (1f - timingFieldRatio) / names.Length);
			scrollableLength = names.Length * fieldWidth - 1f + timingAnchorMaxX;
			for (int i = 0; i < names.Length; i++)
			{
				string name = names[i];
				GameObject instance = Object.Instantiate(namePrefab, nameTransform);
				RectTransform instanceRect = instance.GetComponent<RectTransform>();
				instanceRect.anchorMin = new Vector2(i * fieldWidth + timingFieldRatio, 0f);
				instanceRect.anchorMax = new Vector2((i + 1) * fieldWidth + timingFieldRatio, 1f);
				instanceRect.offsetMin = Vector2.zero;
				instanceRect.offsetMax = Vector2.zero;
				TMP_Text nameLabel = instance.GetComponentInChildren<TMP_Text>();
				nameLabel.text = name;
				nameTexts.Add(instance);
			}
		}
	
		public void SetFieldOffsetX(float x)
		{
			float offset = (0f - x) * scrollableLength;
			nameTransform.anchorMin = new Vector2(offset, 0f);
			float offsetMax = (1f - x * scrollableLength);
			nameTransform.anchorMax = new Vector2(offsetMax, 1f);
		}
	}
	
}