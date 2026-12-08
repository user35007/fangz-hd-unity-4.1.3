using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.SocialPlatforms.GameCenter;

public class DataManager : MonoBehaviour
{
	[Serializable]
	public class WeaponNameToIcon
	{
		public WeaponName Weapon;

		public string Icon;
	}

	public delegate void AmmoLevelChange(int ammo);

	public const string GameVersion = "1.0";

	private static DataManager mInstance;

	public bool SaveOnQuit = true;

	public bool SaveOnPause = true;

	public string[] Tips;

	public bool SelectedSurvival;

	public int Kills;

	public int Gold;

	public bool FirstKill;

	public bool VampBeater;

	public bool VampSlayer;

	public bool NinjaStyle;

	public bool NinjaMaster;

	public bool BoneBasher;

	public bool RoastEm;

	public bool Zen;

	public bool Flow;

	public bool BigHeart;

	public bool ManOfSteel;

	public bool FiveMinuteStint;

	public bool MrsSullivan;

	public bool MVA;

	public bool PuttingTrashOut;

	public bool SavedTheWorld;

	public bool Overtime;

	public bool JustInTime;

	private DifficultyLevel mDifficultyLevel;

	private Action mDiffLevelListeners;

	private int mFatWingsLevel;

	private int mCoinMultiplierLevel;

	private int mBunnyFeetLevel;

	private int mTotalPoints;

	private int mTotalKills;

	private int mKatanaTotalKills;

	private int mBatTotalKills;

	private int mFlameTotalKills;

	private int[] mCampaignHighscore;

	private int[] mSurvivalHighscore;

	private int mPlayerStrengthLevel;

	private int mPlayerStaminaLevel;

	public Action StaminaLevelCallbacks;

	private int mPlayerFirepowerLevel;

	private int mPlayerSpeedLevel;

	public Action SpeedLevelCallbacks;

	private int mPlayerLevel;

	private int mXPPointsAvailable;

	public Action XPPointsAvailableChangedCallbacks;

	private float mPlayerVariableEnergy;

	private float mPlayerEnergy;

	private float mPlayerXP;

	public float PlayerJumpEnergy;

	private int mNumberOfCoins;

	public Action CoinsChangedCallbacks;

	private WeaponName mWeaponBeingUsed;

	private List<WeaponName> mEquippedWeapons;

	public int CurrentlySelectedEquippedWeaponIndex;

	public Action EquippedWeaponsChangedCallbacks;

	private bool mSoundOn;

	private bool mMusicOn;

	private bool mPlayIntro;

	private bool mAutoWeapon;

	private bool mCloudSync;

	private string mLevelToLoad;

	private int mScore;

	private bool mPlayedTutorial;

	private bool mShowedWarehouseDialogBox;

	private bool mRegisteredAtGamewhizzes;

	private Dictionary<WeaponName, InventoryWeapon> mWeaponInventory;

	public Action WeaponInventoryChanged;

	private int[] mWeaponsLevel;

	public AmmoLevelChange AmmoLevelListener;

	private int mMaxLevelUnlocked;

	private int mLastLevelPlayed;

	private int mLastSubLevelPlayed;

	private bool mStartMainMenuInMap;

	private int mLastCheckPoint;

	private string[] mLevelsNames;

	private Dictionary<WeaponName, string> mWeaponNameToWeaponIconString;

	private Dictionary<WeaponName, string> mWeaponNameToAmmoIconString;

	private bool mGamecenterAuthenticated;

	public static DataManager Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = UnityEngine.Object.FindObjectOfType(typeof(DataManager)) as DataManager;
				if (mInstance == null)
				{
					MonoBehaviour.print("No Data Manager was found.");
				}
			}
			return mInstance;
		}
	}

	public DifficultyLevel DiffLevel
	{
		get
		{
			return mDifficultyLevel;
		}
		set
		{
			if (value < DifficultyLevel.Easy)
			{
				mDifficultyLevel = DifficultyLevel.Easy;
			}
			else if (value > DifficultyLevel.Insane)
			{
				mDifficultyLevel = DifficultyLevel.Insane;
			}
			else
			{
				mDifficultyLevel = value;
			}
			if (mDiffLevelListeners != null)
			{
				mDiffLevelListeners();
			}
		}
	}

	public int FatWingsLevel
	{
		get
		{
			return mFatWingsLevel;
		}
		set
		{
			mFatWingsLevel = value;
		}
	}

	public int CoinMultiplierLevel
	{
		get
		{
			return mCoinMultiplierLevel;
		}
		set
		{
			mCoinMultiplierLevel = value;
		}
	}

	public int BunnyFeetLevel
	{
		get
		{
			return mBunnyFeetLevel;
		}
		set
		{
			mBunnyFeetLevel = value;
		}
	}

	public int TotalPoints
	{
		get
		{
			return mTotalPoints;
		}
		set
		{
			mTotalPoints = value;
		}
	}

	public int TotalKills
	{
		get
		{
			return mTotalKills;
		}
		set
		{
			CheckKillsAchievements();
			mTotalKills = value;
		}
	}

	public int KatanaTotalKills
	{
		get
		{
			return mKatanaTotalKills;
		}
		set
		{
			mKatanaTotalKills = value;
		}
	}

	public int BatTotalKills
	{
		get
		{
			return mBatTotalKills;
		}
		set
		{
			mBatTotalKills = value;
		}
	}

	public int FlameTotalKills
	{
		get
		{
			return mFlameTotalKills;
		}
		set
		{
			mFlameTotalKills = value;
		}
	}

	public int CumulativeCampaignHighscore
	{
		get
		{
			int num = 0;
			for (int i = 0; i < mCampaignHighscore.Length; i++)
			{
				num += mCampaignHighscore[i];
			}
			return num;
		}
	}

	public int PlayerStrengthLevel
	{
		get
		{
			return mPlayerStrengthLevel;
		}
		set
		{
			mPlayerStrengthLevel = value;
			CheckStatsAchievements();
		}
	}

	public int PlayerStaminaLevel
	{
		get
		{
			return mPlayerStaminaLevel;
		}
		set
		{
			mPlayerStaminaLevel = value;
			CheckStatsAchievements();
			if (StaminaLevelCallbacks != null)
			{
				StaminaLevelCallbacks();
			}
		}
	}

	public int PlayerFirepowerLevel
	{
		get
		{
			return mPlayerFirepowerLevel;
		}
		set
		{
			mPlayerFirepowerLevel = value;
		}
	}

	public int PlayerSpeedLevel
	{
		get
		{
			return mPlayerSpeedLevel;
		}
		set
		{
			mPlayerSpeedLevel = value;
			if (SpeedLevelCallbacks != null)
			{
				SpeedLevelCallbacks();
			}
		}
	}

	public int XPPointsAvailable
	{
		get
		{
			return mXPPointsAvailable;
		}
		set
		{
			mXPPointsAvailable = value;
			if (XPPointsAvailableChangedCallbacks != null)
			{
				XPPointsAvailableChangedCallbacks();
			}
		}
	}

	public float PlayerVariableEnergy
	{
		get
		{
			return mPlayerVariableEnergy;
		}
		set
		{
			mPlayerVariableEnergy = value;
		}
	}

	public float PlayerEnergy
	{
		get
		{
			return mPlayerEnergy;
		}
		set
		{
			mPlayerEnergy = value;
		}
	}

	public float PlayerXP
	{
		get
		{
			return mPlayerXP;
		}
		set
		{
			mPlayerXP = value;
		}
	}

	public int PlayerLevel
	{
		get
		{
			return XPPointsAvailable + PlayerStaminaLevel + PlayerFirepowerLevel + PlayerSpeedLevel + PlayerStrengthLevel;
		}
	}

	public int PlayerMaxEnergy
	{
		get
		{
			return 100 + PlayerStaminaLevel * 20;
		}
	}

	public int NumberOfCoins
	{
		get
		{
			return mNumberOfCoins;
		}
		set
		{
			mNumberOfCoins = value;
			if (CoinsChangedCallbacks != null)
			{
				CoinsChangedCallbacks();
			}
		}
	}

	public WeaponName WeaponBeingUsed
	{
		get
		{
			return mWeaponBeingUsed;
		}
		set
		{
			mWeaponBeingUsed = value;
		}
	}

	public WeaponName[] EquippedWeapons
	{
		get
		{
			return mEquippedWeapons.ToArray();
		}
	}

	public bool SoundOn
	{
		get
		{
			return mSoundOn;
		}
		set
		{
			mSoundOn = value;
		}
	}

	public bool MusicOn
	{
		get
		{
			return mMusicOn;
		}
		set
		{
			mMusicOn = value;
		}
	}

	public bool PlayIntro
	{
		get
		{
			return mPlayIntro;
		}
		set
		{
			mPlayIntro = value;
		}
	}

	public bool AutoWeapon
	{
		get
		{
			return mAutoWeapon;
		}
		set
		{
			mAutoWeapon = value;
		}
	}

	public bool CloudSync
	{
		get
		{
			return mCloudSync;
		}
		set
		{
			mCloudSync = value;
		}
	}

	public string LevelToLoad
	{
		get
		{
			return mLevelToLoad;
		}
		set
		{
			mLevelToLoad = value;
		}
	}

	public int Score
	{
		get
		{
			return mScore;
		}
		set
		{
			mScore = value;
		}
	}

	public bool PlayedTutorial
	{
		get
		{
			return mPlayedTutorial;
		}
		set
		{
			mPlayedTutorial = value;
		}
	}

	public bool ShowedWarehouseDialogBox
	{
		get
		{
			return mShowedWarehouseDialogBox;
		}
		set
		{
			mShowedWarehouseDialogBox = value;
		}
	}

	public bool RegisteredAtGamewhizzes
	{
		get
		{
			return mRegisteredAtGamewhizzes;
		}
		set
		{
			mRegisteredAtGamewhizzes = value;
		}
	}

	public int MaxLevelUnlocked
	{
		get
		{
			return mMaxLevelUnlocked;
		}
		set
		{
			mMaxLevelUnlocked = value;
		}
	}

	public int LastLevelPlayed
	{
		get
		{
			return mLastLevelPlayed;
		}
		set
		{
			mLastLevelPlayed = value;
		}
	}

	public int LastSubLevelPlayed
	{
		get
		{
			return mLastSubLevelPlayed;
		}
		set
		{
			mLastSubLevelPlayed = value;
		}
	}

	public bool StartMainMenuInMap
	{
		get
		{
			return mStartMainMenuInMap;
		}
		set
		{
			mStartMainMenuInMap = value;
		}
	}

	public int LastCheckPoint
	{
		get
		{
			return mLastCheckPoint;
		}
		set
		{
			mLastCheckPoint = value;
		}
	}

	public void SetDiffLevelListeners(Action dlListener)
	{
		mDiffLevelListeners = (Action)Delegate.Combine(mDiffLevelListeners, dlListener);
	}

	public void CheckKillsAchievements()
	{
		if (mTotalKills >= 1 && !FirstKill)
		{
			FirstKill = true;
			EarnAchievement("grp.FirstKill", 100.0);
		}
		if (mTotalKills >= 1000 && !VampBeater)
		{
			VampBeater = true;
			EarnAchievement("grp.VampBeater", 100.0);
		}
		if (mTotalKills >= 5000 && !VampSlayer)
		{
			VampSlayer = true;
			EarnAchievement("grp.VampSlayer", 100.0);
		}
		if (mKatanaTotalKills >= 100 && !NinjaStyle)
		{
			NinjaStyle = true;
			EarnAchievement("grp.NinjaStyle", 100.0);
		}
		if (mKatanaTotalKills >= 1000 && !NinjaMaster)
		{
			NinjaMaster = true;
			EarnAchievement("grp.NinjaMaster", 100.0);
		}
		if (mBatTotalKills >= 100 && !BoneBasher)
		{
			BoneBasher = true;
			EarnAchievement("grp.BoneBasher", 100.0);
		}
		if (mFlameTotalKills >= 1000 && !RoastEm)
		{
			RoastEm = true;
			EarnAchievement("grp.RoastEm", 100.0);
		}
	}

	public void UpdateKillsAchievements()
	{
		if (!VampBeater)
		{
			EarnAchievement("grp.VampBeater", (double)mTotalKills / 1000.0);
		}
		if (!VampSlayer)
		{
			EarnAchievement("grp.VampSlayer", (double)mTotalKills / 5000.0);
		}
		if (!NinjaStyle)
		{
			EarnAchievement("grp.NinjaStyle", (double)mKatanaTotalKills / 100.0);
		}
		if (!NinjaMaster)
		{
			EarnAchievement("grp.NinjaMaster", (double)mKatanaTotalKills / 1000.0);
		}
		if (!BoneBasher)
		{
			EarnAchievement("grp.BoneBasher", (double)mBatTotalKills / 100.0);
		}
		if (!RoastEm)
		{
			EarnAchievement("grp.RoastEm", (double)mFlameTotalKills / 1000.0);
		}
	}

	public void CheckMultiplierAchievements(int multiplier)
	{
		if (multiplier >= 20 && !Zen)
		{
			Zen = true;
			EarnAchievement("grp.Zen", 100.0);
		}
		if (multiplier >= 50 && !Flow)
		{
			Flow = true;
			EarnAchievement("grp.Flow", 100.0);
		}
	}

	public void CheckStatsAchievements()
	{
		if (mPlayerStaminaLevel == 10 && !BigHeart)
		{
			BigHeart = true;
			EarnAchievement("grp.BigHeart", 100.0);
		}
		if (mPlayerStrengthLevel == 10 && !ManOfSteel)
		{
			ManOfSteel = true;
			EarnAchievement("grp.ManOfSteel", 100.0);
		}
	}

	public void SetCampaignHighscore(int level, int score)
	{
		if (score > mCampaignHighscore[level])
		{
			mCampaignHighscore[level] = score;
		}
	}

	public bool SetSurvivalHighscore(int level, int score)
	{
		if (score > mSurvivalHighscore[level])
		{
			mSurvivalHighscore[level] = score;
			return true;
		}
		return false;
	}

	public int GetSurvivalHighScore(int level)
	{
		return mSurvivalHighscore[level];
	}

	public void EquipWeapon(WeaponName weaponName)
	{
		mEquippedWeapons.Add(weaponName);
		if (EquippedWeaponsChangedCallbacks != null)
		{
			EquippedWeaponsChangedCallbacks();
		}
	}

	public void EquipWeapon(WeaponName weaponName, int position)
	{
		if (mEquippedWeapons.Contains(weaponName))
		{
			if (position < mEquippedWeapons.Count)
			{
				if (mEquippedWeapons[position] == WeaponName.Nada)
				{
					mEquippedWeapons[position] = weaponName;
				}
				else
				{
					int index = mEquippedWeapons.IndexOf(weaponName);
					WeaponName value = mEquippedWeapons[position];
					mEquippedWeapons[position] = weaponName;
					mEquippedWeapons[index] = value;
				}
			}
			else
			{
				for (int i = mEquippedWeapons.Count; i < position; i++)
				{
					mEquippedWeapons.Add(WeaponName.Nada);
				}
				mEquippedWeapons.Add(weaponName);
			}
		}
		else if (position < mEquippedWeapons.Count)
		{
			UnequipWeapon(mEquippedWeapons[position]);
			if (position == mEquippedWeapons.Count)
			{
				mEquippedWeapons.Add(weaponName);
			}
			else
			{
				mEquippedWeapons[position] = weaponName;
			}
		}
		else
		{
			for (int j = mEquippedWeapons.Count; j < position; j++)
			{
				mEquippedWeapons.Add(WeaponName.Nada);
			}
			mEquippedWeapons.Add(weaponName);
		}
		if (EquippedWeaponsChangedCallbacks != null)
		{
			EquippedWeaponsChangedCallbacks();
		}
	}

	public void UnequipWeapon(WeaponName weaponName)
	{
		if (weaponName == WeaponName.Nada)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < mEquippedWeapons.Count; i++)
		{
			if (mEquippedWeapons[i] != WeaponName.Nada)
			{
				num++;
			}
		}
		if (num == 1)
		{
			return;
		}
		WeaponName weaponName2 = WeaponName.Nada;
		if (mEquippedWeapons.Contains(weaponName))
		{
			if (mEquippedWeapons.IndexOf(weaponName) == mEquippedWeapons.Count - 1)
			{
				mEquippedWeapons.Remove(weaponName);
			}
			else
			{
				mEquippedWeapons[mEquippedWeapons.IndexOf(weaponName)] = WeaponName.Nada;
			}
		}
		if (EquippedWeaponsChangedCallbacks != null)
		{
			EquippedWeaponsChangedCallbacks();
		}
	}

	public string GetLevelName(int i)
	{
		return mLevelsNames[i];
	}

	private void ProcessAuthentication(bool success)
	{
		mGamecenterAuthenticated = success;
		Social.LoadAchievements(ProcessLoadedAchievements);
	}

	private void ProcessLoadedAchievements(IAchievement[] achievements)
	{
		if (achievements.Length > 0)
		{
			if (FirstKill && Array.Find(achievements, (IAchievement element) => element.id == "FirstKill") == null)
			{
				EarnAchievement("grp.FirstKill", 100.0);
			}
			if (VampBeater && Array.Find(achievements, (IAchievement element) => element.id == "VampBeater") == null)
			{
				EarnAchievement("grp.VampBeater", 100.0);
			}
			if (VampSlayer && Array.Find(achievements, (IAchievement element) => element.id == "VampSlayer") == null)
			{
				EarnAchievement("grp.VampSlayer", 100.0);
			}
			if (NinjaStyle && Array.Find(achievements, (IAchievement element) => element.id == "NinjaStyle") == null)
			{
				EarnAchievement("grp.NinjaStyle", 100.0);
			}
			if (NinjaMaster && Array.Find(achievements, (IAchievement element) => element.id == "NinjaMaster") == null)
			{
				EarnAchievement("grp.NinjaMaster", 100.0);
			}
			if (BoneBasher && Array.Find(achievements, (IAchievement element) => element.id == "BoneBasher") == null)
			{
				EarnAchievement("grp.BoneBasher", 100.0);
			}
			if (RoastEm && Array.Find(achievements, (IAchievement element) => element.id == "RoastEm") == null)
			{
				EarnAchievement("grp.RoastEm", 100.0);
			}
			if (Zen && Array.Find(achievements, (IAchievement element) => element.id == "Zen") == null)
			{
				EarnAchievement("grp.Zen", 100.0);
			}
			if (Flow && Array.Find(achievements, (IAchievement element) => element.id == "Flow") == null)
			{
				EarnAchievement("grp.Flow", 100.0);
			}
			if (BigHeart && Array.Find(achievements, (IAchievement element) => element.id == "BigHeart") == null)
			{
				EarnAchievement("grp.BigHeart", 100.0);
			}
			if (ManOfSteel && Array.Find(achievements, (IAchievement element) => element.id == "ManOfSteel") == null)
			{
				EarnAchievement("grp.ManOfSteel", 100.0);
			}
			if (FiveMinuteStint && Array.Find(achievements, (IAchievement element) => element.id == "FiveMinuteStint") == null)
			{
				EarnAchievement("grp.FiveMinuteStint", 100.0);
			}
			if (MrsSullivan && Array.Find(achievements, (IAchievement element) => element.id == "MrsSullivan") == null)
			{
				EarnAchievement("grp.MrsSullivan", 100.0);
			}
			if (MVA && Array.Find(achievements, (IAchievement element) => element.id == "MVA") == null)
			{
				EarnAchievement("grp.MVA", 100.0);
			}
			if (PuttingTrashOut && Array.Find(achievements, (IAchievement element) => element.id == "PuttingTrashOut") == null)
			{
				EarnAchievement("grp.PuttingTrashOut", 100.0);
			}
			if (SavedTheWorld && Array.Find(achievements, (IAchievement element) => element.id == "SavedTheWorld") == null)
			{
				EarnAchievement("grp.SavedTheWorld", 100.0);
			}
			if (Overtime && Array.Find(achievements, (IAchievement element) => element.id == "Overtime") == null)
			{
				EarnAchievement("grp.Overtime", 100.0);
			}
			if (JustInTime && Array.Find(achievements, (IAchievement element) => element.id == "JustInTime") == null)
			{
				EarnAchievement("grp.JustInTime", 100.0);
			}
		}
	}

	public void EarnAchievement(string id, double percentage)
	{
		IAchievement achievement = Social.CreateAchievement();
		achievement.id = id;
		achievement.percentCompleted = percentage;
		achievement.ReportProgress((bool result) =>
		{
			if (result)
			{
				Debug.Log("Successfully reported achievement");
			}
			else
			{
				Debug.Log("Failed to report achievement");
			}
		});
	}

	private void ReportScore(string id, int scoreToReport)
	{
		Social.ReportScore(scoreToReport, id, (bool result) =>
		{
			if (result)
			{
				Debug.Log("Successfully reported score");
			}
			else
			{
				Debug.Log("Failed to report score");
			}
		});
	}

	public void ReportScores()
	{
		ReportScore("grp.TotalPointsInGame", Instance.TotalPoints);
		ReportScore("grp.TotalVampiresKilled", Instance.TotalKills);
		ReportScore("grp.CampaignHighScore", Instance.CumulativeCampaignHighscore);
		string[] array = new string[10] { "grp.SuburbiaSurvivalHighScore", "grp.DowntownSurvivalHighScore", "grp.VamptasiaSurvivalHighScore", "grp.SubwayFinancialSurvivalHighScore", "grp.VampStreetSurvivalHighScore", "grp.SubwayJunkyardSurvivalHighScore", "grp.JunkyardSurvivalHighScore", "grp.SubwayCemiterySurvivalHighScore", "grp.CemiterySurvivalHighScore", "grp.CastleSurvivalHighScore" };
		for (int i = 0; i < array.Length; i++)
		{
			if (Instance.GetSurvivalHighScore(i) != 0)
			{
				ReportScore(array[i], Instance.GetSurvivalHighScore(i));
			}
		}
	}

	public void ShowAchievements()
	{
		if (mGamecenterAuthenticated)
		{
			Social.ShowAchievementsUI();
		}
		else
		{
			Social.localUser.Authenticate(ProcessAuthentication);
		}
	}

	public void ShowLeaderboards()
	{
		if (mGamecenterAuthenticated)
		{
			Social.ShowLeaderboardUI();
		}
		else
		{
			Social.localUser.Authenticate(ProcessAuthentication);
		}
	}

	private void OnEnable()
	{
	}

	private void Awake()
	{
		// -restoresave / -resetsave are handled before any saved value is read.
		PlayerSave.ProcessCommandLine();
		// A marker left by an older build is still honoured before anything
		// reads a saved value; the Options box now erases immediately.
		PlayerSave.ApplyPendingReset();
		EncryptedPlayerPrefs.keys = new string[30];
		EncryptedPlayerPrefs.keys[0] = "js756dhg";
		EncryptedPlayerPrefs.keys[1] = "JAh3HJ38";
		EncryptedPlayerPrefs.keys[2] = "02jhS731";
		EncryptedPlayerPrefs.keys[3] = "tHa3fHH6";
		EncryptedPlayerPrefs.keys[4] = "PIOSHSD7";
		EncryptedPlayerPrefs.keys[5] = "sus8374j";
		EncryptedPlayerPrefs.keys[6] = "327rhfsi";
		EncryptedPlayerPrefs.keys[7] = "34jfsjud";
		EncryptedPlayerPrefs.keys[8] = "vsia9383";
		EncryptedPlayerPrefs.keys[9] = "sadjUSJ7";
		EncryptedPlayerPrefs.keys[10] = "JKSDFJj7";
		EncryptedPlayerPrefs.keys[11] = "0sjeh37d";
		EncryptedPlayerPrefs.keys[12] = "HSH8sh8s";
		EncryptedPlayerPrefs.keys[13] = "8alkdIs8";
		EncryptedPlayerPrefs.keys[14] = "zbatdo8s";
		EncryptedPlayerPrefs.keys[15] = "8ssdhfj3";
		EncryptedPlayerPrefs.keys[16] = "Jd7Js6dj";
		EncryptedPlayerPrefs.keys[17] = "94jshayH";
		EncryptedPlayerPrefs.keys[18] = "kakdHA22";
		EncryptedPlayerPrefs.keys[19] = "bxg7shHH";
		EncryptedPlayerPrefs.keys[20] = "2jhs77fh";
		EncryptedPlayerPrefs.keys[21] = "djshHJd3";
		EncryptedPlayerPrefs.keys[22] = "qjvJj384";
		EncryptedPlayerPrefs.keys[23] = "sbfyw045";
		EncryptedPlayerPrefs.keys[24] = "cnJJDH72";
		EncryptedPlayerPrefs.keys[25] = "NJJD78JJ";
		EncryptedPlayerPrefs.keys[26] = "aswhj8JJ";
		EncryptedPlayerPrefs.keys[27] = "k3syhd84";
		EncryptedPlayerPrefs.keys[28] = "12jsJH88";
		EncryptedPlayerPrefs.keys[29] = "wehsdo7F";
		EncryptedPlayerPrefsCloud.keys = new string[30];
		EncryptedPlayerPrefsCloud.keys[0] = "js756dhg";
		EncryptedPlayerPrefsCloud.keys[1] = "JAh3HJ38";
		EncryptedPlayerPrefsCloud.keys[2] = "02jhS731";
		EncryptedPlayerPrefsCloud.keys[3] = "tHa3fHH6";
		EncryptedPlayerPrefsCloud.keys[4] = "PIOSHSD7";
		EncryptedPlayerPrefsCloud.keys[5] = "sus8374j";
		EncryptedPlayerPrefsCloud.keys[6] = "327rhfsi";
		EncryptedPlayerPrefsCloud.keys[7] = "34jfsjud";
		EncryptedPlayerPrefsCloud.keys[8] = "vsia9383";
		EncryptedPlayerPrefsCloud.keys[9] = "sadjUSJ7";
		EncryptedPlayerPrefsCloud.keys[10] = "JKSDFJj7";
		EncryptedPlayerPrefsCloud.keys[11] = "0sjeh37d";
		EncryptedPlayerPrefsCloud.keys[12] = "HSH8sh8s";
		EncryptedPlayerPrefsCloud.keys[13] = "8alkdIs8";
		EncryptedPlayerPrefsCloud.keys[14] = "zbatdo8s";
		EncryptedPlayerPrefsCloud.keys[15] = "8ssdhfj3";
		EncryptedPlayerPrefsCloud.keys[16] = "Jd7Js6dj";
		EncryptedPlayerPrefsCloud.keys[17] = "94jshayH";
		EncryptedPlayerPrefsCloud.keys[18] = "kakdHA22";
		EncryptedPlayerPrefsCloud.keys[19] = "bxg7shHH";
		EncryptedPlayerPrefsCloud.keys[20] = "2jhs77fh";
		EncryptedPlayerPrefsCloud.keys[21] = "djshHJd3";
		EncryptedPlayerPrefsCloud.keys[22] = "qjvJj384";
		EncryptedPlayerPrefsCloud.keys[23] = "sbfyw045";
		EncryptedPlayerPrefsCloud.keys[24] = "cnJJDH72";
		EncryptedPlayerPrefsCloud.keys[25] = "NJJD78JJ";
		EncryptedPlayerPrefsCloud.keys[26] = "aswhj8JJ";
		EncryptedPlayerPrefsCloud.keys[27] = "k3syhd84";
		EncryptedPlayerPrefsCloud.keys[28] = "12jsJH88";
		EncryptedPlayerPrefsCloud.keys[29] = "wehsdo7F";
		WeaponName[] array = (WeaponName[])Enum.GetValues(typeof(WeaponName));
		mWeaponNameToWeaponIconString = new Dictionary<WeaponName, string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != WeaponName.Nada)
			{
				mWeaponNameToWeaponIconString.Add(array[i], string.Concat(array[i], " icon"));
			}
			else
			{
				mWeaponNameToWeaponIconString.Add(array[i], "Weapon slot");
			}
		}
		mWeaponNameToAmmoIconString = new Dictionary<WeaponName, string>();
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] != WeaponName.Nada)
			{
				mWeaponNameToAmmoIconString.Add(array[j], string.Concat(array[j], " ammo icon"));
			}
		}
		int num = array.Length;
		mWeaponsLevel = new int[num];
		mEquippedWeapons = new List<WeaponName>();
		mWeaponInventory = new Dictionary<WeaponName, InventoryWeapon>();
		mCampaignHighscore = new int[10];
		mSurvivalHighscore = new int[10];
		if (!HasSaveGame())
		{
			DefaultData();
		}
		else
		{
			DefaultDataFields();
			StaticData();
			LoadGame();
		}
		GameCenterPlatform.ShowDefaultAchievementCompletionBanner(true);
		Social.localUser.Authenticate(ProcessAuthentication);
	}

	public Dictionary<WeaponName, int> GetWeaponToAmmoDictionary()
	{
		Dictionary<WeaponName, int> dictionary = new Dictionary<WeaponName, int>();
		foreach (WeaponName mEquippedWeapon in mEquippedWeapons)
		{
			if (mEquippedWeapon != WeaponName.Nada)
			{
				dictionary.Add(mEquippedWeapon, mWeaponInventory[mEquippedWeapon].CurrentAmmo);
			}
		}
		return dictionary;
	}

	public void SetAmmoLevel(Dictionary<WeaponName, int> dic)
	{
		foreach (WeaponName mEquippedWeapon in mEquippedWeapons)
		{
			if (mEquippedWeapon != WeaponName.Nada)
			{
				if (mEquippedWeapon == WeaponBeingUsed)
				{
					SetWeaponAmmo(mEquippedWeapon, dic[mEquippedWeapon]);
				}
				else
				{
					mWeaponInventory[mEquippedWeapon].CurrentAmmo = dic[mEquippedWeapon];
				}
			}
		}
	}

	public string GetWeaponIconString(WeaponName name)
	{
		return mWeaponNameToWeaponIconString[name];
	}

	public string GetAmmoIconString(WeaponName name)
	{
		return mWeaponNameToAmmoIconString[name];
	}

	private int GetWeaponLevel(WeaponName weapon)
	{
		if ((int)weapon < mWeaponsLevel.Length)
		{
			return mWeaponsLevel[(int)weapon];
		}
		return -1;
	}

	private void SetWeaponLevel(WeaponName weapon, int level)
	{
		if ((int)weapon < mWeaponsLevel.Length && level > mWeaponsLevel[(int)weapon])
		{
			mWeaponsLevel[(int)weapon] = level;
		}
	}

	public void SetWeaponAmmo(WeaponName weapon, int ammo, bool notifyListeners = true)
	{
		if ((int)weapon >= mWeaponsLevel.Length || mWeaponInventory[weapon].MaxAmountOfAmmo == null)
		{
			return;
		}
		if (CheatCodes.UnlimitedAmmo && ammo < mWeaponInventory[weapon].CurrentAmmo)
		{
			// The cheat keeps every magazine topped up: ignore the spend.
			return;
		}
		if (ammo > mWeaponInventory[weapon].MaxAmountOfAmmo[mWeaponInventory[weapon].CurrentLevel - 1])
		{
			mWeaponInventory[weapon].CurrentAmmo = mWeaponInventory[weapon].MaxAmountOfAmmo[mWeaponInventory[weapon].CurrentLevel - 1];
			if (notifyListeners)
			{
				AmmoLevelListener(mWeaponInventory[weapon].CurrentAmmo);
			}
		}
		else
		{
			mWeaponInventory[weapon].CurrentAmmo = ammo;
			if (notifyListeners)
			{
				AmmoLevelListener(ammo);
			}
		}
	}

	private bool CanBuyWeapon(InventoryWeapon inventoryWeapon)
	{
		if (mNumberOfCoins >= inventoryWeapon.Price[inventoryWeapon.CurrentLevel] && mPlayerStrengthLevel >= inventoryWeapon.RequiredStrength && mPlayerFirepowerLevel >= inventoryWeapon.RequiredFirepower && mPlayerSpeedLevel >= inventoryWeapon.RequiredSpeed)
		{
			return true;
		}
		return false;
	}

	public string GetInsufficientStatsMessage(WeaponName weaponName)
	{
		InventoryWeapon inventoryWeapon = mWeaponInventory[weaponName];
		inventoryWeapon.InsufficientStats = "You need";
		bool flag = false;
		if (mPlayerStrengthLevel < inventoryWeapon.RequiredStrength)
		{
			flag = true;
			string insufficientStats = inventoryWeapon.InsufficientStats;
			inventoryWeapon.InsufficientStats = insufficientStats + " strength of level [FF0000]" + inventoryWeapon.RequiredStrength + "[FFFFFF] or more, ";
		}
		if (mPlayerFirepowerLevel < inventoryWeapon.RequiredFirepower)
		{
			flag = true;
			string insufficientStats = inventoryWeapon.InsufficientStats;
			inventoryWeapon.InsufficientStats = insufficientStats + "firepower of level [FFFF00]" + inventoryWeapon.RequiredFirepower + "[FFFFFF] or more";
		}
		if (mPlayerSpeedLevel < inventoryWeapon.RequiredSpeed)
		{
			if (flag)
			{
				inventoryWeapon.InsufficientStats += " and ";
			}
			string insufficientStats = inventoryWeapon.InsufficientStats;
			inventoryWeapon.InsufficientStats = insufficientStats + "speed of level [00AAFF]" + inventoryWeapon.RequiredSpeed + "[FFFFFF] or more to be able to buy this weapon.";
		}
		return inventoryWeapon.InsufficientStats;
	}

	private void DefaultData()
	{
		mPlayerStrengthLevel = 0;
		mPlayerFirepowerLevel = 0;
		mPlayerSpeedLevel = 0;
		mPlayerStaminaLevel = 0;
		mXPPointsAvailable = 0;
		mPlayerXP = 0f;
		mNumberOfCoins = 0;
		mLastLevelPlayed = 0;
		mLastSubLevelPlayed = 0;
		mStartMainMenuInMap = false;
		mLastCheckPoint = 0;
		mPlayerEnergy = (mPlayerVariableEnergy = PlayerMaxEnergy);
		mPlayedTutorial = false;
		mShowedWarehouseDialogBox = false;
		mRegisteredAtGamewhizzes = false;
		mEquippedWeapons.Add(WeaponName.Pistol);
		mEquippedWeapons.Add(WeaponName.Shotgun);
		mEquippedWeapons.Add(WeaponName.Bat);
		mWeaponBeingUsed = WeaponName.Shotgun;
		StaticData();
		mWeaponInventory[WeaponName.Bat].Owned = true;
		mWeaponInventory[WeaponName.Pistol].Owned = true;
		mWeaponInventory[WeaponName.Pistol].CurrentAmmo = mWeaponInventory[WeaponName.Pistol].MaxAmountOfAmmo[0];
		mWeaponInventory[WeaponName.Shotgun].Owned = true;
		mWeaponInventory[WeaponName.Shotgun].CurrentAmmo = mWeaponInventory[WeaponName.Shotgun].MaxAmountOfAmmo[0];
		WeaponBeingUsed = WeaponName.Shotgun;
		mMaxLevelUnlocked = 0;
		mSoundOn = (mMusicOn = true);
		mPlayIntro = (mAutoWeapon = (mCloudSync = true));
		FirstKill = false;
		VampBeater = false;
		VampSlayer = false;
		NinjaStyle = false;
		NinjaMaster = false;
		BoneBasher = false;
		RoastEm = false;
		Zen = false;
		Flow = false;
		BigHeart = false;
		ManOfSteel = false;
		FiveMinuteStint = false;
		MrsSullivan = false;
		MVA = false;
		PuttingTrashOut = false;
		SavedTheWorld = false;
		Overtime = false;
		JustInTime = false;
		mDifficultyLevel = DifficultyLevel.Normal;
		mFatWingsLevel = 0;
		mCoinMultiplierLevel = 0;
		mBunnyFeetLevel = 0;
	}

	private void DefaultDataFields()
	{
		mPlayerStrengthLevel = 0;
		mPlayerFirepowerLevel = 0;
		mPlayerSpeedLevel = 0;
		mPlayerStaminaLevel = 0;
		mXPPointsAvailable = 0;
		mPlayerXP = 0f;
		mNumberOfCoins = 0;
		mLastLevelPlayed = 0;
		mLastSubLevelPlayed = 0;
		mStartMainMenuInMap = false;
		mLastCheckPoint = 0;
		mPlayerEnergy = (mPlayerVariableEnergy = PlayerMaxEnergy);
		mPlayedTutorial = false;
		mShowedWarehouseDialogBox = false;
		mRegisteredAtGamewhizzes = false;
		mEquippedWeapons.Add(WeaponName.Pistol);
		mEquippedWeapons.Add(WeaponName.Shotgun);
		mEquippedWeapons.Add(WeaponName.Bat);
		mWeaponBeingUsed = WeaponName.Shotgun;
		mMaxLevelUnlocked = 0;
		mSoundOn = (mMusicOn = true);
		mPlayIntro = (mAutoWeapon = (mCloudSync = true));
		FirstKill = false;
		VampBeater = false;
		VampSlayer = false;
		NinjaStyle = false;
		NinjaMaster = false;
		BoneBasher = false;
		RoastEm = false;
		Zen = false;
		Flow = false;
		BigHeart = false;
		ManOfSteel = false;
		FiveMinuteStint = false;
		MrsSullivan = false;
		MVA = false;
		PuttingTrashOut = false;
		SavedTheWorld = false;
		Overtime = false;
		JustInTime = false;
		mDifficultyLevel = DifficultyLevel.Normal;
		mFatWingsLevel = 0;
		mCoinMultiplierLevel = 0;
		mBunnyFeetLevel = 0;
	}

	private void StaticData()
	{
		InventoryWeapon inventoryWeapon = new InventoryWeapon();
		inventoryWeapon.NameTextual = "AXE";
		inventoryWeapon.Description = new string[5];
		inventoryWeapon.Description[0] = "Slow but with a devastating impact. Most vamps can't resist more than a single axe blow.";
		inventoryWeapon.Description[1] = "A sharper blade and stronger steel makes this upgraded axe do 20% more damage than the previous generation.";
		inventoryWeapon.Description[2] = "Highly advanced nano materials made their way into this vampire killing axe. Lighter materials means 20% less energy spent when jumping and air striking.";
		inventoryWeapon.Description[3] = "Special composite blade, made of steel and silver elevates this axe above the previous generation. 10% more damage.";
		inventoryWeapon.Description[4] = "First impressions matter. Double your critical hit chance with the last available upgrade for the axe.";
		inventoryWeapon.CurrentLevel = 1;
		inventoryWeapon.DamagePerRound = new int[5];
		inventoryWeapon.DamagePerRound[0] = 100;
		inventoryWeapon.DamagePerRound[1] = 120;
		inventoryWeapon.DamagePerRound[2] = 120;
		inventoryWeapon.DamagePerRound[3] = 135;
		inventoryWeapon.DamagePerRound[4] = 135;
		inventoryWeapon.EnergySpentJumping = new float[5];
		inventoryWeapon.EnergySpentJumping[0] = 1f;
		inventoryWeapon.EnergySpentJumping[1] = 1f;
		inventoryWeapon.EnergySpentJumping[2] = 0.8f;
		inventoryWeapon.EnergySpentJumping[3] = 0.8f;
		inventoryWeapon.EnergySpentJumping[4] = 0.8f;
		inventoryWeapon.RequiredFirepower = 0;
		inventoryWeapon.RequiredSpeed = 2;
		inventoryWeapon.RequiredStrength = 3;
		inventoryWeapon.Name = WeaponName.Axe;
		inventoryWeapon.Owned = false;
		inventoryWeapon.Price = new int[5];
		inventoryWeapon.Price[0] = 300;
		inventoryWeapon.Price[1] = 600;
		inventoryWeapon.Price[2] = 900;
		inventoryWeapon.Price[3] = 1200;
		inventoryWeapon.Price[4] = 1500;
		inventoryWeapon.RangeX = new float[5];
		inventoryWeapon.RangeX[0] = 2f;
		inventoryWeapon.RangeX[1] = 2f;
		inventoryWeapon.RangeX[2] = 2f;
		inventoryWeapon.RangeX[3] = 2f;
		inventoryWeapon.RangeX[4] = 2f;
		inventoryWeapon.RangeZ = new float[5];
		inventoryWeapon.RangeZ[0] = 1f;
		inventoryWeapon.RangeZ[1] = 1f;
		inventoryWeapon.RangeZ[2] = 1f;
		inventoryWeapon.RangeZ[3] = 1f;
		inventoryWeapon.RangeZ[4] = 1f;
		inventoryWeapon.CriticalHitChance = new float[5];
		inventoryWeapon.CriticalHitChance[0] = 0.2f;
		inventoryWeapon.CriticalHitChance[1] = 0.2f;
		inventoryWeapon.CriticalHitChance[2] = 0.2f;
		inventoryWeapon.CriticalHitChance[3] = 0.2f;
		inventoryWeapon.CriticalHitChance[4] = 0.4f;
		inventoryWeapon.WType = WeaponType.Melee;
		mWeaponInventory.Add(WeaponName.Axe, inventoryWeapon);
		InventoryWeapon inventoryWeapon2 = new InventoryWeapon();
		inventoryWeapon2.NameTextual = "BAT";
		inventoryWeapon2.Description = new string[5];
		inventoryWeapon2.Description[0] = "Light, reliable and robust. Now is your opportunity to show everyone that you can hit a home run.";
		inventoryWeapon2.Description[1] = "Increase your batting average by dipping your bat into a home made garlic sludge. 50% more damage.";
		inventoryWeapon2.Description[2] = "Hit a home run! Be a vampire slayer hero! This upgrade doubles your chance of a critical hit.";
		inventoryWeapon2.Description[3] = "You're holding it wrong. An extra large grip makes the bat more efficient, making you spend 20% less energy when jumping and air striking.";
		inventoryWeapon2.Description[4] = "Mr. Frank with the lead pipe in the study. Great idea adding a lead pipe inside the bat to give you 50% more vampy crushing power.";
		inventoryWeapon2.CurrentLevel = 1;
		inventoryWeapon2.DamagePerRound = new int[5];
		inventoryWeapon2.DamagePerRound[0] = 10;
		inventoryWeapon2.DamagePerRound[1] = 15;
		inventoryWeapon2.DamagePerRound[2] = 15;
		inventoryWeapon2.DamagePerRound[3] = 15;
		inventoryWeapon2.DamagePerRound[4] = 23;
		inventoryWeapon2.EnergySpentJumping = new float[5];
		inventoryWeapon2.EnergySpentJumping[0] = 1f;
		inventoryWeapon2.EnergySpentJumping[1] = 1f;
		inventoryWeapon2.EnergySpentJumping[2] = 1f;
		inventoryWeapon2.EnergySpentJumping[3] = 0.8f;
		inventoryWeapon2.EnergySpentJumping[4] = 0.8f;
		inventoryWeapon2.RequiredFirepower = 0;
		inventoryWeapon2.RequiredSpeed = 0;
		inventoryWeapon2.RequiredStrength = 0;
		inventoryWeapon2.Name = WeaponName.Bat;
		inventoryWeapon2.Owned = false;
		inventoryWeapon2.Price = new int[5];
		inventoryWeapon2.Price[0] = 0;
		inventoryWeapon2.Price[1] = 200;
		inventoryWeapon2.Price[2] = 300;
		inventoryWeapon2.Price[3] = 400;
		inventoryWeapon2.Price[4] = 500;
		inventoryWeapon2.RangeX = new float[5];
		inventoryWeapon2.RangeX[0] = 2f;
		inventoryWeapon2.RangeX[1] = 2f;
		inventoryWeapon2.RangeX[2] = 2f;
		inventoryWeapon2.RangeX[3] = 2f;
		inventoryWeapon2.RangeX[4] = 2f;
		inventoryWeapon2.RangeZ = new float[5];
		inventoryWeapon2.RangeZ[0] = 1f;
		inventoryWeapon2.RangeZ[1] = 1f;
		inventoryWeapon2.RangeZ[2] = 1f;
		inventoryWeapon2.RangeZ[3] = 1f;
		inventoryWeapon2.RangeZ[4] = 1f;
		inventoryWeapon2.CriticalHitChance = new float[5];
		inventoryWeapon2.CriticalHitChance[0] = 0.1f;
		inventoryWeapon2.CriticalHitChance[1] = 0.1f;
		inventoryWeapon2.CriticalHitChance[2] = 0.2f;
		inventoryWeapon2.CriticalHitChance[3] = 0.2f;
		inventoryWeapon2.CriticalHitChance[4] = 0.2f;
		inventoryWeapon2.WType = WeaponType.Melee;
		mWeaponInventory.Add(WeaponName.Bat, inventoryWeapon2);
		InventoryWeapon inventoryWeapon3 = new InventoryWeapon();
		inventoryWeapon3.NameTextual = "CLUB";
		inventoryWeapon3.Description = new string[5];
		inventoryWeapon3.Description[0] = "Basically a bat with spikes. But those spikes cause major damage to all kinds of vampires...";
		inventoryWeapon3.Description[1] = "Bigger is better. Larger spikes give the club a 50% damage increase.";
		inventoryWeapon3.Description[2] = "Blessed with holy water, this club doubles your chance of a critical hit.";
		inventoryWeapon3.Description[3] = "Weight matters. By streamlining the spikes while maintaining their efficacy, this club makes you spend 20% less energy while jumping and air striking.";
		inventoryWeapon3.Description[4] = "Substitute all steel spikes by their silver counterparts. 50% more damage.";
		inventoryWeapon3.CurrentLevel = 1;
		inventoryWeapon3.DamagePerRound = new int[5];
		inventoryWeapon3.DamagePerRound[0] = 20;
		inventoryWeapon3.DamagePerRound[1] = 30;
		inventoryWeapon3.DamagePerRound[2] = 30;
		inventoryWeapon3.DamagePerRound[3] = 30;
		inventoryWeapon3.DamagePerRound[4] = 45;
		inventoryWeapon3.EnergySpentJumping = new float[5];
		inventoryWeapon3.EnergySpentJumping[0] = 1f;
		inventoryWeapon3.EnergySpentJumping[1] = 1f;
		inventoryWeapon3.EnergySpentJumping[2] = 1f;
		inventoryWeapon3.EnergySpentJumping[3] = 0.8f;
		inventoryWeapon3.EnergySpentJumping[4] = 0.8f;
		inventoryWeapon3.RequiredFirepower = 0;
		inventoryWeapon3.RequiredSpeed = 1;
		inventoryWeapon3.RequiredStrength = 2;
		inventoryWeapon3.Name = WeaponName.Club;
		inventoryWeapon3.Owned = false;
		inventoryWeapon3.Price = new int[5];
		inventoryWeapon3.Price[0] = 150;
		inventoryWeapon3.Price[1] = 300;
		inventoryWeapon3.Price[2] = 450;
		inventoryWeapon3.Price[3] = 600;
		inventoryWeapon3.Price[4] = 750;
		inventoryWeapon3.RangeX = new float[5];
		inventoryWeapon3.RangeX[0] = 2f;
		inventoryWeapon3.RangeX[1] = 2f;
		inventoryWeapon3.RangeX[2] = 2f;
		inventoryWeapon3.RangeX[3] = 2f;
		inventoryWeapon3.RangeX[4] = 2f;
		inventoryWeapon3.RangeZ = new float[5];
		inventoryWeapon3.RangeZ[0] = 1f;
		inventoryWeapon3.RangeZ[1] = 1f;
		inventoryWeapon3.RangeZ[2] = 1f;
		inventoryWeapon3.RangeZ[3] = 1f;
		inventoryWeapon3.RangeZ[4] = 1f;
		inventoryWeapon3.CriticalHitChance = new float[5];
		inventoryWeapon3.CriticalHitChance[0] = 0.15f;
		inventoryWeapon3.CriticalHitChance[1] = 0.15f;
		inventoryWeapon3.CriticalHitChance[2] = 0.3f;
		inventoryWeapon3.CriticalHitChance[3] = 0.3f;
		inventoryWeapon3.CriticalHitChance[4] = 0.3f;
		inventoryWeapon3.WType = WeaponType.Melee;
		mWeaponInventory.Add(WeaponName.Club, inventoryWeapon3);
		InventoryWeapon inventoryWeapon4 = new InventoryWeapon();
		inventoryWeapon4.NameTextual = "SWORD";
		inventoryWeapon4.Description = new string[5];
		inventoryWeapon4.Description[0] = "Straight from grandma's attic. Albeit a bit slow, this sword always lands devastating blows.";
		inventoryWeapon4.Description[1] = "Sharpened blade, polished gems and... 20% more damage done to all vamps.";
		inventoryWeapon4.Description[2] = "Serrated tip blades allow for that extra 20% ripping action as you remove it from the vamp's wriggling bodies. Might be harder to clean though.";
		inventoryWeapon4.Description[3] = "Better balance between grip and blade allow for accurate carotid artery aiming and an extra 50% critical hits and heads flying off.";
		inventoryWeapon4.Description[4] = "Adding some dwarvish runes to the hilt of the blade magically lightens the burden allow 30% extra energy for jumping and striking.";
		inventoryWeapon4.CurrentLevel = 1;
		inventoryWeapon4.DamagePerRound = new int[5];
		inventoryWeapon4.DamagePerRound[0] = 70;
		inventoryWeapon4.DamagePerRound[1] = 80;
		inventoryWeapon4.DamagePerRound[2] = 90;
		inventoryWeapon4.DamagePerRound[3] = 100;
		inventoryWeapon4.DamagePerRound[4] = 100;
		inventoryWeapon4.EnergySpentJumping = new float[5];
		inventoryWeapon4.EnergySpentJumping[0] = 1f;
		inventoryWeapon4.EnergySpentJumping[1] = 1f;
		inventoryWeapon4.EnergySpentJumping[2] = 1f;
		inventoryWeapon4.EnergySpentJumping[3] = 1f;
		inventoryWeapon4.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon4.RequiredFirepower = 0;
		inventoryWeapon4.RequiredSpeed = 1;
		inventoryWeapon4.RequiredStrength = 6;
		inventoryWeapon4.Name = WeaponName.Sword;
		inventoryWeapon4.Owned = false;
		inventoryWeapon4.Price = new int[5];
		inventoryWeapon4.Price[0] = 400;
		inventoryWeapon4.Price[1] = 800;
		inventoryWeapon4.Price[2] = 1200;
		inventoryWeapon4.Price[3] = 1600;
		inventoryWeapon4.Price[4] = 2000;
		inventoryWeapon4.RangeX = new float[5];
		inventoryWeapon4.RangeX[0] = 2f;
		inventoryWeapon4.RangeX[1] = 2f;
		inventoryWeapon4.RangeX[2] = 2f;
		inventoryWeapon4.RangeX[3] = 2f;
		inventoryWeapon4.RangeX[4] = 2f;
		inventoryWeapon4.RangeZ = new float[5];
		inventoryWeapon4.RangeZ[0] = 1f;
		inventoryWeapon4.RangeZ[1] = 1f;
		inventoryWeapon4.RangeZ[2] = 1f;
		inventoryWeapon4.RangeZ[3] = 1f;
		inventoryWeapon4.RangeZ[4] = 1f;
		inventoryWeapon4.CriticalHitChance = new float[5];
		inventoryWeapon4.CriticalHitChance[0] = 0.1f;
		inventoryWeapon4.CriticalHitChance[1] = 0.1f;
		inventoryWeapon4.CriticalHitChance[2] = 0.1f;
		inventoryWeapon4.CriticalHitChance[3] = 0.2f;
		inventoryWeapon4.CriticalHitChance[4] = 0.2f;
		inventoryWeapon4.WType = WeaponType.Melee;
		mWeaponInventory.Add(WeaponName.Sword, inventoryWeapon4);
		InventoryWeapon inventoryWeapon5 = new InventoryWeapon();
		inventoryWeapon5.NameTextual = "KATANA";
		inventoryWeapon5.Description = new string[5];
		inventoryWeapon5.Description[0] = "Forged in an ancient ninja furnace, the katana is a fast and light weapon that can cause major devastation.";
		inventoryWeapon5.Description[1] = "Blade re-tempered and mixed with silver. 50% of additional damage against all types of vamps.";
		inventoryWeapon5.Description[2] = "\"Ninjutsu in 24h\". Buy the book and spend less energy when jumping around and air striking.";
		inventoryWeapon5.Description[3] = "Know some dwarfs who had some elven steel lying around and forged this in a deep mountain somewhere. 50% deadlier to Vamps.";
		inventoryWeapon5.Description[4] = "Even weight distribution to counter Frank's \"extra\" weight doubles the chance of landing a critical hit.";
		inventoryWeapon5.CurrentLevel = 1;
		inventoryWeapon5.DamagePerRound = new int[5];
		inventoryWeapon5.DamagePerRound[0] = 30;
		inventoryWeapon5.DamagePerRound[1] = 45;
		inventoryWeapon5.DamagePerRound[2] = 45;
		inventoryWeapon5.DamagePerRound[3] = 70;
		inventoryWeapon5.DamagePerRound[4] = 70;
		inventoryWeapon5.EnergySpentJumping = new float[5];
		inventoryWeapon5.EnergySpentJumping[0] = 1f;
		inventoryWeapon5.EnergySpentJumping[1] = 1f;
		inventoryWeapon5.EnergySpentJumping[2] = 0.8f;
		inventoryWeapon5.EnergySpentJumping[3] = 0.8f;
		inventoryWeapon5.EnergySpentJumping[4] = 0.8f;
		inventoryWeapon5.RequiredFirepower = 0;
		inventoryWeapon5.RequiredSpeed = 5;
		inventoryWeapon5.RequiredStrength = 3;
		inventoryWeapon5.Name = WeaponName.Katana;
		inventoryWeapon5.Owned = false;
		inventoryWeapon5.Price = new int[5];
		inventoryWeapon5.Price[0] = 500;
		inventoryWeapon5.Price[1] = 1000;
		inventoryWeapon5.Price[2] = 1500;
		inventoryWeapon5.Price[3] = 2000;
		inventoryWeapon5.Price[4] = 2500;
		inventoryWeapon5.RangeX = new float[5];
		inventoryWeapon5.RangeX[0] = 2f;
		inventoryWeapon5.RangeX[1] = 2f;
		inventoryWeapon5.RangeX[2] = 2f;
		inventoryWeapon5.RangeX[3] = 2f;
		inventoryWeapon5.RangeX[4] = 2f;
		inventoryWeapon5.RangeZ = new float[5];
		inventoryWeapon5.RangeZ[0] = 1f;
		inventoryWeapon5.RangeZ[1] = 1f;
		inventoryWeapon5.RangeZ[2] = 1f;
		inventoryWeapon5.RangeZ[3] = 1f;
		inventoryWeapon5.RangeZ[4] = 1f;
		inventoryWeapon5.CriticalHitChance = new float[5];
		inventoryWeapon5.CriticalHitChance[0] = 0.1f;
		inventoryWeapon5.CriticalHitChance[1] = 0.1f;
		inventoryWeapon5.CriticalHitChance[2] = 0.1f;
		inventoryWeapon5.CriticalHitChance[3] = 0.1f;
		inventoryWeapon5.CriticalHitChance[4] = 0.2f;
		inventoryWeapon5.WType = WeaponType.Melee;
		mWeaponInventory.Add(WeaponName.Katana, inventoryWeapon5);
		InventoryWeapon inventoryWeapon6 = new InventoryWeapon();
		inventoryWeapon6.NameTextual = "LIGHTSABER";
		inventoryWeapon6.Description = new string[5];
		inventoryWeapon6.Description[0] = "The lightsaber is powerful and fast. Merely equipping it will allow Frank to evade ALL enemy attacks while jumping.";
		inventoryWeapon6.Description[1] = "Plasmatic induced quantum nano tech increases lightsaber damage by 20%.";
		inventoryWeapon6.Description[2] = "Advances in high frequency magnetic fields make your lightsaber yield an additional 25% damage.";
		inventoryWeapon6.Description[3] = "Lighter space age materials get into your lightsaber, making you spend 20% less energy jumping and air attacking.";
		inventoryWeapon6.Description[4] = "Lightsaber 2.0. The last firmware revision improves magnetic field generation by rerouting plasmatic subfields through the inner core. 20% more damage.";
		inventoryWeapon6.CurrentLevel = 1;
		inventoryWeapon6.DamagePerRound = new int[5];
		inventoryWeapon6.DamagePerRound[0] = 100;
		inventoryWeapon6.DamagePerRound[1] = 120;
		inventoryWeapon6.DamagePerRound[2] = 150;
		inventoryWeapon6.DamagePerRound[3] = 150;
		inventoryWeapon6.DamagePerRound[4] = 180;
		inventoryWeapon6.EnergySpentJumping = new float[5];
		inventoryWeapon6.EnergySpentJumping[0] = 1f;
		inventoryWeapon6.EnergySpentJumping[1] = 1f;
		inventoryWeapon6.EnergySpentJumping[2] = 1f;
		inventoryWeapon6.EnergySpentJumping[3] = 0.8f;
		inventoryWeapon6.EnergySpentJumping[4] = 0.8f;
		inventoryWeapon6.RequiredFirepower = 0;
		inventoryWeapon6.RequiredSpeed = 9;
		inventoryWeapon6.RequiredStrength = 9;
		inventoryWeapon6.Name = WeaponName.Lightsaber;
		inventoryWeapon6.Owned = false;
		inventoryWeapon6.Price = new int[5];
		inventoryWeapon6.Price[0] = 2000;
		inventoryWeapon6.Price[1] = 2500;
		inventoryWeapon6.Price[2] = 3000;
		inventoryWeapon6.Price[3] = 3500;
		inventoryWeapon6.Price[4] = 4000;
		inventoryWeapon6.RangeX = new float[5];
		inventoryWeapon6.RangeX[0] = 2f;
		inventoryWeapon6.RangeX[1] = 2f;
		inventoryWeapon6.RangeX[2] = 2f;
		inventoryWeapon6.RangeX[3] = 2f;
		inventoryWeapon6.RangeX[4] = 2f;
		inventoryWeapon6.RangeZ = new float[5];
		inventoryWeapon6.RangeZ[0] = 1f;
		inventoryWeapon6.RangeZ[1] = 1f;
		inventoryWeapon6.RangeZ[2] = 1f;
		inventoryWeapon6.RangeZ[3] = 1f;
		inventoryWeapon6.RangeZ[4] = 1f;
		inventoryWeapon6.CriticalHitChance = new float[5];
		inventoryWeapon6.CriticalHitChance[0] = 0.05f;
		inventoryWeapon6.CriticalHitChance[1] = 0.05f;
		inventoryWeapon6.CriticalHitChance[2] = 0.05f;
		inventoryWeapon6.CriticalHitChance[3] = 0.05f;
		inventoryWeapon6.CriticalHitChance[4] = 0.05f;
		inventoryWeapon6.WType = WeaponType.Melee;
		mWeaponInventory.Add(WeaponName.Lightsaber, inventoryWeapon6);
		InventoryWeapon inventoryWeapon7 = new InventoryWeapon();
		inventoryWeapon7.NameTextual = "PISTOL";
		inventoryWeapon7.Description = new string[5];
		inventoryWeapon7.Description[0] = "Are you talking to me? Of course you are ... because NOBODY ELSE IS ALIVE! Use the pistol to pick 'em off one by one, or piece by piece, you choose.";
		inventoryWeapon7.Description[1] = "Try out some hollow points for putting some more holes into your targets. Get 10% more damage per bullet.";
		inventoryWeapon7.Description[2] = "Steel grips? Replace them with zombie bone for better lightweight handling and balance. Allows you to spend 30% less energy while jumping.";
		inventoryWeapon7.Description[3] = "12 in the chamber, and 6 more standing by. This upgrade allows you to blow up those last 50% of zombie heads just before you rush to reload.";
		inventoryWeapon7.Description[4] = "Carving tiny crosses on the bullets go the extra mile (by 50%) by increasing your chance of critical hits. Bless you tiny steady hands.";
		inventoryWeapon7.AmmoPrice = 50;
		inventoryWeapon7.CurrentLevel = 1;
		inventoryWeapon7.DamagePerRound = new int[5];
		inventoryWeapon7.DamagePerRound[0] = 20;
		inventoryWeapon7.DamagePerRound[1] = 22;
		inventoryWeapon7.DamagePerRound[2] = 22;
		inventoryWeapon7.DamagePerRound[3] = 25;
		inventoryWeapon7.DamagePerRound[4] = 25;
		inventoryWeapon7.EnergySpentJumping = new float[5];
		inventoryWeapon7.EnergySpentJumping[0] = 1f;
		inventoryWeapon7.EnergySpentJumping[1] = 1f;
		inventoryWeapon7.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon7.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon7.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon7.SlidePerRound = new float[5];
		inventoryWeapon7.SlidePerRound[0] = 1f;
		inventoryWeapon7.SlidePerRound[1] = 1f;
		inventoryWeapon7.SlidePerRound[2] = 1f;
		inventoryWeapon7.SlidePerRound[3] = 1f;
		inventoryWeapon7.SlidePerRound[4] = 1f;
		inventoryWeapon7.MaxAmountOfAmmo = new int[5];
		inventoryWeapon7.MaxAmountOfAmmo[0] = 100;
		inventoryWeapon7.MaxAmountOfAmmo[1] = 100;
		inventoryWeapon7.MaxAmountOfAmmo[2] = 100;
		inventoryWeapon7.MaxAmountOfAmmo[3] = 150;
		inventoryWeapon7.MaxAmountOfAmmo[4] = 150;
		inventoryWeapon7.RequiredFirepower = 0;
		inventoryWeapon7.RequiredSpeed = 0;
		inventoryWeapon7.RequiredStrength = 0;
		inventoryWeapon7.Name = WeaponName.Pistol;
		inventoryWeapon7.Owned = false;
		inventoryWeapon7.Price = new int[5];
		inventoryWeapon7.Price[0] = 0;
		inventoryWeapon7.Price[1] = 500;
		inventoryWeapon7.Price[2] = 750;
		inventoryWeapon7.Price[3] = 1000;
		inventoryWeapon7.Price[4] = 1250;
		inventoryWeapon7.RangeX = new float[5];
		inventoryWeapon7.RangeX[0] = 5f;
		inventoryWeapon7.RangeX[1] = 5f;
		inventoryWeapon7.RangeX[2] = 5f;
		inventoryWeapon7.RangeX[3] = 5f;
		inventoryWeapon7.RangeX[4] = 5f;
		inventoryWeapon7.RangeZ = new float[5];
		inventoryWeapon7.RangeZ[0] = 1f;
		inventoryWeapon7.RangeZ[1] = 1f;
		inventoryWeapon7.RangeZ[2] = 1f;
		inventoryWeapon7.RangeZ[3] = 1f;
		inventoryWeapon7.RangeZ[4] = 1f;
		inventoryWeapon7.CriticalHitChance = new float[5];
		inventoryWeapon7.CriticalHitChance[0] = 0.05f;
		inventoryWeapon7.CriticalHitChance[1] = 0.05f;
		inventoryWeapon7.CriticalHitChance[2] = 0.05f;
		inventoryWeapon7.CriticalHitChance[3] = 0.05f;
		inventoryWeapon7.CriticalHitChance[4] = 0.075f;
		inventoryWeapon7.RoundsPerSecond = new int[5];
		inventoryWeapon7.RoundsPerSecond[0] = 1;
		inventoryWeapon7.RoundsPerSecond[1] = 1;
		inventoryWeapon7.RoundsPerSecond[2] = 1;
		inventoryWeapon7.RoundsPerSecond[3] = 1;
		inventoryWeapon7.RoundsPerSecond[4] = 1;
		inventoryWeapon7.WType = WeaponType.FirearmSingleShot;
		mWeaponInventory.Add(WeaponName.Pistol, inventoryWeapon7);
		InventoryWeapon inventoryWeapon8 = new InventoryWeapon();
		inventoryWeapon8.NameTextual = "REVOLVER";
		inventoryWeapon8.Description = new string[5];
		inventoryWeapon8.Description[0] = "Enjoy those old westerns where the hero always plays russian roulette, well, vamp roulette is more fun, with full load of course.";
		inventoryWeapon8.Description[1] = "Licking each bullet after grandma's Heavenly Garlic Pasta gives them 20% more damage power to vamps.";
		inventoryWeapon8.Description[2] = "All those extra moving parts for nothing. Removing them allows for 20% more ammo and a 50% higher chance of a critical hit.";
		inventoryWeapon8.Description[3] = "Double up on the amount of gunpowder in each of the bullets, to give them that extra piercing power, and do 20% more damage.";
		inventoryWeapon8.Description[4] = "Put those extra large jockey shorts to good use and add storage space, for carrying 65% more ammo.";
		inventoryWeapon8.AmmoPrice = 100;
		inventoryWeapon8.CurrentLevel = 1;
		inventoryWeapon8.DamagePerRound = new int[5];
		inventoryWeapon8.DamagePerRound[0] = 150;
		inventoryWeapon8.DamagePerRound[1] = 180;
		inventoryWeapon8.DamagePerRound[2] = 180;
		inventoryWeapon8.DamagePerRound[3] = 220;
		inventoryWeapon8.DamagePerRound[4] = 220;
		inventoryWeapon8.EnergySpentJumping = new float[5];
		inventoryWeapon8.EnergySpentJumping[0] = 1f;
		inventoryWeapon8.EnergySpentJumping[1] = 1f;
		inventoryWeapon8.EnergySpentJumping[2] = 1f;
		inventoryWeapon8.EnergySpentJumping[3] = 1f;
		inventoryWeapon8.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon8.SlidePerRound = new float[5];
		inventoryWeapon8.SlidePerRound[0] = 2f;
		inventoryWeapon8.SlidePerRound[1] = 2f;
		inventoryWeapon8.SlidePerRound[2] = 2f;
		inventoryWeapon8.SlidePerRound[3] = 2f;
		inventoryWeapon8.SlidePerRound[4] = 2f;
		inventoryWeapon8.MaxAmountOfAmmo = new int[5];
		inventoryWeapon8.MaxAmountOfAmmo[0] = 50;
		inventoryWeapon8.MaxAmountOfAmmo[1] = 50;
		inventoryWeapon8.MaxAmountOfAmmo[2] = 60;
		inventoryWeapon8.MaxAmountOfAmmo[3] = 60;
		inventoryWeapon8.MaxAmountOfAmmo[4] = 100;
		inventoryWeapon8.RequiredFirepower = 3;
		inventoryWeapon8.RequiredSpeed = 1;
		inventoryWeapon8.RequiredStrength = 2;
		inventoryWeapon8.Name = WeaponName.Revolver;
		inventoryWeapon8.Owned = false;
		inventoryWeapon8.Price = new int[5];
		inventoryWeapon8.Price[0] = 750;
		inventoryWeapon8.Price[1] = 1250;
		inventoryWeapon8.Price[2] = 2000;
		inventoryWeapon8.Price[3] = 2750;
		inventoryWeapon8.Price[4] = 3500;
		inventoryWeapon8.RangeX = new float[5];
		inventoryWeapon8.RangeX[0] = 5f;
		inventoryWeapon8.RangeX[1] = 5f;
		inventoryWeapon8.RangeX[2] = 5f;
		inventoryWeapon8.RangeX[3] = 5f;
		inventoryWeapon8.RangeX[4] = 5f;
		inventoryWeapon8.RangeZ = new float[5];
		inventoryWeapon8.RangeZ[0] = 1f;
		inventoryWeapon8.RangeZ[1] = 1f;
		inventoryWeapon8.RangeZ[2] = 1f;
		inventoryWeapon8.RangeZ[3] = 1f;
		inventoryWeapon8.RangeZ[4] = 1f;
		inventoryWeapon8.CriticalHitChance = new float[5];
		inventoryWeapon8.CriticalHitChance[0] = 0.2f;
		inventoryWeapon8.CriticalHitChance[1] = 0.2f;
		inventoryWeapon8.CriticalHitChance[2] = 0.3f;
		inventoryWeapon8.CriticalHitChance[3] = 0.3f;
		inventoryWeapon8.CriticalHitChance[4] = 0.3f;
		inventoryWeapon8.RoundsPerSecond = new int[5];
		inventoryWeapon8.RoundsPerSecond[0] = 1;
		inventoryWeapon8.RoundsPerSecond[1] = 1;
		inventoryWeapon8.RoundsPerSecond[2] = 1;
		inventoryWeapon8.RoundsPerSecond[3] = 1;
		inventoryWeapon8.RoundsPerSecond[4] = 1;
		inventoryWeapon8.WType = WeaponType.FirearmSingleShot;
		mWeaponInventory.Add(WeaponName.Revolver, inventoryWeapon8);
		InventoryWeapon inventoryWeapon9 = new InventoryWeapon();
		inventoryWeapon9.NameTextual = "SHOTGUN";
		inventoryWeapon9.Description = new string[5];
		inventoryWeapon9.Description[0] = "Fill em up with rock salt and sprinkle some icing sugar on top for taste. That'll leave a BOOMING taste in your mouth.";
		inventoryWeapon9.Description[1] = "Add some ball bearings to the mix for an extra 20% damage. Enough to get to those hard to reach places in a Vampire's head.";
		inventoryWeapon9.Description[2] = "Rambo had TWO straps of bullets across his chest so why can't Frank? An extra belt with 20% more ammo for more POW-WOW and two consecutive shots before reloading.";
		inventoryWeapon9.Description[3] = "Have you ever seen potassium react to water? You should see what it does with blood. Get an extra 15% damage with potassium pellets.";
		inventoryWeapon9.Description[4] = "Don't let the 60'' waist go to waste. Wrap another ammo belt around it, for an extra 30% increase in ammo.";
		inventoryWeapon9.AmmoPrice = 100;
		inventoryWeapon9.CurrentLevel = 1;
		inventoryWeapon9.DamagePerRound = new int[5];
		inventoryWeapon9.DamagePerRound[0] = 25;
		inventoryWeapon9.DamagePerRound[1] = 30;
		inventoryWeapon9.DamagePerRound[2] = 35;
		inventoryWeapon9.DamagePerRound[3] = 40;
		inventoryWeapon9.DamagePerRound[4] = 45;
		inventoryWeapon9.EnergySpentJumping = new float[5];
		inventoryWeapon9.EnergySpentJumping[0] = 1f;
		inventoryWeapon9.EnergySpentJumping[1] = 1f;
		inventoryWeapon9.EnergySpentJumping[2] = 1f;
		inventoryWeapon9.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon9.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon9.NumShotsBeforeReload = new int[5];
		inventoryWeapon9.NumShotsBeforeReload[0] = 1;
		inventoryWeapon9.NumShotsBeforeReload[1] = 1;
		inventoryWeapon9.NumShotsBeforeReload[2] = 2;
		inventoryWeapon9.NumShotsBeforeReload[3] = 2;
		inventoryWeapon9.NumShotsBeforeReload[4] = 2;
		inventoryWeapon9.SlidePerRound = new float[5];
		inventoryWeapon9.SlidePerRound[0] = 3f;
		inventoryWeapon9.SlidePerRound[1] = 3f;
		inventoryWeapon9.SlidePerRound[2] = 3f;
		inventoryWeapon9.SlidePerRound[3] = 3f;
		inventoryWeapon9.SlidePerRound[4] = 3f;
		inventoryWeapon9.MaxAmountOfAmmo = new int[5];
		inventoryWeapon9.MaxAmountOfAmmo[0] = 50;
		inventoryWeapon9.MaxAmountOfAmmo[1] = 50;
		inventoryWeapon9.MaxAmountOfAmmo[2] = 60;
		inventoryWeapon9.MaxAmountOfAmmo[3] = 60;
		inventoryWeapon9.MaxAmountOfAmmo[4] = 80;
		inventoryWeapon9.RequiredFirepower = 0;
		inventoryWeapon9.RequiredSpeed = 0;
		inventoryWeapon9.RequiredStrength = 0;
		inventoryWeapon9.Name = WeaponName.Shotgun;
		inventoryWeapon9.Owned = false;
		inventoryWeapon9.Price = new int[5];
		inventoryWeapon9.Price[0] = 250;
		inventoryWeapon9.Price[1] = 750;
		inventoryWeapon9.Price[2] = 1000;
		inventoryWeapon9.Price[3] = 2000;
		inventoryWeapon9.Price[4] = 3000;
		inventoryWeapon9.RangeX = new float[5];
		inventoryWeapon9.RangeX[0] = 5f;
		inventoryWeapon9.RangeX[1] = 5f;
		inventoryWeapon9.RangeX[2] = 5f;
		inventoryWeapon9.RangeX[3] = 5f;
		inventoryWeapon9.RangeX[4] = 5f;
		inventoryWeapon9.RangeZ = new float[5];
		inventoryWeapon9.RangeZ[0] = 1f;
		inventoryWeapon9.RangeZ[1] = 1f;
		inventoryWeapon9.RangeZ[2] = 1f;
		inventoryWeapon9.RangeZ[3] = 1f;
		inventoryWeapon9.RangeZ[4] = 1f;
		inventoryWeapon9.CriticalHitChance = new float[5];
		inventoryWeapon9.CriticalHitChance[0] = 0.1f;
		inventoryWeapon9.CriticalHitChance[1] = 0.15f;
		inventoryWeapon9.CriticalHitChance[2] = 0.15f;
		inventoryWeapon9.CriticalHitChance[3] = 0.15f;
		inventoryWeapon9.CriticalHitChance[4] = 0.15f;
		inventoryWeapon9.RoundsPerSecond = new int[5];
		inventoryWeapon9.RoundsPerSecond[0] = 1;
		inventoryWeapon9.RoundsPerSecond[1] = 1;
		inventoryWeapon9.RoundsPerSecond[2] = 1;
		inventoryWeapon9.RoundsPerSecond[3] = 1;
		inventoryWeapon9.RoundsPerSecond[4] = 1;
		inventoryWeapon9.WType = WeaponType.FirearmSingleShot;
		mWeaponInventory.Add(WeaponName.Shotgun, inventoryWeapon9);
		InventoryWeapon inventoryWeapon10 = new InventoryWeapon();
		inventoryWeapon10.NameTextual = "MACHINE GUN";
		inventoryWeapon10.Description = new string[5];
		inventoryWeapon10.Description[0] = "Non-stop vamp wasting fun. This cool weapon will keep on firing until Frank's dead finger stops itching.";
		inventoryWeapon10.Description[1] = "Explosive bullet heads are the next best thing since Mac and Cheese. 20% more damage and 33% more ammo capacity.";
		inventoryWeapon10.Description[2] = "A little bit of sticky tape, tin foil and some imagination can increase ammo capacity by 25%.";
		inventoryWeapon10.Description[3] = "Did you know Valf blood is corrosive to Vamps. Yessiree, adding just a drop of their blood to each bullet gives 25% extra damage.";
		inventoryWeapon10.Description[4] = "Found some magazines on eBay and they claim to be compatible. Let's give them a try for an extra 20% extra ammo capacity + 20% extra damage.";
		inventoryWeapon10.AmmoPrice = 75;
		inventoryWeapon10.CurrentLevel = 1;
		inventoryWeapon10.DamagePerRound = new int[5];
		inventoryWeapon10.DamagePerRound[0] = 25;
		inventoryWeapon10.DamagePerRound[1] = 30;
		inventoryWeapon10.DamagePerRound[2] = 30;
		inventoryWeapon10.DamagePerRound[3] = 40;
		inventoryWeapon10.DamagePerRound[4] = 50;
		inventoryWeapon10.EnergySpentJumping = new float[5];
		inventoryWeapon10.EnergySpentJumping[0] = 1f;
		inventoryWeapon10.EnergySpentJumping[1] = 1f;
		inventoryWeapon10.EnergySpentJumping[2] = 1f;
		inventoryWeapon10.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon10.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon10.SlidePerRound = new float[5];
		inventoryWeapon10.SlidePerRound[0] = 0.5f;
		inventoryWeapon10.SlidePerRound[1] = 0.5f;
		inventoryWeapon10.SlidePerRound[2] = 0.5f;
		inventoryWeapon10.SlidePerRound[3] = 0.5f;
		inventoryWeapon10.SlidePerRound[4] = 0.5f;
		inventoryWeapon10.RoundsPerSecond = new int[5];
		inventoryWeapon10.RoundsPerSecond[0] = 10;
		inventoryWeapon10.RoundsPerSecond[1] = 10;
		inventoryWeapon10.RoundsPerSecond[2] = 10;
		inventoryWeapon10.RoundsPerSecond[3] = 10;
		inventoryWeapon10.RoundsPerSecond[4] = 10;
		inventoryWeapon10.MaxAmountOfAmmo = new int[5];
		inventoryWeapon10.MaxAmountOfAmmo[0] = 300;
		inventoryWeapon10.MaxAmountOfAmmo[1] = 400;
		inventoryWeapon10.MaxAmountOfAmmo[2] = 500;
		inventoryWeapon10.MaxAmountOfAmmo[3] = 500;
		inventoryWeapon10.MaxAmountOfAmmo[4] = 600;
		inventoryWeapon10.RequiredFirepower = 5;
		inventoryWeapon10.RequiredSpeed = 2;
		inventoryWeapon10.RequiredStrength = 3;
		inventoryWeapon10.Name = WeaponName.Machinegun;
		inventoryWeapon10.Owned = false;
		inventoryWeapon10.Price = new int[5];
		inventoryWeapon10.Price[0] = 1500;
		inventoryWeapon10.Price[1] = 2500;
		inventoryWeapon10.Price[2] = 3500;
		inventoryWeapon10.Price[3] = 4500;
		inventoryWeapon10.Price[4] = 6000;
		inventoryWeapon10.RangeX = new float[5];
		inventoryWeapon10.RangeX[0] = 5f;
		inventoryWeapon10.RangeX[1] = 5f;
		inventoryWeapon10.RangeX[2] = 5f;
		inventoryWeapon10.RangeX[3] = 5f;
		inventoryWeapon10.RangeX[4] = 5f;
		inventoryWeapon10.RangeZ = new float[5];
		inventoryWeapon10.RangeZ[0] = 1f;
		inventoryWeapon10.RangeZ[1] = 1f;
		inventoryWeapon10.RangeZ[2] = 1f;
		inventoryWeapon10.RangeZ[3] = 1f;
		inventoryWeapon10.RangeZ[4] = 1f;
		inventoryWeapon10.CriticalHitChance = new float[5];
		inventoryWeapon10.CriticalHitChance[0] = 0.02f;
		inventoryWeapon10.CriticalHitChance[1] = 0.02f;
		inventoryWeapon10.CriticalHitChance[2] = 0.02f;
		inventoryWeapon10.CriticalHitChance[3] = 0.02f;
		inventoryWeapon10.CriticalHitChance[4] = 0.02f;
		inventoryWeapon10.WType = WeaponType.FirearmContinuousShot;
		mWeaponInventory.Add(WeaponName.Machinegun, inventoryWeapon10);
		InventoryWeapon inventoryWeapon11 = new InventoryWeapon();
		inventoryWeapon11.NameTextual = "FLAMETHROWER";
		inventoryWeapon11.Description = new string[5];
		inventoryWeapon11.Description[0] = "Smells like roast pork. This flamethrower is able to smoke the fiercest of all Vampire Pigs.";
		inventoryWeapon11.Description[1] = "Add some 20 year old scotch to this explosive mixture, giving you an extra 20% damage and 20% more ammo.";
		inventoryWeapon11.Description[2] = "The lightest aluminuim tanks allow for 30% less energy spent when air-striking or jumping around and 20% more ammo. Light as a feather, deadly as a Phoenix.";
		inventoryWeapon11.Description[3] = "Forget biofuel, this is jet fuel on Steroids for an extra 25% damage. ";
		inventoryWeapon11.Description[4] = "Can you spell N-A-P-A-L-M? Twin fuel tanks allow for 33% more ammo capacity.";
		inventoryWeapon11.AmmoPrice = 75;
		inventoryWeapon11.CurrentLevel = 1;
		inventoryWeapon11.DamagePerRound = new int[5];
		inventoryWeapon11.DamagePerRound[0] = 60;
		inventoryWeapon11.DamagePerRound[1] = 75;
		inventoryWeapon11.DamagePerRound[2] = 75;
		inventoryWeapon11.DamagePerRound[3] = 100;
		inventoryWeapon11.DamagePerRound[4] = 100;
		inventoryWeapon11.EnergySpentJumping = new float[5];
		inventoryWeapon11.EnergySpentJumping[0] = 1f;
		inventoryWeapon11.EnergySpentJumping[1] = 1f;
		inventoryWeapon11.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon11.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon11.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon11.SlidePerRound = new float[5];
		inventoryWeapon11.SlidePerRound[0] = 0f;
		inventoryWeapon11.SlidePerRound[1] = 0f;
		inventoryWeapon11.SlidePerRound[2] = 0f;
		inventoryWeapon11.SlidePerRound[3] = 0f;
		inventoryWeapon11.SlidePerRound[4] = 0f;
		inventoryWeapon11.RoundsPerSecond = new int[5];
		inventoryWeapon11.RoundsPerSecond[0] = 5;
		inventoryWeapon11.RoundsPerSecond[1] = 5;
		inventoryWeapon11.RoundsPerSecond[2] = 5;
		inventoryWeapon11.RoundsPerSecond[3] = 5;
		inventoryWeapon11.RoundsPerSecond[4] = 5;
		inventoryWeapon11.MaxAmountOfAmmo = new int[5];
		inventoryWeapon11.MaxAmountOfAmmo[0] = 100;
		inventoryWeapon11.MaxAmountOfAmmo[1] = 120;
		inventoryWeapon11.MaxAmountOfAmmo[2] = 150;
		inventoryWeapon11.MaxAmountOfAmmo[3] = 150;
		inventoryWeapon11.MaxAmountOfAmmo[4] = 200;
		inventoryWeapon11.RequiredFirepower = 6;
		inventoryWeapon11.RequiredSpeed = 3;
		inventoryWeapon11.RequiredStrength = 5;
		inventoryWeapon11.Name = WeaponName.Flamethrower;
		inventoryWeapon11.Owned = false;
		inventoryWeapon11.Price = new int[5];
		inventoryWeapon11.Price[0] = 2000;
		inventoryWeapon11.Price[1] = 3000;
		inventoryWeapon11.Price[2] = 4000;
		inventoryWeapon11.Price[3] = 5000;
		inventoryWeapon11.Price[4] = 6000;
		inventoryWeapon11.RangeX = new float[5];
		inventoryWeapon11.RangeX[0] = 2.4f;
		inventoryWeapon11.RangeX[1] = 2.4f;
		inventoryWeapon11.RangeX[2] = 2.4f;
		inventoryWeapon11.RangeX[3] = 2.4f;
		inventoryWeapon11.RangeX[4] = 2.4f;
		inventoryWeapon11.RangeZ = new float[5];
		inventoryWeapon11.RangeZ[0] = 1f;
		inventoryWeapon11.RangeZ[1] = 1f;
		inventoryWeapon11.RangeZ[2] = 1f;
		inventoryWeapon11.RangeZ[3] = 1f;
		inventoryWeapon11.RangeZ[4] = 1f;
		inventoryWeapon11.CriticalHitChance = new float[5];
		inventoryWeapon11.CriticalHitChance[0] = 0.02f;
		inventoryWeapon11.CriticalHitChance[1] = 0.02f;
		inventoryWeapon11.CriticalHitChance[2] = 0.02f;
		inventoryWeapon11.CriticalHitChance[3] = 0.02f;
		inventoryWeapon11.CriticalHitChance[4] = 0.02f;
		inventoryWeapon11.WType = WeaponType.FirearmContinuousShot;
		mWeaponInventory.Add(WeaponName.Flamethrower, inventoryWeapon11);
		InventoryWeapon inventoryWeapon12 = new InventoryWeapon();
		inventoryWeapon12.NameTextual = "MINIGUN";
		inventoryWeapon12.Description = new string[5];
		inventoryWeapon12.Description[0] = "Not a mini gun, but a minigun. May be awkward if you get those mixed up and try sticking it in your pants.";
		inventoryWeapon12.Description[1] = "You'd be surprised what mixing a little paprika with your gunpowder will do. Expect 20% more kick in your firepower and 20% more ammo capacity.";
		inventoryWeapon12.Description[2] = "Why a minigun needs 200 moving parts beats me, but removing 50 \"extra\" ones lightens the load and gives you 30% more energy to jump at your enemies and 15% more ammo.";
		inventoryWeapon12.Description[3] = "Replace lead bullets with silver and whadya know, 20% more splatter effect and blood and guts and just a whole lot more gorey.";
		inventoryWeapon12.Description[4] = "Nanotech puts a laser sight on each bullet for +50% chance of a critical blow, and being smaller allows 15% more ammo in your pocket.";
		inventoryWeapon12.AmmoPrice = 100;
		inventoryWeapon12.CurrentLevel = 1;
		inventoryWeapon12.DamagePerRound = new int[5];
		inventoryWeapon12.DamagePerRound[0] = 25;
		inventoryWeapon12.DamagePerRound[1] = 30;
		inventoryWeapon12.DamagePerRound[2] = 30;
		inventoryWeapon12.DamagePerRound[3] = 35;
		inventoryWeapon12.DamagePerRound[4] = 35;
		inventoryWeapon12.EnergySpentJumping = new float[5];
		inventoryWeapon12.EnergySpentJumping[0] = 1f;
		inventoryWeapon12.EnergySpentJumping[1] = 1f;
		inventoryWeapon12.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon12.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon12.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon12.SlidePerRound = new float[5];
		inventoryWeapon12.SlidePerRound[0] = 0.7f;
		inventoryWeapon12.SlidePerRound[1] = 0.7f;
		inventoryWeapon12.SlidePerRound[2] = 0.7f;
		inventoryWeapon12.SlidePerRound[3] = 0.7f;
		inventoryWeapon12.SlidePerRound[4] = 0.7f;
		inventoryWeapon12.RoundsPerSecond = new int[5];
		inventoryWeapon12.RoundsPerSecond[0] = 20;
		inventoryWeapon12.RoundsPerSecond[1] = 20;
		inventoryWeapon12.RoundsPerSecond[2] = 20;
		inventoryWeapon12.RoundsPerSecond[3] = 20;
		inventoryWeapon12.RoundsPerSecond[4] = 20;
		inventoryWeapon12.MaxAmountOfAmmo = new int[5];
		inventoryWeapon12.MaxAmountOfAmmo[0] = 500;
		inventoryWeapon12.MaxAmountOfAmmo[1] = 600;
		inventoryWeapon12.MaxAmountOfAmmo[2] = 700;
		inventoryWeapon12.MaxAmountOfAmmo[3] = 700;
		inventoryWeapon12.MaxAmountOfAmmo[4] = 800;
		inventoryWeapon12.RequiredFirepower = 7;
		inventoryWeapon12.RequiredSpeed = 3;
		inventoryWeapon12.RequiredStrength = 7;
		inventoryWeapon12.Name = WeaponName.Minigun;
		inventoryWeapon12.Owned = false;
		inventoryWeapon12.Price = new int[5];
		inventoryWeapon12.Price[0] = 2500;
		inventoryWeapon12.Price[1] = 4000;
		inventoryWeapon12.Price[2] = 6000;
		inventoryWeapon12.Price[3] = 8000;
		inventoryWeapon12.Price[4] = 10000;
		inventoryWeapon12.RangeX = new float[5];
		inventoryWeapon12.RangeX[0] = 5f;
		inventoryWeapon12.RangeX[1] = 5f;
		inventoryWeapon12.RangeX[2] = 5f;
		inventoryWeapon12.RangeX[3] = 5f;
		inventoryWeapon12.RangeX[4] = 5f;
		inventoryWeapon12.RangeZ = new float[5];
		inventoryWeapon12.RangeZ[0] = 1f;
		inventoryWeapon12.RangeZ[1] = 1f;
		inventoryWeapon12.RangeZ[2] = 1f;
		inventoryWeapon12.RangeZ[3] = 1f;
		inventoryWeapon12.RangeZ[4] = 1f;
		inventoryWeapon12.CriticalHitChance = new float[5];
		inventoryWeapon12.CriticalHitChance[0] = 0.01f;
		inventoryWeapon12.CriticalHitChance[1] = 0.01f;
		inventoryWeapon12.CriticalHitChance[2] = 0.01f;
		inventoryWeapon12.CriticalHitChance[3] = 0.01f;
		inventoryWeapon12.CriticalHitChance[4] = 0.015f;
		inventoryWeapon12.WType = WeaponType.FirearmContinuousShot;
		mWeaponInventory.Add(WeaponName.Minigun, inventoryWeapon12);
		InventoryWeapon inventoryWeapon13 = new InventoryWeapon();
		inventoryWeapon13.NameTextual = "BAZOOKA";
		inventoryWeapon13.Description = new string[5];
		inventoryWeapon13.Description[0] = "Fire and forget ...";
		inventoryWeapon13.Description[1] = "The cold war brought about some great things, like laser targeting for higher precision and targeting. Get an extra 15% damage by actually hitting the target.";
		inventoryWeapon13.Description[2] = "Heavy machinary doesn't have to be heavy. Replace all those EXTRA parts with lightweight counterparts to use 20% less energy jumping, and get one more round.";
		inventoryWeapon13.Description[3] = "The Wrapper(tm) allows the bazooka to actually wrap around the target before exploding, giving it an extra 15% more damage power.";
		inventoryWeapon13.Description[4] = "Found a shrink ray and used it on those extra large bazooka blasts. Now you can carry around an extra zooka and increase damage by 20%.";
		inventoryWeapon13.AmmoPrice = 150;
		inventoryWeapon13.CurrentLevel = 1;
		inventoryWeapon13.DamagePerRound = new int[5];
		inventoryWeapon13.DamagePerRound[0] = 1600;
		inventoryWeapon13.DamagePerRound[1] = 1800;
		inventoryWeapon13.DamagePerRound[2] = 1800;
		inventoryWeapon13.DamagePerRound[3] = 2000;
		inventoryWeapon13.DamagePerRound[4] = 2400;
		inventoryWeapon13.EnergySpentJumping = new float[5];
		inventoryWeapon13.EnergySpentJumping[0] = 1f;
		inventoryWeapon13.EnergySpentJumping[1] = 1f;
		inventoryWeapon13.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon13.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon13.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon13.SlidePerRound = new float[5];
		inventoryWeapon13.SlidePerRound[0] = 0f;
		inventoryWeapon13.SlidePerRound[1] = 0f;
		inventoryWeapon13.SlidePerRound[2] = 0f;
		inventoryWeapon13.SlidePerRound[3] = 0f;
		inventoryWeapon13.SlidePerRound[4] = 0f;
		inventoryWeapon13.MaxAmountOfAmmo = new int[5];
		inventoryWeapon13.MaxAmountOfAmmo[0] = 3;
		inventoryWeapon13.MaxAmountOfAmmo[1] = 3;
		inventoryWeapon13.MaxAmountOfAmmo[2] = 4;
		inventoryWeapon13.MaxAmountOfAmmo[3] = 5;
		inventoryWeapon13.MaxAmountOfAmmo[4] = 5;
		inventoryWeapon13.RequiredFirepower = 7;
		inventoryWeapon13.RequiredSpeed = 4;
		inventoryWeapon13.RequiredStrength = 7;
		inventoryWeapon13.Name = WeaponName.Bazooka;
		inventoryWeapon13.Owned = false;
		inventoryWeapon13.Price = new int[5];
		inventoryWeapon13.Price[0] = 2000;
		inventoryWeapon13.Price[1] = 3000;
		inventoryWeapon13.Price[2] = 4000;
		inventoryWeapon13.Price[3] = 5000;
		inventoryWeapon13.Price[4] = 6000;
		inventoryWeapon13.RangeX = new float[5];
		inventoryWeapon13.RangeX[0] = 2f;
		inventoryWeapon13.RangeX[1] = 2f;
		inventoryWeapon13.RangeX[2] = 2f;
		inventoryWeapon13.RangeX[3] = 2f;
		inventoryWeapon13.RangeX[4] = 2f;
		inventoryWeapon13.RangeZ = new float[5];
		inventoryWeapon13.RangeZ[0] = 1f;
		inventoryWeapon13.RangeZ[1] = 1f;
		inventoryWeapon13.RangeZ[2] = 1f;
		inventoryWeapon13.RangeZ[3] = 1f;
		inventoryWeapon13.RangeZ[4] = 1f;
		inventoryWeapon13.CriticalHitChance = new float[5];
		inventoryWeapon13.CriticalHitChance[0] = 0f;
		inventoryWeapon13.CriticalHitChance[1] = 0f;
		inventoryWeapon13.CriticalHitChance[2] = 0f;
		inventoryWeapon13.CriticalHitChance[3] = 0f;
		inventoryWeapon13.CriticalHitChance[4] = 0f;
		inventoryWeapon13.RoundsPerSecond = new int[5];
		inventoryWeapon13.RoundsPerSecond[0] = 1;
		inventoryWeapon13.RoundsPerSecond[1] = 1;
		inventoryWeapon13.RoundsPerSecond[2] = 1;
		inventoryWeapon13.RoundsPerSecond[3] = 1;
		inventoryWeapon13.RoundsPerSecond[4] = 1;
		inventoryWeapon13.WType = WeaponType.FirearmSingleShot;
		mWeaponInventory.Add(WeaponName.Bazooka, inventoryWeapon13);
		InventoryWeapon inventoryWeapon14 = new InventoryWeapon();
		inventoryWeapon14.NameTextual = "PLASMAGUN";
		inventoryWeapon14.Description = new string[5];
		inventoryWeapon14.Description[0] = "Brought this souvenir back from my visit to Area 51. They said not to use rechargable batteries, but nobody said it would melt Vamps.";
		inventoryWeapon14.Description[1] = "Love taking things apart and putting them back together. This time, I managed to fit in an extra 20% more ammo, instead of some extra parts.";
		inventoryWeapon14.Description[2] = "This anti-grav button on the side, allows for 25% more damage and an extra round. At least that's what the instruction manual says.";
		inventoryWeapon14.Description[3] = "Tuning the weapon frequency to harvest nearby cell tower signals give an extra 50% chance of a critical hit.";
		inventoryWeapon14.Description[4] = "Walking around with a Mini-UPS allows for a 20% more damage and 2 more rounds, while still keeping that geeky look about yourself.";
		inventoryWeapon14.AmmoPrice = 200;
		inventoryWeapon14.CurrentLevel = 1;
		inventoryWeapon14.DamagePerRound = new int[5];
		inventoryWeapon14.DamagePerRound[0] = 150;
		inventoryWeapon14.DamagePerRound[1] = 150;
		inventoryWeapon14.DamagePerRound[2] = 190;
		inventoryWeapon14.DamagePerRound[3] = 190;
		inventoryWeapon14.DamagePerRound[4] = 240;
		inventoryWeapon14.EnergySpentJumping = new float[5];
		inventoryWeapon14.EnergySpentJumping[0] = 1f;
		inventoryWeapon14.EnergySpentJumping[1] = 0.7f;
		inventoryWeapon14.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon14.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon14.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon14.SlidePerRound = new float[5];
		inventoryWeapon14.SlidePerRound[0] = 0f;
		inventoryWeapon14.SlidePerRound[1] = 0f;
		inventoryWeapon14.SlidePerRound[2] = 0f;
		inventoryWeapon14.SlidePerRound[3] = 0f;
		inventoryWeapon14.SlidePerRound[4] = 0f;
		inventoryWeapon14.RoundsPerSecond = new int[5];
		inventoryWeapon14.RoundsPerSecond[0] = 10;
		inventoryWeapon14.RoundsPerSecond[1] = 10;
		inventoryWeapon14.RoundsPerSecond[2] = 10;
		inventoryWeapon14.RoundsPerSecond[3] = 10;
		inventoryWeapon14.RoundsPerSecond[4] = 10;
		inventoryWeapon14.MaxAmountOfAmmo = new int[5];
		inventoryWeapon14.MaxAmountOfAmmo[0] = 10;
		inventoryWeapon14.MaxAmountOfAmmo[1] = 11;
		inventoryWeapon14.MaxAmountOfAmmo[2] = 12;
		inventoryWeapon14.MaxAmountOfAmmo[3] = 12;
		inventoryWeapon14.MaxAmountOfAmmo[4] = 14;
		inventoryWeapon14.RequiredFirepower = 9;
		inventoryWeapon14.RequiredSpeed = 4;
		inventoryWeapon14.RequiredStrength = 8;
		inventoryWeapon14.Name = WeaponName.Plasmagun;
		inventoryWeapon14.Owned = false;
		inventoryWeapon14.Price = new int[5];
		inventoryWeapon14.Price[0] = 5000;
		inventoryWeapon14.Price[1] = 7000;
		inventoryWeapon14.Price[2] = 10000;
		inventoryWeapon14.Price[3] = 12000;
		inventoryWeapon14.Price[4] = 15000;
		inventoryWeapon14.RangeX = new float[5];
		inventoryWeapon14.RangeX[0] = 2f;
		inventoryWeapon14.RangeX[1] = 2f;
		inventoryWeapon14.RangeX[2] = 2f;
		inventoryWeapon14.RangeX[3] = 2f;
		inventoryWeapon14.RangeX[4] = 2f;
		inventoryWeapon14.RangeZ = new float[5];
		inventoryWeapon14.RangeZ[0] = 1f;
		inventoryWeapon14.RangeZ[1] = 1f;
		inventoryWeapon14.RangeZ[2] = 1f;
		inventoryWeapon14.RangeZ[3] = 1f;
		inventoryWeapon14.RangeZ[4] = 1f;
		inventoryWeapon14.CriticalHitChance = new float[5];
		inventoryWeapon14.CriticalHitChance[0] = 0.01f;
		inventoryWeapon14.CriticalHitChance[1] = 0.01f;
		inventoryWeapon14.CriticalHitChance[2] = 0.01f;
		inventoryWeapon14.CriticalHitChance[3] = 0.015f;
		inventoryWeapon14.CriticalHitChance[4] = 0.015f;
		inventoryWeapon14.WType = WeaponType.FirearmPressAndRelease;
		mWeaponInventory.Add(WeaponName.Plasmagun, inventoryWeapon14);
		InventoryWeapon inventoryWeapon15 = new InventoryWeapon();
		inventoryWeapon15.NameTextual = "CHAINSAW";
		inventoryWeapon15.Description = new string[5];
		inventoryWeapon15.Description[0] = "The M2500 chainsaw will go through a Chestnut tree in under 8 seconds. Imagine what it'll do to soft cold Vampire flesh.";
		inventoryWeapon15.Description[1] = "98 octane goes the extra mile when you need more umf. 20% more damage.";
		inventoryWeapon15.Description[2] = "How the hell can you make a chainsaw lighter? I dunno, but those \"made in china\" dudes do. 20% less energy spent while jumping and 50% more ammo.";
		inventoryWeapon15.Description[3] = "Replaced the steel teeth with actual Vamp teeth. They're lighter, tougher and in a huge supply at the moment. 25% more damage.";
		inventoryWeapon15.Description[4] = "Twin gas tanks and streamlined design manage to squeeze in 33% more fuel and make the chainsaw 25% more deadly.";
		inventoryWeapon15.AmmoPrice = 75;
		inventoryWeapon15.CurrentLevel = 1;
		inventoryWeapon15.DamagePerRound = new int[5];
		inventoryWeapon15.DamagePerRound[0] = 50;
		inventoryWeapon15.DamagePerRound[1] = 60;
		inventoryWeapon15.DamagePerRound[2] = 60;
		inventoryWeapon15.DamagePerRound[3] = 75;
		inventoryWeapon15.DamagePerRound[4] = 100;
		inventoryWeapon15.EnergySpentJumping = new float[5];
		inventoryWeapon15.EnergySpentJumping[0] = 1f;
		inventoryWeapon15.EnergySpentJumping[1] = 1f;
		inventoryWeapon15.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon15.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon15.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon15.SlidePerRound = new float[5];
		inventoryWeapon15.SlidePerRound[0] = 0f;
		inventoryWeapon15.SlidePerRound[1] = 0f;
		inventoryWeapon15.SlidePerRound[2] = 0f;
		inventoryWeapon15.SlidePerRound[3] = 0f;
		inventoryWeapon15.SlidePerRound[4] = 0f;
		inventoryWeapon15.RoundsPerSecond = new int[5];
		inventoryWeapon15.RoundsPerSecond[0] = 10;
		inventoryWeapon15.RoundsPerSecond[1] = 10;
		inventoryWeapon15.RoundsPerSecond[2] = 10;
		inventoryWeapon15.RoundsPerSecond[3] = 10;
		inventoryWeapon15.RoundsPerSecond[4] = 10;
		inventoryWeapon15.MaxAmountOfAmmo = new int[5];
		inventoryWeapon15.MaxAmountOfAmmo[0] = 200;
		inventoryWeapon15.MaxAmountOfAmmo[1] = 200;
		inventoryWeapon15.MaxAmountOfAmmo[2] = 300;
		inventoryWeapon15.MaxAmountOfAmmo[3] = 300;
		inventoryWeapon15.MaxAmountOfAmmo[4] = 400;
		inventoryWeapon15.RequiredFirepower = 5;
		inventoryWeapon15.RequiredSpeed = 5;
		inventoryWeapon15.RequiredStrength = 5;
		inventoryWeapon15.Name = WeaponName.Chainsaw;
		inventoryWeapon15.Owned = false;
		inventoryWeapon15.Price = new int[5];
		inventoryWeapon15.Price[0] = 750;
		inventoryWeapon15.Price[1] = 1250;
		inventoryWeapon15.Price[2] = 2000;
		inventoryWeapon15.Price[3] = 2500;
		inventoryWeapon15.Price[4] = 3000;
		inventoryWeapon15.RangeX = new float[5];
		inventoryWeapon15.RangeX[0] = 1f;
		inventoryWeapon15.RangeX[1] = 1f;
		inventoryWeapon15.RangeX[2] = 1f;
		inventoryWeapon15.RangeX[3] = 1f;
		inventoryWeapon15.RangeX[4] = 1f;
		inventoryWeapon15.RangeZ = new float[5];
		inventoryWeapon15.RangeZ[0] = 1f;
		inventoryWeapon15.RangeZ[1] = 1f;
		inventoryWeapon15.RangeZ[2] = 1f;
		inventoryWeapon15.RangeZ[3] = 1f;
		inventoryWeapon15.RangeZ[4] = 1f;
		inventoryWeapon15.CriticalHitChance = new float[5];
		inventoryWeapon15.CriticalHitChance[0] = 0.02f;
		inventoryWeapon15.CriticalHitChance[1] = 0.02f;
		inventoryWeapon15.CriticalHitChance[2] = 0.02f;
		inventoryWeapon15.CriticalHitChance[3] = 0.02f;
		inventoryWeapon15.CriticalHitChance[4] = 0.03f;
		inventoryWeapon15.WType = WeaponType.FirearmContinuousShot;
		mWeaponInventory.Add(WeaponName.Chainsaw, inventoryWeapon15);
		InventoryWeapon inventoryWeapon16 = new InventoryWeapon();
		inventoryWeapon16.NameTextual = "TWEETS";
		inventoryWeapon16.Description = new string[5];
		inventoryWeapon16.Description[0] = "Take wringing a bird's neck to the next level, by actually ... wringing a bird's neck. Vampire's can't take that awful screeching as their heads explode.";
		inventoryWeapon16.Description[1] = "Add some metal studs to your shirt sleeves, for crushing the bird's wind pipe just that little bit harder whilst adding 50% more damage to its scream.";
		inventoryWeapon16.Description[2] = "Hormone treatment allows for lighter birds, and saves you 20% energy while jumping and air-striking. Also allows for that one extra scream.";
		inventoryWeapon16.Description[3] = "Don't just squeeze the bird, use these tiny tweezers to pull out some feathers while in mid-scream to add an extra 50% damage to sensitive vampire ears.";
		inventoryWeapon16.Description[4] = "Free range birds can take a lot more beating, so this breed of birds allows for double the scream for critical damage and one extra SQUEEEEM.";
		inventoryWeapon16.AmmoPrice = 75;
		inventoryWeapon16.CurrentLevel = 1;
		inventoryWeapon16.DamagePerRound = new int[5];
		inventoryWeapon16.DamagePerRound[0] = 30;
		inventoryWeapon16.DamagePerRound[1] = 45;
		inventoryWeapon16.DamagePerRound[2] = 45;
		inventoryWeapon16.DamagePerRound[3] = 70;
		inventoryWeapon16.DamagePerRound[4] = 70;
		inventoryWeapon16.EnergySpentJumping = new float[5];
		inventoryWeapon16.EnergySpentJumping[0] = 1f;
		inventoryWeapon16.EnergySpentJumping[1] = 1f;
		inventoryWeapon16.EnergySpentJumping[2] = 0.7f;
		inventoryWeapon16.EnergySpentJumping[3] = 0.7f;
		inventoryWeapon16.EnergySpentJumping[4] = 0.7f;
		inventoryWeapon16.SlidePerRound = new float[5];
		inventoryWeapon16.SlidePerRound[0] = 0f;
		inventoryWeapon16.SlidePerRound[1] = 0f;
		inventoryWeapon16.SlidePerRound[2] = 0f;
		inventoryWeapon16.SlidePerRound[3] = 0f;
		inventoryWeapon16.SlidePerRound[4] = 0f;
		inventoryWeapon16.MaxAmountOfAmmo = new int[5];
		inventoryWeapon16.MaxAmountOfAmmo[0] = 5;
		inventoryWeapon16.MaxAmountOfAmmo[1] = 5;
		inventoryWeapon16.MaxAmountOfAmmo[2] = 6;
		inventoryWeapon16.MaxAmountOfAmmo[3] = 6;
		inventoryWeapon16.MaxAmountOfAmmo[4] = 7;
		inventoryWeapon16.RequiredFirepower = 6;
		inventoryWeapon16.RequiredSpeed = 6;
		inventoryWeapon16.RequiredStrength = 6;
		inventoryWeapon16.Name = WeaponName.Bird;
		inventoryWeapon16.Owned = false;
		inventoryWeapon16.Price = new int[5];
		inventoryWeapon16.Price[0] = 2000;
		inventoryWeapon16.Price[1] = 4000;
		inventoryWeapon16.Price[2] = 6000;
		inventoryWeapon16.Price[3] = 8000;
		inventoryWeapon16.Price[4] = 10000;
		inventoryWeapon16.RangeX = new float[5];
		inventoryWeapon16.RangeX[0] = 2f;
		inventoryWeapon16.RangeX[1] = 2f;
		inventoryWeapon16.RangeX[2] = 2f;
		inventoryWeapon16.RangeX[3] = 2f;
		inventoryWeapon16.RangeX[4] = 2f;
		inventoryWeapon16.RangeZ = new float[5];
		inventoryWeapon16.RangeZ[0] = 1f;
		inventoryWeapon16.RangeZ[1] = 1f;
		inventoryWeapon16.RangeZ[2] = 1f;
		inventoryWeapon16.RangeZ[3] = 1f;
		inventoryWeapon16.RangeZ[4] = 1f;
		inventoryWeapon16.CriticalHitChance = new float[5];
		inventoryWeapon16.CriticalHitChance[0] = 0.02f;
		inventoryWeapon16.CriticalHitChance[1] = 0.02f;
		inventoryWeapon16.CriticalHitChance[2] = 0.02f;
		inventoryWeapon16.CriticalHitChance[3] = 0.02f;
		inventoryWeapon16.CriticalHitChance[4] = 0.04f;
		inventoryWeapon16.RoundsPerSecond = new int[5];
		inventoryWeapon16.RoundsPerSecond[0] = 1;
		inventoryWeapon16.RoundsPerSecond[1] = 1;
		inventoryWeapon16.RoundsPerSecond[2] = 1;
		inventoryWeapon16.RoundsPerSecond[3] = 1;
		inventoryWeapon16.RoundsPerSecond[4] = 1;
		inventoryWeapon16.WType = WeaponType.FirearmSingleShot;
		mWeaponInventory.Add(WeaponName.Bird, inventoryWeapon16);
		InventoryWeapon inventoryWeapon17 = new InventoryWeapon();
		inventoryWeapon17.NameTextual = "BOWL";
		inventoryWeapon17.Description = new string[5];
		inventoryWeapon17.Description[0] = "Snap, Crackle, BURRRRP. Beans for breakfast? Tasty, yummy, and a helluva lotta heart-burn.";
		inventoryWeapon17.Description[1] = "Ever squished 100 baked beans into a small bite-sized bundle of goodness? De-li-cious. Carry 30% more food with this upgrade.";
		inventoryWeapon17.Description[2] = "Leaving the beans basking in whiskey for a fort-night, really brings out that deep earthy flavor. 20% more energy to waste.";
		inventoryWeapon17.Description[3] = "Bake 'em, stomp 'em, run them over with a steamroller and scoop them up into a whammy packed bowl of delicious runny beans allowing 25% more food.";
		inventoryWeapon17.Description[4] = "Bean flavoured energy bars? Come-on, what'll they come up with next? Bacon flavoured gum balls? Still, they pack 20% more energy than regulars.";
		inventoryWeapon17.AmmoPrice = 75;
		inventoryWeapon17.CurrentLevel = 1;
		inventoryWeapon17.DamagePerRound = new int[5];
		inventoryWeapon17.DamagePerRound[0] = 40;
		inventoryWeapon17.DamagePerRound[1] = 40;
		inventoryWeapon17.DamagePerRound[2] = 50;
		inventoryWeapon17.DamagePerRound[3] = 50;
		inventoryWeapon17.DamagePerRound[4] = 60;
		inventoryWeapon17.EnergySpentJumping = new float[5];
		inventoryWeapon17.EnergySpentJumping[0] = 1f;
		inventoryWeapon17.EnergySpentJumping[1] = 1f;
		inventoryWeapon17.EnergySpentJumping[2] = 1f;
		inventoryWeapon17.EnergySpentJumping[3] = 1f;
		inventoryWeapon17.EnergySpentJumping[4] = 1f;
		inventoryWeapon17.SlidePerRound = new float[5];
		inventoryWeapon17.SlidePerRound[0] = 0f;
		inventoryWeapon17.SlidePerRound[1] = 0f;
		inventoryWeapon17.SlidePerRound[2] = 0f;
		inventoryWeapon17.SlidePerRound[3] = 0f;
		inventoryWeapon17.SlidePerRound[4] = 0f;
		inventoryWeapon17.MaxAmountOfAmmo = new int[5];
		inventoryWeapon17.MaxAmountOfAmmo[0] = 3;
		inventoryWeapon17.MaxAmountOfAmmo[1] = 4;
		inventoryWeapon17.MaxAmountOfAmmo[2] = 4;
		inventoryWeapon17.MaxAmountOfAmmo[3] = 5;
		inventoryWeapon17.MaxAmountOfAmmo[4] = 5;
		inventoryWeapon17.RequiredFirepower = 0;
		inventoryWeapon17.RequiredSpeed = 3;
		inventoryWeapon17.RequiredStrength = 3;
		inventoryWeapon17.Name = WeaponName.Bowl;
		inventoryWeapon17.Owned = false;
		inventoryWeapon17.Price = new int[5];
		inventoryWeapon17.Price[0] = 500;
		inventoryWeapon17.Price[1] = 1500;
		inventoryWeapon17.Price[2] = 2500;
		inventoryWeapon17.Price[3] = 3500;
		inventoryWeapon17.Price[4] = 5000;
		inventoryWeapon17.RangeX = new float[5];
		inventoryWeapon17.RangeX[0] = 2f;
		inventoryWeapon17.RangeX[1] = 2f;
		inventoryWeapon17.RangeX[2] = 2f;
		inventoryWeapon17.RangeX[3] = 2f;
		inventoryWeapon17.RangeX[4] = 2f;
		inventoryWeapon17.RangeZ = new float[5];
		inventoryWeapon17.RangeZ[0] = 1f;
		inventoryWeapon17.RangeZ[1] = 1f;
		inventoryWeapon17.RangeZ[2] = 1f;
		inventoryWeapon17.RangeZ[3] = 1f;
		inventoryWeapon17.RangeZ[4] = 1f;
		inventoryWeapon17.WType = WeaponType.FirearmSingleShot;
		mWeaponInventory.Add(WeaponName.Bowl, inventoryWeapon17);
		mLevelsNames = new string[10];
		mLevelsNames[0] = "SUBURBIA";
		mLevelsNames[1] = "DOWNTOWN";
		mLevelsNames[2] = "VAMPTASIA";
		mLevelsNames[3] = "SUBWAY";
		mLevelsNames[4] = "VAMP ST.";
		mLevelsNames[5] = "SUBWAY";
		mLevelsNames[6] = "JUNKYARD";
		mLevelsNames[7] = "SUBWAY";
		mLevelsNames[8] = "CEMITERY";
		mLevelsNames[9] = "CASTLE";
	}

	public bool IsWeaponOwned(WeaponName weaponName)
	{
		if (mWeaponInventory.ContainsKey(weaponName))
		{
			return mWeaponInventory[weaponName].Owned;
		}
		return false;
	}

	// Cheat: every weapon in the store becomes owned. Level and current ammo
	// are left alone so each one still has to be upgraded normally.
	public void UnlockAllWeapons()
	{
		foreach (InventoryWeapon value in mWeaponInventory.Values)
		{
			value.Owned = true;
		}
		if (WeaponInventoryChanged != null)
		{
			WeaponInventoryChanged();
		}
		SaveGame();
	}

	// Cheat: every owned weapon jumps to its final upgrade and gets a full
	// magazine. The level cap comes from the upgrade tables, so this follows
	// the data if a future weapon has fewer or more levels.
	public void MaxUpgradeOwnedWeapons()
	{
		foreach (InventoryWeapon value in mWeaponInventory.Values)
		{
			if (!value.Owned || value.Description == null || value.Description.Length == 0)
			{
				continue;
			}
			int maxLevel = value.Description.Length;
			if (value.DamagePerRound != null)
			{
				maxLevel = Math.Min(maxLevel, value.DamagePerRound.Length);
			}
			if (value.Price != null)
			{
				maxLevel = Math.Min(maxLevel, value.Price.Length);
			}
			if (value.MaxAmountOfAmmo != null && value.MaxAmountOfAmmo.Length > 0)
			{
				maxLevel = Math.Min(maxLevel, value.MaxAmountOfAmmo.Length);
			}
			if (maxLevel < 1)
			{
				continue;
			}
			value.CurrentLevel = maxLevel;
			if (value.MaxAmountOfAmmo != null && value.MaxAmountOfAmmo.Length >= maxLevel)
			{
				value.CurrentAmmo = value.MaxAmountOfAmmo[maxLevel - 1];
			}
		}
		if (WeaponInventoryChanged != null)
		{
			WeaponInventoryChanged();
		}
		SaveGame();
	}

	public bool IsWeaponEquipped(WeaponName weaponName)
	{
		return mEquippedWeapons.Contains(weaponName);
	}

	public bool IsStatsLocked(WeaponName weaponName)
	{
		if (mWeaponInventory[weaponName].RequiredFirepower <= mPlayerFirepowerLevel && mWeaponInventory[weaponName].RequiredSpeed <= mPlayerSpeedLevel && mWeaponInventory[weaponName].RequiredStrength <= mPlayerStrengthLevel)
		{
			return false;
		}
		return true;
	}

	public InventoryWeapon GetWeapon(WeaponName weaponName)
	{
		return mWeaponInventory[weaponName];
	}

	public float GetWeightFactor()
	{
		int num = mEquippedWeapons.Count - 3;
		if (num <= 0)
		{
			return 1f;
		}
		float num2 = 186f / 1023f;
		num -= (int)((float)(mPlayerStrengthLevel + mPlayerSpeedLevel) * num2);
		if (num <= 0)
		{
			return 1f;
		}
		return 0.7f - Mathf.Min(0.5f, (float)(num - 1) * 0.1f);
	}

	public void DeleteAll()
	{
		PlayerSave.DeleteAll();
		JCloudData.DeleteAll();
		Awake();
	}

	public void SaveGame()
	{
		SaveGameLocal();
		if (Instance.CloudSync)
		{
			SaveGameCloud();
		}
	}

	public void SaveGameLocal()
	{
		EncryptedPlayerPrefs.SetString("Version", "1.0");
		EncryptedPlayerPrefs.SetInt("PSL", mPlayerStrengthLevel);
		EncryptedPlayerPrefs.SetInt("PSTL", mPlayerStaminaLevel);
		EncryptedPlayerPrefs.SetInt("PFL", mPlayerFirepowerLevel);
		EncryptedPlayerPrefs.SetInt("PSPL", mPlayerSpeedLevel);
		EncryptedPlayerPrefs.SetInt("PXPPA", mXPPointsAvailable);
		EncryptedPlayerPrefs.SetFloat("PE", mPlayerEnergy);
		EncryptedPlayerPrefs.SetFloat("PVE", mPlayerVariableEnergy);
		EncryptedPlayerPrefs.SetFloat("PXP", mPlayerXP);
		EncryptedPlayerPrefs.SetInt("PC", mNumberOfCoins);
		EncryptedPlayerPrefs.SetInt("WBU", (int)mWeaponBeingUsed);
		EncryptedPlayerPrefs.SetInt("LLP", mLastLevelPlayed);
		EncryptedPlayerPrefs.SetInt("LSLP", mLastSubLevelPlayed);
		if (mStartMainMenuInMap)
		{
			EncryptedPlayerPrefs.SetInt("SMMM", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("SMMM", 0);
		}
		EncryptedPlayerPrefs.SetInt("LCHP", mLastCheckPoint);
		EncryptedPlayerPrefs.SetString("LTL", mLevelToLoad);
		EncryptedPlayerPrefs.SetInt("SCO", mScore);
		EncryptedPlayerPrefs.SetInt("NEW", mEquippedWeapons.Count);
		for (int i = 0; i < mEquippedWeapons.Count; i++)
		{
			EncryptedPlayerPrefs.SetInt("NEW" + i, (int)mEquippedWeapons[i]);
		}
		EncryptedPlayerPrefs.SetInt("TPOI", mTotalPoints);
		EncryptedPlayerPrefs.SetInt("TKIL", mTotalKills);
		for (int j = 0; j < 10; j++)
		{
			EncryptedPlayerPrefs.SetInt("CHS" + j, mCampaignHighscore[j]);
		}
		for (int k = 0; k < 10; k++)
		{
			EncryptedPlayerPrefs.SetInt("SHS" + k, mSurvivalHighscore[k]);
		}
		int num = 0;
		foreach (KeyValuePair<WeaponName, InventoryWeapon> item in mWeaponInventory)
		{
			if (item.Value.Owned)
			{
				EncryptedPlayerPrefs.SetInt("POW" + num, (int)item.Value.Name);
				EncryptedPlayerPrefs.SetInt("POWL" + num, item.Value.CurrentLevel);
				EncryptedPlayerPrefs.SetInt("POWCA" + num, item.Value.CurrentAmmo);
				num++;
			}
		}
		EncryptedPlayerPrefs.SetInt("POW", num);
		EncryptedPlayerPrefs.SetInt("MLU", mMaxLevelUnlocked);
		if (mSoundOn)
		{
			EncryptedPlayerPrefs.SetInt("SO", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("SO", 0);
		}
		if (mMusicOn)
		{
			EncryptedPlayerPrefs.SetInt("MO", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("MO", 0);
		}
		if (mPlayIntro)
		{
			EncryptedPlayerPrefs.SetInt("SETPI", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("SETPI", 0);
		}
		if (mAutoWeapon)
		{
			EncryptedPlayerPrefs.SetInt("SETAW", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("SETAW", 0);
		}
		if (mCloudSync)
		{
			EncryptedPlayerPrefs.SetInt("SETCS", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("SETCS", 0);
		}
		if (mPlayedTutorial)
		{
			EncryptedPlayerPrefs.SetInt("PT", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("PT", 0);
		}
		if (mShowedWarehouseDialogBox)
		{
			EncryptedPlayerPrefs.SetInt("SWDB", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("SWDB", 0);
		}
		if (mRegisteredAtGamewhizzes)
		{
			EncryptedPlayerPrefs.SetInt("RAGW", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("RAGW", 0);
		}
		if (FirstKill)
		{
			EncryptedPlayerPrefs.SetInt("ACHFK", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHFK", 0);
		}
		if (VampBeater)
		{
			EncryptedPlayerPrefs.SetInt("ACHVB", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHVB", 0);
		}
		if (VampSlayer)
		{
			EncryptedPlayerPrefs.SetInt("ACHVS", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHVS", 0);
		}
		if (NinjaStyle)
		{
			EncryptedPlayerPrefs.SetInt("ACHNS", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHNS", 0);
		}
		if (NinjaMaster)
		{
			EncryptedPlayerPrefs.SetInt("ACHNM", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHNM", 0);
		}
		if (BoneBasher)
		{
			EncryptedPlayerPrefs.SetInt("ACHBB", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHBB", 0);
		}
		if (RoastEm)
		{
			EncryptedPlayerPrefs.SetInt("ACHRE", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHRE", 0);
		}
		if (Zen)
		{
			EncryptedPlayerPrefs.SetInt("ACHZE", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHZE", 0);
		}
		if (Flow)
		{
			EncryptedPlayerPrefs.SetInt("ACHFL", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHFL", 0);
		}
		if (BigHeart)
		{
			EncryptedPlayerPrefs.SetInt("ACHBH", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHBH", 0);
		}
		if (ManOfSteel)
		{
			EncryptedPlayerPrefs.SetInt("ACHMOS", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHMOS", 0);
		}
		if (FiveMinuteStint)
		{
			EncryptedPlayerPrefs.SetInt("ACHFMS", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHFMS", 0);
		}
		if (MrsSullivan)
		{
			EncryptedPlayerPrefs.SetInt("ACHMRSS", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHMRSS", 0);
		}
		if (MVA)
		{
			EncryptedPlayerPrefs.SetInt("ACHMVA", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHMVA", 0);
		}
		if (PuttingTrashOut)
		{
			EncryptedPlayerPrefs.SetInt("ACHPTO", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHPTO", 0);
		}
		if (SavedTheWorld)
		{
			EncryptedPlayerPrefs.SetInt("ACHSTW", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHSTW", 0);
		}
		if (Overtime)
		{
			EncryptedPlayerPrefs.SetInt("ACHOT", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHOT", 0);
		}
		if (JustInTime)
		{
			EncryptedPlayerPrefs.SetInt("ACHJIT", 1);
		}
		else
		{
			EncryptedPlayerPrefs.SetInt("ACHJIT", 0);
		}
		EncryptedPlayerPrefs.SetInt("TKILKAT", mKatanaTotalKills);
		EncryptedPlayerPrefs.SetInt("TKILBAT", mBatTotalKills);
		EncryptedPlayerPrefs.SetInt("TKILFLA", mFlameTotalKills);
		EncryptedPlayerPrefs.SetInt("F11DL", (int)mDifficultyLevel);
		EncryptedPlayerPrefs.SetInt("F11FWL", mFatWingsLevel);
		EncryptedPlayerPrefs.SetInt("F11CML", mCoinMultiplierLevel);
		EncryptedPlayerPrefs.SetInt("F11BFL", mBunnyFeetLevel);
		PlayerSave.Save();
	}

	public void SaveGameCloud()
	{
		EncryptedPlayerPrefsCloud.SetString("Version", "1.0");
		EncryptedPlayerPrefsCloud.SetInt("PSL", mPlayerStrengthLevel);
		EncryptedPlayerPrefsCloud.SetInt("PSTL", mPlayerStaminaLevel);
		EncryptedPlayerPrefsCloud.SetInt("PFL", mPlayerFirepowerLevel);
		EncryptedPlayerPrefsCloud.SetInt("PSPL", mPlayerSpeedLevel);
		EncryptedPlayerPrefsCloud.SetInt("PXPPA", mXPPointsAvailable);
		EncryptedPlayerPrefsCloud.SetFloat("PE", mPlayerEnergy);
		EncryptedPlayerPrefsCloud.SetFloat("PVE", mPlayerVariableEnergy);
		EncryptedPlayerPrefsCloud.SetFloat("PXP", mPlayerXP);
		EncryptedPlayerPrefsCloud.SetInt("PC", mNumberOfCoins);
		EncryptedPlayerPrefsCloud.SetInt("WBU", (int)mWeaponBeingUsed);
		EncryptedPlayerPrefsCloud.SetInt("LLP", mLastLevelPlayed);
		EncryptedPlayerPrefsCloud.SetInt("LSLP", mLastSubLevelPlayed);
		if (mStartMainMenuInMap)
		{
			EncryptedPlayerPrefsCloud.SetInt("SMMM", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("SMMM", 0);
		}
		EncryptedPlayerPrefsCloud.SetInt("LCHP", mLastCheckPoint);
		EncryptedPlayerPrefsCloud.SetString("LTL", mLevelToLoad);
		EncryptedPlayerPrefsCloud.SetInt("SCO", mScore);
		EncryptedPlayerPrefsCloud.SetInt("NEW", mEquippedWeapons.Count);
		for (int i = 0; i < mEquippedWeapons.Count; i++)
		{
			EncryptedPlayerPrefsCloud.SetInt("NEW" + i, (int)mEquippedWeapons[i]);
		}
		EncryptedPlayerPrefsCloud.SetInt("TPOI", mTotalPoints);
		EncryptedPlayerPrefsCloud.SetInt("TKIL", mTotalKills);
		for (int j = 0; j < 10; j++)
		{
			EncryptedPlayerPrefsCloud.SetInt("CHS" + j, mCampaignHighscore[j]);
		}
		for (int k = 0; k < 10; k++)
		{
			EncryptedPlayerPrefsCloud.SetInt("SHS" + k, mSurvivalHighscore[k]);
		}
		int num = 0;
		foreach (KeyValuePair<WeaponName, InventoryWeapon> item in mWeaponInventory)
		{
			if (item.Value.Owned)
			{
				EncryptedPlayerPrefsCloud.SetInt("POW" + num, (int)item.Value.Name);
				EncryptedPlayerPrefsCloud.SetInt("POWL" + num, item.Value.CurrentLevel);
				EncryptedPlayerPrefsCloud.SetInt("POWCA" + num, item.Value.CurrentAmmo);
				num++;
			}
		}
		EncryptedPlayerPrefsCloud.SetInt("POW", num);
		EncryptedPlayerPrefsCloud.SetInt("MLU", mMaxLevelUnlocked);
		if (mSoundOn)
		{
			EncryptedPlayerPrefsCloud.SetInt("SO", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("SO", 0);
		}
		if (mMusicOn)
		{
			EncryptedPlayerPrefsCloud.SetInt("MO", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("MO", 0);
		}
		if (mPlayIntro)
		{
			EncryptedPlayerPrefsCloud.SetInt("SETPI", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("SETPI", 0);
		}
		if (mAutoWeapon)
		{
			EncryptedPlayerPrefsCloud.SetInt("SETAW", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("SETAW", 0);
		}
		if (mCloudSync)
		{
			EncryptedPlayerPrefsCloud.SetInt("SETCS", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("SETCS", 0);
		}
		if (mPlayedTutorial)
		{
			EncryptedPlayerPrefsCloud.SetInt("PT", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("PT", 0);
		}
		if (mShowedWarehouseDialogBox)
		{
			EncryptedPlayerPrefsCloud.SetInt("SWDB", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("SWDB", 0);
		}
		if (mRegisteredAtGamewhizzes)
		{
			EncryptedPlayerPrefsCloud.SetInt("RAGW", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("RAGW", 0);
		}
		if (FirstKill)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHFK", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHFK", 0);
		}
		if (VampBeater)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHVB", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHVB", 0);
		}
		if (VampSlayer)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHVS", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHVS", 0);
		}
		if (NinjaStyle)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHNS", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHNS", 0);
		}
		if (NinjaMaster)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHNM", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHNM", 0);
		}
		if (BoneBasher)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHBB", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHBB", 0);
		}
		if (RoastEm)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHRE", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHRE", 0);
		}
		if (Zen)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHZE", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHZE", 0);
		}
		if (Flow)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHFL", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHFL", 0);
		}
		if (BigHeart)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHBH", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHBH", 0);
		}
		if (ManOfSteel)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHMOS", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHMOS", 0);
		}
		if (FiveMinuteStint)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHFMS", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHFMS", 0);
		}
		if (MrsSullivan)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHMRSS", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHMRSS", 0);
		}
		if (MVA)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHMVA", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHMVA", 0);
		}
		if (PuttingTrashOut)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHPTO", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHPTO", 0);
		}
		if (SavedTheWorld)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHSTW", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHSTW", 0);
		}
		if (Overtime)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHOT", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHOT", 0);
		}
		if (JustInTime)
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHJIT", 1);
		}
		else
		{
			EncryptedPlayerPrefsCloud.SetInt("ACHJIT", 0);
		}
		EncryptedPlayerPrefsCloud.SetInt("TKILKAT", mKatanaTotalKills);
		EncryptedPlayerPrefsCloud.SetInt("TKILBAT", mBatTotalKills);
		EncryptedPlayerPrefsCloud.SetInt("TKILFLA", mFlameTotalKills);
		EncryptedPlayerPrefsCloud.SetInt("F11DL", (int)mDifficultyLevel);
		EncryptedPlayerPrefsCloud.SetInt("F11FWL", mFatWingsLevel);
		EncryptedPlayerPrefsCloud.SetInt("F11CML", mCoinMultiplierLevel);
		EncryptedPlayerPrefsCloud.SetInt("F11BFL", mBunnyFeetLevel);
		JCloudData.Save();
	}

	private bool HasSaveGame()
	{
		if (EncryptedPlayerPrefs.HasKey("Version") || EncryptedPlayerPrefsCloud.HasKey("Version"))
		{
			return true;
		}
		return false;
	}

	private void LoadGame()
	{
		if (!Instance.CloudSync)
		{
			LoadGameLocal();
		}
		else if (EncryptedPlayerPrefsCloud.HasKey("Version"))
		{
			int num = EncryptedPlayerPrefs.GetInt("PSL") + EncryptedPlayerPrefs.GetInt("PSTL") + EncryptedPlayerPrefs.GetInt("PFL") + EncryptedPlayerPrefs.GetInt("PSPL") + EncryptedPlayerPrefs.GetInt("PXPPA") + EncryptedPlayerPrefs.GetInt("F11FWL") + EncryptedPlayerPrefs.GetInt("F11CML") + EncryptedPlayerPrefs.GetInt("F11BFL");
			int num2 = EncryptedPlayerPrefsCloud.GetInt("PSL") + EncryptedPlayerPrefsCloud.GetInt("PSTL") + EncryptedPlayerPrefsCloud.GetInt("PFL") + EncryptedPlayerPrefsCloud.GetInt("PSPL") + EncryptedPlayerPrefsCloud.GetInt("PXPPA") + EncryptedPlayerPrefsCloud.GetInt("F11FWL") + EncryptedPlayerPrefsCloud.GetInt("F11CML") + EncryptedPlayerPrefsCloud.GetInt("F11BFL");
			if (num > num2)
			{
				LoadGameLocal();
				return;
			}
			if (num < num2)
			{
				LoadGameCloud();
				return;
			}
			int num3 = EncryptedPlayerPrefs.GetInt("MLU");
			int num4 = EncryptedPlayerPrefsCloud.GetInt("MLU");
			if (num3 > num4)
			{
				LoadGameLocal();
				return;
			}
			if (num3 < num4)
			{
				LoadGameCloud();
				return;
			}
			int num5 = EncryptedPlayerPrefs.GetInt("POW");
			int num6 = EncryptedPlayerPrefsCloud.GetInt("POW");
			if (num5 > num6)
			{
				LoadGameLocal();
				return;
			}
			if (num5 < num6)
			{
				LoadGameCloud();
				return;
			}
			int num7 = 0;
			int num8 = 0;
			int num9 = EncryptedPlayerPrefs.GetInt("POW");
			for (int i = 0; i < num9; i++)
			{
				int num10 = EncryptedPlayerPrefs.GetInt("POWL" + i);
				num7 += num10;
			}
			for (int j = 0; j < num9; j++)
			{
				int num11 = EncryptedPlayerPrefsCloud.GetInt("POWL" + j);
				num8 += num11;
			}
			if (num7 > num8)
			{
				LoadGameLocal();
				return;
			}
			if (num7 < num8)
			{
				LoadGameCloud();
				return;
			}
			int num12 = 0;
			int num13 = 0;
			for (int k = 0; k < num9; k++)
			{
				int num14 = EncryptedPlayerPrefs.GetInt("POWCA" + k);
				num12 += num14;
			}
			for (int l = 0; l < num9; l++)
			{
				int num15 = EncryptedPlayerPrefsCloud.GetInt("POWCA" + l);
				num13 += num15;
			}
			if (num12 > num13)
			{
				LoadGameLocal();
				return;
			}
			if (num12 < num13)
			{
				LoadGameCloud();
				return;
			}
			int num16 = EncryptedPlayerPrefs.GetInt("PC");
			int num17 = EncryptedPlayerPrefsCloud.GetInt("PC");
			if (num16 > num17)
			{
				LoadGameLocal();
			}
			else if (num16 < num17)
			{
				LoadGameCloud();
			}
			else
			{
				LoadGameLocal();
			}
		}
		else
		{
			LoadGameLocal();
		}
	}

	private void LoadGameLocal()
	{
		if (EncryptedPlayerPrefs.HasKey("PSL"))
		{
			mPlayerStrengthLevel = EncryptedPlayerPrefs.GetInt("PSL");
		}
		if (EncryptedPlayerPrefs.HasKey("PSTL"))
		{
			mPlayerStaminaLevel = EncryptedPlayerPrefs.GetInt("PSTL");
		}
		if (EncryptedPlayerPrefs.HasKey("PFL"))
		{
			mPlayerFirepowerLevel = EncryptedPlayerPrefs.GetInt("PFL");
		}
		if (EncryptedPlayerPrefs.HasKey("PSPL"))
		{
			mPlayerSpeedLevel = EncryptedPlayerPrefs.GetInt("PSPL");
		}
		if (EncryptedPlayerPrefs.HasKey("PXPPA"))
		{
			mXPPointsAvailable = EncryptedPlayerPrefs.GetInt("PXPPA");
		}
		if (EncryptedPlayerPrefs.HasKey("PE"))
		{
			mPlayerEnergy = EncryptedPlayerPrefs.GetFloat("PE");
		}
		if (EncryptedPlayerPrefs.HasKey("PVE"))
		{
			mPlayerVariableEnergy = EncryptedPlayerPrefs.GetFloat("PVE");
		}
		if (EncryptedPlayerPrefs.HasKey("PXP"))
		{
			mPlayerXP = EncryptedPlayerPrefs.GetFloat("PXP");
		}
		if (EncryptedPlayerPrefs.HasKey("PC"))
		{
			mNumberOfCoins = EncryptedPlayerPrefs.GetInt("PC");
		}
		if (EncryptedPlayerPrefs.HasKey("WBU"))
		{
			mWeaponBeingUsed = (WeaponName)EncryptedPlayerPrefs.GetInt("WBU");
		}
		if (EncryptedPlayerPrefs.HasKey("LLP"))
		{
			mLastLevelPlayed = EncryptedPlayerPrefs.GetInt("LLP");
		}
		if (EncryptedPlayerPrefs.HasKey("LSLP"))
		{
			mLastSubLevelPlayed = EncryptedPlayerPrefs.GetInt("LSLP");
		}
		if (EncryptedPlayerPrefs.HasKey("SMMM"))
		{
			if (EncryptedPlayerPrefs.GetInt("SMMM") == 1)
			{
				mStartMainMenuInMap = true;
			}
			else
			{
				mStartMainMenuInMap = false;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("LCHP"))
		{
			mLastCheckPoint = EncryptedPlayerPrefs.GetInt("LCHP");
		}
		if (EncryptedPlayerPrefs.HasKey("LTL"))
		{
			mLevelToLoad = EncryptedPlayerPrefs.GetString("LTL");
		}
		if (EncryptedPlayerPrefs.HasKey("SCO"))
		{
			mScore = EncryptedPlayerPrefs.GetInt("SCO");
		}
		if (EncryptedPlayerPrefs.HasKey("NEW"))
		{
			mEquippedWeapons.Clear();
			int num = EncryptedPlayerPrefs.GetInt("NEW");
			for (int i = 0; i < num; i++)
			{
				mEquippedWeapons.Add((WeaponName)EncryptedPlayerPrefs.GetInt("NEW" + i));
			}
		}
		if (EncryptedPlayerPrefs.HasKey("TPOI"))
		{
			mTotalPoints = EncryptedPlayerPrefs.GetInt("TPOI");
		}
		if (EncryptedPlayerPrefs.HasKey("TKIL"))
		{
			mTotalKills = EncryptedPlayerPrefs.GetInt("TKIL");
		}
		for (int j = 0; j < 10; j++)
		{
			mCampaignHighscore[j] = EncryptedPlayerPrefs.GetInt("CHS" + j);
		}
		for (int k = 0; k < 10; k++)
		{
			mSurvivalHighscore[k] = EncryptedPlayerPrefs.GetInt("SHS" + k);
		}
		foreach (KeyValuePair<WeaponName, InventoryWeapon> item in mWeaponInventory)
		{
			item.Value.Owned = false;
		}
		if (EncryptedPlayerPrefs.HasKey("POW"))
		{
			int num2 = EncryptedPlayerPrefs.GetInt("POW");
			for (int l = 0; l < num2; l++)
			{
				WeaponName key = (WeaponName)EncryptedPlayerPrefs.GetInt("POW" + l);
				int currentLevel = EncryptedPlayerPrefs.GetInt("POWL" + l);
				int currentAmmo = EncryptedPlayerPrefs.GetInt("POWCA" + l);
				mWeaponInventory[key].Owned = true;
				mWeaponInventory[key].CurrentLevel = currentLevel;
				mWeaponInventory[key].CurrentAmmo = currentAmmo;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("MLU"))
		{
			mMaxLevelUnlocked = EncryptedPlayerPrefs.GetInt("MLU");
		}
		int num3 = 0;
		if (EncryptedPlayerPrefs.HasKey("SO"))
		{
			if (EncryptedPlayerPrefs.GetInt("SO") == 0)
			{
				mSoundOn = false;
			}
			else
			{
				mSoundOn = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("MO"))
		{
			if (EncryptedPlayerPrefs.GetInt("MO") == 0)
			{
				mMusicOn = false;
			}
			else
			{
				mMusicOn = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("SETPI"))
		{
			if (EncryptedPlayerPrefs.GetInt("SETPI") == 0)
			{
				mPlayIntro = false;
			}
			else
			{
				mPlayIntro = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("SETAW"))
		{
			if (EncryptedPlayerPrefs.GetInt("SETAW") == 0)
			{
				mAutoWeapon = false;
			}
			else
			{
				mAutoWeapon = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("SETCS"))
		{
			if (EncryptedPlayerPrefs.GetInt("SETCS") == 0)
			{
				mCloudSync = false;
			}
			else
			{
				mCloudSync = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("PT"))
		{
			if (EncryptedPlayerPrefs.GetInt("PT") == 0)
			{
				mPlayedTutorial = false;
			}
			else
			{
				mPlayedTutorial = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("SWDB"))
		{
			if (EncryptedPlayerPrefs.GetInt("SWDB") == 0)
			{
				mShowedWarehouseDialogBox = false;
			}
			else
			{
				mShowedWarehouseDialogBox = true;
			}
		}
		if (EncryptedPlayerPrefs.HasKey("RAGW"))
		{
			if (EncryptedPlayerPrefs.GetInt("RAGW") == 0)
			{
				mRegisteredAtGamewhizzes = false;
			}
			else
			{
				mRegisteredAtGamewhizzes = true;
			}
		}
		if (EncryptedPlayerPrefs.GetInt("ACHFK") == 0)
		{
			FirstKill = false;
		}
		else
		{
			FirstKill = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHVB") == 0)
		{
			VampBeater = false;
		}
		else
		{
			VampBeater = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHVS") == 0)
		{
			VampSlayer = false;
		}
		else
		{
			VampSlayer = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHNS") == 0)
		{
			NinjaStyle = false;
		}
		else
		{
			NinjaStyle = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHNM") == 0)
		{
			NinjaMaster = false;
		}
		else
		{
			NinjaMaster = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHBB") == 0)
		{
			BoneBasher = false;
		}
		else
		{
			BoneBasher = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHRE") == 0)
		{
			RoastEm = false;
		}
		else
		{
			RoastEm = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHZE") == 0)
		{
			Zen = false;
		}
		else
		{
			Zen = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHFL") == 0)
		{
			Flow = false;
		}
		else
		{
			Flow = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHBH") == 0)
		{
			BigHeart = false;
		}
		else
		{
			BigHeart = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHMOS") == 0)
		{
			ManOfSteel = false;
		}
		else
		{
			ManOfSteel = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHFMS") == 0)
		{
			FiveMinuteStint = false;
		}
		else
		{
			FiveMinuteStint = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHMRSS") == 0)
		{
			MrsSullivan = false;
		}
		else
		{
			MrsSullivan = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHMVA") == 0)
		{
			MVA = false;
		}
		else
		{
			MVA = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHPTO") == 0)
		{
			PuttingTrashOut = false;
		}
		else
		{
			PuttingTrashOut = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHSTW") == 0)
		{
			SavedTheWorld = false;
		}
		else
		{
			SavedTheWorld = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHOT") == 0)
		{
			Overtime = false;
		}
		else
		{
			Overtime = true;
		}
		if (EncryptedPlayerPrefs.GetInt("ACHJIT") == 0)
		{
			JustInTime = false;
		}
		else
		{
			JustInTime = true;
		}
		mKatanaTotalKills = EncryptedPlayerPrefs.GetInt("TKILKAT");
		mBatTotalKills = EncryptedPlayerPrefs.GetInt("TKILBAT");
		mFlameTotalKills = EncryptedPlayerPrefs.GetInt("TKILFLA");
		if (EncryptedPlayerPrefs.HasKey("F11DL"))
		{
			mDifficultyLevel = (DifficultyLevel)EncryptedPlayerPrefs.GetInt("F11DL");
		}
		if (EncryptedPlayerPrefs.HasKey("F11FWL"))
		{
			mFatWingsLevel = EncryptedPlayerPrefs.GetInt("F11FWL");
		}
		if (EncryptedPlayerPrefs.HasKey("F11CML"))
		{
			mCoinMultiplierLevel = EncryptedPlayerPrefs.GetInt("F11CML");
		}
		if (EncryptedPlayerPrefs.HasKey("F11BFL"))
		{
			mBunnyFeetLevel = EncryptedPlayerPrefs.GetInt("F11BFL");
		}
	}

	private void LoadGameCloud()
	{
		if (EncryptedPlayerPrefsCloud.HasKey("PSL"))
		{
			mPlayerStrengthLevel = EncryptedPlayerPrefsCloud.GetInt("PSL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PSTL"))
		{
			mPlayerStaminaLevel = EncryptedPlayerPrefsCloud.GetInt("PSTL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PFL"))
		{
			mPlayerFirepowerLevel = EncryptedPlayerPrefsCloud.GetInt("PFL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PSPL"))
		{
			mPlayerSpeedLevel = EncryptedPlayerPrefsCloud.GetInt("PSPL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PXPPA"))
		{
			mXPPointsAvailable = EncryptedPlayerPrefsCloud.GetInt("PXPPA");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PE"))
		{
			mPlayerEnergy = EncryptedPlayerPrefsCloud.GetFloat("PE");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PVE"))
		{
			mPlayerVariableEnergy = EncryptedPlayerPrefsCloud.GetFloat("PVE");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PXP"))
		{
			mPlayerXP = EncryptedPlayerPrefsCloud.GetFloat("PXP");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PC"))
		{
			mNumberOfCoins = EncryptedPlayerPrefsCloud.GetInt("PC");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("WBU"))
		{
			mWeaponBeingUsed = (WeaponName)EncryptedPlayerPrefsCloud.GetInt("WBU");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("LLP"))
		{
			mLastLevelPlayed = EncryptedPlayerPrefsCloud.GetInt("LLP");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("LSLP"))
		{
			mLastSubLevelPlayed = EncryptedPlayerPrefsCloud.GetInt("LSLP");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("SMMM"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("SMMM") == 1)
			{
				mStartMainMenuInMap = true;
			}
			else
			{
				mStartMainMenuInMap = false;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("LCHP"))
		{
			mLastCheckPoint = EncryptedPlayerPrefsCloud.GetInt("LCHP");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("LTL"))
		{
			mLevelToLoad = EncryptedPlayerPrefsCloud.GetString("LTL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("SCO"))
		{
			mScore = EncryptedPlayerPrefsCloud.GetInt("SCO");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("NEW"))
		{
			mEquippedWeapons.Clear();
			int num = EncryptedPlayerPrefsCloud.GetInt("NEW");
			for (int i = 0; i < num; i++)
			{
				mEquippedWeapons.Add((WeaponName)EncryptedPlayerPrefsCloud.GetInt("NEW" + i));
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("TPOI"))
		{
			mTotalPoints = EncryptedPlayerPrefsCloud.GetInt("TPOI");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("TKIL"))
		{
			mTotalKills = EncryptedPlayerPrefsCloud.GetInt("TKIL");
		}
		for (int j = 0; j < 10; j++)
		{
			mCampaignHighscore[j] = EncryptedPlayerPrefsCloud.GetInt("CHS" + j);
		}
		for (int k = 0; k < 10; k++)
		{
			mSurvivalHighscore[k] = EncryptedPlayerPrefsCloud.GetInt("SHS" + k);
		}
		foreach (KeyValuePair<WeaponName, InventoryWeapon> item in mWeaponInventory)
		{
			item.Value.Owned = false;
		}
		if (EncryptedPlayerPrefsCloud.HasKey("POW"))
		{
			int num2 = EncryptedPlayerPrefsCloud.GetInt("POW");
			for (int l = 0; l < num2; l++)
			{
				WeaponName key = (WeaponName)EncryptedPlayerPrefsCloud.GetInt("POW" + l);
				int currentLevel = EncryptedPlayerPrefsCloud.GetInt("POWL" + l);
				int currentAmmo = EncryptedPlayerPrefsCloud.GetInt("POWCA" + l);
				mWeaponInventory[key].Owned = true;
				mWeaponInventory[key].CurrentLevel = currentLevel;
				mWeaponInventory[key].CurrentAmmo = currentAmmo;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("MLU"))
		{
			mMaxLevelUnlocked = EncryptedPlayerPrefsCloud.GetInt("MLU");
		}
		int num3 = 0;
		if (EncryptedPlayerPrefsCloud.HasKey("SO"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("SO") == 0)
			{
				mSoundOn = false;
			}
			else
			{
				mSoundOn = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("MO"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("MO") == 0)
			{
				mMusicOn = false;
			}
			else
			{
				mMusicOn = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("SETPI"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("SETPI") == 0)
			{
				mPlayIntro = false;
			}
			else
			{
				mPlayIntro = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("SETAW"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("SETAW") == 0)
			{
				mAutoWeapon = false;
			}
			else
			{
				mAutoWeapon = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("SETCS"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("SETCS") == 0)
			{
				mCloudSync = false;
			}
			else
			{
				mCloudSync = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("PT"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("PT") == 0)
			{
				mPlayedTutorial = false;
			}
			else
			{
				mPlayedTutorial = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("SWDB"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("SWDB") == 0)
			{
				mShowedWarehouseDialogBox = false;
			}
			else
			{
				mShowedWarehouseDialogBox = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.HasKey("RAGW"))
		{
			if (EncryptedPlayerPrefsCloud.GetInt("RAGW") == 0)
			{
				mRegisteredAtGamewhizzes = false;
			}
			else
			{
				mRegisteredAtGamewhizzes = true;
			}
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHFK") == 0)
		{
			FirstKill = false;
		}
		else
		{
			FirstKill = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHVB") == 0)
		{
			VampBeater = false;
		}
		else
		{
			VampBeater = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHVS") == 0)
		{
			VampSlayer = false;
		}
		else
		{
			VampSlayer = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHNS") == 0)
		{
			NinjaStyle = false;
		}
		else
		{
			NinjaStyle = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHNM") == 0)
		{
			NinjaMaster = false;
		}
		else
		{
			NinjaMaster = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHBB") == 0)
		{
			BoneBasher = false;
		}
		else
		{
			BoneBasher = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHRE") == 0)
		{
			RoastEm = false;
		}
		else
		{
			RoastEm = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHZE") == 0)
		{
			Zen = false;
		}
		else
		{
			Zen = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHFL") == 0)
		{
			Flow = false;
		}
		else
		{
			Flow = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHBH") == 0)
		{
			BigHeart = false;
		}
		else
		{
			BigHeart = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHMOS") == 0)
		{
			ManOfSteel = false;
		}
		else
		{
			ManOfSteel = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHFMS") == 0)
		{
			FiveMinuteStint = false;
		}
		else
		{
			FiveMinuteStint = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHMRSS") == 0)
		{
			MrsSullivan = false;
		}
		else
		{
			MrsSullivan = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHMVA") == 0)
		{
			MVA = false;
		}
		else
		{
			MVA = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHPTO") == 0)
		{
			PuttingTrashOut = false;
		}
		else
		{
			PuttingTrashOut = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHSTW") == 0)
		{
			SavedTheWorld = false;
		}
		else
		{
			SavedTheWorld = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHOT") == 0)
		{
			Overtime = false;
		}
		else
		{
			Overtime = true;
		}
		if (EncryptedPlayerPrefsCloud.GetInt("ACHJIT") == 0)
		{
			JustInTime = false;
		}
		else
		{
			JustInTime = true;
		}
		mKatanaTotalKills = EncryptedPlayerPrefsCloud.GetInt("TKILKAT");
		mBatTotalKills = EncryptedPlayerPrefsCloud.GetInt("TKILBAT");
		mFlameTotalKills = EncryptedPlayerPrefsCloud.GetInt("TKILFLA");
		if (EncryptedPlayerPrefsCloud.HasKey("F11DL"))
		{
			mDifficultyLevel = (DifficultyLevel)EncryptedPlayerPrefsCloud.GetInt("F11DL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("F11FWL"))
		{
			mFatWingsLevel = EncryptedPlayerPrefsCloud.GetInt("F11FWL");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("F11CML"))
		{
			mCoinMultiplierLevel = EncryptedPlayerPrefsCloud.GetInt("F11CML");
		}
		if (EncryptedPlayerPrefsCloud.HasKey("F11BFL"))
		{
			mBunnyFeetLevel = EncryptedPlayerPrefsCloud.GetInt("F11BFL");
		}
	}

	private void OnApplicationQuit()
	{
		if (SaveOnQuit)
		{
			SaveGame();
		}
		// Keep a restorable snapshot of the save next to the profile file.
		PlayerSave.Backup();
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused && SaveOnPause)
		{
			SaveGame();
		}
	}

	public WeaponName GetMostPowerfulWeaponWithAmmo()
	{
		List<WeaponName> list = new List<WeaponName>(mEquippedWeapons);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num] == WeaponName.Nada)
			{
				list.RemoveAt(num);
			}
		}
		if (list.Count > 1)
		{
			list.Sort(WeaponComparison);
			list.Reverse();
		}
		foreach (WeaponName item in list)
		{
			if (mWeaponInventory[item].CurrentAmmo > 0)
			{
				return item;
			}
			if (mWeaponInventory[item].RoundsPerSecond == null)
			{
				return item;
			}
		}
		return WeaponName.Nada;
	}

	private int WeaponComparison(WeaponName a, WeaponName b)
	{
		if (mWeaponInventory[a].RoundsPerSecond != null && mWeaponInventory[b].RoundsPerSecond == null)
		{
			return 1;
		}
		if (mWeaponInventory[a].RoundsPerSecond == null && mWeaponInventory[b].RoundsPerSecond != null)
		{
			return -1;
		}
		if (mWeaponInventory[a].RoundsPerSecond == null && mWeaponInventory[b].RoundsPerSecond == null)
		{
			return mWeaponInventory[a].DamagePerRound[mWeaponInventory[a].CurrentLevel - 1] - mWeaponInventory[b].DamagePerRound[mWeaponInventory[b].CurrentLevel - 1];
		}
		int num = mWeaponInventory[a].DamagePerRound[mWeaponInventory[a].CurrentLevel - 1] * mWeaponInventory[a].RoundsPerSecond[mWeaponInventory[a].CurrentLevel - 1];
		int num2 = mWeaponInventory[b].DamagePerRound[mWeaponInventory[b].CurrentLevel - 1] * mWeaponInventory[b].RoundsPerSecond[mWeaponInventory[b].CurrentLevel - 1];
		return num - num2;
	}
}
