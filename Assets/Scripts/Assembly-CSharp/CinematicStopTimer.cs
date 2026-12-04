using UnityEngine;

public class CinematicStopTimer : CinematicScene
{
	private InGameGUIViewController mInGameGUIViewController;

	public string TimerText;

	public override void Scene()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mInGameGUIViewController.StopTimer();
		if (TimerText != string.Empty)
		{
			mInGameGUIViewController.SetTimerText(TimerText);
		}
		mPlayer.DontAnswerToInput = false;
		mInGameGUIViewController.ActivateControls(true);
	}

	public override void Cleanup()
	{
	}
}
