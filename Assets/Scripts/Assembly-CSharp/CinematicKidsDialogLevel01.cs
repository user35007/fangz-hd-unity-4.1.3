using System.Collections;
using UnityEngine;

public class CinematicKidsDialogLevel01 : CinematicScene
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

	public int TotalNumEnemies = 20;

	public int SimultaneousEnemies = 4;

	public DialogBox DialogBox1;

	public DialogBox DialogBox2;

	private bool mPlayerReachedPos;

	private bool mThrowerReachedPos;

	private bool mDialogBox1End;

	private bool mDialogBox2End;

	private bool mLastValfReachedPos;

	private ActorCamera mCamera;

	private ActorCameraState mCameraState;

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
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 0.2f;
			mCamera.SetCameraState(ActorCameraState.ZoomOutFollowingPlayer);
			mCamera.FollowPlayerYOffset = -0.35f;
			CheckpointManager.Instance.CurrentCinematicScene = this;
			mCameraState = mCamera.GetCameraState();
			mCamera.SetCameraState(ActorCameraState.ZoomOutFollowingPlayer);
		}
		mPlayerReachedPos = false;
		mThrowerReachedPos = false;
		mDialogBox1End = false;
		mDialogBox2End = false;
		mLastValfReachedPos = false;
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
		mSceneJobId = StartJob(SceneCo(pos));
	}

	private void PlayerReachedPos()
	{
		mPlayerReachedPos = true;
	}

	private void ThrowerReachedPos()
	{
		mThrowerReachedPos = true;
	}

	private void DialogBox1End()
	{
		mDialogBox1End = true;
	}

	private void DialogBox2End()
	{
		mDialogBox2End = true;
	}

	private void LastValfReachedPos()
	{
		mLastValfReachedPos = true;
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
			while (!mPlayerReachedPos)
			{
				yield return null;
			}
			mCamera.FollowPlayerSecondsOfInterpolation = 1.5f;
			mCamera.FollowPlayerXOffset = 1.3f;
			mCamera.ZoomOutFollowPlayerXOffset = 1.3f;
			Enemy thrower = null;
			while (thrower == null)
			{
				thrower = EnemyManagementSystem.Instance.PutEnemyOnScreen(0, Pos + new Vector3(5f, 0f, 0f));
				yield return null;
			}
			thrower.MoveTo(Pos + new Vector3(1.8f, 0f, 0f), ThrowerReachedPos);
			while (!mThrowerReachedPos)
			{
				yield return null;
			}
			DialogBox1.gameObject.SetActive(true);
			DialogBox1.RegisterExitCallback(DialogBox1End);
			DialogBox1.Show();
			while (!mDialogBox1End)
			{
				yield return null;
			}
			Enemy valf1 = EnemyManagementSystem.Instance.PutEnemyOnScreen(1, Pos + new Vector3(5f, 0f, 0.7f));
			valf1.MoveTo(Pos + new Vector3(1.4f, 0f, 0.7f), null);
			yield return new WaitForSeconds(1f);
			Enemy valf2 = EnemyManagementSystem.Instance.PutEnemyOnScreen(2, Pos + new Vector3(5f, 0f, -0.4f));
			valf2.MoveTo(Pos + new Vector3(1.2f, 0f, -0.4f), null);
			yield return new WaitForSeconds(1f);
			Enemy valf3 = EnemyManagementSystem.Instance.PutEnemyOnScreen(2, Pos + new Vector3(5f, 0f, 0.3f));
			valf3.MoveTo(Pos + new Vector3(1f, 0f, 0.3f), LastValfReachedPos);
			while (!mLastValfReachedPos)
			{
				yield return null;
			}
			DialogBox2.gameObject.SetActive(true);
			DialogBox2.RegisterExitCallback(DialogBox2End);
			DialogBox2.Show();
			while (!mDialogBox2End)
			{
				yield return null;
			}
			mInGameGUIViewController.RestartTimer();
			mInGameGUIViewController.ActivateControls(true);
			mPlayer.DontAnswerToInput = false;
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
			mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
			mCamera.FollowPlayerXOffset = 0.3f;
			mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
			mCamera.FollowPlayerYOffset = 0f;
			mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
			yield return new WaitForSeconds(1f);
			DidDialog = true;
		}
		else
		{
			while (mPlayer.Position.x < pos.x)
			{
				yield return null;
			}
		}
		EnemyManagementSystem.Instance.ActivateOnScreenEnemies();
	}

	public override void Cleanup()
	{
		DialogBox1.MBLabel.GetComponent<UILabel>().text = string.Empty;
		DialogBox1.gameObject.SetActive(false);
		DialogBox2.MBLabel.GetComponent<UILabel>().text = string.Empty;
		DialogBox2.gameObject.SetActive(false);
		StopJob(mSceneJobId);
		mInGameGUIViewController.ActivateControls(true);
		mPlayer.DontAnswerToInput = false;
		mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
		mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
		mCamera.FollowPlayerXOffset = 0.3f;
		mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
		mCamera.FollowPlayerYOffset = 0f;
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
	}

	private void AllEnemiesDeadCallBack()
	{
		mCamera.ResetTempRestriction();
	}
}
