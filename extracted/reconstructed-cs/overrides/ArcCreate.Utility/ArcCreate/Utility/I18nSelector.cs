using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Utility;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class I18nSelector : MonoBehaviour
{
	[SerializeField]
	private TMP_Dropdown dropdown;

	[SerializeField]
	private Button reloadButton;

	[SerializeField]
	private Button openFolderButton;

	[SerializeField]
	private Button reportMissingButton;

	private List<I18n.LocaleEntry> options;

	private void Awake()
	{
		dropdown.onValueChanged.AddListener(OnDropdown);
		I18n.OnLocaleChanged += Reload;
		if (reloadButton != null)
		{
			reloadButton.onClick.AddListener(Reload);
		}
		if (openFolderButton != null)
		{
			openFolderButton.onClick.AddListener(OpenFolder);
		}
		if (reportMissingButton != null)
		{
			reportMissingButton.onClick.AddListener(ReportMissing);
		}
		Reload();
	}

	private void OnDestroy()
	{
		dropdown.onValueChanged.RemoveListener(OnDropdown);
		I18n.OnLocaleChanged -= Reload;
		if (reloadButton != null)
		{
			reloadButton.onClick.RemoveListener(Reload);
		}
		if (openFolderButton != null)
		{
			openFolderButton.onClick.RemoveListener(OpenFolder);
		}
		if (reportMissingButton != null)
		{
			reportMissingButton.onClick.RemoveListener(ReportMissing);
		}
	}

	private void ReportMissing()
	{
		I18n.ReportMissingEntries().Forget();
	}

	private void OnDropdown(int opt)
	{
		int index = ((opt >= 0) ? opt : 0);
		if (index > options.Count - 1)
		{
			index = options.Count - 1;
		}
		Settings.Locale.Value = options[index].Id;
		I18n.SetLocale(Settings.Locale.Value);
	}

	private void Reload()
	{
		List<I18n.LocaleEntry> localeList = I18n.LocaleList;
		options = localeList;
		dropdown.options = localeList.Select((I18n.LocaleEntry s) => new TMP_Dropdown.OptionData(s.LocalName)).ToList();
		for (int i = 0; i < options.Count; i++)
		{
			if (options[i].Id == I18n.CurrentLocale)
			{
				dropdown.SetValueWithoutNotify(i);
				if (reportMissingButton != null)
				{
					reportMissingButton.interactable = I18n.CurrentLocale != "en-us";
				}
				break;
			}
		}
	}

	private void OpenFolder()
	{
		Shell.OpenExplorer(I18n.LocaleDirectory);
	}
}
