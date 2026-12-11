using TMPro;
using UnityEngine;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[RequireComponent(typeof(TMP_Text))]
public class VersionDisplay : MonoBehaviour
{
	private void Awake()
	{
		TMP_Text component = GetComponent<TMP_Text>();
		component.text = I18n.S("Compose.UI.Startup.Version", new object[1] { Application.version });
	}
}
