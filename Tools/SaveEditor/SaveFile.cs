// Reader/writer for FangzHD.save.
//
// The file is one value per line: "<base64 key>\t<tag>:<data>", where the tag
// is i (int), f (float) or s (base64 UTF-8 string). EncryptedPlayerPrefs also
// writes "<key>_checksum" (base64 of the MD5 hex digest) and "<key>_used_key"
// (index into the 30-entry key table), and refuses any value whose checksum
// does not match. This class reproduces that scheme exactly so an edited file
// is still accepted by the game.
//
// Untouched lines are written back byte for byte, in their original order.
// Edited values keep their existing <key>_used_key when it is valid and only
// the checksum is recomputed.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FangzHDSaveEditor
{
	public enum SaveValueType
	{
		Int,
		Float,
		String
	}

	public sealed class SaveEntry
	{
		public string Key { get; private set; }

		public string Raw { get; set; }

		public SaveEntry(string key, string raw)
		{
			Key = key;
			Raw = raw;
		}
	}

	public sealed class ChecksumReport
	{
		public bool ValuePresent;
		public bool ChecksumPresent;
		public bool UsedKeyPresent;
		public bool UsedKeyValid;
		public bool ChecksumMatches;
		public int UsedKey;
		public string Actual;
		public string Expected;
		public string Problem;
	}

	public sealed class SaveFormatException : Exception
	{
		public SaveFormatException(string message) : base(message)
		{
		}
	}

	public sealed class SaveFile
	{
		public const string PrivateKey = "FRach3rEs9gexETWaaDr";

		// DataManager.Awake fills EncryptedPlayerPrefs.keys with these values.
		public static readonly string[] KeyTable = new string[]
		{
			"js756dhg", "JAh3HJ38", "02jhS731", "tHa3fHH6", "PIOSHSD7",
			"sus8374j", "327rhfsi", "34jfsjud", "vsia9383", "sadjUSJ7",
			"JKSDFJj7", "0sjeh37d", "HSH8sh8s", "8alkdIs8", "zbatdo8s",
			"8ssdhfj3", "Jd7Js6dj", "94jshayH", "kakdHA22", "bxg7shHH",
			"2jhs77fh", "djshHJd3", "qjvJj384", "sbfyw045", "cnJJDH72",
			"NJJD78JJ", "aswhj8JJ", "k3syhd84", "12jsJH88", "wehsdo7F"
		};

		private readonly List<SaveEntry> mEntries = new List<SaveEntry>();
		private readonly Dictionary<string, SaveEntry> mByKey = new Dictionary<string, SaveEntry>(StringComparer.Ordinal);
		private readonly HashSet<string> mChanged = new HashSet<string>(StringComparer.Ordinal);
		private readonly List<string> mWarnings = new List<string>();
		private bool mHasDeletions;

		private SaveFile()
		{
		}

		public string FilePath { get; private set; }

		public IList<SaveEntry> Entries
		{
			get { return mEntries; }
		}

		public IList<string> Warnings
		{
			get { return mWarnings; }
		}

		public bool IsDirty
		{
			get { return mChanged.Count > 0 || mHasDeletions; }
		}

		public static SaveFile Load(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			SaveFile file = new SaveFile();
			file.FilePath = Path.GetFullPath(path);
			string text = File.ReadAllText(file.FilePath);
			string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i];
				if (line.Length == 0)
				{
					continue;
				}
				int tab = line.IndexOf('\t');
				if (tab <= 0 || tab >= line.Length - 1)
				{
					file.mWarnings.Add("Line " + (i + 1) + " has no key/value tab and was skipped.");
					continue;
				}
				string key;
				try
				{
					key = Encoding.UTF8.GetString(Convert.FromBase64String(line.Substring(0, tab)));
				}
				catch (FormatException)
				{
					file.mWarnings.Add("Line " + (i + 1) + " has a key that is not valid base64 and was skipped.");
					continue;
				}
				string raw = line.Substring(tab + 1);
				SaveEntry existing;
				if (file.mByKey.TryGetValue(key, out existing))
				{
					file.mWarnings.Add("Key \"" + key + "\" appears more than once; the last line wins.");
					existing.Raw = raw;
				}
				else
				{
					SaveEntry entry = new SaveEntry(key, raw);
					file.mByKey[key] = entry;
					file.mEntries.Add(entry);
				}
			}
			return file;
		}

		public bool HasKey(string key)
		{
			return mByKey.ContainsKey(key);
		}

		public string GetRaw(string key)
		{
			SaveEntry entry;
			if (!mByKey.TryGetValue(key, out entry))
			{
				return null;
			}
			return entry.Raw;
		}

		public static bool IsTechnicalKey(string key)
		{
			return key.EndsWith("_checksum", StringComparison.Ordinal) || key.EndsWith("_used_key", StringComparison.Ordinal);
		}

		public static bool TryParseRaw(string raw, out SaveValueType type, out string data)
		{
			type = SaveValueType.Int;
			data = null;
			if (raw == null || raw.Length < 2 || raw[1] != ':')
			{
				return false;
			}
			switch (raw[0])
			{
			case 'i':
				type = SaveValueType.Int;
				break;
			case 'f':
				type = SaveValueType.Float;
				break;
			case 's':
				type = SaveValueType.String;
				break;
			default:
				return false;
			}
			data = raw.Substring(2);
			return true;
		}

		public bool TryGetInt(string key, out int value)
		{
			value = 0;
			string raw = GetRaw(key);
			SaveValueType type;
			string data;
			if (!TryParseRaw(raw, out type, out data) || type != SaveValueType.Int)
			{
				return false;
			}
			return int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		}

		public bool TryGetFloat(string key, out float value)
		{
			value = 0f;
			string raw = GetRaw(key);
			SaveValueType type;
			string data;
			if (!TryParseRaw(raw, out type, out data) || type != SaveValueType.Float)
			{
				return false;
			}
			return float.TryParse(data, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
		}

		public bool TryGetString(string key, out string value)
		{
			value = null;
			string raw = GetRaw(key);
			SaveValueType type;
			string data;
			if (!TryParseRaw(raw, out type, out data) || type != SaveValueType.String)
			{
				return false;
			}
			try
			{
				value = Encoding.UTF8.GetString(Convert.FromBase64String(data));
				return true;
			}
			catch (FormatException)
			{
				return false;
			}
		}

		public int GetInt(string key, int defaultValue)
		{
			int value;
			return TryGetInt(key, out value) ? value : defaultValue;
		}

		public float GetFloat(string key, float defaultValue)
		{
			float value;
			return TryGetFloat(key, out value) ? value : defaultValue;
		}

		public string GetString(string key, string defaultValue)
		{
			string value;
			return TryGetString(key, out value) ? value : defaultValue;
		}

		public void SetInt(string key, int value)
		{
			SetRaw(key, "i:" + value.ToString(CultureInfo.InvariantCulture));
		}

		public void SetFloat(string key, float value)
		{
			SetRaw(key, "f:" + value.ToString("R", CultureInfo.InvariantCulture));
		}

		public void SetString(string key, string value)
		{
			SetRaw(key, "s:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? string.Empty)));
		}

		public void SetRaw(string key, string raw)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentException("A save key cannot be empty.", "key");
			}
			SaveValueType type;
			string unused;
			if (!TryParseRaw(raw, out type, out unused))
			{
				throw new SaveFormatException("The value for \"" + key + "\" does not start with i:, f: or s:.");
			}
			SaveEntry entry;
			if (mByKey.TryGetValue(key, out entry))
			{
				if (entry.Raw == raw)
				{
					return;
				}
				entry.Raw = raw;
			}
			else
			{
				entry = new SaveEntry(key, raw);
				mByKey[key] = entry;
				mEntries.Add(entry);
			}
			mChanged.Add(key);
		}

		// Removes a value and its checksum/used-key companions. Used when an
		// inventory slot disappears.
		public void DeleteKey(string key)
		{
			bool removed = false;
			removed |= RemoveEntry(key);
			removed |= RemoveEntry(key + "_checksum");
			removed |= RemoveEntry(key + "_used_key");
			if (removed)
			{
				mHasDeletions = true;
				mChanged.Remove(key);
			}
		}

		private bool RemoveEntry(string key)
		{
			SaveEntry entry;
			if (!mByKey.TryGetValue(key, out entry))
			{
				return false;
			}
			mByKey.Remove(key);
			mEntries.Remove(entry);
			mChanged.Remove(key);
			return true;
		}

		public ChecksumReport InspectChecksum(string key)
		{
			ChecksumReport report = new ChecksumReport();
			SaveEntry entry;
			if (!mByKey.TryGetValue(key, out entry))
			{
				report.Problem = "Value missing.";
				return report;
			}
			report.ValuePresent = true;
			SaveValueType type;
			string data;
			if (!TryParseRaw(entry.Raw, out type, out data))
			{
				report.Problem = "Value has no i:/f:/s: tag.";
				return report;
			}

			int used;
			report.UsedKeyPresent = TryGetInt(key + "_used_key", out used);
			report.UsedKey = used;
			report.UsedKeyValid = report.UsedKeyPresent && used >= 0 && used < KeyTable.Length;

			string actual;
			report.ChecksumPresent = TryGetString(key + "_checksum", out actual);
			report.Actual = actual;

			if (!report.UsedKeyPresent)
			{
				report.Problem = "Used-key index is missing.";
				return report;
			}
			if (!report.ChecksumPresent)
			{
				report.Problem = "Checksum is missing.";
				return report;
			}
			if (!report.UsedKeyValid)
			{
				report.Problem = "Used-key index " + used + " is outside 0.." + (KeyTable.Length - 1) + ".";
				return report;
			}

			string typeName;
			string material;
			try
			{
				GetChecksumMaterial(key, out typeName, out material);
			}
			catch (SaveFormatException e)
			{
				report.Problem = e.Message;
				return report;
			}
			report.Expected = ComputeChecksum(key, typeName, used, material);
			report.ChecksumMatches = string.Equals(actual, report.Expected, StringComparison.Ordinal);
			if (!report.ChecksumMatches)
			{
				report.Problem = "Checksum does not match the stored value.";
			}
			return report;
		}

		// Recomputes every existing "<key>_checksum". Existing used-key indexes
		// are kept; invalid or missing ones become 0. Returns the number of
		// lines that actually changed.
		public int RepairAllChecksums()
		{
			List<SaveEntry> snapshot = new List<SaveEntry>(mEntries);
			int repaired = 0;
			for (int i = 0; i < snapshot.Count; i++)
			{
				string key = snapshot[i].Key;
				if (IsTechnicalKey(key) || !mByKey.ContainsKey(key + "_checksum"))
				{
					continue;
				}
				try
				{
					if (EnsureKeyChecksum(key))
					{
						repaired++;
					}
				}
				catch (SaveFormatException)
				{
					// Leave values that cannot be parsed alone; the Raw tab shows
					// why they were rejected.
				}
			}
			return repaired;
		}

		private bool EnsureKeyChecksum(string key)
		{
			string typeName;
			string material;
			GetChecksumMaterial(key, out typeName, out material);

			int used = 0;
			int existing;
			if (TryGetInt(key + "_used_key", out existing) && existing >= 0 && existing < KeyTable.Length)
			{
				used = existing;
			}

			bool changed = false;
			string usedRaw = "i:" + used.ToString(CultureInfo.InvariantCulture);
			if (GetRaw(key + "_used_key") != usedRaw)
			{
				SetRaw(key + "_used_key", usedRaw);
				changed = true;
			}

			string checksum = ComputeChecksum(key, typeName, used, material);
			string checksumRaw = "s:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(checksum));
			if (GetRaw(key + "_checksum") != checksumRaw)
			{
				SetRaw(key + "_checksum", checksumRaw);
				changed = true;
			}
			return changed;
		}

		private void GetChecksumMaterial(string key, out string typeName, out string material)
		{
			SaveEntry entry;
			if (!mByKey.TryGetValue(key, out entry))
			{
				throw new SaveFormatException("Value \"" + key + "\" is missing.");
			}
			SaveValueType type;
			string data;
			if (!TryParseRaw(entry.Raw, out type, out data))
			{
				throw new SaveFormatException("Value \"" + key + "\" has no i:/f:/s: tag.");
			}
			if (type == SaveValueType.Int)
			{
				int value;
				if (!int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					throw new SaveFormatException("Value \"" + key + "\" is not a valid int.");
				}
				typeName = "int";
				material = value.ToString(CultureInfo.InvariantCulture);
				return;
			}
			if (type == SaveValueType.Float)
			{
				float value;
				if (!float.TryParse(data, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
				{
					throw new SaveFormatException("Value \"" + key + "\" is not a valid float.");
				}
				typeName = "float";
				material = FloatChecksumMaterial(value);
				return;
			}
			string text;
			try
			{
				text = Encoding.UTF8.GetString(Convert.FromBase64String(data));
			}
			catch (FormatException)
			{
				throw new SaveFormatException("Value \"" + key + "\" is not valid base64 text.");
			}
			typeName = "string";
			material = text;
		}

		// EncryptedPlayerPrefs.SetFloat hashes
		// Mathf.Floor(value * 1000f).ToString().
		public static string FloatChecksumMaterial(float value)
		{
			float scaled = value * 1000f;
			int truncated = (int)Math.Floor((double)scaled);
			return truncated.ToString(CultureInfo.InvariantCulture);
		}

		public static string ComputeChecksum(string key, string typeName, int usedKey, string material)
		{
			if (usedKey < 0 || usedKey >= KeyTable.Length)
			{
				throw new ArgumentOutOfRangeException("usedKey");
			}
			string text = key + "_" + typeName + "_" + PrivateKey + "_" + KeyTable[usedKey] + "_" + material;
			using (MD5 md5 = MD5.Create())
			{
				byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(text));
				StringBuilder hex = new StringBuilder(hash.Length * 2);
				for (int i = 0; i < hash.Length; i++)
				{
					hex.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
				}
				return hex.ToString();
			}
		}

		public string GetDisplayValue(string key)
		{
			string raw = GetRaw(key);
			SaveValueType type;
			string data;
			if (!TryParseRaw(raw, out type, out data))
			{
				return raw ?? string.Empty;
			}
			if (type == SaveValueType.Int)
			{
				int value;
				return int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
					? value.ToString(CultureInfo.InvariantCulture)
					: data;
			}
			if (type == SaveValueType.Float)
			{
				float value;
				return float.TryParse(data, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
					? value.ToString("R", CultureInfo.InvariantCulture)
					: data;
			}
			try
			{
				return Encoding.UTF8.GetString(Convert.FromBase64String(data));
			}
			catch (FormatException)
			{
				return data;
			}
		}

		public void Save()
		{
			if (FilePath == null)
			{
				throw new InvalidOperationException("The profile has no file path.");
			}
			SaveTo(FilePath);
		}

		public void SaveTo(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			// Recompute checksums for edited values before touching the file.
			List<string> pending = new List<string>(mChanged);
			pending.Sort(StringComparer.Ordinal);
			for (int i = 0; i < pending.Count; i++)
			{
				string key = pending[i];
				if (!IsTechnicalKey(key) && mByKey.ContainsKey(key))
				{
					EnsureKeyChecksum(key);
				}
			}

			StringBuilder text = new StringBuilder();
			for (int i = 0; i < mEntries.Count; i++)
			{
				SaveEntry entry = mEntries[i];
				text.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(entry.Key)));
				text.Append('\t');
				text.Append(entry.Raw);
				text.Append('\n');
			}

			string full = Path.GetFullPath(path);
			string temp = full + ".tmp";
			File.WriteAllText(temp, text.ToString(), new UTF8Encoding(false));
			if (File.Exists(full))
			{
				File.Replace(temp, full, null);
			}
			else
			{
				File.Move(temp, full);
			}
			FilePath = full;
			mChanged.Clear();
			mHasDeletions = false;
		}
	}
}
