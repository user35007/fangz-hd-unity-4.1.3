using System;
using UnityEngine;

// Hidden cheat codes, typed with the keyboard while a level is running.
// Each code is matched against the tail of the typed text, so stray movement
// keys before it do not matter. Toggle cheats switch off when retyped.
public static class CheatCodes
{
	private const string kUnlockWeapons = "steaktotheheart";

	private const string kUnlimitedAmmo = "silverbullet";

	private const string kInvincible = "garlic";

	private const string kUnlimitedMoney = "givemegold";

	private const string kUnlimitedHealth = "givemeblood";

	private const string kSkipLevel = "flybynight";

	private const string kUnlockLevels = "teamjacob";

	private const string kFullyChargedJump = "bunnyhop";

	private const int kLastLevel = 9;

	private const int kRich = 999999;

	private const int kMaxTyped = 24;

	public static bool Invincible;

	public static bool UnlimitedAmmo;

	public static bool UnlimitedHealth;

	public static bool FullyChargedJump;

	public static bool UnlimitedMoney;

	private static string mTyped = string.Empty;

	public static void ReadInput()
	{
		string inputString = Input.inputString;
		if (string.IsNullOrEmpty(inputString))
		{
			return;
		}
		foreach (char c in inputString)
		{
			if (!char.IsLetter(c))
			{
				continue;
			}
			mTyped += char.ToLowerInvariant(c);
			if (mTyped.Length > kMaxTyped)
			{
				mTyped = mTyped.Substring(mTyped.Length - kMaxTyped);
			}
			string text = MatchCode(mTyped);
			if (text != null)
			{
				mTyped = string.Empty;
				Activate(text);
			}
		}
	}

	private static string MatchCode(string typed)
	{
		if (typed.EndsWith(kUnlockWeapons))
		{
			return kUnlockWeapons;
		}
		if (typed.EndsWith(kUnlimitedAmmo))
		{
			return kUnlimitedAmmo;
		}
		if (typed.EndsWith(kInvincible))
		{
			return kInvincible;
		}
		if (typed.EndsWith(kUnlimitedMoney))
		{
			return kUnlimitedMoney;
		}
		if (typed.EndsWith(kUnlimitedHealth))
		{
			return kUnlimitedHealth;
		}
		if (typed.EndsWith(kSkipLevel))
		{
			return kSkipLevel;
		}
		if (typed.EndsWith(kUnlockLevels))
		{
			return kUnlockLevels;
		}
		if (typed.EndsWith(kFullyChargedJump))
		{
			return kFullyChargedJump;
		}
		return null;
	}

	private static void Activate(string code)
	{
		if (code == kUnlockWeapons)
		{
			DataManager.Instance.UnlockAllWeapons();
			Toast("ALL WEAPONS UNLOCKED");
			Debug.Log("[Cheat] weapons owned=" + CountOwnedWeapons());
			return;
		}
		if (code == kUnlimitedMoney)
		{
			UnlimitedMoney = true;
			DataManager.Instance.NumberOfCoins = kRich;
			Toast("UNLIMITED MONEY");
			Debug.Log("[Cheat] coins=" + DataManager.Instance.NumberOfCoins);
			return;
		}
		if (code == kUnlockLevels)
		{
			DataManager.Instance.MaxLevelUnlocked = kLastLevel;
			DataManager.Instance.SaveGame();
			Toast("ALL LEVELS UNLOCKED");
			Debug.Log("[Cheat] maxLevel=" + DataManager.Instance.MaxLevelUnlocked);
			return;
		}
		if (code == kSkipLevel)
		{
			SkipLevel();
			return;
		}
		if (code == kUnlimitedAmmo)
		{
			UnlimitedAmmo = !UnlimitedAmmo;
			Toast(UnlimitedAmmo ? "UNLIMITED AMMO ON" : "UNLIMITED AMMO OFF");
			return;
		}
		if (code == kInvincible)
		{
			Invincible = !Invincible;
			Toast(Invincible ? "INVINCIBLE ON" : "INVINCIBLE OFF");
			return;
		}
		if (code == kUnlimitedHealth)
		{
			UnlimitedHealth = !UnlimitedHealth;
			Toast(UnlimitedHealth ? "UNLIMITED HEALTH ON" : "UNLIMITED HEALTH OFF");
			return;
		}
		if (code == kFullyChargedJump)
		{
			FullyChargedJump = !FullyChargedJump;
			Toast(FullyChargedJump ? "JUMP ALWAYS CHARGED" : "JUMP CHARGES NORMALLY");
		}
	}

	// Keeps the effects that must last continuously applied. Called from the
	// player every frame while a level runs.
	public static void Update(Player player)
	{
		DataManager dataManager = DataManager.Instance;
		if (UnlimitedMoney && dataManager.NumberOfCoins < kRich)
		{
			dataManager.NumberOfCoins = kRich;
		}
		if (FullyChargedJump && player.JumpEnergy < (float)dataManager.PlayerMaxEnergy)
		{
			player.JumpEnergy = dataManager.PlayerMaxEnergy;
		}
		if (UnlimitedHealth && player.VariableEnergy < (float)dataManager.PlayerMaxEnergy)
		{
			player.VariableEnergy = dataManager.PlayerMaxEnergy;
			player.Energy = player.VariableEnergy;
		}
	}

	private static int CountOwnedWeapons()
	{
		int num = 0;
		foreach (WeaponName value in Enum.GetValues(typeof(WeaponName)))
		{
			if (DataManager.Instance.IsWeaponOwned(value))
			{
				num++;
			}
		}
		return num;
	}

	private static void SkipLevel()
	{
		string text = Application.loadedLevelName;
		int num = text.IndexOf('.');
		int result = -1;
		if (num > 5 && text.StartsWith("level") && int.TryParse(text.Substring(5, num - 5), out result) && result >= 0 && result < kLastLevel)
		{
			int num2 = result + 1;
			if (DataManager.Instance.MaxLevelUnlocked < num2)
			{
				DataManager.Instance.MaxLevelUnlocked = num2;
			}
			Toast("SKIPPING TO LEVEL " + (num2 + 1));
			DataManager.Instance.SaveGame();
			if (God.Instance != null)
			{
				God.Instance.LoadLevel("level" + num2 + ".0");
			}
			return;
		}
		Toast("CANNOT SKIP FROM HERE");
	}

	private static void Toast(string text)
	{
		Debug.Log("[Cheat] " + text);
		if (GameParticleController.Instance != null)
		{
			GameParticleController.Instance.ShowCheatText(text);
		}
	}
}
