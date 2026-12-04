using System.Collections;
using UnityEngine;

public class CinematicPlayerRunToSubway : CinematicScene
{
	public SubwayWithDoors Subway;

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
		mPlayer.StopArrowMovement();
		Transform transform = Subway.transform.parent.transform;
		transform.position = new Vector3(mPlayer.Position.x - 7f, transform.position.y, transform.position.z);
		Subway.StopTrain(TrainStopped);
	}

	private Vector3 GetClosestSubwayDoor()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("SubwayDoorWaypoint");
		Vector3 result = Vector3.zero;
		float num = float.MaxValue;
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			float num2 = Mathf.Abs(mPlayer.Position.x - gameObject.transform.position.x);
			if (num2 < num)
			{
				num = num2;
				result = new Vector3(gameObject.transform.position.x, mPlayer.Position.y, EnemyManagementSystem.Instance.LevelMaxZ);
			}
		}
		return result;
	}

	private void TrainStopped()
	{
		Vector3 closestSubwayDoor = GetClosestSubwayDoor();
		if (DontMoveCamera)
		{
			mActorCameraGO.GetComponent<ActorCamera>().enabled = false;
		}
		mInGameGUIViewController.ActivateControls(false);
		mPlayer.DontAnswerToInput = true;
		mPlayer.MakePlayerUnhittable();
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, true);
		mSceneJobId = StartJob(SceneCo(closestSubwayDoor));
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
			yield return StartCoroutine(StartJobAsCoroutine(WaitUntilDistance(pos, 2f)));
			mFadeSoundJobId = StartJob(SoundSwitch.FadeSoundCo(TimeToLoad + 2f));
			yield return new WaitForSeconds(TimeToLoad);
		}
		else
		{
			mPlayer.MoveTo(pos, ArrivedCallback);
			yield return StartCoroutine(StartJobAsCoroutine(WaitUntilDistance(pos, 2f)));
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
		mArrivedAtPosition = false;
		StopJob(mSceneJobId);
		StopJob(mFadeSoundJobId);
		if (!mGoingToLoad)
		{
			mPlayer.MakePlayerHittable();
			Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
			AudioController.SetGlobalVolume(1f);
			mInGameGUIViewController.ActivateControls(true);
			mPlayer.DontAnswerToInput = false;
			mPlayer.FadeIn(10f);
		}
		Subway.Cleanup();
	}
}
