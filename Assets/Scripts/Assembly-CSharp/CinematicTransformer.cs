using System.Collections;
using UnityEngine;

public class CinematicTransformer : CinematicScene
{
	public Vector3 Pos;

	public bool UseX = true;

	public bool UseY = true;

	public bool UseZ = true;

	private InGameGUIViewController mInGameGUIViewController;

	private Transformer mTransformer;

	public ManagedEnemyType[] EnemyTypes;

	public float DifficultyFactor = 1f;

	public float ChanceOfCollectable = 0.4f;

	public float ChanceOfAmmoCollectable = 0.1f;

	public float ChanceOfValuableCollectable = 0.6f;

	public int TotalNumEnemies = 1;

	public int SimultaneousEnemies = 1;

	public DialogBox DialogBox1;

	private bool mPlayerReachedPos;

	private bool mDialogBox1End;

	private ActorCamera mCamera;

	private long mSceneJobId;

	private new void Start()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		DidDialog = false;
	}

	public override void Scene()
	{
		if (!DidDialog)
		{
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 0.5f;
			mCamera.SetCameraState(ActorCameraState.ZoomOutFollowingPlayer);
			mCamera.FollowPlayerYOffset = -0.35f;
		}
		mPlayerReachedPos = false;
		mDialogBox1End = false;
		EnemyManagementSystem.Instance.Enemies = EnemyTypes;
		EnemyManagementSystem.Instance.AllEnemiesDeadCallBack = AllEnemiesDeadCallBack;
		EnemyManagementSystem.Instance.DifficultyFactor = DifficultyFactor;
		EnemyManagementSystem.Instance.ChanceOfCollectable = ChanceOfCollectable;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(TotalNumEnemies, SimultaneousEnemies);
		Vector3 pos = default(Vector3);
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
		GameObject.FindGameObjectWithTag("BossHealthBar").GetComponent<UIFilledSprite>().fillAmount = 1f;
		mSceneJobId = StartJob(SceneCo(pos));
	}

	private void PlayerReachedPos()
	{
		mPlayerReachedPos = true;
	}

	private void DialogBox1End()
	{
		mDialogBox1End = true;
	}

	private IEnumerator SceneCo(Vector3 pos)
	{
		if (!DidDialog)
		{
			while (!mPlayer.CanBeAttacked())
			{
				yield return null;
			}
			mPlayer.MoveTo(pos, PlayerReachedPos);
			mTransformer = null;
			while (mTransformer == null)
			{
				mTransformer = (Transformer)EnemyManagementSystem.Instance.PutEnemyOnScreen(0, Pos + new Vector3(2.8f, 0f, 0f));
				yield return null;
			}
			mTransformer.PlayPreJoinIdleAnim();
			while (!mPlayerReachedPos)
			{
				yield return null;
			}
			mCamera.FollowPlayerSecondsOfInterpolation = 1.5f;
			mCamera.FollowPlayerXOffset = 1.7f;
			mCamera.ZoomOutFollowPlayerXOffset = 1.7f;
			mInGameGUIViewController.ShowBossHealth();
			DialogBox1.gameObject.SetActive(true);
			DialogBox1.RegisterExitCallback(DialogBox1End);
			DialogBox1.Show();
			while (!mDialogBox1End)
			{
				yield return null;
			}
			mCamera.SetTempRestriction(10217.07f, 10220f);
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
			mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
			mCamera.FollowPlayerXOffset = 0.3f;
			mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
			mCamera.FollowPlayerYOffset = 0f;
			mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
			mInGameGUIViewController.RestartTimer();
			mPlayer.DontAnswerToInput = false;
			mPlayer.StopArrowMovement();
			mInGameGUIViewController.ActivateControls(true);
			mPlayer.DontAnswerToInput = false;
			DidDialog = true;
		}
		else
		{
			mTransformer = null;
			while (mTransformer == null)
			{
				mTransformer = (Transformer)EnemyManagementSystem.Instance.PutEnemyOnScreen(0, Pos + new Vector3(2.8f, 0f, 0f));
				yield return null;
			}
			mTransformer.DeactivateColliders();
			mTransformer.PlayPreJoinIdleAnim();
			while (mPlayer.Position.x < pos.x)
			{
				yield return null;
			}
			mCamera.SetTempRestriction(10217.07f, 10220f);
			mInGameGUIViewController.ShowBossHealth();
		}
		mTransformer.ActivateColliders();
		yield return StartCoroutine(StartJobAsCoroutine(mTransformer.JoinAnimation()));
		mTransformer.Initialize();
	}

	private void AllEnemiesDeadCallBack()
	{
	}

	public override void Cleanup()
	{
		AudioController.Stop("TransformerWhoosh");
		AudioController.Stop("FlightLoop");
		DialogBox1.MBLabel.GetComponent<UILabel>().text = string.Empty;
		DialogBox1.gameObject.SetActive(false);
		StopJob(mSceneJobId);
		GameObject gameObject = GameObject.FindGameObjectWithTag("BossHealthBarContainer");
		gameObject.animation.Play("BossHealthReset");
		mPlayer.ResetPlayer();
		mPlayer.FadeIn(10f);
		mTransformer.Cleanup();
		mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
		mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
		mCamera.FollowPlayerXOffset = 0.3f;
		mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
		mCamera.FollowPlayerYOffset = 0f;
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
		mInGameGUIViewController.ActivateControls(true);
		mPlayer.DontAnswerToInput = false;
	}
}
