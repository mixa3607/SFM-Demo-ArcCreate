using System.IO;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Selection.Interface
{
	/// <summary>Loads StreamingAssets/credits.txt into the required TMP_Text and re-reads it whenever I18n raises OnLocaleChanged.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
	[RequireComponent(typeof(TMP_Text))]
	public class CreditsView : MonoBehaviour
	{
		private static readonly string CreditsPath;
	
		private void Awake()
		{
			I18n.OnLocaleChanged += Reload;
			StartReloading().Forget();
		}
	
		private void OnDestroy()
		{
			I18n.OnLocaleChanged -= Reload;
		}
	
		private void Reload()
		{
			StartReloading().Forget();
		}
	
		/// <summary>Reads the credits file (via UnityWebRequest on Android), expands {i18nKey} placeholders with I18n.S and [localeId] with I18n.GetLocalName, then assigns the result to the TMP text.</summary>
		private async UniTask StartReloading()
		{
			TMP_Text creditsText = GetComponent<TMP_Text>();
			string content;
			if (Application.platform != RuntimePlatform.Android)
			{
				content = File.ReadAllText(CreditsPath);
			}
			else
			{
				using (UnityWebRequest req = UnityWebRequest.Get(CreditsPath))
				{
					UnityWebRequestAsyncOperation operation = req.SendWebRequest();
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = UnityAsyncExtensions.GetAwaiter(operation);
					if (!awaiter.IsCompleted)
					{
						UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
						awaiter.UnsafeOnCompleted(() =>
						{
							completionSource.TrySetResult();
						});
						await completionSource.Task;
					}
					awaiter.GetResult();
					if (!string.IsNullOrEmpty(req.error))
					{
						Debug.LogWarning("Couldn't load credit file at " + CreditsPath);
						return;
					}
					content = req.downloadHandler.text;
				}
			}
			content = Regex.Replace(content, "{([^}]+)}", (Match match) => I18n.S(match.Groups[1].Value));
			content = Regex.Replace(content, "\\[([^\\]]+)\\]", (Match match) => I18n.GetLocalName(match.Groups[1].Value));
			creditsText.text = content;
		}
	
		static CreditsView()
		{
			CreditsPath = Path.Combine(Application.streamingAssetsPath, "credits.txt");
		}
	}
	
}