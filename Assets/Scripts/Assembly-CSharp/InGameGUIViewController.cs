using System;
using System.Collections;
using UnityEngine;

public class InGameGUIViewController : Entity
{
	public GameObject PauseMenu;

	public GameObject DeathMenu;

	public GameObject ArrowMovement;

	public UICamera MainCamera;

	private int mTempScore;

	private GameObject mScoreContainer;

	private UILabel mScoreLabel;

	private GameObject mVampsNumberContainer;

	private UILabel mVampsNumberLabel;

	public int LevelTime;

	public bool TimerTicksWhenTimeIsRunningOut = true;

	public bool CountTimeUpwards;

	public bool CountTimeDownwards;

	public CinematicScene CinematicForOutOfTime;

	private GameObject mTimerContainer;

	private GameObject mFlagContainer;

	private UILabel mFlagLabel;

	private GameObject mVampsContainer;

	private UILabel mTimerLabel;

	private GameObject mPauseButton;

	private Player mPlayer;

	private GameObject mArrowMovement;

	private GameObject mMultiplierContainer;

	private UILabel mMultiplierLabel;

	private float mMultiplierTimeOutTime;

	private long mMultiplierJobId;

	private bool mIsShowingMultiplier;

	private bool mPaused;

	private Collider mAttackButtonCollider;

	private Collider mJumpButtonCollider;

	private Collider mDirectionWheelCollider;

	private long mTimerJobId;

	private bool mLoadingCantStop;

	private GameObject mFPSLabel;

	private GameObject mPauseSymbol;

	private GameObject[] mDialogBoxes;

	public bool ShowTimer;

	public bool ShowPause;

	public bool ShowFlag;

	public float EndX;

	public float YardsPerX = 2.5f;

	public bool ShowVamps;

	public bool ShowFPS;

	public bool ShowMovementArrow = true;

	public void LoadingAboutToBegin()
	{
		mLoadingCantStop = true;
	}

	protected override void Awake()
	{
		base.Awake();
		if (MainCamera != null)
		{
			float num = Screen.width;
			float num2 = Screen.height;
			if (num / num2 > 1.7777778f)
			{
				float num3 = num2 * 1.7777778f;
				float num4 = num - num3;
				float num5 = num4 / num;
				MainCamera.camera.rect = new Rect(num5 / 2f, 0f, 1f - num5, 1f);
			}
		}
		mScoreContainer = GameObject.FindGameObjectWithTag("ScoreContainer");
		mVampsNumberContainer = GameObject.FindGameObjectWithTag("VampsContainer");
		mTimerContainer = GameObject.FindGameObjectWithTag("TimerContainer");
		mVampsContainer = GameObject.FindGameObjectWithTag("VampsContainer");
		mFlagContainer = GameObject.FindGameObjectWithTag("FlagContainer");
		mFPSLabel = GameObject.FindGameObjectWithTag("FPS Label");
		mPauseSymbol = GameObject.FindGameObjectWithTag("PauseSymbol");
	}

	protected override void Start()
	{
		base.Start();
		if (mTimerContainer != null)
		{
			mTimerContainer.SetActive(ShowTimer);
		}
		if (mVampsContainer != null)
		{
			mVampsContainer.SetActive(ShowVamps);
		}
		if (mFlagContainer != null)
		{
			mFlagContainer.SetActive(ShowFlag);
		}
		if (mFPSLabel != null)
		{
			mFPSLabel.SetActive(ShowFPS);
		}
		if (mPauseSymbol != null)
		{
			mPauseSymbol.SetActive(ShowPause);
		}
		mDialogBoxes = GameObject.FindGameObjectsWithTag("DialogBox");
		GameObject[] array = mDialogBoxes;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(false);
		}
		mMultiplierContainer = GameObject.FindGameObjectWithTag("MultiplierContainer");
		mPauseButton = GameObject.FindGameObjectWithTag("PauseButton");
		mArrowMovement = GameObject.FindGameObjectWithTag("ArrowMovement");
		if (mArrowMovement != null)
		{
			mArrowMovement.SetActive(false);
		}
		GameObject gameObject2 = GameObject.FindGameObjectWithTag("AttackButton");
		if (gameObject2 != null)
		{
			mAttackButtonCollider = gameObject2.GetComponent<Collider>();
		}
		GameObject gameObject3 = GameObject.FindGameObjectWithTag("JumpButton");
		if (gameObject3 != null)
		{
			mJumpButtonCollider = gameObject3.GetComponent<Collider>();
		}
		GameObject gameObject4 = GameObject.FindGameObjectWithTag("DirectionWheel");
		if (gameObject4 != null)
		{
			mDirectionWheelCollider = gameObject4.GetComponent<Collider>();
		}
		UIEventListener uIEventListener = UIEventListener.Get(mPauseButton);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(PauseButtonOnClick));
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mPlayer.RegisterPlayerDeathCallback(PlayerDead);
		PauseMenu = GameObject.FindGameObjectWithTag("PauseMenu");
		DeathMenu = GameObject.FindGameObjectWithTag("DeathMenu");
		if (DeathMenu.GetComponent<DeathMenuViewController>() != null)
		{
			DeathMenu.GetComponent<DeathMenuViewController>().Initialize();
			DeathMenu.GetComponent<DeathMenuViewController>().InGameGUI = this;
		}
		else if (DeathMenu.GetComponent<DeathMenuSurvivalViewController>() != null)
		{
			DeathMenu.GetComponent<DeathMenuSurvivalViewController>().Initialize();
			DeathMenu.GetComponent<DeathMenuSurvivalViewController>().InGameGUI = this;
		}
		PauseMenu.GetComponent<PauseMenuViewController>().Initialize();
		PauseMenu.GetComponent<PauseMenuViewController>().InGameGUI = this;
		if (PauseMenu != null)
		{
			PauseMenu.SetActive(false);
		}
		if (DeathMenu != null)
		{
			DeathMenu.SetActive(false);
		}
		ArrowMovement.SetActive(false);
		if (DataManager.Instance.LevelToLoad.EndsWith("0"))
		{
			DataManager.Instance.Score = 0;
		}
		mTempScore = DataManager.Instance.Score;
		if (mScoreContainer != null)
		{
			mScoreLabel = mScoreContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (mFlagContainer != null && ShowFlag)
		{
			mFlagLabel = mFlagContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (mVampsNumberContainer != null && ShowVamps)
		{
			mVampsNumberLabel = mVampsNumberContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
			mVampsNumberLabel.text = CheckpointManager.Instance.TotalEnemiesCurrentValue.ToString("D3");
		}
		if (mMultiplierContainer != null)
		{
			mMultiplierLabel = mMultiplierContainer.GetComponent<ResolutionObjectChooser>().GetComponentInChildren<UILabel>();
		}
		if (mScoreLabel != null)
		{
			mScoreLabel.text = mTempScore.ToString("D8");
		}
		StartJob(UpdateScoreAndDistanceLabel());
		if (mTimerContainer != null)
		{
			mTimerLabel = mTimerContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		string timerString = GetTimerString();
		if (ShowTimer || CountTimeUpwards || CountTimeDownwards)
		{
			if (ShowTimer)
			{
				mTimerLabel.text = timerString;
			}
			mTimerJobId = StartJob(UpdateTimer());
		}
		CheckpointManager.Instance.RegisterVampsNumberCallback(UpdateVampsNumber);
		// Player.Awake already hides the touch HUD, but a level that opens on a
		// dialog may not have these objects active yet at that point. Start runs
		// when the GUI becomes active, which is also the moment they can appear.
		HudControls.Apply();
	}

	public void SetTimerText(string text)
	{
		if (ShowTimer)
		{
			mTimerLabel.text = text;
		}
	}

	private string GetTimerString()
	{
		int num = LevelTime % 60;
		return LevelTime / 60 + ":" + num.ToString("D2");
	}

	public void AddScore(int score)
	{
		DataManager.Instance.Score += score * EnemyManagementSystem.Instance.EnemyMultiplier;
	}

	private IEnumerator UpdateScoreAndDistanceLabel()
	{
		while (true)
		{
			if (mTempScore < DataManager.Instance.Score)
			{
				if (DataManager.Instance.Score - mTempScore < 10)
				{
					mTempScore++;
				}
				else if (DataManager.Instance.Score - mTempScore < 100)
				{
					mTempScore += 10;
				}
				else if (DataManager.Instance.Score - mTempScore < 1000)
				{
					mTempScore += 100;
				}
				else if (DataManager.Instance.Score - mTempScore < 10000)
				{
					mTempScore += 1000;
				}
				else if (DataManager.Instance.Score - mTempScore < 100000)
				{
					mTempScore += 10000;
				}
				else if (DataManager.Instance.Score - mTempScore < 1000000)
				{
					mTempScore += 100000;
				}
				else if (DataManager.Instance.Score - mTempScore < 10000000)
				{
					mTempScore += 1000000;
				}
				else
				{
					mTempScore += 10000000;
				}
				mScoreLabel.text = mTempScore.ToString("D8");
			}
			else if (mTempScore > DataManager.Instance.Score)
			{
				mTempScore = DataManager.Instance.Score;
				mScoreLabel.text = mTempScore.ToString("D8");
			}
			if (ShowFlag)
			{
				float yardsToGo = (EndX - mPlayer.Position.x) * YardsPerX;
				if (yardsToGo < 0f)
				{
					yardsToGo = 0f;
				}
				if (mFlagLabel != null)
				{
					mFlagLabel.text = ((int)yardsToGo).ToString("D4") + " yd.";
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
	}

	private IEnumerator UpdateTimer()
	{
		while (true)
		{
			if (!CountTimeUpwards)
			{
				if (LevelTime > 0)
				{
					yield return new WaitForSeconds(1f);
					LevelTime--;
					if (ShowTimer)
					{
						mTimerLabel.text = GetTimerString();
						if (LevelTime <= 10 && TimerTicksWhenTimeIsRunningOut)
						{
							AudioController.Play("ClockTicking");
						}
					}
					continue;
				}
				if (!(CinematicForOutOfTime == null) || !ShowTimer)
				{
					break;
				}
				yield return new WaitForSeconds(0.25f);
				if (Mathf.Abs(LevelTime % 4) == 0)
				{
					mTimerLabel.text = "0:00";
					AudioController.Play("TimeOut");
					mPlayer.Hit2Event(10);
				}
				else if (Mathf.Abs(LevelTime % 2) == 0)
				{
					mTimerLabel.text = "0:00";
				}
				else
				{
					mTimerLabel.text = string.Empty;
				}
				LevelTime--;
			}
			else
			{
				yield return new WaitForSeconds(1f);
				LevelTime++;
				if (ShowTimer)
				{
					mTimerLabel.text = GetTimerString();
				}
			}
		}
		if (mPlayer.Energy > 0f)
		{
			ActivateControls(false);
			mPlayer.DontAnswerToInput = true;
			CheckpointManager.Instance.PreviousCinematicScene = CheckpointManager.Instance.CurrentCinematicScene;
			CheckpointManager.Instance.CurrentCinematicScene = CinematicForOutOfTime;
			CinematicForOutOfTime.Scene();
		}
	}

	public void UpdateTimerLabel()
	{
		if (ShowTimer)
		{
			mTimerLabel.text = GetTimerString();
		}
	}

	public void AddToMultiplier()
	{
		EnemyManagementSystem.Instance.EnemyMultiplier++;
		if (EnemyManagementSystem.Instance.EnemyMultiplier > 999)
		{
			EnemyManagementSystem.Instance.EnemyMultiplier = 999;
		}
		DataManager.Instance.CheckMultiplierAchievements(EnemyManagementSystem.Instance.EnemyMultiplier);
		int enemyMultiplier = EnemyManagementSystem.Instance.EnemyMultiplier;
		if (!mIsShowingMultiplier || enemyMultiplier == 10 || enemyMultiplier == 100)
		{
			StopJob(mMultiplierJobId);
			mMultiplierLabel.text = "x" + enemyMultiplier;
			mMultiplierJobId = StartJob(ShowMultiplier());
		}
		else
		{
			StopJob(mMultiplierJobId);
			mMultiplierJobId = StartJob(WaitAndHideMultiplier());
			mMultiplierLabel.text = "x" + enemyMultiplier;
		}
	}

	private IEnumerator ShowMultiplier()
	{
		mIsShowingMultiplier = true;
		mMultiplierLabel.enabled = true;
		mMultiplierContainer.animation.Play("Multiplier" + EnemyManagementSystem.Instance.EnemyMultiplier.ToString().Length + "DigitIn");
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForSeconds(EnemyManagementSystem.Instance.GetMultiplierTimeOut());
		for (float interval = 0.11f; interval > 0f; interval -= 0.3f * Time.deltaTime)
		{
			mMultiplierLabel.enabled = !mMultiplierLabel.enabled;
			yield return new WaitForSeconds(interval);
		}
		mMultiplierLabel.enabled = false;
		mMultiplierContainer.animation.Play("Multiplier" + EnemyManagementSystem.Instance.EnemyMultiplier.ToString().Length + "DigitOut");
		EnemyManagementSystem.Instance.EnemyMultiplier = 1;
		mIsShowingMultiplier = false;
	}

	private IEnumerator WaitAndHideMultiplier()
	{
		mMultiplierLabel.enabled = true;
		yield return new WaitForSeconds(EnemyManagementSystem.Instance.GetMultiplierTimeOut());
		for (float interval = 0.11f; interval > 0f; interval -= 0.3f * Time.deltaTime)
		{
			mMultiplierLabel.enabled = !mMultiplierLabel.enabled;
			yield return new WaitForSeconds(interval);
		}
		mMultiplierLabel.enabled = false;
		mMultiplierContainer.animation.Play("Multiplier" + EnemyManagementSystem.Instance.EnemyMultiplier.ToString().Length + "DigitOut");
		EnemyManagementSystem.Instance.EnemyMultiplier = 1;
		mIsShowingMultiplier = false;
	}

	public void HideMultiplier()
	{
		if (EnemyManagementSystem.Instance.EnemyMultiplier != 1)
		{
			StopJob(mMultiplierJobId);
			mMultiplierLabel.enabled = false;
			mMultiplierContainer.animation.Play("Multiplier" + EnemyManagementSystem.Instance.EnemyMultiplier.ToString().Length + "DigitOut");
			EnemyManagementSystem.Instance.EnemyMultiplier = 1;
			mIsShowingMultiplier = false;
		}
	}

	public void UpdateVampsNumber()
	{
		if (mVampsNumberLabel != null)
		{
			mVampsNumberLabel.text = CheckpointManager.Instance.TotalEnemiesCurrentValue.ToString("D3");
		}
	}

	private void OnApplicationFocus(bool focused)
	{
		if (focused)
		{
			return;
		}
		// Desktop alt-tab / clicking away: pause right away instead of letting
		// the level run (and the pad keep shooting) behind another window.
		// Mobile backgrounding is handled by OnApplicationPause below.
		if (Time.timeScale > 0f && mPlayer != null && !mLoadingCantStop)
		{
			PauseButtonOnClick(base.gameObject);
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			mPaused = true;
		}
		else if (mPaused)
		{
			if (mPlayer.Energy > 0f && !mLoadingCantStop && GameObject.FindGameObjectWithTag("Loading UI Out") == null)
			{
				PauseButtonOnClick(base.gameObject);
			}
			mPaused = false;
		}
	}

	public void PauseButtonOnClick(GameObject go)
	{
		if (mPlayer.Energy > 0f && !mLoadingCantStop && GameObject.FindGameObjectWithTag("Loading UI Out") == null)
		{
			AudioController.PauseAll();
			Time.timeScale = 0f;
			GUIManager.Instance.ActivateControls("Ingame GUI", false);
			PauseMenu.SetActive(true);
			PauseMenu.GetComponent<PauseMenuViewController>().Show();
		}
	}

	public void ActivateControls(bool activate)
	{
		if (mJumpButtonCollider != null)
		{
			mJumpButtonCollider.enabled = activate;
		}
		if (mAttackButtonCollider != null)
		{
			mAttackButtonCollider.enabled = activate;
		}
		if (mDirectionWheelCollider != null)
		{
			mDirectionWheelCollider.enabled = activate;
		}
		if (!activate)
		{
			if (DragSpin.mLastTouch != null)
			{
				DragSpin.mLastTouch.pressed = null;
				DragSpin.mLastTouch = null;
			}
			if (mDirectionWheelCollider != null)
			{
				mDirectionWheelCollider.gameObject.SendMessage("OnPress", false);
			}
			if (mJumpButtonCollider != null)
			{
				mJumpButtonCollider.gameObject.SendMessage("OnPress", false);
			}
			if (mAttackButtonCollider != null)
			{
				mAttackButtonCollider.gameObject.SendMessage("OnPress", false);
			}
		}
		// The loop above re-enables every collider, including the wheel and the
		// two buttons we hid. Put the hidden state back before the next frame,
		// so a dialog, cinematic or resume cannot leave them clickable.
		HudControls.Enforce();
	}

	private void PlayerDead()
	{
		if (ShowTimer)
		{
			StopTimer();
		}
	}

	public void StopTimer()
	{
		if (ShowTimer)
		{
			if (mTimerLabel.text == string.Empty)
			{
				mTimerLabel.text = "0:00";
			}
			StopJob(mTimerJobId);
		}
	}

	public void RestartTimer()
	{
		if (ShowTimer || CountTimeUpwards || CountTimeDownwards)
		{
			if (ShowTimer)
			{
				string timerString = GetTimerString();
				mTimerLabel.text = timerString;
			}
			StopJob(mTimerJobId);
			mTimerJobId = StartJob(UpdateTimer());
		}
	}

	public void ShowBossHealth()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("BossHealthBarContainer");
		gameObject.animation.Play("BossHealthShow");
	}

	public void HideBossHealth()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("BossHealthBarContainer");
		gameObject.animation.Play("BossHealthHide");
	}

	private void Update()
	{
		// Keep the hidden touch HUD hidden even after the game re-enables every
		// collider (dialogs, cinematics, pause/resume).
		HudControls.Enforce();
		UpdateDesktopCursor();
		if (PadMenuButton.Pressed())
		{
			Collider component = mPauseButton.GetComponent<Collider>();
			if (component != null && component.enabled)
			{
				PauseButtonOnClick(base.gameObject);
			}
		}
	}

	// A desktop player moves Frank with the keyboard or pad, so the OS pointer
	// has nothing to point at during a level. It is only brought back where a
	// mouse can actually be used: a dialog, the pause menu (Time.timeScale is
	// 0 while it is up, including a focus-loss pause) and the death screens.
	private void UpdateDesktopCursor()
	{
		if (Application.platform != RuntimePlatform.WindowsPlayer)
		{
			return;
		}
		bool show = Time.timeScale <= 0f;
		if (DeathMenu != null && DeathMenu.activeSelf)
		{
			show = true;
		}
		if (!show && mDialogBoxes != null)
		{
			for (int i = 0; i < mDialogBoxes.Length; i++)
			{
				if (mDialogBoxes[i] != null && mDialogBoxes[i].activeSelf)
				{
					show = true;
					break;
				}
			}
		}
		Screen.showCursor = show;
	}

	// Leaving the level destroys this object; make sure the pointer is back for
	// the main menu, bindings and options pages.
	private void OnDestroy()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			Screen.showCursor = true;
		}
	}
}
