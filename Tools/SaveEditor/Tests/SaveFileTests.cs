// Headless checks for SaveFile: exact round-trip, checksum validation,
// editing, corruption detection and repair. Run with a pristine FangzHD.save.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using FangzHDSaveEditor;

internal static class SaveFileTests
{
	private static int sChecks;
	private static int sFailures;

	private static void Check(bool ok, string what)
	{
		sChecks++;
		if (!ok)
		{
			sFailures++;
			Console.WriteLine("FAIL: " + what);
		}
		else
		{
			Console.WriteLine("ok:   " + what);
		}
	}

	private static int CountBadChecksums(SaveFile file)
	{
		int bad = 0;
		for (int i = 0; i < file.Entries.Count; i++)
		{
			string key = file.Entries[i].Key;
			if (SaveFile.IsTechnicalKey(key))
			{
				continue;
			}
			if (!file.InspectChecksum(key).ChecksumMatches)
			{
				bad++;
			}
		}
		return bad;
	}

	private static void ReplaceRaw(string path, string key, string raw)
	{
		string[] lines = File.ReadAllText(path).Replace("\r\n", "\n").Split('\n');
		string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(key));
		for (int i = 0; i < lines.Length; i++)
		{
			int tab = lines[i].IndexOf('\t');
			if (tab > 0 && lines[i].Substring(0, tab) == encoded)
			{
				lines[i] = encoded + "\t" + raw;
			}
		}
		File.WriteAllText(path, string.Join("\n", lines), new UTF8Encoding(false));
	}

	public static int Main(string[] args)
	{
		if (args.Length != 1)
		{
			Console.Error.WriteLine("usage: SaveFileTests.exe <pristine FangzHD.save>");
			return 2;
		}
		string source = Path.GetFullPath(args[0]);
		string dir = Path.Combine(Path.GetTempPath(), "fangz-save-editor-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(dir);
		try
		{
			byte[] originalBytes = File.ReadAllBytes(source);
			SaveFile profile = SaveFile.Load(source);
			Check(profile.Entries.Count > 100, "loads the profile (" + profile.Entries.Count + " lines)");
			Check(profile.Warnings.Count == 0, "loads without format warnings");
			Check(CountBadChecksums(profile) == 0, "every stored value has a valid checksum");

			string roundTrip = Path.Combine(dir, "roundtrip.save");
			profile.SaveTo(roundTrip);
			byte[] roundBytes = File.ReadAllBytes(roundTrip);
			Check(BytesEqual(originalBytes, roundBytes), "an unmodified profile round-trips byte for byte");

			SaveFile edited = SaveFile.Load(roundTrip);
			edited.SetInt("MLU", 9);
			edited.SetFloat("PE", 133.25f);
			edited.SetString("LTL", "Castle");
			edited.SetInt("PC", 123456);
			edited.SetInt("POW", 4);
			edited.SetInt("POW3", 9);
			edited.SetInt("POWL3", 2);
			edited.SetInt("POWCA3", 300);
			string editedPath = Path.Combine(dir, "edited.save");
			edited.SaveTo(editedPath);

			SaveFile check = SaveFile.Load(editedPath);
			Check(check.GetInt("MLU", -1) == 9, "int edit survives (MLU=9)");
			Check(Math.Abs(check.GetFloat("PE", 0f) - 133.25f) < 0.0005f, "float edit survives (PE=133.25)");
			Check(check.GetString("LTL", null) == "Castle", "string edit survives (LTL=Castle)");
			Check(check.GetInt("PC", -1) == 123456, "coin edit survives (PC=123456)");
			Check(check.GetInt("POW", -1) == 4 && check.GetInt("POW3", -1) == 9 && check.GetInt("POWL3", -1) == 2 && check.GetInt("POWCA3", -1) == 300, "added inventory slot survives");
			Check(CountBadChecksums(check) == 0, "edits get valid checksums");
			Check(check.GetRaw("PXP") == profile.GetRaw("PXP"), "untouched float keeps its exact stored text");
			Check(check.GetRaw("Version") == profile.GetRaw("Version"), "untouched string keeps its exact stored text");
			Check(check.Entries.Count == profile.Entries.Count + 9, "only the new slot's nine lines were added");

			ChecksumReport report = check.InspectChecksum("MLU");
			Check(report.ChecksumMatches && report.UsedKeyValid && report.Problem == null, "edited key reports OK");

			string broken = Path.Combine(dir, "broken.save");
			File.Copy(editedPath, broken);
			ReplaceRaw(broken, "MLU", "i:4");
			SaveFile brokenFile = SaveFile.Load(broken);
			ChecksumReport brokenReport = brokenFile.InspectChecksum("MLU");
			Check(!brokenReport.ChecksumMatches, "a changed value without a new checksum is detected");
			int repaired = brokenFile.RepairAllChecksums();
			Check(repaired == 1, "repair fixes exactly one checksum");
			Check(brokenFile.InspectChecksum("MLU").ChecksumMatches, "repaired key reports OK");
			string repairedPath = Path.Combine(dir, "repaired.save");
			brokenFile.SaveTo(repairedPath);
			SaveFile repairedFile = SaveFile.Load(repairedPath);
			Check(repairedFile.GetInt("MLU", -1) == 4 && CountBadChecksums(repairedFile) == 0, "repaired file reloads with MLU=4");

			string deleted = Path.Combine(dir, "deleted.save");
			SaveFile deletion = SaveFile.Load(editedPath);
			deletion.DeleteKey("POW3");
			deletion.DeleteKey("POWL3");
			deletion.DeleteKey("POWCA3");
			deletion.SetInt("POW", 3);
			deletion.SaveTo(deleted);
			SaveFile afterDelete = SaveFile.Load(deleted);
			Check(!afterDelete.HasKey("POW3") && afterDelete.GetInt("POW", -1) == 3, "deleting an inventory slot removes its keys");
		}
		finally
		{
			try
			{
				Directory.Delete(dir, true);
			}
			catch
			{
			}
		}

		Console.WriteLine();
		Console.WriteLine(sFailures == 0
			? "PASS: " + sChecks + " checks"
			: "FAILED: " + sFailures + " of " + sChecks + " checks");
		return sFailures == 0 ? 0 : 1;
	}

	private static bool BytesEqual(byte[] a, byte[] b)
	{
		if (a.Length != b.Length)
		{
			Console.WriteLine("      (length " + a.Length + " vs " + b.Length + ")");
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] != b[i])
			{
				Console.WriteLine("      (first difference at byte " + i + ")");
				return false;
			}
		}
		return true;
	}
}
