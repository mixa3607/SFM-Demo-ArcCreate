using UnityEngine;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public abstract class Dialog : MonoBehaviour
{
	private static int dialogCount;

	private static Dialog topmostDialog;

	private Dialog prevDialog;

	private Dialog nextDialog;

	public static bool IsAnyOpen => dialogCount > 0;

	public static void CloseTopmost()
	{
		if (topmostDialog != null)
		{
			topmostDialog.Close();
		}
	}

	public virtual void Open()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		int num = dialogCount + 1;
		dialogCount = num;
		Dialog dialog = topmostDialog;
		prevDialog = topmostDialog;
		if (dialog != null)
		{
			Dialog dialog2 = prevDialog;
			dialog2.nextDialog = this;
		}
		Transform transform = base.transform;
		transform.SetAsLastSibling();
		topmostDialog = this;
	}

	public virtual void Close()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		int num = dialogCount - 1;
		dialogCount = num;
		if (topmostDialog == this)
		{
			topmostDialog = prevDialog;
		}
		if (nextDialog != null)
		{
			Dialog dialog = nextDialog;
			dialog.prevDialog = prevDialog;
		}
	}
}
