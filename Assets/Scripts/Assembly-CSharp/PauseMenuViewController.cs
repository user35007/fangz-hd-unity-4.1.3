using System;
using System.Collections;
using UnityEngine;

public class PauseMenuViewController : MonoBehaviour
{
	public float FourButtonsPanelY = -50f;

	public float ThreeButtonsPanelY;

	public float TwoButtonsPanelY = 50f;

	public bool ActivateResume = true;

	public bool ActivateRestart = true;

	public bool ActivateReplayLevel = true;

	public bool ActivateQuit = true;

	public GameObject ResumeButton;

	public GameObject RestartButton;

	public GameObject ReplayLevelButton;

	public GameObject QuitButton;

	public GameObject LoadingUIIn;

	public InGameGUIViewController InGameGUI;

	public Action RestartCallback;

	private FadeScreen mPauseFadeScreen;

	private float mShownTime = -1f;

	public Transform ButtonsPanel;

	public void Initialize()
	{
		int num = 0;
		if (ActivateResume)
		{
			num++;
		}
		else
		{
			UnityEngine.Object.Destroy(ResumeButton);
		}
		if (ActivateRestart)
		{
			num++;
		}
		else
		{
			UnityEngine.Object.Destroy(RestartButton);
		}
		if (ActivateReplayLevel)
		{
			num++;
		}
		else
		{
			UnityEngine.Object.Destroy(ReplayLevelButton);
		}
		if (ActivateQuit)
		{
			num++;
		}
		else
		{
			UnityEngine.Object.Destroy(QuitButton);
		}
		float y = 0f;
		switch (num)
		{
		case 2:
			y = 50f;
			break;
		case 3:
			y = 0f;
			break;
		case 4:
			y = -50f;
			break;
		default:
			Debug.LogWarning("DeathMenu: Between 2 and 4 buttons should be active.");
			break;
		}
		ButtonsPanel.localPosition = new Vector3(ButtonsPanel.localPosition.x, y, ButtonsPanel.localPosition.z);
		float num2 = 200f;
		switch (num)
		{
		case 2:
			num2 = 0f;
			break;
		case 3:
			num2 = 100f;
			break;
		case 4:
			num2 = 200f;
			break;
		default:
			Debug.LogWarning("DeathMenu: Between 2 and 4 buttons should be active.");
			break;
		}
		if (ActivateResume)
		{
			Vector3 localPosition = ResumeButton.transform.localPosition;
			localPosition.y = num2;
			ResumeButton.transform.localPosition = localPosition;
			num2 -= 100f;
		}
		if (ActivateRestart)
		{
			Vector3 localPosition2 = RestartButton.transform.localPosition;
			localPosition2.y = num2;
			RestartButton.transform.localPosition = localPosition2;
			num2 -= 100f;
		}
		if (ActivateReplayLevel)
		{
			Vector3 localPosition3 = ReplayLevelButton.transform.localPosition;
			localPosition3.y = num2;
			ReplayLevelButton.transform.localPosition = localPosition3;
			num2 -= 100f;
		}
		if (ActivateQuit)
		{
			Vector3 localPosition4 = QuitButton.transform.localPosition;
			localPosition4.y = num2;
			QuitButton.transform.localPosition = localPosition4;
			num2 -= 100f;
		}
		if (RestartButton != null)
		{
			UIEventListener uIEventListener = UIEventListener.Get(RestartButton);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(RestartButtonPress));
		}
		if (ReplayLevelButton != null)
		{
			UIEventListener uIEventListener2 = UIEventListener.Get(ReplayLevelButton);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(ReplayLevelButtonPress));
		}
		if (ResumeButton != null)
		{
			UIEventListener uIEventListener3 = UIEventListener.Get(ResumeButton);
			uIEventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener3.onClick, new UIEventListener.VoidDelegate(ResumeButtonPress));
		}
		if (QuitButton != null)
		{
			UIEventListener uIEventListener4 = UIEventListener.Get(QuitButton);
			uIEventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener4.onClick, new UIEventListener.VoidDelegate(QuitButtonPress));
		}
		mPauseFadeScreen = base.gameObject.GetComponent<FadeScreen>();
		mPauseFadeScreen.FadePanel.GetComponent<UIPanel>().alpha = 0f;
		if (mPauseFadeScreen.ExtraFadePanel != null)
		{
			mPauseFadeScreen.ExtraFadePanel.GetComponent<UIPanel>().alpha = 0f;
		}
	}

	public void Show()
	{
		mPauseFadeScreen.FadeIn();
		ActivateButtons(true);
		mShownTime = Time.realtimeSinceStartup;
	}

	private void ResumeButtonPress(GameObject go)
	{
		mPauseFadeScreen.FadeOut(false, AfterFadeOut);
		ActivateButtons(false);
	}

	private void ReplayLevelButtonPress(GameObject go)
	{
		ActivateButtons(false);
		LoadingUIIn.GetComponent<FadeScreen>().TimeIndependent = true;
		LoadingUIIn.GetComponent<FadeScreen>().AlphaSpeed = 3f;
		LoadingUIIn.SetActive(true);
		StartCoroutine(SoundSwitch.FadeSoundCo(0.5f));
		StartCoroutine(ReplayLevel());
	}

	private void RestartButtonPress(GameObject go)
	{
		mPauseFadeScreen.FadeOut(false, AfterFadeOutRestart);
		AudioController.UnpauseAll();
		AudioController.StopAll();
		ActivateButtons(false);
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

	public void AfterFadeOutRestart()
	{
		GUIManager.Instance.ActivateControls("Ingame GUI", true);
	}

	private void ActivateButtons(bool activate)
	{
		ResumeButton.GetComponent<Collider>().enabled = activate;
		QuitButton.GetComponent<Collider>().enabled = activate;
	}

	private void QuitButtonPress(GameObject go)
	{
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
		DataManager.Instance.LastSubLevelPlayed = -1;
		DataManager.Instance.SaveGame();
		yield return new WaitForSeconds(0.1f);
		God.Instance.LoadLevel("MainMenu");
	}

	private IEnumerator ReplayLevel()
	{
		InGameGUI.LoadingAboutToBegin();
		int level = DataManager.Instance.LastLevelPlayed;
		float lastTime = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - lastTime < 0.6f)
		{
			yield return null;
		}
		Time.timeScale = 1f;
		DataManager.Instance.SaveGame();
		yield return new WaitForSeconds(0.1f);
		CheckpointManager.Instance.ReturnToInitialPosition();
		God.Instance.LoadLevel("level" + level + ".0");
	}

	// Escape is the keyboard equivalent of the pad's Back button (button 7).
	// The pause menu is the only menu where B also works: there it resumes the
	// level. Everywhere else B stays attack / dialog-skip, and Back/Start or
	// Escape are the way out.
	private void Update()
	{
		if (!PadMenuButton.PressedToResume())
		{
			return;
		}
		if (Time.realtimeSinceStartup - mShownTime < 0.4f)
		{
			// Ignore the very key press that opened the menu this frame.
			return;
		}
		if (ResumeButton != null)
		{
			Collider component = ResumeButton.GetComponent<Collider>();
			if (component != null && component.enabled)
			{
				ResumeButtonPress(base.gameObject);
			}
		}
	}
}
