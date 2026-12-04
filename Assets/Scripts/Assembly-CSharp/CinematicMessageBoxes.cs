using System.Collections;
using UnityEngine;

public class CinematicMessageBoxes : CinematicScene
{
	private InGameGUIViewController mInGameGUIViewController;

	public GameObject[] MessageBoxes;

	public float Delay = 1f;

	public bool StartMusicAfterMessageBoxes;

	private bool mMessageBoxEnd;

	private long mSceneCoJobId;

	public override void Scene()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mPlayer.DontAnswerToInput = true;
		mMessageBoxEnd = false;
		mSceneCoJobId = StartJob(SceneCo());
	}

	private void MessageBoxEnd()
	{
		mMessageBoxEnd = true;
	}

	private IEnumerator SceneCo()
	{
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mInGameGUIViewController.StopTimer();
		yield return new WaitForSeconds(Delay);
		for (int i = 0; i < MessageBoxes.Length; i++)
		{
			MessageBoxes[i].gameObject.SetActive(true);
			MessageBoxes[i].GetComponent<MessageBox>().Show();
			MessageBoxes[i].GetComponent<MessageBox>().RegisterExitCallback(MessageBoxEnd);
			while (!mMessageBoxEnd)
			{
				yield return null;
			}
			mMessageBoxEnd = false;
		}
		mInGameGUIViewController.RestartTimer();
		mPlayer.DontAnswerToInput = false;
		mInGameGUIViewController.ActivateControls(true);
		if (StartMusicAfterMessageBoxes && DataManager.Instance.MusicOn)
		{
			AudioController.Play(SoundSwitch.Instance.Music);
		}
	}

	public override void Cleanup()
	{
		StopJob(mSceneCoJobId);
		for (int i = 0; i < MessageBoxes.Length; i++)
		{
			MessageBoxes[i].GetComponent<MessageBox>().Cleanup();
			MessageBoxes[i].gameObject.SetActive(false);
		}
		mInGameGUIViewController.RestartTimer();
		mPlayer.DontAnswerToInput = false;
		mInGameGUIViewController.ActivateControls(true);
	}
}
