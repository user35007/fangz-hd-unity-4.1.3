using System.Collections;
using UnityEngine;

public class CinematicEnterCastleRoom : CinematicScene
{
	public Vector3 Pos;

	private InGameGUIViewController mInGameGUIViewController;

	private int mPlayerLayer;

	private int mEnemyLayer;

	private long mSceneJobId;

	private long mFadeSoundJobId;

	private new void Start()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mActorCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		mEnemyLayer = LayerMask.NameToLayer("Enemies");
		mPlayerLayer = mPlayer.gameObject.layer;
	}

	public override void Scene()
	{
		mPlayer.MakePlayerUnhittable();
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, true);
		mSceneJobId = StartJob(SceneCo());
	}

	private IEnumerator SceneCo()
	{
		while (!mPlayer.CanBeAttacked())
		{
			yield return null;
		}
		mPlayer.FadeOut(4f);
		yield return new WaitForSeconds(0.5f);
		God.Instance.FadeOut(1f);
		yield return new WaitForSeconds(1.1f);
		mPlayer.Position = Pos;
		CheckpointManager.Instance.SetPlayerInitialPosition(Pos);
		CheckpointManager.Instance.SetCameraInitialMinX(10044.77f);
		mActorCamera.SetNewCamValues(10044.77f, 10050.38f, 9.7f, 3.244509f, 7.217942f, 10.14801f, 6.879807f, 10.50047f, 7.293221f, 10.07097f);
		yield return new WaitForSeconds(0.5f);
		God.Instance.FadeIn(1f);
		mPlayer.FadeIn(4f);
		yield return new WaitForSeconds(0.5f);
		mInGameGUIViewController.ActivateControls(true);
		mPlayer.MakePlayerHittable();
		mPlayer.DontAnswerToInput = false;
	}

	public override void Cleanup()
	{
		StopJob(mSceneJobId);
		StopJob(mFadeSoundJobId);
		mPlayer.MakePlayerHittable();
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
		AudioController.SetGlobalVolume(1f);
		mPlayer.ResetPlayer();
		mPlayer.StopArrowMovement();
		mInGameGUIViewController.ActivateControls(true);
		mPlayer.DontAnswerToInput = false;
	}
}
