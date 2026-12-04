using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : Entity
{
	public delegate void CheckpointCallback(Checkpoint checkpoint);

	private static CheckpointManager mInstance;

	public Checkpoint[] Checkpoints;

	public CinematicScene CurrentCinematicScene;

	public CinematicScene PreviousCinematicScene;

	public CinematicScene VirtualCheckpointCinematicScene;

	public CinematicScene EndOfNonBlockingLevelCinematicScene;

	public bool DontResetXPAndCoins;

	private Player mPlayer;

	private InGameGUIViewController mInGameGUIViewController;

	private Vector3 mPlayerInitialPos;

	private Vector3 mPlayerInitialScale;

	private int mInitialScore;

	private float mInitialPlayerVariableEnergy;

	private float mInitialPlayerEnergy;

	private float mInitialPlayerXP;

	private int mInitialXPAvailablePoints;

	private int mInitialPlayerCoins;

	private int mInitialTime;

	private Dictionary<WeaponName, int> mInitialWeaponToAmmoDic;

	private float mInitialCamMinX;

	private Checkpoint mLastCrossedCheckpoint;

	private Vector3 mPlayerLastPos;

	private Vector3 mPlayerLastScale;

	private int mLastScore;

	private float mLastPlayerVariableEnergy;

	private float mLastPlayerEnergy;

	private float mLastPlayerXP;

	private int mLastXPAvailablePoints;

	private int mLastPlayerCoins;

	private int mLastTime;

	private ActorCamera mCamera;

	public bool DontRestartMusic;

	public bool DeactivateControlsAtEndScene = true;

	private Dictionary<WeaponName, int> mLastWeaponToAmmoDic;

	public bool AlwaysContinueFromBeginning;

	private int mTotalNumberOfEnemies;

	public int TotalEnemiesTarget;

	private float mHalfAScreenXInWorldCoordinates;

	private int mTotalEnemiesCurrentValue;

	private Action VampsNumberListeners;

	public static CheckpointManager Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = UnityEngine.Object.FindObjectOfType(typeof(CheckpointManager)) as CheckpointManager;
				if (mInstance == null)
				{
					MonoBehaviour.print("No Checkpoint manager found");
				}
			}
			return mInstance;
		}
	}

	public int TotalEnemiesCurrentValue
	{
		get
		{
			return mTotalEnemiesCurrentValue;
		}
		set
		{
			mTotalEnemiesCurrentValue = value;
			if (mTotalEnemiesCurrentValue < 0)
			{
				mTotalEnemiesCurrentValue = 0;
			}
			if (EndOfNonBlockingLevelCinematicScene != null && mTotalEnemiesCurrentValue == 0 && !mPlayer.DontAnswerToInput)
			{
				mTotalEnemiesCurrentValue = 0;
				if (mPlayer.VariableEnergy > 0f)
				{
					mInGameGUIViewController.StopTimer();
					if (DeactivateControlsAtEndScene)
					{
						mPlayer.DontAnswerToInput = true;
						mInGameGUIViewController.ActivateControls(false);
					}
					mPlayer.HideMovementArrow();
					CurrentCinematicScene = EndOfNonBlockingLevelCinematicScene;
					EndOfNonBlockingLevelCinematicScene.Scene();
				}
			}
			if (VampsNumberListeners != null)
			{
				VampsNumberListeners();
			}
		}
	}

	public void RegisterVampsNumberCallback(Action callback)
	{
		VampsNumberListeners = (Action)Delegate.Combine(VampsNumberListeners, callback);
	}

	protected override void Awake()
	{
		base.Awake();
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mPlayerLastScale = mPlayer.transform.localScale;
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Checkpoint");
		Checkpoints = new Checkpoint[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Checkpoints[i] = array[i].GetComponent<Checkpoint>();
			mTotalNumberOfEnemies += Checkpoints[i].TotalNumEnemies;
		}
		TotalEnemiesCurrentValue = TotalEnemiesTarget;
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
	}

	private new void Start()
	{
		for (int i = 0; i < Checkpoints.Length; i++)
		{
			Checkpoints[i].RegisterCheckpointCallback(CheckpointCrossedCallback);
		}
		CheckpointCrossedCallback(null);
		if (VirtualCheckpointCinematicScene != null)
		{
			CurrentCinematicScene = VirtualCheckpointCinematicScene;
			VirtualCheckpointCinematicScene.Scene();
		}
		float x = mCamera.camera.ViewportToScreenPoint(new Vector3(1f, 0f, 0f)).x;
		mHalfAScreenXInWorldCoordinates = (mCamera.camera.ScreenToWorldPoint(new Vector3(x, 0f, 0f)).x - mCamera.camera.ScreenToWorldPoint(new Vector3(0f, 0f, 0f)).x) / 2f;
	}

	public void ReturnToLastCheckpoint()
	{
		mCamera.ResetTempRestriction(false);
		ResetCheckpoints();
		for (int i = 0; i < Checkpoints.Length; i++)
		{
			Checkpoints[i].DetectCollisions = false;
		}
		StartJob(ReturnToLastCheckpointCo());
	}

	private IEnumerator ReturnToLastCheckpointCo()
	{
		EnemyManagementSystem.Instance.RemoveAllEnemies();
		mPlayer.ResetPlayer();
		mPlayer.StartArrowMovement();
		if (mLastCrossedCheckpoint != null)
		{
			if (mPlayerLastScale.x == 1f)
			{
				mPlayer.Position = new Vector3(mPlayerLastPos.x + 0.5f, mPlayer.InitialY, mPlayerLastPos.z);
			}
			else
			{
				mPlayer.Position = new Vector3(mPlayerLastPos.x - 0.5f, mPlayer.InitialY, mPlayerLastPos.z);
			}
		}
		else
		{
			mPlayer.Position = mPlayerLastPos;
		}
		mPlayer.transform.localScale = new Vector3(-1f, mPlayer.transform.localScale.y, mPlayer.transform.localScale.z);
		DataManager.Instance.Score = mLastScore;
		mPlayer.VariableEnergy = mLastPlayerVariableEnergy;
		mPlayer.Energy = mLastPlayerEnergy;
		mPlayer.JumpEnergy = DataManager.Instance.PlayerMaxEnergy;
		mPlayer.XP = mLastPlayerXP;
		DataManager.Instance.XPPointsAvailable = mLastXPAvailablePoints;
		DataManager.Instance.NumberOfCoins = mLastPlayerCoins;
		mInGameGUIViewController.LevelTime = mLastTime;
		if (mLastCrossedCheckpoint != null && mInGameGUIViewController.LevelTime < 15)
		{
			mInGameGUIViewController.LevelTime = 15;
		}
		mInGameGUIViewController.RestartTimer();
		DataManager.Instance.SetAmmoLevel(mLastWeaponToAmmoDic);
		yield return new WaitForSeconds(0.1f);
		for (int i = 0; i < Checkpoints.Length; i++)
		{
			if (Checkpoints[i].NonBlocking || Checkpoints[i].transform.position.x >= mPlayerLastPos.x)
			{
				Checkpoints[i].DetectCollisions = true;
			}
		}
		if (mLastCrossedCheckpoint != null)
		{
			mLastCrossedCheckpoint.DetectCollisions = true;
			mLastCrossedCheckpoint.CurrentlyBeingEnforced = false;
		}
		yield return null;
	}

	private void CheckpointCrossedCallback(Checkpoint checkpoint)
	{
		if (mLastCrossedCheckpoint != null && checkpoint != mLastCrossedCheckpoint && mLastCrossedCheckpoint.NonBlocking)
		{
			mLastCrossedCheckpoint.StopTriggerCheckDistance();
		}
		if (checkpoint != null)
		{
			if (checkpoint.TotalNumEnemies > 0 || checkpoint.mCinematicScene != null)
			{
				if (!AlwaysContinueFromBeginning)
				{
					mLastCrossedCheckpoint = checkpoint;
					mPlayerLastPos = mPlayer.Position;
					mPlayerLastScale = mPlayer.transform.localScale;
					mLastScore = DataManager.Instance.Score;
					mLastPlayerVariableEnergy = mPlayer.VariableEnergy;
					mLastPlayerEnergy = mPlayer.Energy;
					mLastPlayerXP = mPlayer.XP;
					mLastXPAvailablePoints = DataManager.Instance.XPPointsAvailable;
					mLastPlayerCoins = DataManager.Instance.NumberOfCoins;
					mLastTime = mInGameGUIViewController.LevelTime;
					mLastWeaponToAmmoDic = DataManager.Instance.GetWeaponToAmmoDictionary();
				}
			}
			else if (checkpoint.NonBlocking)
			{
				checkpoint.StartDistanceCheck();
			}
			CurrentCinematicScene = checkpoint.mCinematicScene;
			return;
		}
		mLastCrossedCheckpoint = checkpoint;
		mPlayerLastPos = mPlayer.Position;
		mPlayerLastScale = mPlayer.transform.localScale;
		mLastScore = DataManager.Instance.Score;
		mLastPlayerXP = mPlayer.XP;
		mLastXPAvailablePoints = DataManager.Instance.XPPointsAvailable;
		mLastPlayerCoins = DataManager.Instance.NumberOfCoins;
		mLastTime = mInGameGUIViewController.LevelTime;
		mPlayerInitialPos = mPlayer.Position;
		mPlayerInitialScale = mPlayer.transform.localScale;
		mInitialScore = DataManager.Instance.Score;
		mInitialPlayerXP = mPlayer.XP;
		mInitialXPAvailablePoints = DataManager.Instance.XPPointsAvailable;
		mInitialPlayerCoins = DataManager.Instance.NumberOfCoins;
		mInitialTime = mInGameGUIViewController.LevelTime;
		mInitialCamMinX = mCamera.CameraMinX;
		if (DataManager.Instance.LevelToLoad.EndsWith("0"))
		{
			DataManager instance = DataManager.Instance;
			float num = DataManager.Instance.PlayerMaxEnergy;
			DataManager.Instance.PlayerVariableEnergy = num;
			instance.PlayerEnergy = num;
			WeaponName[] equippedWeapons = DataManager.Instance.EquippedWeapons;
			foreach (WeaponName weaponName in equippedWeapons)
			{
				if (weaponName != WeaponName.Nada && DataManager.Instance.GetWeapon(weaponName).MaxAmountOfAmmo != null)
				{
					DataManager.Instance.GetWeapon(weaponName).CurrentAmmo = DataManager.Instance.GetWeapon(weaponName).MaxAmountOfAmmo[DataManager.Instance.GetWeapon(weaponName).CurrentLevel - 1];
				}
			}
			Player player = mPlayer;
			num = DataManager.Instance.PlayerMaxEnergy;
			DataManager.Instance.PlayerEnergy = num;
			num = num;
			mPlayer.Energy = num;
			player.VariableEnergy = num;
			DataManager.Instance.PlayerVariableEnergy = DataManager.Instance.PlayerMaxEnergy;
			mLastPlayerVariableEnergy = (mLastPlayerEnergy = (mInitialPlayerVariableEnergy = (mInitialPlayerEnergy = DataManager.Instance.PlayerMaxEnergy)));
			mLastWeaponToAmmoDic = (mInitialWeaponToAmmoDic = DataManager.Instance.GetWeaponToAmmoDictionary());
		}
		else
		{
			mLastWeaponToAmmoDic = (mInitialWeaponToAmmoDic = DataManager.Instance.GetWeaponToAmmoDictionary());
			mLastPlayerVariableEnergy = mPlayer.VariableEnergy;
			mLastPlayerEnergy = mPlayer.Energy;
			mInitialPlayerVariableEnergy = mPlayer.VariableEnergy;
			mInitialPlayerEnergy = mPlayer.Energy;
		}
	}

	public void ResetCheckpoints()
	{
		mTotalNumberOfEnemies = 0;
		for (int i = 0; i < Checkpoints.Length; i++)
		{
			Checkpoints[i].ResetEnemyCounters();
			Checkpoints[i].DetectCollisions = true;
			Checkpoints[i].CurrentlyBeingEnforced = false;
			mTotalNumberOfEnemies += Checkpoints[i].TotalNumEnemies;
			if (Checkpoints[i].mCinematicScene != null)
			{
				Checkpoints[i].mCinematicScene.Cleanup();
			}
		}
		TotalEnemiesCurrentValue = TotalEnemiesTarget;
	}

	public Checkpoint GetLastCrossedCheckpoint()
	{
		return mLastCrossedCheckpoint;
	}

	public void ReturnToInitialPosition()
	{
		mCamera.ResetTempRestriction(false);
		ResetCheckpoints();
		EnemyManagementSystem.Instance.RemoveAllCollectables();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Prop");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			gameObject.GetComponent<Prop>().ResetProp();
		}
		for (int j = 0; j < Checkpoints.Length; j++)
		{
			Checkpoints[j].DetectCollisions = false;
		}
		StartJob(ReturnToInitialPositionCo());
	}

	private IEnumerator ReturnToInitialPositionCo()
	{
		mPlayer.StartArrowMovement();
		if (PreviousCinematicScene != null)
		{
			PreviousCinematicScene.Cleanup();
		}
		if (CurrentCinematicScene != null)
		{
			CurrentCinematicScene.Cleanup();
		}
		PreviousCinematicScene = (CurrentCinematicScene = null);
		EnemyManagementSystem.Instance.RemoveAllEnemies();
		mPlayer.ResetPlayer();
		mPlayer.Position = mPlayerInitialPos;
		mPlayer.transform.localScale = new Vector3(-1f, mPlayer.transform.localScale.y, mPlayer.transform.localScale.z);
		DataManager.Instance.Score = mInitialScore;
		mPlayer.VariableEnergy = mInitialPlayerVariableEnergy;
		mPlayer.Energy = mInitialPlayerEnergy;
		mPlayer.JumpEnergy = DataManager.Instance.PlayerMaxEnergy;
		if (mPlayer.Energy <= 0f || mPlayer.VariableEnergy <= 0f)
		{
			mPlayer.Energy = 10f;
			mPlayer.VariableEnergy = 10f;
		}
		if (!DontResetXPAndCoins)
		{
			mPlayer.XP = mInitialPlayerXP;
			DataManager.Instance.XPPointsAvailable = mInitialXPAvailablePoints;
			DataManager.Instance.NumberOfCoins = mInitialPlayerCoins;
		}
		mInGameGUIViewController.LevelTime = mInitialTime;
		mInGameGUIViewController.RestartTimer();
		DataManager.Instance.SetAmmoLevel(mInitialWeaponToAmmoDic);
		mCamera.CameraMinX = mInitialCamMinX;
		yield return new WaitForSeconds(0.1f);
		for (int i = 0; i < Checkpoints.Length; i++)
		{
			Checkpoints[i].DetectCollisions = true;
			Checkpoints[i].CurrentlyBeingEnforced = false;
		}
		if (VirtualCheckpointCinematicScene != null)
		{
			CurrentCinematicScene = VirtualCheckpointCinematicScene;
			VirtualCheckpointCinematicScene.Scene();
		}
		if (!DontRestartMusic)
		{
			yield return null;
			if (DataManager.Instance.MusicOn)
			{
				AudioController.Play(SoundSwitch.Instance.Music);
			}
		}
		yield return null;
	}

	public void SetPlayerInitialPosition(Vector3 pos)
	{
		mPlayerInitialPos = pos;
	}

	public void SetCameraInitialMinX(float x)
	{
		mInitialCamMinX = x;
	}

	public float GetCurrentCheckpointMinX()
	{
		if (mLastCrossedCheckpoint != null)
		{
			if (mLastCrossedCheckpoint.CurrentlyBeingEnforced)
			{
				return mLastCrossedCheckpoint.transform.position.x - mLastCrossedCheckpoint.BackDeltaX - mHalfAScreenXInWorldCoordinates + 0.6f;
			}
			return mCamera.CameraMinX;
		}
		return mCamera.CameraMinX;
	}

	public float GetCurrentCheckpointMaxX()
	{
		if (mLastCrossedCheckpoint != null)
		{
			if (mLastCrossedCheckpoint.CurrentlyBeingEnforced)
			{
				return mLastCrossedCheckpoint.transform.position.x + mLastCrossedCheckpoint.FrontDeltaX + mHalfAScreenXInWorldCoordinates - 0.6f;
			}
			return mCamera.CameraMaxX;
		}
		return mCamera.CameraMaxX;
	}

	public Vector3 GetInCheckpointDestination(Vector3 pos)
	{
		Vector3 result = pos;
		Checkpoint lastCrossedCheckpoint = Instance.GetLastCrossedCheckpoint();
		if (lastCrossedCheckpoint != null)
		{
			if (mCamera.CurrentMinX() < lastCrossedCheckpoint.Position.x - lastCrossedCheckpoint.BackDeltaX)
			{
				if (result.x < lastCrossedCheckpoint.Position.x - lastCrossedCheckpoint.BackDeltaX - mHalfAScreenXInWorldCoordinates + 0.6f)
				{
					result.x = lastCrossedCheckpoint.Position.x - lastCrossedCheckpoint.BackDeltaX - mHalfAScreenXInWorldCoordinates + 0.6f;
				}
			}
			else if (result.x < mCamera.CurrentMinX() - mHalfAScreenXInWorldCoordinates + 0.6f)
			{
				result.x = mCamera.CurrentMinX() - mHalfAScreenXInWorldCoordinates + 0.6f;
			}
			if (mCamera.CurrentMaxX() > lastCrossedCheckpoint.Position.x + lastCrossedCheckpoint.FrontDeltaX)
			{
				if (result.x > lastCrossedCheckpoint.Position.x + lastCrossedCheckpoint.FrontDeltaX + mHalfAScreenXInWorldCoordinates - 0.6f)
				{
					result.x = lastCrossedCheckpoint.Position.x + lastCrossedCheckpoint.FrontDeltaX + mHalfAScreenXInWorldCoordinates - 0.6f;
				}
			}
			else if (result.x > mCamera.CurrentMaxX() + mHalfAScreenXInWorldCoordinates - 0.6f)
			{
				result.x = mCamera.CurrentMaxX() + mHalfAScreenXInWorldCoordinates - 0.6f;
			}
		}
		else if (result.x < mCamera.CurrentMinX() - mHalfAScreenXInWorldCoordinates + 0.6f)
		{
			result.x = mCamera.CurrentMinX() - mHalfAScreenXInWorldCoordinates + 0.6f;
		}
		else if (result.x > mCamera.CurrentMaxX() + mHalfAScreenXInWorldCoordinates - 0.6f)
		{
			result.x = mCamera.CurrentMaxX() + mHalfAScreenXInWorldCoordinates - 0.6f;
		}
		return result;
	}

	public bool IsInsideCheckpoint(Vector3 pos)
	{
		Vector3 vector = pos;
		Checkpoint lastCrossedCheckpoint = Instance.GetLastCrossedCheckpoint();
		if (lastCrossedCheckpoint != null)
		{
			if (mCamera.CurrentMinX() < lastCrossedCheckpoint.Position.x - lastCrossedCheckpoint.BackDeltaX)
			{
				if (vector.x < lastCrossedCheckpoint.Position.x - lastCrossedCheckpoint.BackDeltaX - mHalfAScreenXInWorldCoordinates + 0.6f)
				{
					return false;
				}
			}
			else if (vector.x < mCamera.CurrentMinX() - mHalfAScreenXInWorldCoordinates + 0.6f)
			{
				return false;
			}
			if (mCamera.CurrentMaxX() > lastCrossedCheckpoint.Position.x + lastCrossedCheckpoint.FrontDeltaX)
			{
				if (vector.x > lastCrossedCheckpoint.Position.x + lastCrossedCheckpoint.FrontDeltaX + mHalfAScreenXInWorldCoordinates - 0.6f)
				{
					return false;
				}
			}
			else if (vector.x > mCamera.CurrentMaxX() + mHalfAScreenXInWorldCoordinates - 0.6f)
			{
				return false;
			}
		}
		else
		{
			if (vector.x < mCamera.CurrentMinX() - mHalfAScreenXInWorldCoordinates + 0.6f)
			{
				return false;
			}
			if (vector.x > mCamera.CurrentMaxX() + mHalfAScreenXInWorldCoordinates - 0.6f)
			{
				return false;
			}
		}
		return true;
	}

	public void UnloadEverything()
	{
		if (PreviousCinematicScene != null)
		{
			PreviousCinematicScene.Cleanup();
		}
		if (CurrentCinematicScene != null)
		{
			CurrentCinematicScene.Cleanup();
		}
		for (int i = 0; i < Checkpoints.Length; i++)
		{
			for (int j = 0; j < Checkpoints[i].EnemyTypes.Length; j++)
			{
				Checkpoints[i].EnemyTypes[j] = null;
			}
			Checkpoints[i].EnemyTypes = null;
		}
	}
}
