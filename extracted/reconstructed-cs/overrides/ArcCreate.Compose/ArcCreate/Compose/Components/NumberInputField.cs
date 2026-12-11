using System.Threading;
using ArcCreate.Utility.Parser;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[RequireComponent(typeof(TMP_InputField))]
public class NumberInputField : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private TMP_InputField inputField;

	[SerializeField]
	private Button increaseButton;

	[SerializeField]
	private Button decreaseButton;

	[SerializeField]
	private float increment;

	[SerializeField]
	private int debounceMs = 1000;

	private CancellationTokenSource cts = new CancellationTokenSource();

	public void OnPointerEnter(PointerEventData eventData)
	{
		increaseButton.gameObject.SetActive(value: true);
		decreaseButton.gameObject.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		increaseButton.gameObject.SetActive(value: false);
		decreaseButton.gameObject.SetActive(value: false);
	}

	private void Increment()
	{
		if (Evaluator.TryFloat(inputField.text, out float value))
		{
			value += increment;
			string str = value.ToString();
			inputField.text = str;
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
			StartNotifying(cts.Token, str).Forget();
		}
	}

	private void Decrement()
	{
		if (Evaluator.TryFloat(inputField.text, out float value))
		{
			value -= increment;
			string str = value.ToString();
			inputField.text = str;
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
			StartNotifying(cts.Token, str).Forget();
		}
	}

	private async UniTask StartNotifying(CancellationToken ct, string str)
	{
		bool canceled = await UniTask.Delay(debounceMs, ignoreTimeScale: false, PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
		if (!canceled)
		{
			inputField.onEndEdit.Invoke(str);
		}
	}

	private void Awake()
	{
		inputField = GetComponent<TMP_InputField>();
		increaseButton.onClick.AddListener(Increment);
		decreaseButton.onClick.AddListener(Decrement);
		increaseButton.gameObject.SetActive(value: false);
		decreaseButton.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		increaseButton.onClick.RemoveAllListeners();
		decreaseButton.onClick.RemoveAllListeners();
	}
}
