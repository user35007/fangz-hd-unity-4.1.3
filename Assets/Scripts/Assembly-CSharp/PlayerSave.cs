using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// The profile used to live only in the registry (Unity's PlayerPrefs on
// Windows). It is now a small text file inside the player data folder, so a
// save can be copied, backed up or deleted like any other game file.
//
// The file is a line per value: "<tag>:<data>\t<base64 key>". Values are the
// same ints/floats/strings PlayerPrefs stored, and are still encrypted and
// checksummed by EncryptedPlayerPrefs before they get here.
//
// If no file exists yet (first run after the switch) reads fall back to the
// old registry data, so existing progress is not lost; the first save writes
// everything out to the file and the file becomes authoritative.
public static class PlayerSave
{
	public const string FileName = "FangzHD.save";

	public const string BackupName = "FangzHD.save.bak";

	// Written by older builds when the reset box was ticked. The Options box
	// now erases the profile as soon as the player confirms; this marker is
	// only read at startup so saves armed by those builds are still honoured.
	public const string ResetMarkerName = "FangzHD.reset";

	private const char IntTag = 'i';

	private const char FloatTag = 'f';

	private const char StringTag = 's';

	private static readonly Dictionary<string, string> sValues = new Dictionary<string, string>();

	private static bool sLoaded;

	private static bool sDirty;

	private static bool sLegacyFallback;

	private static bool sProcessedCommandLine;

	// Set when this launch is performing a reset. The .bak then holds the
	// profile from just before the wipe, and the quit at the end of this
	// session must not replace it with the new stock profile.
	private static bool sResetThisSession;

	// After the Options box erases the profile the rest of this session only
	// holds stale values, so the shutdown save must stay off while the player
	// is restarted.
	private static bool sSuppressSaves;

	private static string sPath;

	private static string sBackupPath;

	public static string SavePath
	{
		get
		{
			EnsureLoaded();
			return sPath;
		}
	}

	public static string BackupPath
	{
		get
		{
			EnsureLoaded();
			return sBackupPath;
		}
	}

	// -restoresave puts the last backup back before the game reads anything.
	// -resetsave keeps a backup and then starts from a clean profile.
	public static void ProcessCommandLine()
	{
		if (sProcessedCommandLine)
		{
			return;
		}
		sProcessedCommandLine = true;
		try
		{
			string[] args = Environment.GetCommandLineArgs();
			if (Array.IndexOf(args, "-restoresave") >= 0)
			{
				RestoreBackup();
			}
			if (Array.IndexOf(args, "-resetsave") >= 0)
			{
				Backup();
				DeleteAll();
				sResetThisSession = true;
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("PlayerSave command line failed: " + e.Message);
		}
	}

	public static bool ResetPending
	{
		get
		{
			EnsureLoaded();
			return File.Exists(ResetMarkerPath) || File.Exists(FallbackResetMarkerPath);
		}
	}

	// Arms or cancels the wipe that happens at the next launch. The marker is a
	// separate file so it survives the profile being deleted.
	public static void SetResetPending(bool pending)
	{
		EnsureLoaded();
		if (pending)
		{
			if (WriteResetMarker(ResetMarkerPath))
			{
				return;
			}
			// The player folder can be read-only; keep the marker with the
			// fallback profile location instead.
			if (!string.Equals(ResetMarkerPath, FallbackResetMarkerPath, StringComparison.OrdinalIgnoreCase))
			{
				WriteResetMarker(FallbackResetMarkerPath);
			}
			return;
		}
		TryDelete(ResetMarkerPath);
		TryDelete(FallbackResetMarkerPath);
	}

	// Called once at startup, before the profile is read: keeps a copy of the
	// current save as .bak, erases the profile (file and legacy registry) and
	// drops the marker so later launches are normal. Only stale markers written
	// by older builds reach this now; the Options box erases straight away.
	public static bool ApplyPendingReset()
	{
		if (!ResetPending)
		{
			return false;
		}
		Backup();
		DeleteAll();
		SetResetPending(false);
		sResetThisSession = true;
		Debug.Log("[PlayerSave] Pending reset applied; profile erased.");
		return true;
	}

	// The confirmation box already asked the player, so erase now instead of
	// waiting for the next launch: keep the old profile as .bak, wipe the save
	// and the legacy registry copy, and stop this session writing its stale
	// values back while the player is restarted.
	public static void EraseNow()
	{
		EnsureLoaded();
		Backup();
		DeleteAll();
		// Leave the marker behind: the restarted process runs the startup path
		// again, which keeps this pre-reset .bak safe from being replaced by
		// the stock profile when the new session quits.
		SetResetPending(true);
		sSuppressSaves = true;
		Debug.Log("[PlayerSave] Profile erased on request.");
	}

	public static void SetInt(string key, int value)
	{
		EnsureLoaded();
		sValues[key] = IntTag + ":" + value.ToString(CultureInfo.InvariantCulture);
		sDirty = true;
	}

	public static void SetFloat(string key, float value)
	{
		EnsureLoaded();
		sValues[key] = FloatTag + ":" + value.ToString("R", CultureInfo.InvariantCulture);
		sDirty = true;
	}

	public static void SetString(string key, string value)
	{
		EnsureLoaded();
		sValues[key] = StringTag + ":" + Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? string.Empty));
		sDirty = true;
	}

	public static int GetInt(string key)
	{
		return GetInt(key, 0);
	}

	public static int GetInt(string key, int defaultValue)
	{
		EnsureLoaded();
		string encoded;
		int value;
		if (sValues.TryGetValue(key, out encoded) && encoded.Length > 2 && encoded[0] == IntTag && int.TryParse(encoded.Substring(2), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
		{
			return value;
		}
		if (sLegacyFallback && PlayerPrefs.HasKey(key))
		{
			// Copy the old registry value into the file as it is read, so a
			// normal quit writes the whole profile out and the registry copy
			// stops being needed.
			value = PlayerPrefs.GetInt(key, defaultValue);
			SetInt(key, value);
			return value;
		}
		return defaultValue;
	}

	public static float GetFloat(string key)
	{
		return GetFloat(key, 0f);
	}

	public static float GetFloat(string key, float defaultValue)
	{
		EnsureLoaded();
		string encoded;
		float value;
		if (sValues.TryGetValue(key, out encoded) && encoded.Length > 2 && encoded[0] == FloatTag && float.TryParse(encoded.Substring(2), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
		{
			return value;
		}
		if (sLegacyFallback && PlayerPrefs.HasKey(key))
		{
			value = PlayerPrefs.GetFloat(key, defaultValue);
			SetFloat(key, value);
			return value;
		}
		return defaultValue;
	}

	public static string GetString(string key)
	{
		return GetString(key, string.Empty);
	}

	public static string GetString(string key, string defaultValue)
	{
		EnsureLoaded();
		string encoded;
		if (sValues.TryGetValue(key, out encoded) && encoded.Length >= 2 && encoded[0] == StringTag)
		{
			try
			{
				return Encoding.UTF8.GetString(Convert.FromBase64String(encoded.Substring(2)));
			}
			catch (FormatException)
			{
				return defaultValue;
			}
		}
		if (sLegacyFallback && PlayerPrefs.HasKey(key))
		{
			string legacy = PlayerPrefs.GetString(key, defaultValue);
			SetString(key, legacy);
			return legacy;
		}
		return defaultValue;
	}

	public static bool HasKey(string key)
	{
		EnsureLoaded();
		return sValues.ContainsKey(key) || (sLegacyFallback && PlayerPrefs.HasKey(key));
	}

	public static void DeleteKey(string key)
	{
		EnsureLoaded();
		sValues.Remove(key);
		sDirty = true;
		PlayerPrefs.DeleteKey(key);
	}

	// Wipes the profile and the legacy registry copy but keeps the .bak file,
	// which is the "save before reset" recovery point.
	public static void DeleteAll()
	{
		EnsureLoaded();
		sValues.Clear();
		sDirty = false;
		sLegacyFallback = false;
		TryDelete(sPath);
		string fallback = Path.Combine(FallbackFolder, FileName);
		if (!string.Equals(fallback, sPath, StringComparison.OrdinalIgnoreCase))
		{
			TryDelete(fallback);
		}
		PlayerPrefs.DeleteAll();
		PlayerPrefs.Save();
	}

	public static void Save()
	{
		EnsureLoaded();
		if (sSuppressSaves)
		{
			return;
		}
		if (!sDirty)
		{
			return;
		}
		if (WriteTo(sPath))
		{
			sDirty = false;
			sLegacyFallback = false;
			return;
		}
		// The player folder can be read-only (Program Files); use the normal
		// per-user location instead of losing the save.
		string fallback = Path.Combine(FallbackFolder, FileName);
		if (!string.Equals(fallback, sPath, StringComparison.OrdinalIgnoreCase) && WriteTo(fallback))
		{
			sPath = fallback;
			sBackupPath = Path.Combine(FallbackFolder, BackupName);
			sDirty = false;
			sLegacyFallback = false;
		}
	}

	public static void Backup()
	{
		EnsureLoaded();
		// Make sure the file holds the latest values before copying it.
		Save();
		if (sResetThisSession)
		{
			// Keep the pre-reset profile in .bak instead of overwriting it
			// with the stock profile this reset launch will save on exit.
			return;
		}
		try
		{
			if (File.Exists(sPath))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(sBackupPath));
				File.Copy(sPath, sBackupPath, true);
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("Save backup failed: " + e.Message);
		}
	}

	public static void RestoreBackup()
	{
		EnsureLoaded();
		try
		{
			if (!File.Exists(sBackupPath))
			{
				return;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(sPath));
			File.Copy(sBackupPath, sPath, true);
			sValues.Clear();
			sLoaded = false;
			sDirty = false;
			EnsureLoaded();
		}
		catch (Exception e)
		{
			Debug.LogWarning("Save restore failed: " + e.Message);
		}
	}

	private static string ResetMarkerPath
	{
		get
		{
			return Path.Combine(Path.GetDirectoryName(sPath), ResetMarkerName);
		}
	}

	private static string FallbackResetMarkerPath
	{
		get
		{
			return Path.Combine(FallbackFolder, ResetMarkerName);
		}
	}

	private static bool WriteResetMarker(string path)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, "reset\n");
			return true;
		}
		catch (Exception e)
		{
			Debug.LogWarning("Reset marker could not be written (" + path + "): " + e.Message);
			return false;
		}
	}

	private static string PrimaryFolder
	{
		get
		{
			// In the player this is ...\FangzHD_Data, next to the executable.
			return Application.isEditor ? Application.persistentDataPath : Application.dataPath;
		}
	}

	private static string FallbackFolder
	{
		get
		{
			return Application.persistentDataPath;
		}
	}

	private static void EnsureLoaded()
	{
		if (sLoaded)
		{
			return;
		}
		sLoaded = true;
		sPath = Path.Combine(PrimaryFolder, FileName);
		sBackupPath = Path.Combine(PrimaryFolder, BackupName);
		string loadPath = null;
		if (File.Exists(sPath))
		{
			loadPath = sPath;
		}
		else
		{
			string fallback = Path.Combine(FallbackFolder, FileName);
			if (!string.Equals(fallback, sPath, StringComparison.OrdinalIgnoreCase) && File.Exists(fallback))
			{
				sPath = fallback;
				sBackupPath = Path.Combine(FallbackFolder, BackupName);
				loadPath = fallback;
			}
		}
		sLegacyFallback = loadPath == null;
		if (loadPath != null)
		{
			try
			{
				Parse(File.ReadAllLines(loadPath));
			}
			catch (Exception e)
			{
				Debug.LogWarning("Save file could not be read: " + e.Message);
				sLegacyFallback = true;
			}
		}
	}

	private static void Parse(string[] lines)
	{
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i];
			if (string.IsNullOrEmpty(line))
			{
				continue;
			}
			int tab = line.IndexOf('\t');
			if (tab <= 0 || tab >= line.Length - 1)
			{
				continue;
			}
			try
			{
				string key = Encoding.UTF8.GetString(Convert.FromBase64String(line.Substring(0, tab)));
				sValues[key] = line.Substring(tab + 1);
			}
			catch (FormatException)
			{
			}
		}
	}

	private static bool WriteTo(string path)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			StringBuilder text = new StringBuilder();
			foreach (KeyValuePair<string, string> pair in sValues)
			{
				text.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(pair.Key)));
				text.Append('\t');
				text.Append(pair.Value);
				text.Append('\n');
			}
			string temp = path + ".tmp";
			File.WriteAllText(temp, text.ToString(), new UTF8Encoding(false));
			if (File.Exists(path))
			{
				File.Replace(temp, path, null);
			}
			else
			{
				File.Move(temp, path);
			}
			return true;
		}
		catch (Exception e)
		{
			Debug.LogWarning("Save file could not be written (" + path + "): " + e.Message);
			return false;
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("Save file could not be deleted (" + path + "): " + e.Message);
		}
	}
}
