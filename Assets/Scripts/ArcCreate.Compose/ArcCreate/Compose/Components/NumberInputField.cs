using System.Threading;
using ArcCreate.Utility.Parser;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>TMP_InputField wrapper that shows +/- buttons on hover and fires onEndEdit with the stepped value after a debounce.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[RequireComponent(typeof(TMP_InputField))]
	public class NumberInputField : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		private TMP_InputField inputField;
	
		[SerializeField]
		private Button increaseButton;
	
		[SerializeField]
		private Button decreaseButton;
	
		/// <summary>Amount added or subtracted from the current field value per button click.</summary>
		[SerializeField]
		private float increment;
	
		/// <summary>Delay in milliseconds before the stepped value is committed via onEndEdit.</summary>
		[SerializeField]
		private int debounceMs = 1000;
	
		/// <summary>Cancels the pending debounced notification whenever a new step is applied.</summary>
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
				string newText = value.ToString();
				inputField.text = newText;
				cts.Cancel();
				cts.Dispose();
				cts = new CancellationTokenSource();
				StartNotifying(cts.Token, newText).Forget();
			}
		}
	
		private void Decrement()
		{
			if (Evaluator.TryFloat(inputField.text, out float value))
			{
				value -= increment;
				string newText = value.ToString();
				inputField.text = newText;
				cts.Cancel();
				cts.Dispose();
				cts = new CancellationTokenSource();
				StartNotifying(cts.Token, newText).Forget();
			}
		}
	
		private async UniTask StartNotifying(CancellationToken ct, string pendingText)
		{
			bool canceled = await UniTask.Delay(debounceMs, ignoreTimeScale: false, PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
			if (!canceled)
			{
				inputField.onEndEdit.Invoke(pendingText);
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
	
}