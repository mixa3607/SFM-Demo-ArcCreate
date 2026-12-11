using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Static utility that resolves key aliases and parses keystrokes for navigation keybinds, owning the alias tables consumed by NavigationService and KeystrokeDisplay.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public static class KeybindUtils
	{
		/// <summary>Maps lowercase key aliases and shifted symbols to Unity KeyCodes used during keybind parsing.</summary>
		public static readonly Dictionary<string, KeyCode> KeyboardAlias = new Dictionary<string, KeyCode>
		{
			{
				"a",
				KeyCode.A
			},
			{
				"b",
				KeyCode.B
			},
			{
				"c",
				KeyCode.C
			},
			{
				"d",
				KeyCode.D
			},
			{
				"e",
				KeyCode.E
			},
			{
				"f",
				KeyCode.F
			},
			{
				"g",
				KeyCode.G
			},
			{
				"h",
				KeyCode.H
			},
			{
				"i",
				KeyCode.I
			},
			{
				"j",
				KeyCode.J
			},
			{
				"k",
				KeyCode.K
			},
			{
				"l",
				KeyCode.L
			},
			{
				"m",
				KeyCode.M
			},
			{
				"n",
				KeyCode.N
			},
			{
				"o",
				KeyCode.O
			},
			{
				"p",
				KeyCode.P
			},
			{
				"q",
				KeyCode.Q
			},
			{
				"r",
				KeyCode.R
			},
			{
				"s",
				KeyCode.S
			},
			{
				"t",
				KeyCode.T
			},
			{
				"u",
				KeyCode.U
			},
			{
				"v",
				KeyCode.V
			},
			{
				"w",
				KeyCode.W
			},
			{
				"x",
				KeyCode.X
			},
			{
				"y",
				KeyCode.Y
			},
			{
				"z",
				KeyCode.Z
			},
			{
				"left",
				KeyCode.LeftArrow
			},
			{
				"leftarrow",
				KeyCode.LeftArrow
			},
			{
				"arrowleft",
				KeyCode.LeftArrow
			},
			{
				"right",
				KeyCode.RightArrow
			},
			{
				"rightarrow",
				KeyCode.RightArrow
			},
			{
				"arrowright",
				KeyCode.RightArrow
			},
			{
				"up",
				KeyCode.UpArrow
			},
			{
				"uparrow",
				KeyCode.UpArrow
			},
			{
				"arrowup",
				KeyCode.UpArrow
			},
			{
				"down",
				KeyCode.DownArrow
			},
			{
				"downarrow",
				KeyCode.DownArrow
			},
			{
				"arrowdown",
				KeyCode.DownArrow
			},
			{
				"backquote",
				KeyCode.BackQuote
			},
			{
				"quote",
				KeyCode.Quote
			},
			{
				"semicolon",
				KeyCode.Semicolon
			},
			{
				"comma",
				KeyCode.Comma
			},
			{
				"period",
				KeyCode.Period
			},
			{
				"slash",
				KeyCode.Slash
			},
			{
				"backslash",
				KeyCode.Backslash
			},
			{
				"leftbracket",
				KeyCode.LeftBracket
			},
			{
				"rightbracket",
				KeyCode.RightBracket
			},
			{
				"minus",
				KeyCode.Minus
			},
			{
				"equals",
				KeyCode.Equals
			},
			{
				"`",
				KeyCode.BackQuote
			},
			{
				"'",
				KeyCode.Quote
			},
			{
				";",
				KeyCode.Semicolon
			},
			{
				",",
				KeyCode.Comma
			},
			{
				".",
				KeyCode.Period
			},
			{
				"/",
				KeyCode.Slash
			},
			{
				"\\",
				KeyCode.Backslash
			},
			{
				"[",
				KeyCode.LeftBracket
			},
			{
				"]",
				KeyCode.RightBracket
			},
			{
				"-",
				KeyCode.Minus
			},
			{
				"=",
				KeyCode.Equals
			},
			{
				"bs",
				KeyCode.Backspace
			},
			{
				"backspace",
				KeyCode.Backspace
			},
			{
				"menu",
				KeyCode.Menu
			},
			{
				"apps",
				KeyCode.Menu
			},
			{
				"contextmenu",
				KeyCode.Menu
			},
			{
				"del",
				KeyCode.Delete
			},
			{
				"delete",
				KeyCode.Delete
			},
			{
				"return",
				KeyCode.Return
			},
			{
				"cr",
				KeyCode.Return
			},
			{
				"enter",
				KeyCode.Return
			},
			{
				"esc",
				KeyCode.Escape
			},
			{
				"escape",
				KeyCode.Escape
			},
			{
				"pgup",
				KeyCode.PageUp
			},
			{
				"pageup",
				KeyCode.PageUp
			},
			{
				"pgdn",
				KeyCode.PageDown
			},
			{
				"pagedown",
				KeyCode.PageDown
			},
			{
				"space",
				KeyCode.Space
			},
			{
				"tab",
				KeyCode.Tab
			},
			{
				"leftshift",
				KeyCode.LeftShift
			},
			{
				"rightshift",
				KeyCode.RightShift
			},
			{
				"shift",
				KeyCode.LeftShift
			},
			{
				"leftalt",
				KeyCode.LeftAlt
			},
			{
				"rightalt",
				KeyCode.RightAlt
			},
			{
				"alt",
				KeyCode.LeftAlt
			},
			{
				"altgr",
				KeyCode.AltGr
			},
			{
				"leftctrl",
				KeyCode.LeftControl
			},
			{
				"rightctrl",
				KeyCode.RightControl
			},
			{
				"ctrl",
				KeyCode.LeftControl
			},
			{
				"leftmeta",
				KeyCode.LeftWindows
			},
			{
				"leftwindows",
				KeyCode.LeftWindows
			},
			{
				"leftapple",
				KeyCode.LeftMeta
			},
			{
				"leftcommand",
				KeyCode.LeftMeta
			},
			{
				"rightmeta",
				KeyCode.RightWindows
			},
			{
				"rightwindows",
				KeyCode.RightWindows
			},
			{
				"rightapple",
				KeyCode.RightMeta
			},
			{
				"rightcommand",
				KeyCode.RightMeta
			},
			{
				"meta",
				KeyCode.LeftWindows
			},
			{
				"windows",
				KeyCode.LeftWindows
			},
			{
				"apple",
				KeyCode.LeftMeta
			},
			{
				"command",
				KeyCode.LeftMeta
			},
			{
				"home",
				KeyCode.Home
			},
			{
				"end",
				KeyCode.End
			},
			{
				"insert",
				KeyCode.Insert
			},
			{
				"capslock",
				KeyCode.CapsLock
			},
			{
				"numlock",
				KeyCode.Numlock
			},
			{
				"printscreen",
				KeyCode.Print
			},
			{
				"prtscn",
				KeyCode.Print
			},
			{
				"scrolllock",
				KeyCode.ScrollLock
			},
			{
				"pause",
				KeyCode.Pause
			},
			{
				"digit1",
				KeyCode.Alpha1
			},
			{
				"digit2",
				KeyCode.Alpha2
			},
			{
				"digit3",
				KeyCode.Alpha3
			},
			{
				"digit4",
				KeyCode.Alpha4
			},
			{
				"digit5",
				KeyCode.Alpha5
			},
			{
				"digit6",
				KeyCode.Alpha6
			},
			{
				"digit7",
				KeyCode.Alpha7
			},
			{
				"digit8",
				KeyCode.Alpha8
			},
			{
				"digit9",
				KeyCode.Alpha9
			},
			{
				"digit0",
				KeyCode.Alpha0
			},
			{
				"1",
				KeyCode.Alpha1
			},
			{
				"2",
				KeyCode.Alpha2
			},
			{
				"3",
				KeyCode.Alpha3
			},
			{
				"4",
				KeyCode.Alpha4
			},
			{
				"5",
				KeyCode.Alpha5
			},
			{
				"6",
				KeyCode.Alpha6
			},
			{
				"7",
				KeyCode.Alpha7
			},
			{
				"8",
				KeyCode.Alpha8
			},
			{
				"9",
				KeyCode.Alpha9
			},
			{
				"0",
				KeyCode.Alpha0
			},
			{
				"numpad0",
				KeyCode.Keypad0
			},
			{
				"numpad1",
				KeyCode.Keypad1
			},
			{
				"numpad2",
				KeyCode.Keypad2
			},
			{
				"numpad3",
				KeyCode.Keypad3
			},
			{
				"numpad4",
				KeyCode.Keypad4
			},
			{
				"numpad5",
				KeyCode.Keypad5
			},
			{
				"numpad6",
				KeyCode.Keypad6
			},
			{
				"numpad7",
				KeyCode.Keypad7
			},
			{
				"numpad8",
				KeyCode.Keypad8
			},
			{
				"numpad9",
				KeyCode.Keypad9
			},
			{
				"numpadenter",
				KeyCode.KeypadEnter
			},
			{
				"numpaddivide",
				KeyCode.KeypadDivide
			},
			{
				"numpadmultiply",
				KeyCode.KeypadMultiply
			},
			{
				"numpadplus",
				KeyCode.KeypadPlus
			},
			{
				"numpadminus",
				KeyCode.KeypadMinus
			},
			{
				"numpadperiod",
				KeyCode.KeypadPeriod
			},
			{
				"numpadequals",
				KeyCode.KeypadEquals
			},
			{
				"f1",
				KeyCode.F1
			},
			{
				"f2",
				KeyCode.F2
			},
			{
				"f3",
				KeyCode.F3
			},
			{
				"f4",
				KeyCode.F4
			},
			{
				"f5",
				KeyCode.F5
			},
			{
				"f6",
				KeyCode.F6
			},
			{
				"f7",
				KeyCode.F7
			},
			{
				"f8",
				KeyCode.F8
			},
			{
				"f9",
				KeyCode.F9
			},
			{
				"f10",
				KeyCode.F10
			},
			{
				"f11",
				KeyCode.F11
			},
			{
				"f12",
				KeyCode.F12
			},
			{
				"~",
				KeyCode.BackQuote
			},
			{
				"_",
				KeyCode.Minus
			},
			{
				"+",
				KeyCode.Equals
			},
			{
				"{",
				KeyCode.LeftBracket
			},
			{
				"}",
				KeyCode.RightBracket
			},
			{
				"|",
				KeyCode.Backslash
			},
			{
				":",
				KeyCode.Semicolon
			},
			{
				"\"",
				KeyCode.Quote
			},
			{
				"<",
				KeyCode.Comma
			},
			{
				">",
				KeyCode.Period
			},
			{
				"?",
				KeyCode.Slash
			},
			{
				"!",
				KeyCode.Alpha1
			},
			{
				"@",
				KeyCode.Alpha2
			},
			{
				"#",
				KeyCode.Alpha3
			},
			{
				"$",
				KeyCode.Alpha4
			},
			{
				"%",
				KeyCode.Alpha5
			},
			{
				"^",
				KeyCode.Alpha6
			},
			{
				"&",
				KeyCode.Alpha7
			},
			{
				"*",
				KeyCode.Alpha8
			},
			{
				"(",
				KeyCode.Alpha9
			},
			{
				")",
				KeyCode.Alpha0
			},
			{
				"mouse1",
				KeyCode.Mouse0
			},
			{
				"btn1",
				KeyCode.Mouse0
			},
			{
				"button1",
				KeyCode.Mouse0
			},
			{
				"mouse2",
				KeyCode.Mouse1
			},
			{
				"btn2",
				KeyCode.Mouse1
			},
			{
				"button2",
				KeyCode.Mouse1
			},
			{
				"mouse3",
				KeyCode.Mouse2
			},
			{
				"btn3",
				KeyCode.Mouse2
			},
			{
				"button3",
				KeyCode.Mouse2
			}
		};
	
		/// <summary>Symbols that require an implicit Shift modifier when parsed from a single-character keybind token.</summary>
		public static readonly HashSet<string> IsShiftedKey;
	
		/// <summary>Reverse lookup producing display labels (e.g. "LShift", "Numpad 1") for KeyCodes shown to the user.</summary>
		public static readonly Dictionary<KeyCode, string> KeyToString;
	
		/// <summary>Letter modifiers (c/s/a) accepted inside &lt;...&gt; keystrokes, mapped to their left-side modifier keys.</summary>
		public static readonly Dictionary<string, KeyCode> ModMap;
	
		public static bool TryGetKeyCode(string alias, out KeyCode key)
		{
			string lowerAlias = alias.ToLower();
			if (!KeyboardAlias.TryGetValue(lowerAlias, out key))
			{
				key = KeyCode.None;
				return false;
			}
			return true;
		}
	
		public static string GetString(KeyCode key)
		{
			if (!KeyToString.TryGetValue(key, out var value))
			{
				return string.Empty;
			}
			return value;
		}
	
		public static bool TryParseKeybind(string keybindString, IAction action, out Keybind keybind, out string reason)
		{
			Regex regex = new Regex("<[^<>\\s]+>|[\\s\\S]|^$");
			MatchCollection matchCollection = regex.Matches(keybindString);
			Keystroke[] keystrokes = new Keystroke[matchCollection.Count];
			for (int i = 0; i < matchCollection.Count; i++)
			{
				string keystrokeString = matchCollection[i].Value;
				if (!TryParseKeystroke(keystrokeString, out var keystroke, out var innerReason))
				{
					keybind = null;
					reason = I18n.S("Compose.Exception.Navigation.ParseKeybind", new object[1] { innerReason });
					return false;
				}
				keystrokes[i] = keystroke;
			}
			keybind = new Keybind(keystrokes, action);
			reason = null;
			return true;
		}
	
		/// <summary>Parses a single keystroke token, honoring h (hold) and u (release) modifiers and rejecting duplicate modifiers.</summary>
		public static bool TryParseKeystroke(string keystrokeString, out Keystroke keystroke, out string reason)
		{
			keystroke = default;
			if (keystrokeString.Length == 1)
			{
				Regex whitespaceRegex = new Regex("\\s");
				if (whitespaceRegex.IsMatch(keystrokeString))
				{
					keystroke = default;
					reason = I18n.S("Compose.Exception.Navigation.ParseWhitespace");
					return false;
				}
				string lowerAlias = keystrokeString.ToLower();
				if (!KeyboardAlias.TryGetValue(lowerAlias, out var key))
				{
					keystroke = default;
					reason = I18n.S("Compose.Exception.Navigation.InvalidKey", new object[1] { keystrokeString });
					return false;
				}
				if (IsShiftedKey.Contains(keystrokeString) || char.IsUpper(keystrokeString[0]))
				{
					keystroke = new Keystroke(new KeyCode[1] { KeyCode.LeftShift }, key, actuateOnHold: false, actuateOnRelease: false);
				}
				else
				{
					keystroke = new Keystroke(key, actuateOnHold: false, actuateOnRelease: false);
				}
				reason = null;
				return true;
			}
			Regex keystrokeRegex = new Regex("^<((?:[a-z]-)*)([a-z\\d]+|[^<>\\s])>$", RegexOptions.IgnoreCase);
			MatchCollection matchCollection = keystrokeRegex.Matches(keystrokeString);
			if (matchCollection.Count != 1)
			{
				keystroke = default;
				reason = I18n.S("Compose.Exception.Navigation.InvalidKeystroke", new object[1] { keystrokeString });
				return false;
			}
			Match match = matchCollection[0];
			GroupCollection groups = match.Groups;
			if (groups.Count != 3)
			{
				keystroke = default;
				reason = I18n.S("Compose.Exception.Navigation.InvalidKeystroke", new object[1] { keystrokeString });
				return false;
			}
			string modifiersString = groups[1].Value.ToLower();
			string keyString = groups[2].Value;
			string keyAlias = keyString.ToLower();
			if (!KeyboardAlias.TryGetValue(keyAlias, out var keyCode))
			{
				keystroke = default;
				reason = I18n.S("Compose.Exception.Navigation.InvalidKey", new object[1] { keyString });
				return false;
			}
			keystroke = new Keystroke(keyCode, actuateOnHold: false, actuateOnRelease: false);
			HashSet<KeyCode> hashSet = new HashSet<KeyCode>();
			if (IsShiftedKey.Contains(keyString) || (keyString.Length == 1 && char.IsUpper(keyString[0])))
			{
				hashSet.Add(KeyCode.LeftShift);
			}
			string[] parts = modifiersString.Split('-');
			for (int i = 0; i < parts.Length - 1; i++)
			{
				string part = parts[i].ToLower();
				if (part == "u")
				{
					bool wasSet = keystroke.ActuateOnRelease;
					keystroke.ActuateOnRelease = true;
					if (wasSet)
					{
						keystroke = default;
						reason = I18n.S("Compose.Exception.Navigation.DuplicateModifier", new object[1] { part });
						return false;
					}
				}
				else if (part == "h")
				{
					bool wasSet = keystroke.ActuateOnHold;
					keystroke.ActuateOnHold = true;
					if (wasSet)
					{
						keystroke = default;
						reason = I18n.S("Compose.Exception.Navigation.DuplicateModifier", new object[1] { part });
						return false;
					}
				}
				else if (ModMap.ContainsKey(part))
				{
					KeyCode modifier = ModMap[part];
					bool alreadyPresent = hashSet.Contains(modifier);
					hashSet.Add(modifier);
					if (alreadyPresent)
					{
						keystroke = default;
						reason = I18n.S("Compose.Exception.Navigation.DuplicateModifier", new object[1] { part });
						return false;
					}
				}
				else
				{
					keystroke = default;
					reason = I18n.S("Compose.Exception.Navigation.InvalidModifier", new object[1] { part });
					return false;
				}
			}
			keystroke.Modifiers = hashSet.ToArray();
			reason = null;
			return true;
		}
	
		static KeybindUtils()
		{
			HashSet<string> hashSet = new HashSet<string>();
			bool tildeAdded = hashSet.Add("~");
			bool exclamationAdded = hashSet.Add("!");
			bool atSignAdded = hashSet.Add("@");
			bool hashAdded = hashSet.Add("#");
			bool dollarAdded = hashSet.Add("$");
			bool percentAdded = hashSet.Add("%");
			bool caretAdded = hashSet.Add("^");
			bool ampersandAdded = hashSet.Add("&");
			bool asteriskAdded = hashSet.Add("*");
			bool leftParenAdded = hashSet.Add("(");
			bool rightParenAdded = hashSet.Add(")");
			bool underscoreAdded = hashSet.Add("_");
			bool plusAdded = hashSet.Add("+");
			bool leftBraceAdded = hashSet.Add("{");
			bool rightBraceAdded = hashSet.Add("}");
			bool pipeAdded = hashSet.Add("|");
			bool colonAdded = hashSet.Add(":");
			bool doubleQuoteAdded = hashSet.Add("\"");
			bool lessThanAdded = hashSet.Add("<");
			bool greaterThanAdded = hashSet.Add(">");
			bool questionMarkAdded = hashSet.Add("?");
			IsShiftedKey = hashSet;
			KeyToString = new Dictionary<KeyCode, string>
			{
				{
					KeyCode.A,
					"A"
				},
				{
					KeyCode.B,
					"B"
				},
				{
					KeyCode.C,
					"C"
				},
				{
					KeyCode.D,
					"D"
				},
				{
					KeyCode.E,
					"E"
				},
				{
					KeyCode.F,
					"F"
				},
				{
					KeyCode.G,
					"G"
				},
				{
					KeyCode.H,
					"H"
				},
				{
					KeyCode.I,
					"I"
				},
				{
					KeyCode.J,
					"J"
				},
				{
					KeyCode.K,
					"K"
				},
				{
					KeyCode.L,
					"L"
				},
				{
					KeyCode.M,
					"M"
				},
				{
					KeyCode.N,
					"N"
				},
				{
					KeyCode.O,
					"O"
				},
				{
					KeyCode.P,
					"P"
				},
				{
					KeyCode.Q,
					"Q"
				},
				{
					KeyCode.R,
					"R"
				},
				{
					KeyCode.S,
					"S"
				},
				{
					KeyCode.T,
					"T"
				},
				{
					KeyCode.U,
					"U"
				},
				{
					KeyCode.V,
					"V"
				},
				{
					KeyCode.W,
					"W"
				},
				{
					KeyCode.X,
					"X"
				},
				{
					KeyCode.Y,
					"Y"
				},
				{
					KeyCode.Z,
					"Z"
				},
				{
					KeyCode.LeftArrow,
					"←"
				},
				{
					KeyCode.RightArrow,
					"→"
				},
				{
					KeyCode.UpArrow,
					"↑"
				},
				{
					KeyCode.DownArrow,
					"↓"
				},
				{
					KeyCode.BackQuote,
					"`"
				},
				{
					KeyCode.Quote,
					"'"
				},
				{
					KeyCode.Semicolon,
					"\""
				},
				{
					KeyCode.Comma,
					","
				},
				{
					KeyCode.Period,
					"."
				},
				{
					KeyCode.Slash,
					"/"
				},
				{
					KeyCode.Backslash,
					"\\"
				},
				{
					KeyCode.LeftBracket,
					"["
				},
				{
					KeyCode.RightBracket,
					"]"
				},
				{
					KeyCode.Minus,
					"-"
				},
				{
					KeyCode.Equals,
					"="
				},
				{
					KeyCode.Backspace,
					"Backspace"
				},
				{
					KeyCode.Menu,
					"Menu"
				},
				{
					KeyCode.Delete,
					"Del"
				},
				{
					KeyCode.Return,
					"Enter"
				},
				{
					KeyCode.Escape,
					"Esc"
				},
				{
					KeyCode.PageUp,
					"PgUp"
				},
				{
					KeyCode.PageDown,
					"PgDn"
				},
				{
					KeyCode.Space,
					"␣"
				},
				{
					KeyCode.Tab,
					"Tab"
				},
				{
					KeyCode.LeftShift,
					"LShift"
				},
				{
					KeyCode.RightShift,
					"RShift"
				},
				{
					KeyCode.LeftAlt,
					"LAlt"
				},
				{
					KeyCode.RightAlt,
					"RAlt"
				},
				{
					KeyCode.LeftControl,
					"LCtrl"
				},
				{
					KeyCode.RightControl,
					"RCtrl"
				},
				{
					KeyCode.Home,
					"Home"
				},
				{
					KeyCode.End,
					"End"
				},
				{
					KeyCode.Insert,
					"Ins"
				},
				{
					KeyCode.CapsLock,
					"CapsLk"
				},
				{
					KeyCode.Numlock,
					"NumLk"
				},
				{
					KeyCode.Print,
					"PrtSc"
				},
				{
					KeyCode.ScrollLock,
					"ScrLk"
				},
				{
					KeyCode.Pause,
					"Pause"
				},
				{
					KeyCode.LeftWindows,
					"LWin"
				},
				{
					KeyCode.LeftMeta,
					"LWin"
				},
				{
					KeyCode.RightWindows,
					"RWin"
				},
				{
					KeyCode.RightMeta,
					"RWin"
				},
				{
					KeyCode.Alpha1,
					"1"
				},
				{
					KeyCode.Alpha2,
					"2"
				},
				{
					KeyCode.Alpha3,
					"3"
				},
				{
					KeyCode.Alpha4,
					"4"
				},
				{
					KeyCode.Alpha5,
					"5"
				},
				{
					KeyCode.Alpha6,
					"6"
				},
				{
					KeyCode.Alpha7,
					"7"
				},
				{
					KeyCode.Alpha8,
					"8"
				},
				{
					KeyCode.Alpha9,
					"9"
				},
				{
					KeyCode.Alpha0,
					"0"
				},
				{
					KeyCode.Keypad0,
					"Numpad 0"
				},
				{
					KeyCode.Keypad1,
					"Numpad 1"
				},
				{
					KeyCode.Keypad2,
					"Numpad 2"
				},
				{
					KeyCode.Keypad3,
					"Numpad 3"
				},
				{
					KeyCode.Keypad4,
					"Numpad 4"
				},
				{
					KeyCode.Keypad5,
					"Numpad 5"
				},
				{
					KeyCode.Keypad6,
					"Numpad 6"
				},
				{
					KeyCode.Keypad7,
					"Numpad 7"
				},
				{
					KeyCode.Keypad8,
					"Numpad 8"
				},
				{
					KeyCode.Keypad9,
					"Numpad 9"
				},
				{
					KeyCode.KeypadEnter,
					"Numpad Enter"
				},
				{
					KeyCode.KeypadDivide,
					"Numpad /"
				},
				{
					KeyCode.KeypadMultiply,
					"Numpad *"
				},
				{
					KeyCode.KeypadPlus,
					"Numpad +"
				},
				{
					KeyCode.KeypadMinus,
					"Numpad -"
				},
				{
					KeyCode.KeypadPeriod,
					"Numpad ."
				},
				{
					KeyCode.KeypadEquals,
					"Numpad ="
				},
				{
					KeyCode.F1,
					"F1"
				},
				{
					KeyCode.F2,
					"F2"
				},
				{
					KeyCode.F3,
					"F3"
				},
				{
					KeyCode.F4,
					"F4"
				},
				{
					KeyCode.F5,
					"F5"
				},
				{
					KeyCode.F6,
					"F6"
				},
				{
					KeyCode.F7,
					"F7"
				},
				{
					KeyCode.F8,
					"F8"
				},
				{
					KeyCode.F9,
					"F9"
				},
				{
					KeyCode.F10,
					"F10"
				},
				{
					KeyCode.F11,
					"F11"
				},
				{
					KeyCode.F12,
					"F12"
				},
				{
					KeyCode.Mouse0,
					"LMouse"
				},
				{
					KeyCode.Mouse1,
					"RMouse"
				},
				{
					KeyCode.Mouse2,
					"MMouse"
				}
			};
			ModMap = new Dictionary<string, KeyCode>
			{
				{
					"c",
					KeyCode.LeftControl
				},
				{
					"s",
					KeyCode.LeftShift
				},
				{
					"a",
					KeyCode.LeftAlt
				}
			};
		}
	}
	
}