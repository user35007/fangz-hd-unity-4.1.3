using System;
using System.Collections;
using UnityEngine;

public class DeathMenuSurvivalViewController : Entity
{
	public GameObject RestartButton;

	public GameObject QuitButton;

	public GameObject LoadingUIIn;

	public InGameGUIViewController InGameGUI;

	private FadeScreen mPauseFadeScreen;

	public Action RestartCallback;

	public Transform ButtonsPanel;

	public GameObject ScoreLabelContainer;

	public GameObject ScoreContainer;

	public GameObject KillsContainer;

	public GameObject GoldContainer;

	public GameObject TimeCoinsContainer;

	public GameObject HighscoreContainer;

	public GameObject HighscoreLabelContainer;

	public UILabel ScoreLabelLabel;

	public UILabel ScoreLabel;

	public UILabel KillsLabel;

	public UILabel GoldLabel;

	public UILabel TimeCoinsLabel;

	public UILabel HighscoreLabel;

	public GameObject YellowSparksPrefab;

	public GameObject BlueSparksPrefab;

	private long mTimeCoinsJobId;

	private long mSparksJobId;

	private AudioObject mAO;

	public void Show()
	{
		if (DataManager.Instance.SetSurvivalHighscore(DataManager.Instance.LastLevelPlayed, DataManager.Instance.Score))
		{
			HighscoreContainer.SetActive(false);
			HighscoreLabelContainer.SetActive(false);
			ScoreLabelLabel.text = "NEW HIGHSCORE!";
			mSparksJobId = StartJob(Sparks());
		}
		else
		{
			ScoreLabelLabel.text = "SCORE";
			HighscoreContainer.SetActive(true);
			HighscoreLabelContainer.SetActive(true);
			HighscoreLabel.text = DataManager.Instance.GetSurvivalHighScore(DataManager.Instance.LastLevelPlayed).ToString("D8");
		}
		DataManager.Instance.NumberOfCoins += InGameGUI.LevelTime / 2;
		ScoreLabel.text = DataManager.Instance.Score.ToString("D8");
		KillsLabel.text = DataManager.Instance.Kills.ToString("D6");
		GoldLabel.text = DataManager.Instance.Gold.ToString("D6");
		mTimeCoinsJobId = StartJob(AddCoinsFromTime());
		mPauseFadeScreen.FadeIn();
		ActivateButtons(true);
	}

	private IEnumerator AddCoinsFromTime()
	{
		int timeCoins = 0;
		int everyTen = 0;
		while (InGameGUI.LevelTime != 0)
		{
			InGameGUI.LevelTime--;
			InGameGUI.UpdateTimerLabel();
			if (InGameGUI.LevelTime == 0)
			{
				break;
			}
			yield return new WaitForSeconds(0.0125f);
			InGameGUI.LevelTime--;
			InGameGUI.UpdateTimerLabel();
			if (InGameGUI.LevelTime == 0)
			{
				break;
			}
			mAO = AudioController.Play("TimeCoin");
			if (everyTen == 10)
			{
				if (mAO.subItem.PitchShift < 24f)
				{
					mAO.subItem.PitchShift++;
				}
				everyTen = 0;
			}
			everyTen++;
			timeCoins++;
			TimeCoinsLabel.text = timeCoins.ToString("D4");
			yield return new WaitForSeconds(0.0125f);
		}
		if (mAO != null)
		{
			mAO.subItem.PitchShift = 0f;
		}
		AudioController.Play("CashRegister");
	}

	private IEnumerator Sparks()
	{
		int num = Random.Range(8, 16);
		for (int i = 0; i < num; i++)
		{
			UnityEngine.Object.Instantiate(YellowSparksPrefab, ScoreLabelContainer.transform.position + new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(-0.4f, 0f), 0f), Quaternion.identity);
			if (Random.Range(0, 2) < 1)
			{
				UnityEngine.Object.Instantiate(BlueSparksPrefab, ScoreLabelContainer.transform.position + new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(-0.4f, 0f), 0f), Quaternion.identity);
			}
			yield return new WaitForSeconds(0.1f);
		}
	}

	public void Initialize()
	{
		if (RestartButton != null)
		{
			UIEventListener uIEventListener = UIEventListener.Get(RestartButton);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(RestartButtonPress));
		}
		if (QuitButton != null)
		{
			UIEventListener uIEventListener2 = UIEventListener.Get(QuitButton);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(QuitButtonPress));
		}
		mPauseFadeScreen = base.gameObject.GetComponent<FadeScreen>();
		mPauseFadeScreen.FadePanel.GetComponent<UIPanel>().alpha = 0f;
		if (mPauseFadeScreen.ExtraFadePanel != null)
		{
			mPauseFadeScreen.ExtraFadePanel.GetComponent<UIPanel>().alpha = 0f;
		}
		if (ScoreContainer != null)
		{
			ScoreLabel = ScoreContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (HighscoreContainer != null)
		{
			HighscoreLabel = HighscoreContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (ScoreLabelContainer != null)
		{
			ScoreLabelLabel = ScoreLabelContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (KillsContainer != null)
		{
			KillsLabel = KillsContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (GoldContainer != null)
		{
			GoldLabel = GoldContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		if (TimeCoinsContainer != null)
		{
			TimeCoinsLabel = TimeCoinsContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		InGameGUI = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
	}

	private void RestartButtonPress(GameObject go)
	{
		StopJob(mTimeCoinsJobId);
		StopJob(mSparksJobId);
		if (mAO != null)
		{
			mAO.subItem.PitchShift = 0f;
		}
		DataManager.Instance.Kills = 0;
		DataManager.Instance.Gold = 0;
		if (DataManager.Instance.MusicOn)
		{
			AudioController.Stop(SoundSwitch.Instance.Music);
		}
		mPauseFadeScreen.FadeOut(false, AfterFadeOut);
		ActivateButtons(false);
		CheckpointManager.Instance.DontResetXPAndCoins = true;
		CheckpointManager.Instance.ReturnToInitialPosition();
		if (RestartCallback != null)
		{
			RestartCallback();
		}
	}

	public void AfterFadeOut()
	{
		AudioController.UnpauseAll();
		GUIManager.Instance.ActivateControls("Ingame GUI", true);
	}

	private void ActivateButtons(bool activate)
	{
		if (RestartButton != null)
		{
			RestartButton.GetComponent<Collider>().enabled = activate;
		}
		if (QuitButton != null)
		{
			QuitButton.GetComponent<Collider>().enabled = activate;
		}
	}

	private void QuitButtonPress(GameObject go)
	{
		StopJob(mTimeCoinsJobId);
		StopJob(mSparksJobId);
		if (mAO != null)
		{
			mAO.subItem.PitchShift = 0f;
		}
		DataManager.Instance.Kills = 0;
		DataManager.Instance.Gold = 0;
		ActivateButtons(false);
		LoadingUIIn.GetComponent<FadeScreen>().TimeIndependent = true;
		LoadingUIIn.GetComponent<FadeScreen>().AlphaSpeed = 3f;
		LoadingUIIn.SetActive(true);
		StartCoroutine(SoundSwitch.FadeSoundCo(0.5f));
		StartCoroutine(LoadMainMenu());
	}

	private IEnumerator LoadMainMenu()
	{
		InGameGUI.LoadingAboutToBegin();
		int level = DataManager.Instance.LastLevelPlayed;
		int sublevel = DataManager.Instance.LastSubLevelPlayed;
		float lastTime = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - lastTime < 0.6f)
		{
			yield return null;
		}
		Time.timeScale = 1f;
		yield return new WaitForSeconds(0.1f);
		DataManager.Instance.SaveGame();
		God.Instance.LoadLevel("MainMenu");
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			QuitButtonPress(base.gameObject);
		}
	}
}
