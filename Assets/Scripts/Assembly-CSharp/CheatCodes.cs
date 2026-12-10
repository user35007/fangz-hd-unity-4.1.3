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

	private const string kOneHitKills = "onestake";

	private const string kUnlimitedSpecial = "brainfood";

	private const string kKillAllEnemies = "sunlight";

	private const string kMaxStats = "alphawolf";

	private const string kMaxWeapons = "armedtotheteeth";

	private const string kSuperSpeed = "bloodrush";

	private const string kGiant = "supersize";

	private const string kShrink = "shrinkray";

	private const string kShrinkEnemies = "tinyterrors";

	private const string kFullMoon = "fullmoon";

	private const string kMidasTouch = "midastouch";

	private const string kNosferatu = "nosferatu";

	private const int kLastLevel = 9;

	private const int kMaxStatLevel = 10;

	private const int kRich = 999999;

	private const int kMaxTyped = 24;

	public static bool Invincible;

	public static bool UnlimitedAmmo;

	public static bool UnlimitedHealth;

	public static bool FullyChargedJump;

	public static bool UnlimitedMoney;

	public static bool OneHitKills;

	public static bool UnlimitedSpecial;

	public static bool SuperSpeed;

	public static bool Giant;

	public const float GiantVisualScale = 1.5f;

	public const float GiantDamageScale = 1.5f;

	public static bool Shrink;

	public const float ShrinkVisualScale = 0.25f;

	public static bool ShrinkEnemies;

	public const float EnemyVisualScale = 0.25f;

	public const float EnemyDamageScale = 0.5f;

	// Cheat code tinyterrors: one factor for every bit of an enemy that is drawn
	// larger than the enemy itself (gibs, blood drops, smoke puffs).
	public static float EnemyEffectScale
	{
		get
		{
			return ShrinkEnemies ? EnemyVisualScale : 1f;
		}
	}

	public static bool FullMoon;

	public const float FullMoonDamageScale = 2f;

	public static bool MidasTouch;

	public static bool Nosferatu;

	public const float NosferatuHeal = 1f;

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
		if (typed.EndsWith(kMaxWeapons))
		{
			return kMaxWeapons;
		}
		if (typed.EndsWith(kOneHitKills))
		{
			return kOneHitKills;
		}
		if (typed.EndsWith(kUnlimitedSpecial))
		{
			return kUnlimitedSpecial;
		}
		if (typed.EndsWith(kKillAllEnemies))
		{
			return kKillAllEnemies;
		}
		if (typed.EndsWith(kMaxStats))
		{
			return kMaxStats;
		}
		if (typed.EndsWith(kSuperSpeed))
		{
			return kSuperSpeed;
		}
		if (typed.EndsWith(kGiant))
		{
			return kGiant;
		}
		if (typed.EndsWith(kShrink))
		{
			return kShrink;
		}
		if (typed.EndsWith(kShrinkEnemies))
		{
			return kShrinkEnemies;
		}
		if (typed.EndsWith(kFullMoon))
		{
			return kFullMoon;
		}
		if (typed.EndsWith(kMidasTouch))
		{
			return kMidasTouch;
		}
		if (typed.EndsWith(kNosferatu))
		{
			return kNosferatu;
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
			return;
		}
		if (code == kOneHitKills)
		{
			OneHitKills = !OneHitKills;
			Toast(OneHitKills ? "ONE-HIT KILLS ON" : "ONE-HIT KILLS OFF");
			return;
		}
		if (code == kUnlimitedSpecial)
		{
			UnlimitedSpecial = !UnlimitedSpecial;
			Toast(UnlimitedSpecial ? "UNLIMITED SPECIAL ON" : "SPECIAL METER NORMAL");
			return;
		}
		if (code == kSuperSpeed)
		{
			SuperSpeed = !SuperSpeed;
			Toast(SuperSpeed ? "SUPER SPEED ON" : "SUPER SPEED OFF");
			return;
		}
		if (code == kGiant)
		{
			Giant = !Giant;
			if (Giant)
			{
				Shrink = false;
			}
			Toast(Giant ? "SUPERSIZE ON" : "SUPERSIZE OFF");
			GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
			if (playerGo != null)
			{
				Player player = playerGo.GetComponent<Player>();
				if (player != null)
				{
					player.ApplySizeScale();
					Debug.Log("[Cheat] giant=" + Giant + " shrink=" + Shrink + " damage=" + player.WeaponDamage);
				}
			}
			return;
		}
		if (code == kShrink)
		{
			Shrink = !Shrink;
			if (Shrink)
			{
				Giant = false;
			}
			Toast(Shrink ? "SHRINKRAY ON" : "SHRINKRAY OFF");
			GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
			if (playerGo != null)
			{
				Player player = playerGo.GetComponent<Player>();
				if (player != null)
				{
					player.ApplySizeScale();
					Debug.Log("[Cheat] shrink=" + Shrink + " giant=" + Giant);
				}
			}
			return;
		}
		if (code == kShrinkEnemies)
		{
			ShrinkEnemies = !ShrinkEnemies;
			Toast(ShrinkEnemies ? "TINY TERRORS ON" : "TINY TERRORS OFF");
			Enemy[] enemies = UnityEngine.Object.FindObjectsOfType<Enemy>();
			for (int i = 0; i < enemies.Length; i++)
			{
				enemies[i].ApplyShrinkScale();
			}
			Debug.Log("[Cheat] tinyterrors=" + ShrinkEnemies + " enemies=" + enemies.Length);
			return;
		}
		if (code == kFullMoon)
		{
			FullMoon = !FullMoon;
			Toast(FullMoon ? "FULL MOON ON" : "FULL MOON OFF");
			GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
			if (playerGo != null)
			{
				Player player = playerGo.GetComponent<Player>();
				if (player != null)
				{
					Debug.Log("[Cheat] fullmoon=" + FullMoon + " damage=" + player.WeaponDamage);
				}
			}
			return;
		}
		if (code == kMidasTouch)
		{
			MidasTouch = !MidasTouch;
			Toast(MidasTouch ? "MIDAS TOUCH ON" : "MIDAS TOUCH OFF");
			Debug.Log("[Cheat] midastouch=" + MidasTouch);
			return;
		}
		if (code == kNosferatu)
		{
			Nosferatu = !Nosferatu;
			Toast(Nosferatu ? "NOSFERATU ON" : "NOSFERATU OFF");
			Debug.Log("[Cheat] nosferatu=" + Nosferatu);
			return;
		}
		if (code == kKillAllEnemies)
		{
			if (EnemyManagementSystem.Instance != null && EnemyManagementSystem.Instance.AreEnemiesOnScreen())
			{
				EnemyManagementSystem.Instance.KillAllOnScreenEnemies();
				Toast("ENEMIES CLEARED");
			}
			else
			{
				Toast("NO ENEMIES ON SCREEN");
			}
			return;
		}
		if (code == kMaxStats)
		{
			DataManager.Instance.PlayerStrengthLevel = kMaxStatLevel;
			DataManager.Instance.PlayerStaminaLevel = kMaxStatLevel;
			DataManager.Instance.PlayerFirepowerLevel = kMaxStatLevel;
			DataManager.Instance.PlayerSpeedLevel = kMaxStatLevel;
			DataManager.Instance.SaveGame();
			Toast("ALL STATS MAXED");
			Debug.Log("[Cheat] stats=" + DataManager.Instance.PlayerStrengthLevel + "/" + DataManager.Instance.PlayerStaminaLevel + "/" + DataManager.Instance.PlayerFirepowerLevel + "/" + DataManager.Instance.PlayerSpeedLevel);
			return;
		}
		if (code == kMaxWeapons)
		{
			DataManager.Instance.MaxUpgradeOwnedWeapons();
			Toast("OWNED WEAPONS MAXED");
			Debug.Log("[Cheat] weapons owned=" + CountOwnedWeapons());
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
		if (UnlimitedSpecial)
		{
			// The jump gauge is the special-move charge: keep it (and the
			// health it is spent from) topped up so the move is always ready.
			if (player.JumpEnergy < (float)dataManager.PlayerMaxEnergy)
			{
				player.JumpEnergy = dataManager.PlayerMaxEnergy;
			}
			if (player.VariableEnergy < (float)dataManager.PlayerMaxEnergy)
			{
				player.VariableEnergy = dataManager.PlayerMaxEnergy;
				player.Energy = player.VariableEnergy;
			}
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
