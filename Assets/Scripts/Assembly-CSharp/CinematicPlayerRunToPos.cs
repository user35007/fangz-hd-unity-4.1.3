using System.Collections;
using UnityEngine;

public class CinematicPlayerRunToPos : CinematicScene
{
	public Vector3 Pos;

	public bool UseX = true;

	public bool UseY = true;

	public bool UseZ = true;

	public Vector3 IncPos;

	public bool UseIncPos;

	public GameObject LoadingUIIn;

	public float TimeToLoad = 3.5f;

	public string LevelToLoad;

	public bool FadeOutPlayerWhenArriving;

	public bool GoToMapScreen;

	public bool DontMoveCamera;

	private bool mArrivedAtPosition;

	private InGameGUIViewController mInGameGUIViewController;

	private GameObject mActorCameraGO;

	private int mPlayerLayer;

	private int mEnemyLayer;

	private long mSceneJobId;

	private long mFadeSoundJobId;

	public bool WaitTillNearDestinationToFadeMusic = true;

	private bool mGoingToLoad;

	private new void Start()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mActorCameraGO = GameObject.FindGameObjectWithTag("Actor Camera");
		mEnemyLayer = LayerMask.NameToLayer("Enemies");
		mPlayerLayer = mPlayer.gameObject.layer;
	}

	public override void Scene()
	{
		mGoingToLoad = false;
		mPlayer.MakePlayerUnhittable();
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, true);
		Vector3 pos = default(Vector3);
		if (!UseIncPos)
		{
			if (UseX)
			{
				pos.x = Pos.x;
			}
			else
			{
				pos.x = mPlayer.Position.x;
			}
			if (UseY)
			{
				pos.y = Pos.y;
			}
			else
			{
				pos.y = mPlayer.Position.y;
			}
			if (UseZ)
			{
				pos.z = Pos.z;
			}
			else
			{
				pos.z = mPlayer.Position.z;
			}
		}
		else
		{
			pos = mPlayer.Position + IncPos * mPlayer.transform.localScale.x * -1f;
		}
		if (DontMoveCamera)
		{
			mActorCameraGO.GetComponent<ActorCamera>().enabled = false;
		}
		mSceneJobId = StartJob(SceneCo(pos));
	}

	private IEnumerator WaitUntilDistance(Vector3 pos, float distance)
	{
		while (Vector3.Distance(mPlayer.Position, pos) > distance)
		{
			yield return new WaitForSeconds(0.1f);
		}
	}

	private IEnumerator SceneCo(Vector3 pos)
	{
		while (!mPlayer.CanBeAttacked())
		{
			yield return null;
		}
		if (mInGameGUIViewController.LevelTime > 0 && mInGameGUIViewController.LevelTime < 10 && !DataManager.Instance.JustInTime && DataManager.Instance.LastLevelPlayed != 2)
		{
			DataManager.Instance.JustInTime = true;
			DataManager.Instance.EarnAchievement("grp.JustInTime", 100.0);
		}
		if (mInGameGUIViewController.LevelTime == 0 && !DataManager.Instance.Overtime && DataManager.Instance.LastLevelPlayed != 2)
		{
			DataManager.Instance.Overtime = true;
			DataManager.Instance.EarnAchievement("grp.Overtime", 100.0);
		}
		if (!FadeOutPlayerWhenArriving)
		{
			mPlayer.MoveTo(pos, null);
			if (WaitTillNearDestinationToFadeMusic)
			{
				yield return StartCoroutine(StartJobAsCoroutine(WaitUntilDistance(pos, 2f)));
			}
			mFadeSoundJobId = StartJob(SoundSwitch.FadeSoundCo(TimeToLoad + 2f));
			yield return new WaitForSeconds(TimeToLoad);
		}
		else
		{
			mPlayer.MoveTo(pos, ArrivedCallback);
			if (WaitTillNearDestinationToFadeMusic)
			{
				yield return StartCoroutine(StartJobAsCoroutine(WaitUntilDistance(pos, 2f)));
			}
			float lastTime = Time.time;
			mFadeSoundJobId = StartJob(SoundSwitch.FadeSoundCo(TimeToLoad + 2f));
			while (!mArrivedAtPosition)
			{
				yield return null;
			}
			if (Time.time < lastTime + TimeToLoad)
			{
				yield return new WaitForSeconds(lastTime + TimeToLoad - Time.time);
			}
		}
		mInGameGUIViewController.LoadingAboutToBegin();
		mGoingToLoad = true;
		yield return null;
		LoadingUIIn.SetActive(true);
		yield return new WaitForSeconds(2.5f);
		if (GoToMapScreen)
		{
			DataManager.Instance.SetCampaignHighscore(DataManager.Instance.LastLevelPlayed, DataManager.Instance.Score);
			if (DataManager.Instance.LastLevelPlayed == DataManager.Instance.MaxLevelUnlocked)
			{
				DataManager.Instance.MaxLevelUnlocked++;
			}
			DataManager.Instance.StartMainMenuInMap = true;
			MonoBehaviour.print("Saving game");
			DataManager.Instance.SaveGame();
		}
		God.Instance.LoadLevel(LevelToLoad);
	}

	private void ArrivedCallback()
	{
		mPlayer.FadeOut(2f);
		mArrivedAtPosition = true;
	}

	public override void Cleanup()
	{
		StopJob(mSceneJobId);
		StopJob(mFadeSoundJobId);
		if (!mGoingToLoad)
		{
			mPlayer.MakePlayerHittable();
			Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
			AudioController.SetGlobalVolume(1f);
			mPlayer.ResetPlayer();
			mPlayer.FadeIn(10f);
			mInGameGUIViewController.ActivateControls(true);
			mPlayer.DontAnswerToInput = false;
		}
	}
}
