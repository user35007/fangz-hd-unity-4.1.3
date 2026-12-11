using System;
using System.Collections.Generic;
using UnityEngine;

// The four gameplay actions the desktop port added, stored as plain
// PlayerPrefs entries so a rebound key survives a restart. Mouse buttons are
// deliberately not part of the table: left and right click stay attack and
// jump on top of whatever the keyboard is set to, so the mouse never becomes
// unable to play.
public enum BindAction
{
	Attack,
	Jump,
	WeaponNext,
	WeaponPrev
}

public static class KeyBindings
{
	private const string Prefix = "fz.bind.";

	private static readonly BindAction[] All =
	{
		BindAction.Attack,
		BindAction.Jump,
		BindAction.WeaponNext,
		BindAction.WeaponPrev
	};

	private static readonly KeyCode[][] DefaultKeys =
	{
		new KeyCode[2] { KeyCode.Comma, KeyCode.Space },
		new KeyCode[1] { KeyCode.Period },
		new KeyCode[1] { KeyCode.Slash },
		new KeyCode[0]
	};

	private static readonly KeyCode[][] DefaultPad =
	{
		new KeyCode[2] { KeyCode.JoystickButton2, KeyCode.JoystickButton1 },
		new KeyCode[1] { KeyCode.JoystickButton0 },
		new KeyCode[1] { KeyCode.JoystickButton5 },
		new KeyCode[1] { KeyCode.JoystickButton4 }
	};

	private static readonly Dictionary<BindAction, KeyCode[]> mKeys = new Dictionary<BindAction, KeyCode[]>();

	private static readonly Dictionary<BindAction, KeyCode[]> mPad = new Dictionary<BindAction, KeyCode[]>();

	private static bool mLoaded;

	public static void EnsureLoaded()
	{
		if (mLoaded)
		{
			return;
		}
		mLoaded = true;
		for (int i = 0; i < All.Length; i++)
		{
			BindAction action = All[i];
			mKeys[action] = Read(Pref(action, false), DefaultKeys[i]);
			mPad[action] = Read(Pref(action, true), DefaultPad[i]);
		}
	}

	public static KeyCode[] Keys(BindAction action)
	{
		EnsureLoaded();
		return mKeys[action];
	}

	public static KeyCode[] Pad(BindAction action)
	{
		EnsureLoaded();
		return mPad[action];
	}

	public static bool IsHeld(BindAction action)
	{
		KeyCode[] keys = Keys(action);
		for (int i = 0; i < keys.Length; i++)
		{
			if (Input.GetKey(keys[i]))
			{
				return true;
			}
		}
		KeyCode[] pad = Pad(action);
		for (int i = 0; i < pad.Length; i++)
		{
			if (Input.GetKey(pad[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsDown(BindAction action)
	{
		KeyCode[] keys = Keys(action);
		for (int i = 0; i < keys.Length; i++)
		{
			if (Input.GetKeyDown(keys[i]))
			{
				return true;
			}
		}
		KeyCode[] pad = Pad(action);
		for (int i = 0; i < pad.Length; i++)
		{
			if (Input.GetKeyDown(pad[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Rebinding replaces the action's old key or button instead of adding an
	// alternative, so the table never grows an "OR" tail the player did not ask
	// for. Joystick buttons live beside keyboard keys in the same enum, so a pad
	// button taken while rebinding replaces the pad slot and leaves the keys.
	public static void Rebind(BindAction action, KeyCode code)
	{
		EnsureLoaded();
		int raw = (int)code;
		bool pad = raw >= (int)KeyCode.JoystickButton0 && raw <= (int)KeyCode.JoystickButton0 + 19;
		Dictionary<BindAction, KeyCode[]> table = pad ? mPad : mKeys;
		table[action] = new KeyCode[1] { code };
		// A key or button can only belong to one action.
		for (int i = 0; i < All.Length; i++)
		{
			BindAction other = All[i];
			if (other != action)
			{
				RemoveFrom(table, other, code);
			}
		}
		Save();
	}

	public static void ResetAll()
	{
		mLoaded = true;
		for (int i = 0; i < All.Length; i++)
		{
			mKeys[All[i]] = (KeyCode[])DefaultKeys[i].Clone();
			mPad[All[i]] = (KeyCode[])DefaultPad[i].Clone();
			PlayerPrefs.DeleteKey(Pref(All[i], false));
			PlayerPrefs.DeleteKey(Pref(All[i], true));
		}
		PlayerPrefs.Save();
	}

	public static string KeysLabel(BindAction action)
	{
		return Join(Keys(action));
	}

	public static string PadLabel(BindAction action)
	{
		return Join(Pad(action));
	}

	private static string Join(KeyCode[] codes)
	{
		if (codes == null || codes.Length == 0)
		{
			return "NOT SET";
		}
		string text = string.Empty;
		for (int i = 0; i < codes.Length; i++)
		{
			if (i > 0)
			{
				text += " OR ";
			}
			text += Name(codes[i]);
		}
		return text;
	}

	// The font is hand-drawn capitals with no lowercase, so everything here is
	// upper case and short enough for the middle columns.
	public static string Name(KeyCode code)
	{
		switch (code)
		{
			case KeyCode.Comma: return "COMMA";
			case KeyCode.Period: return ".";
			case KeyCode.Slash: return "/";
			case KeyCode.Backslash: return "\\";
			case KeyCode.Space: return "SPACE";
			case KeyCode.Escape: return "ESC";
			case KeyCode.Return: return "ENTER";
			case KeyCode.KeypadEnter: return "NUM ENTER";
			case KeyCode.LeftArrow: return "LEFT";
			case KeyCode.RightArrow: return "RIGHT";
			case KeyCode.UpArrow: return "UP";
			case KeyCode.DownArrow: return "DOWN";
			case KeyCode.LeftShift: return "L SHIFT";
			case KeyCode.RightShift: return "R SHIFT";
			case KeyCode.LeftControl: return "L CTRL";
			case KeyCode.RightControl: return "R CTRL";
			case KeyCode.LeftAlt: return "L ALT";
			case KeyCode.RightAlt: return "R ALT";
			case KeyCode.Tab: return "TAB";
			case KeyCode.Backspace: return "BACKSPACE";
			case KeyCode.Mouse0: return "L CLICK";
			case KeyCode.Mouse1: return "R CLICK";
			case KeyCode.Mouse2: return "M CLICK";
		}
		int joy = (int)code;
		if (joy >= (int)KeyCode.JoystickButton0 && joy <= (int)KeyCode.JoystickButton0 + 19)
		{
			int button = joy - (int)KeyCode.JoystickButton0;
			switch (button)
			{
				case 0: return "A";
				case 1: return "B";
				case 2: return "X";
				case 3: return "Y";
				case 4: return "LB";
				case 5: return "RB";
				case 6: return "BACK";
				case 7: return "START";
				case 8: return "L STICK";
				case 9: return "R STICK";
			}
			return "PAD " + button;
		}
		string name = code.ToString();
		if (name.StartsWith("Alpha"))
		{
			return name.Substring(5).ToUpperInvariant();
		}
		if (name.StartsWith("Keypad"))
		{
			return "NUM " + name.Substring(6).ToUpperInvariant();
		}
		return name.ToUpperInvariant();
	}

	private static void RemoveFrom(Dictionary<BindAction, KeyCode[]> table, BindAction action, KeyCode code)
	{
		KeyCode[] current = table[action];
		bool found = false;
		for (int i = 0; i < current.Length; i++)
		{
			if (current[i] == code)
			{
				found = true;
				break;
			}
		}
		if (!found)
		{
			return;
		}
		List<KeyCode> next = new List<KeyCode>();
		for (int i = 0; i < current.Length; i++)
		{
			if (current[i] != code)
			{
				next.Add(current[i]);
			}
		}
		table[action] = next.ToArray();
	}

	private static string Pref(BindAction action, bool pad)
	{
		return Prefix + action.ToString().ToLowerInvariant() + (pad ? ".pad" : ".key");
	}

	private static KeyCode[] Read(string name, KeyCode[] fallback)
	{
		if (!PlayerPrefs.HasKey(name))
		{
			return (KeyCode[])fallback.Clone();
		}
		string text = PlayerPrefs.GetString(name, string.Empty);
		if (text.Length == 0)
		{
			return new KeyCode[0];
		}
		string[] parts = text.Split(',');
		List<KeyCode> codes = new List<KeyCode>();
		for (int i = 0; i < parts.Length; i++)
		{
			string part = parts[i].Trim();
			if (part.Length == 0)
			{
				continue;
			}
			try
			{
				KeyCode code = (KeyCode)Enum.Parse(typeof(KeyCode), part, true);
				if (code != KeyCode.None)
				{
					codes.Add(code);
				}
			}
			catch (Exception)
			{
				Debug.LogWarning("[Keys] unknown binding " + part + " in " + name);
			}
		}
		// Older builds appended a new button to the list instead of replacing
		// the old one, so a save can hold a "X,B,Y" tail. More than one code is
		// only meaningful when it is the built-in pair; anything else keeps the
		// newest entry, which is the one the player actually pressed last.
		if (codes.Count > 1 && !SameCodes(codes, fallback))
		{
			return new KeyCode[1] { codes[codes.Count - 1] };
		}
		return codes.ToArray();
	}

	private static bool SameCodes(List<KeyCode> codes, KeyCode[] fallback)
	{
		if (fallback == null || codes.Count != fallback.Length)
		{
			return false;
		}
		for (int i = 0; i < fallback.Length; i++)
		{
			if (codes[i] != fallback[i])
			{
				return false;
			}
		}
		return true;
	}

	private static void Save()
	{
		for (int i = 0; i < All.Length; i++)
		{
			BindAction action = All[i];
			PlayerPrefs.SetString(Pref(action, false), JoinRaw(mKeys[action]));
			PlayerPrefs.SetString(Pref(action, true), JoinRaw(mPad[action]));
		}
		PlayerPrefs.Save();
	}

	private static string JoinRaw(KeyCode[] codes)
	{
		string text = string.Empty;
		for (int i = 0; i < codes.Length; i++)
		{
			if (i > 0)
			{
				text += ",";
			}
			text += codes[i].ToString();
		}
		return text;
	}
}
