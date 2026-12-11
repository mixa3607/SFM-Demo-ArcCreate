using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Popups;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public static class EasterEggs
{
	private static readonly HashSet<Graphic> AffectedByColor;

	private static readonly Color Red;

	private static readonly Color Orange;

	private static readonly Color Yellow;

	private static readonly Color Green;

	private static readonly Color Blue;

	private static readonly Color Purple;

	private static readonly Dictionary<string, string> Strings;

	public static void AddAffectedByColor(Graphic graphic)
	{
		AffectedByColor.Add(graphic);
	}

	public static void RemoveAffectedByColor(Graphic graphic)
	{
		AffectedByColor.Remove(graphic);
	}

	public static bool TryTrigger(string text)
	{
		if (text == "random")
		{
			List<string> list = Strings.Keys.ToList();
			string key = list[Random.Range(0, list.Count)];
			Display(key);
			return true;
		}
		if (text == "triggeron")
		{
			Settings.EnableEasterEggs.Value = true;
		}
		else if (text == "triggeroff")
		{
			Settings.EnableEasterEggs.Value = false;
		}
		if (!Strings.ContainsKey(text))
		{
			return false;
		}
		Display(text);
		return true;
	}

	public static void ShowRandom()
	{
		List<string> list = Strings.Keys.ToList();
		string key = list[Random.Range(0, list.Count)];
		Display(key);
	}

	private static void Display(string key)
	{
		Services.Popups.Notify(Severity.Info, Strings[key]);
		if (key == "pentachrome")
		{
			foreach (Graphic graphic in AffectedByColor)
			{
				graphic.color = Red;
				graphic.DOColor(Orange, 0.2f).OnComplete(() =>
				{
					graphic.DOColor(Yellow, 0.2f).OnComplete(() =>
					{
						graphic.DOColor(Green, 0.2f).OnComplete(() =>
						{
							graphic.DOColor(Blue, 0.2f).OnComplete(() =>
							{
								graphic.DOColor(Purple, 0.2f);
							});
						});
					});
				});
			}
		}
		if (key == "vineboom")
		{
			Services.Popups.PlayVineBoom();
		}
	}

	static EasterEggs()
	{
		AffectedByColor = new HashSet<Graphic>();
		Red.r = 0.44f;
		Red.g = 0.09f;
		Red.b = 0.09f;
		Red.a = 1f;
		Orange.r = 0.44f;
		Orange.g = 0.28f;
		Orange.b = 0.09f;
		Orange.a = 1f;
		Yellow.r = 0.43f;
		Yellow.g = 0.44f;
		Yellow.b = 0.09f;
		Yellow.a = 1f;
		Green.r = 0.11f;
		Green.g = 0.44f;
		Green.b = 0.09f;
		Green.a = 1f;
		Blue.r = 0.09f;
		Blue.g = 0.15f;
		Blue.b = 0.44f;
		Blue.a = 1f;
		Purple.r = 0.31f;
		Purple.g = 0.09f;
		Purple.b = 0.44f;
		Purple.a = 1f;
		Strings = new Dictionary<string, string>
		{
			{ "triggeron", "The chaos ensues..." },
			{ "triggeroff", "The chaos subsides..." },
			{ "nullapoptt", "null apo is not a 10.6" },
			{ "unsunscribe", "can i have chart file pls i just want to practice 🥰" },
			{ "overshart", "amazing 5⭐ overchart xoxo" },
			{ "xixi", "god not another one" },
			{ "btstan", "I question your tastes in music..." },
			{ "sdvx", "Let me guess. Sound Voltex?" },
			{ "pentachrome", "Hello!" },
			{ "vineboom", "🗿" },
			{ "inthatlight", "I find deliverance..." },
			{ "taronuke", "💕" },
			{ "camellia", "WE ARE READY TO BREAK YOUR REALITY" }
		};
	}
}
