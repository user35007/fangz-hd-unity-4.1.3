using System;
using System.Collections;
using UnityEngine;

public class CinematicTutorial : CinematicScene
{
	public Vector3 Pos;

	public bool UseX = true;

	public bool UseY = true;

	public bool UseZ = true;

	private InGameGUIViewController mInGameGUIViewController;

	public ManagedEnemyType[] EnemyTypes;

	public float DifficultyFactor = 1f;

	public float ChanceOfCollectable = 0.4f;

	public float ChanceOfAmmoCollectable = 0.1f;

	public float ChanceOfValuableCollectable = 0.6f;

	public int TotalNumEnemies = 1;

	public int SimultaneousEnemies = 1;

	public MessageBox TutMessageBox;

	public MessageBox TutMessageBox2;

	public MessageBox TutMessageBox3;

	public MessageBox TutMessageBoxVamp;

	public MessageBox TutMessageBoxMailbox;

	private bool mMessageBoxTapped;

	private bool mMessageBoxEnd;

	public Prop MailBox;

	private bool mMailboxDestroyed;

	private GameObject mDirectionWheel;

	private long mDirectionWheelBoingJobId;

	private bool mDirectionWheelDoingBoing;

	private GameObject mWeaponSlider;

	private long mWeaponSliderBoingJobId;

	private bool mWeaponSliderDoingBoing;

	private GameObject mAmmoIndicator;

	private long mAmmoIndicatorBoingJobId;

	private bool mAmmoIndicatorDoingBoing;

	private GameObject mAttackButton;

	private long mAttackButtonBoingJobId;

	private bool mAttackButtonDoingBoing;

	private GameObject mJumpButton;

	private long mJumpButtonBoingJobId;

	private bool mJumpButtonDoingBoing;

	private GameObject mPauseButton;

	private long mPauseButtonBoingJobId;

	private bool mPauseButtonDoingBoing;

	private GameObject mHealthXPIndicator;

	private long mHealthXPBoingJobId;

	private bool mHealthXPDoingBoing;

	private GameObject mTimerIndicator;

	private long mTimerBoingJobId;

	private bool mTimerDoingBoing;

	private GameObject mScoreIndicator;

	private long mScoreBoingJobId;

	private bool mScoreDoingBoing;

	private bool mEnemyKilled;

	private ActorCamera mCamera;

	private long mSceneJobId;

	private void DirectionWheelPressed(GameObject go, bool pressed)
	{
		if (mDirectionWheelDoingBoing)
		{
			mDirectionWheelDoingBoing = false;
			StopJob(mDirectionWheelBoingJobId);
			StartJob(StopBoing(mDirectionWheel));
		}
	}

	private void DirectionWheelDragged(GameObject go, Vector2 drag)
	{
		if (mDirectionWheelDoingBoing)
		{
			mDirectionWheelDoingBoing = false;
			StopJob(mDirectionWheelBoingJobId);
			StartJob(StopBoing(mDirectionWheel));
		}
	}

	private void WeaponSliderPressed(GameObject go, bool pressed)
	{
		if (mWeaponSliderDoingBoing)
		{
			mWeaponSliderDoingBoing = false;
			StopJob(mWeaponSliderBoingJobId);
			StartJob(StopBoing(mWeaponSlider));
		}
	}

	private void WeaponSliderDragged(GameObject go, Vector2 drag)
	{
		if (mWeaponSliderDoingBoing)
		{
			mWeaponSliderDoingBoing = false;
			StopJob(mWeaponSliderBoingJobId);
			StartJob(StopBoing(mWeaponSlider));
		}
	}

	private void AttackButtonPressed(GameObject go, bool pressed)
	{
		if (mAttackButtonDoingBoing)
		{
			mAttackButtonDoingBoing = false;
			StopJob(mAttackButtonBoingJobId);
			StartJob(StopBoing(mAttackButton));
		}
	}

	private void JumpButtonPressed(GameObject go, bool pressed)
	{
		if (mJumpButtonDoingBoing)
		{
			mJumpButtonDoingBoing = false;
			StopJob(mJumpButtonBoingJobId);
			StartJob(StopBoing(mJumpButton));
		}
	}

	public override void Scene()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mPlayer.MinEnergy = (float)DataManager.Instance.PlayerMaxEnergy * 0.1f;
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		mMessageBoxEnd = false;
		mMessageBoxTapped = false;
		mDirectionWheelDoingBoing = false;
		mWeaponSliderDoingBoing = false;
		mAmmoIndicatorDoingBoing = false;
		mAttackButtonDoingBoing = false;
		mJumpButtonDoingBoing = false;
		mPauseButtonDoingBoing = false;
		mHealthXPDoingBoing = false;
		mTimerDoingBoing = false;
		mScoreDoingBoing = false;
		mEnemyKilled = false;
		mMailboxDestroyed = false;
		mDirectionWheel = GameObject.FindGameObjectWithTag("DirectionWheel");
		if (mDirectionWheel != null)
		{
			UIEventListener uIEventListener = UIEventListener.Get(mDirectionWheel);
			uIEventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener.onPress, new UIEventListener.BoolDelegate(DirectionWheelPressed));
			UIEventListener uIEventListener2 = UIEventListener.Get(mDirectionWheel);
			uIEventListener2.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uIEventListener2.onDrag, new UIEventListener.VectorDelegate(DirectionWheelDragged));
		}
		mWeaponSlider = GameObject.FindGameObjectWithTag("WeaponShiftButton");
		if (mWeaponSlider != null)
		{
			UIEventListener uIEventListener3 = UIEventListener.Get(mWeaponSlider);
			uIEventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener3.onPress, new UIEventListener.BoolDelegate(WeaponSliderPressed));
			UIEventListener uIEventListener4 = UIEventListener.Get(mWeaponSlider);
			uIEventListener4.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uIEventListener4.onDrag, new UIEventListener.VectorDelegate(WeaponSliderDragged));
		}
		mAmmoIndicator = GameObject.FindGameObjectWithTag("AmmoPanel");
		mAttackButton = GameObject.FindGameObjectWithTag("AttackButton");
		if (mAttackButton != null)
		{
			UIEventListener uIEventListener5 = UIEventListener.Get(mAttackButton);
			uIEventListener5.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener5.onPress, new UIEventListener.BoolDelegate(AttackButtonPressed));
		}
		mJumpButton = GameObject.FindGameObjectWithTag("JumpButton");
		if (mJumpButton != null)
		{
			UIEventListener uIEventListener6 = UIEventListener.Get(mJumpButton);
			uIEventListener6.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener6.onPress, new UIEventListener.BoolDelegate(JumpButtonPressed));
		}
		mHealthXPIndicator = GameObject.FindGameObjectWithTag("HealthAndXP");
		mPauseButton = GameObject.FindGameObjectWithTag("PauseButton");
		mScoreIndicator = GameObject.FindGameObjectWithTag("ScoreContainer");
		Collider[] componentsInChildren = MailBox.gameObject.GetComponentsInChildren<Collider>();
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			collider.enabled = false;
		}
		mSceneJobId = StartJob(SceneCo());
	}

	private void MessageBoxEndCallback()
	{
		mMessageBoxEnd = true;
	}

	private void MessageBoxTapCallback()
	{
		mMessageBoxTapped = true;
	}

	private void MailboxCallback()
	{
		mMailboxDestroyed = true;
	}

	private IEnumerator SceneCo()
	{
		mPlayer.DontAnswerToInput = true;
		mInGameGUIViewController.StopTimer();
		yield return new WaitForSeconds(0.3f);
		mPlayer.DontAnswerToInput = false;
		mCamera.SetTempRestriction(10015f, 10016.24f);
		yield return new WaitForSeconds(2f);
		mPlayer.StopArrowMovement();
		TutMessageBox.gameObject.SetActive(true);
		TutMessageBox.Show();
		TutMessageBox.RegisterTapCallback(MessageBoxEndCallback);
		TutMessageBox.RegisterTapCallback(MessageBoxTapCallback);
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		mDirectionWheelDoingBoing = true;
		mDirectionWheelBoingJobId = StartJob(StartBoing(mDirectionWheel));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		StopJob(mDirectionWheelBoingJobId);
		StartJob(StopBoing(mDirectionWheel));
		mWeaponSliderDoingBoing = true;
		mWeaponSliderBoingJobId = StartJob(StartBoing(mWeaponSlider));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		StopJob(mWeaponSliderBoingJobId);
		StartJob(StopBoing(mWeaponSlider));
		mAttackButtonDoingBoing = true;
		mAttackButtonBoingJobId = StartJob(StartBoing(mAttackButton));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		StopJob(mAttackButtonBoingJobId);
		StartJob(StopBoing(mAttackButton));
		mJumpButtonDoingBoing = true;
		mJumpButtonBoingJobId = StartJob(StartBoing(mJumpButton));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		StopJob(mJumpButtonBoingJobId);
		StartJob(StopBoing(mJumpButton));
		mPauseButtonDoingBoing = true;
		mPauseButtonBoingJobId = StartJob(StartBoing(mPauseButton));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		StopJob(mPauseButtonBoingJobId);
		StartJob(StopBoing(mPauseButton));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		EnemyManagementSystem.Instance.Enemies = EnemyTypes;
		EnemyManagementSystem.Instance.AllEnemiesDeadCallBack = AllEnemiesDeadCallBack;
		EnemyManagementSystem.Instance.DifficultyFactor = DifficultyFactor;
		EnemyManagementSystem.Instance.ChanceOfCollectable = ChanceOfCollectable;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
		EnemyManagementSystem.Instance.GenerateEnemies(TotalNumEnemies, SimultaneousEnemies);
		float startTime = Time.time;
		TutMessageBoxVamp.RegisterTapCallback(MessageBoxEndCallback);
		TutMessageBoxVamp.RegisterTapCallback(MessageBoxTapCallback);
		while (!mEnemyKilled)
		{
			if (Time.time - startTime > 12f && TutMessageBoxVamp != null)
			{
				TutMessageBoxVamp.gameObject.SetActive(true);
				TutMessageBoxVamp.Show();
				while (!mMessageBoxTapped)
				{
					yield return null;
				}
				mMessageBoxTapped = false;
				startTime = Time.time;
			}
			yield return null;
		}
		mEnemyKilled = false;
		mMessageBoxTapped = false;
		TutMessageBox2.gameObject.SetActive(true);
		TutMessageBox2.Show();
		TutMessageBox2.RegisterTapCallback(MessageBoxEndCallback);
		TutMessageBox2.RegisterTapCallback(MessageBoxTapCallback);
		mScoreDoingBoing = true;
		mScoreBoingJobId = StartJob(StartBoing(mScoreIndicator));
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		StopJob(mScoreBoingJobId);
		StartJob(StopBoing(mScoreIndicator));
		MailBox.RegisterDestructionCallback(MailboxCallback);
		Collider[] cols = MailBox.gameObject.GetComponentsInChildren<Collider>();
		Collider[] array = cols;
		foreach (Collider col in array)
		{
			col.enabled = true;
		}
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
		mCamera.SetTempRestriction(10015.08f, 10019.11f);
		startTime = Time.time;
		TutMessageBoxMailbox.RegisterTapCallback(MessageBoxEndCallback);
		TutMessageBoxMailbox.RegisterTapCallback(MessageBoxTapCallback);
		while (!mMailboxDestroyed)
		{
			if (Time.time - startTime > 12f && TutMessageBoxMailbox != null)
			{
				TutMessageBoxMailbox.gameObject.SetActive(true);
				TutMessageBoxMailbox.Show();
				while (!mMessageBoxTapped)
				{
					yield return null;
				}
				mMessageBoxTapped = false;
				startTime = Time.time;
			}
			yield return null;
		}
		mMailboxDestroyed = false;
		DataManager.Instance.PlayedTutorial = true;
		TutMessageBox3.gameObject.SetActive(true);
		TutMessageBox3.Show();
		TutMessageBox3.RegisterTapCallback(MessageBoxEndCallback);
		TutMessageBox3.RegisterTapCallback(MessageBoxTapCallback);
		while (!mMessageBoxTapped)
		{
			yield return null;
		}
		mMessageBoxTapped = false;
	}

	private void AllEnemiesDeadCallBack()
	{
		mEnemyKilled = true;
	}

	private IEnumerator StartBoing(GameObject go)
	{
		Transform goTrans = go.transform;
		Vector3 scale = goTrans.localScale;
		while (true)
		{
			if (scale.x < 1.15f)
			{
				scale += new Vector3(1f, 1f, 1f) * Time.deltaTime;
				if (scale.x > 1.15f)
				{
					scale = new Vector3(1.15f, 1.15f, 1.15f);
				}
				goTrans.localScale = scale;
				yield return null;
				continue;
			}
			while (scale.x > 1f)
			{
				scale -= new Vector3(0.3f, 0.3f, 0.3f) * Time.deltaTime;
				if (scale.x < 1f)
				{
					scale = new Vector3(1f, 1f, 1f);
				}
				goTrans.localScale = scale;
				yield return null;
			}
			yield return new WaitForSeconds(0.5f);
		}
	}

	private IEnumerator StopBoing(GameObject go)
	{
		Transform goTrans = go.transform;
		Vector3 scale = goTrans.localScale;
		while (scale.x > 1f)
		{
			scale -= new Vector3(0.5f, 0.5f, 0.5f) * Time.deltaTime;
			if (scale.x < 1f)
			{
				scale = new Vector3(1f, 1f, 1f);
			}
			goTrans.localScale = scale;
			yield return null;
		}
	}

	public override void Cleanup()
	{
		StopJob(mSceneJobId);
		StopJob(mAmmoIndicatorBoingJobId);
		StopJob(mAttackButtonBoingJobId);
		StopJob(mDirectionWheelBoingJobId);
		StopJob(mHealthXPBoingJobId);
		StopJob(mJumpButtonBoingJobId);
		StopJob(mPauseButtonBoingJobId);
		StopJob(mScoreBoingJobId);
		StopJob(mTimerBoingJobId);
		StopJob(mWeaponSliderBoingJobId);
		TutMessageBox.Cleanup();
		TutMessageBox.gameObject.SetActive(false);
		TutMessageBox2.Cleanup();
		TutMessageBox2.gameObject.SetActive(false);
		TutMessageBox3.Cleanup();
		TutMessageBox3.gameObject.SetActive(false);
		TutMessageBoxVamp.Cleanup();
		TutMessageBoxVamp.gameObject.SetActive(false);
		TutMessageBoxMailbox.Cleanup();
		TutMessageBoxMailbox.gameObject.SetActive(false);
		mMessageBoxEnd = false;
		mMessageBoxTapped = false;
		mDirectionWheelDoingBoing = false;
		mWeaponSliderDoingBoing = false;
		mAmmoIndicatorDoingBoing = false;
		mAttackButtonDoingBoing = false;
		mJumpButtonDoingBoing = false;
		mPauseButtonDoingBoing = false;
		mHealthXPDoingBoing = false;
		mTimerDoingBoing = false;
		mScoreDoingBoing = false;
		mEnemyKilled = false;
		mMailboxDestroyed = false;
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
	}
}
