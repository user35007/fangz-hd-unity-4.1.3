using System;
using System.Collections;
using UnityEngine;

public class Checkpoint : Entity
{
	public int TotalNumEnemies;

	public int SimultaneousEnemies;

	public float DifficultyFactor = 1f;

	public float BackDeltaX;

	public float FrontDeltaX;

	private float mCameraMinX;

	private float mCameraMaxX;

	public ManagedEnemyType[] EnemyTypes;

	public EnemyEmissionPlace EnemyEmissionSpot;

	public bool EnemyRepositionSuicideImmediatelyIfNotVisible;

	public bool EnemyRepositionInsteadOfSuicide = true;

	public float EnemyChanceEnragedWhenRepositioned;

	public float EnemyChanceOfSpawnInRage;

	public bool NonBlocking;

	public float DistanceToStopEnemyEmission = 3f;

	private ActorCamera mCamera;

	private Player mPlayer;

	private InGameGUIViewController mInGameGUIViewController;

	public CinematicScene mCinematicScene;

	public bool DeactivateControlsInCinematicScene = true;

	private CheckpointManager.CheckpointCallback mCrossedCheckpointCallbacks;

	public float TimeBetweenEachEnemySpawn = 0.01f;

	public float ChanceOfCollectable = 0.3f;

	public float ChanceOfAmmoCollectable = 0.1f;

	public float ChanceOfValuableCollectable = 0.5f;

	private long mCheckDistanceJobId;

	private int EmittedEnemies;

	private int DeadEnemies;

	public bool DetectCollisions;

	[HideInInspector]
	public Vector3 Position;

	[HideInInspector]
	public bool CurrentlyBeingEnforced;

	public void ResetEnemyCounters()
	{
		EmittedEnemies = 0;
		DeadEnemies = 0;
	}

	private new void Start()
	{
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		float x = base.transform.position.x;
		mCameraMinX = x - BackDeltaX;
		mCameraMaxX = x + FrontDeltaX;
		DetectCollisions = true;
		Position = base.transform.position;
		if (TimeBetweenEachEnemySpawn < 0.1f)
		{
			TimeBetweenEachEnemySpawn = 0.1f;
		}
	}

	public void OnTriggerEnter(Collider collider)
	{
		if (!DetectCollisions || collider.gameObject.GetComponent<Player>() == null)
		{
			return;
		}
		if (mCrossedCheckpointCallbacks != null)
		{
			mCrossedCheckpointCallbacks(this);
		}
		DetectCollisions = false;
		if (TotalNumEnemies == 0 && mCinematicScene == null)
		{
			return;
		}
		EnemyManagementSystem.Instance.StopGeneratingEnemies();
		if (!NonBlocking)
		{
			mCamera.SetTempRestriction(mCameraMinX, mCameraMaxX);
			CurrentlyBeingEnforced = true;
		}
		if (TotalNumEnemies > 0)
		{
			EnemyManagementSystem.Instance.Enemies = EnemyTypes;
			EnemyManagementSystem.Instance.AllEnemiesDeadCallBack = AllEnemiesDeadCallBack;
			EnemyManagementSystem.Instance.DifficultyFactor = DifficultyFactor;
			EnemyManagementSystem.Instance.ChanceOfCollectable = ChanceOfCollectable;
			EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
			EnemyManagementSystem.Instance.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
			EnemyManagementSystem.Instance.EnemyEmissionSpot = EnemyEmissionSpot;
			EnemyManagementSystem.Instance.EnemyRepositionInsteadOfSuicide = EnemyRepositionInsteadOfSuicide;
			EnemyManagementSystem.Instance.EnemyRepositionSuicideImmediatelyIfNotVisible = EnemyRepositionSuicideImmediatelyIfNotVisible;
			EnemyManagementSystem.Instance.EnemyChanceEnragedWhenRepositioned = EnemyChanceEnragedWhenRepositioned;
			float num = 1f;
			if (DataManager.Instance.DiffLevel == DifficultyLevel.Easy)
			{
				num = 0.4f;
			}
			else if (DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
			{
				num = 0.7f;
			}
			EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = EnemyChanceOfSpawnInRage * num;
			EnemyManagementSystem.Instance.LoopPause = TimeBetweenEachEnemySpawn;
			if (NonBlocking)
			{
				EnemyManagementSystem.Instance.EmittedEnemyCallback = EmittedEnemyCallback;
				EnemyManagementSystem.Instance.DeadEnemyCallback = DeadEnemyCallback;
				EnemyManagementSystem.Instance.EnemyRemovedCallback = EnemyRemovedCallback;
				mCheckDistanceJobId = StartJob(CheckDistance());
				EnemyManagementSystem.Instance.GenerateEnemies(TotalNumEnemies - EmittedEnemies, SimultaneousEnemies);
			}
			else
			{
				EnemyManagementSystem.Instance.EmittedEnemyCallback = null;
				EnemyManagementSystem.Instance.DeadEnemyCallback = null;
				EnemyManagementSystem.Instance.GenerateEnemies(TotalNumEnemies, SimultaneousEnemies);
			}
		}
		if (!(mCinematicScene != null) || !(mPlayer.VariableEnergy > 0f))
		{
			return;
		}
		EnemyManagementSystem.Instance.Enemies = EnemyTypes;
		EnemyManagementSystem.Instance.DifficultyFactor = DifficultyFactor;
		EnemyManagementSystem.Instance.ChanceOfCollectable = ChanceOfCollectable;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
		EnemyManagementSystem.Instance.EnemyEmissionSpot = EnemyEmissionSpot;
		EnemyManagementSystem.Instance.EnemyRepositionInsteadOfSuicide = EnemyRepositionInsteadOfSuicide;
		EnemyManagementSystem.Instance.EnemyRepositionSuicideImmediatelyIfNotVisible = EnemyRepositionSuicideImmediatelyIfNotVisible;
		EnemyManagementSystem.Instance.EnemyChanceEnragedWhenRepositioned = EnemyChanceEnragedWhenRepositioned;
		float num2 = 1f;
		if (DataManager.Instance.DiffLevel == DifficultyLevel.Easy)
		{
			num2 = 0.4f;
		}
		else if (DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
		{
			num2 = 0.7f;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = EnemyChanceOfSpawnInRage * num2;
		EnemyManagementSystem.Instance.LoopPause = TimeBetweenEachEnemySpawn;
		if (!mCinematicScene.DidDialog)
		{
			mInGameGUIViewController.StopTimer();
			mPlayer.HideMovementArrow();
			if (DeactivateControlsInCinematicScene)
			{
				mInGameGUIViewController.ActivateControls(false);
				mPlayer.DontAnswerToInput = true;
			}
		}
		mCinematicScene.Scene();
	}

	private void AllEnemiesDeadCallBack()
	{
		mCamera.ResetTempRestriction();
		CurrentlyBeingEnforced = false;
	}

	private void DeadEnemyCallback()
	{
		DeadEnemies++;
		CheckpointManager.Instance.TotalEnemiesCurrentValue--;
		if (TotalNumEnemies == 0)
		{
			StopJob(mCheckDistanceJobId);
		}
	}

	private void EmittedEnemyCallback()
	{
		EmittedEnemies++;
		if (TotalNumEnemies == EmittedEnemies)
		{
			StopJob(mCheckDistanceJobId);
		}
	}

	private void EnemyRemovedCallback()
	{
		EmittedEnemies--;
	}

	public void StartDistanceCheck()
	{
		StopJob(mCheckDistanceJobId);
		mCheckDistanceJobId = StartJob(CheckDistance());
	}

	private IEnumerator CheckDistance()
	{
		Vector3 pos = base.transform.position;
		while (!(Vector3.Distance(pos, mPlayer.Position) > DistanceToStopEnemyEmission))
		{
			yield return new WaitForSeconds(0.5f);
		}
		EnemyManagementSystem.Instance.StopGeneratingEnemies();
		DetectCollisions = true;
	}

	public void StopTriggerCheckDistance()
	{
		StopJob(mCheckDistanceJobId);
		DetectCollisions = true;
	}

	public void RegisterCheckpointCallback(CheckpointManager.CheckpointCallback callback)
	{
		mCrossedCheckpointCallbacks = (CheckpointManager.CheckpointCallback)Delegate.Combine(mCrossedCheckpointCallbacks, callback);
	}

	public void UnregisterCheckpointCallback(CheckpointManager.CheckpointCallback callback)
	{
		mCrossedCheckpointCallbacks = (CheckpointManager.CheckpointCallback)Delegate.Remove(mCrossedCheckpointCallbacks, callback);
	}
}
