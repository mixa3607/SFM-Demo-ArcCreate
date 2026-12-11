using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ArcCreate;
using ArcCreate.Utility;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

/// <summary>Static localization service that loads YAML locale files from StreamingAssets and resolves keys through the S() overloads, raising OnLocaleChanged after a reload.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
public static class I18n
{
	/// <summary>Deserialized entry from locale_list.yml describing one selectable locale.</summary>
	public class LocaleEntry
	{
		public string Id { get; set; }

		public string CodeName { get; set; }

		public string LocalName { get; set; }
	}

	/// <summary>Fallback locale id used when the saved or system locale is unavailable.</summary>
	public const string DefaultLocale = "en-us";

	private const string MissingLocale = "Missing locale: ({0}){1}";

	private static readonly Dictionary<string, string> DefaultStrings = new Dictionary<string, string>();

	private static Dictionary<string, string> strings = new Dictionary<string, string>();

	public static string CurrentLocale { get; private set; } = DefaultLocale;

	public static List<LocaleEntry> LocaleList { get; private set; } = new List<LocaleEntry>();

	public static string LocaleDirectory
	{
		get
		{
			return Path.Combine(Application.streamingAssetsPath, "Locales");
		}
	}

	public static string LocaleListPath
	{
		get
		{
			return Path.Combine(Application.streamingAssetsPath, "locale_list.yml");
		}
	}

	public static event Action OnLocaleChanged;

	public static async UniTask Initialize()
	{
		string currentLocale = ArcCreate.Settings.Locale.Value;
		await UpdateLocaleList();

		bool isAvailable = false;
		foreach (LocaleEntry entry in LocaleList)
		{
			if (entry.Id == currentLocale)
			{
				isAvailable = true;
				break;
			}
		}
		if (!isAvailable)
		{
			currentLocale = string.Empty;
		}

		if (string.IsNullOrEmpty(currentLocale))
		{
			string systemLanguage = Application.systemLanguage.ToString();
			foreach (LocaleEntry entry in LocaleList)
			{
				if (entry.CodeName == systemLanguage)
				{
					currentLocale = entry.Id;
					break;
				}
			}
		}

		currentLocale = (string.IsNullOrEmpty(currentLocale) ? DefaultLocale : currentLocale);
		CurrentLocale = currentLocale;

		string path = Path.Combine(LocaleDirectory, CurrentLocale) + ".yml";
		if (CurrentLocale != DefaultLocale)
		{
			string defaultPath = Path.Combine(LocaleDirectory, DefaultLocale) + ".yml";
			if (Application.platform == RuntimePlatform.Android)
			{
				await StartLoadingLocaleWithUnityWeb(defaultPath, DefaultStrings, false);
			}
			else
			{
				LoadLocale(defaultPath, DefaultStrings, false);
			}
		}

		if (Application.platform == RuntimePlatform.Android)
		{
			await StartLoadingLocaleWithUnityWeb(path, strings);
		}
		else
		{
			LoadLocale(path, strings);
		}
	}

	public static string S(string key)
	{
		if (strings.Count == 0)
		{
			if (CurrentLocale != DefaultLocale)
			{
				string defaultPath = Path.Combine(LocaleDirectory, DefaultLocale) + ".yml";
				LoadLocale(defaultPath, DefaultStrings, false);
			}
			string path = Path.Combine(LocaleDirectory, CurrentLocale) + ".yml";
			LoadLocale(path, strings);
		}

		if (!strings.ContainsKey(key))
		{
			if (!DefaultStrings.ContainsKey(key))
			{
				string missing = string.Format(MissingLocale, CurrentLocale, key);
				Debug.LogWarning(missing);
				return missing;
			}
			return DefaultStrings[key];
		}
		return strings[key];
	}

	public static string S(string key, params object[] args)
	{
		for (int i = 0; i < args.Length; i++)
		{
			args[i] = args[i].ToString().Replace("\\", "\\\\");
		}
		string format = S(key);
		return string.Format(format, args);
	}

	public static string S(string key, Dictionary<string, object> args)
	{
		string input = S(key);
		return Regex.Replace(input, "{([^}]+)}", (Match match) =>
		{
			if (args.TryGetValue(match.Groups[1].Value, out object value))
			{
				return value.ToString().Replace("\\", "\\\\");
			}
			return "???";
		});
	}

	public static void SetLocale(string locale)
	{
		string previousLocale = CurrentLocale;
		Dictionary<string, string> previousStrings = new Dictionary<string, string>(strings);
		try
		{
			CurrentLocale = locale;
			if (CurrentLocale != DefaultLocale)
			{
				string defaultPath = Path.Combine(LocaleDirectory, DefaultLocale) + ".yml";
				LoadLocale(defaultPath, DefaultStrings, false);
			}
			string path = Path.Combine(LocaleDirectory, CurrentLocale) + ".yml";
			LoadLocale(path, strings);
		}
		catch (Exception ex)
		{
			CurrentLocale = previousLocale;
			strings = previousStrings;
			string logPath = Path.Combine(Application.temporaryCachePath, "error_log.txt");
			File.WriteAllText(logPath, string.Format("Locale file loading error\n\n{0}", ex));
			throw;
		}
	}

	public static async UniTask ReportMissingEntries()
	{
		string path = Path.Combine(LocaleDirectory, "report.txt");
		Debug.Log("Checking for missing localization entries of locale " + CurrentLocale);
		await UniTask.NextFrame();

		using FileStream stream = File.OpenWrite(path);
		using StreamWriter writer = new StreamWriter(stream);
		await writer.WriteLineAsync("Report missing localization entries for locale " + CurrentLocale);
		await writer.WriteLineAsync("-----");

		int count = 0;
		foreach (KeyValuePair<string, string> entry in DefaultStrings)
		{
			if (!strings.ContainsKey(entry.Key))
			{
				await writer.WriteLineAsync("- Missing entry: \"" + entry.Key + "\" with content: \"" + entry.Value + "\"");
				count++;
			}
			await UniTask.NextFrame();
		}

		await writer.WriteLineAsync("-----");
		await writer.WriteLineAsync(string.Format("Found {0} missing entries.", count));
		writer.Flush();
		writer.Close();
		Debug.Log("Check complete. Report file was created at " + path);
		Shell.OpenExplorer(path);
	}

	public static string GetLocalName(string id)
	{
		foreach (LocaleEntry entry in LocaleList)
		{
			if (entry.Id == id)
			{
				return entry.LocalName;
			}
		}
		return id;
	}

	private static void LoadLocale(string path, Dictionary<string, string> target, bool invoke = true)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			StartLoadingLocaleWithUnityWeb(path, target, invoke).Forget();
			return;
		}

		if (!File.Exists(path))
		{
			throw new FileNotFoundException(path);
		}

		using FileStream stream = File.OpenRead(path);
		target.Clear();
		using StreamReader input = new StreamReader(stream);
		YamlExtractor.ExtractTo(target, input);

		if (invoke)
		{
			OnLocaleChanged?.Invoke();
		}
	}

	private static UniTask StartLoadingLocaleWithUnityWeb(string path, Dictionary<string, string> target, bool invoke = true)
	{
		target.Clear();
		UnityWebRequest req = UnityWebRequest.Get(path);
		UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = req.SendWebRequest().GetAwaiter();
		UniTaskCompletionSource completionSource = new UniTaskCompletionSource();

		void CompleteLoading()
		{
			try
			{
				awaiter.GetResult();
				if (!string.IsNullOrEmpty(req.error))
				{
					Debug.LogWarning("Couldn't load locale file at " + path);
				}
				else
				{
					string localeYaml = req.downloadHandler.text;
					YamlExtractor.ExtractTo(target, new StringReader(localeYaml));
					if (invoke)
					{
						OnLocaleChanged?.Invoke();
					}
				}
				completionSource.TrySetResult();
			}
			catch (Exception ex)
			{
				completionSource.TrySetException(ex);
			}
			finally
			{
				req.Dispose();
			}
		}

		if (awaiter.IsCompleted)
		{
			CompleteLoading();
		}
		else
		{
			awaiter.UnsafeOnCompleted(CompleteLoading);
		}
		return completionSource.Task;
	}

	private static async UniTask UpdateLocaleList()
	{
		string localeListYaml;
		if (Application.platform == RuntimePlatform.Android)
		{
			localeListYaml = string.Empty;
			using UnityWebRequest req = UnityWebRequest.Get(LocaleListPath);
			await req.SendWebRequest();
			if (!string.IsNullOrEmpty(req.error))
			{
				Debug.LogWarning("Couldn't load locale file at " + LocaleListPath);
				return;
			}
			localeListYaml = req.downloadHandler.text;
		}
		else
		{
			localeListYaml = File.ReadAllText(LocaleListPath);
		}

		IDeserializer deserializer = new DeserializerBuilder().WithNamingConvention(new PascalCaseNamingConvention()).IgnoreUnmatchedProperties().Build();
		LocaleList = deserializer.Deserialize<List<LocaleEntry>>(localeListYaml);
	}
}
