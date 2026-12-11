using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Popups;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose
{
	/// <summary>Dispatches hidden keyword-triggered notifications and applies their optional visual or audio effects.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public static class EasterEggs
	{
		/// <summary>Graphics registered by UI components whose colors are animated by the "pentachrome" effect.</summary>
		private static readonly HashSet<Graphic> AffectedByColor;
	
		private static readonly Color Red;
	
		private static readonly Color Orange;
	
		private static readonly Color Yellow;
	
		private static readonly Color Green;
	
		private static readonly Color Blue;
	
		private static readonly Color Purple;
	
		/// <summary>Maps each trigger keyword to the notification text shown when it is entered.</summary>
		private static readonly Dictionary<string, string> Strings;
	
		public static void AddAffectedByColor(Graphic graphic)
		{
			AffectedByColor.Add(graphic);
		}
	
		public static void RemoveAffectedByColor(Graphic graphic)
		{
			AffectedByColor.Remove(graphic);
		}
	
		/// <summary>Shows the Easter egg for the given keyword and returns whether a matching entry existed; "triggeron"/"triggeroff" toggle the global setting and "random" picks any entry.</summary>
		public static bool TryTrigger(string triggerKey)
		{
			if (triggerKey == "random")
			{
				List<string> keys = Strings.Keys.ToList();
				string key = keys[Random.Range(0, keys.Count)];
				Display(key);
				return true;
			}
			if (triggerKey == "triggeron")
			{
				Settings.EnableEasterEggs.Value = true;
			}
			else if (triggerKey == "triggeroff")
			{
				Settings.EnableEasterEggs.Value = false;
			}
			if (!Strings.ContainsKey(triggerKey))
			{
				return false;
			}
			Display(triggerKey);
			return true;
		}
	
		/// <summary>Shows a randomly chosen Easter egg notification.</summary>
		public static void ShowRandom()
		{
			List<string> keys = Strings.Keys.ToList();
			string key = keys[Random.Range(0, keys.Count)];
			Display(key);
		}
	
		/// <summary>Shows the notification for the keyword and runs its special effect: a rainbow color cycle for "pentachrome" and a sound for "vineboom".</summary>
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
	
}