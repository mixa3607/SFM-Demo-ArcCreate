using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[RequireComponent(typeof(Button))]
public class LinkButton : MonoBehaviour
{
	[SerializeField]
	private string targetLink;

	private void Awake()
	{
		Button component = GetComponent<Button>();
		UnityAction call = GoToTargetLink;
		component.onClick.AddListener(call);
	}

	private void OnDestroy()
	{
		Button component = GetComponent<Button>();
		UnityAction call = GoToTargetLink;
		component.onClick.RemoveListener(call);
	}

	private void GoToTargetLink()
	{
		Application.OpenURL(targetLink);
	}
}
