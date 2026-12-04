using System.Collections;
using UnityEngine;

public class CinematicLawyerDialogLevel05 : CinematicScene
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

	public MessageBox MessageBox1;

	private bool mPlayerReachedPos;

	private bool mLawyerReachedPos;

	private bool mDialogBox1End;

	private bool mDialogBox2End;

	private bool mMessageBox1End;

	private bool mLastEnemyReachedPos;

	private ActorCamera mCamera;

	private ActorCameraState mCameraState;

	private long mSceneJobId;

	private int mDialogBoxTaps;

	private new void Start()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
	}

	public override void Scene()
	{
		if (!DidDialog)
		{
			mCameraState = mCamera.GetCameraState();
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 0.5f;
			mCamera.SetCameraState(ActorCameraState.ZoomOutFollowingPlayer);
			mCamera.FollowPlayerYOffset = -0.15f;
		}
		mDialogBoxTaps = 0;
		mPlayerReachedPos = false;
		mLawyerReachedPos = false;
		mDialogBox1End = false;
		mDialogBox2End = false;
		mMessageBox1End = false;
		mLastEnemyReachedPos = false;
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
		mLawyerReachedPos = true;
	}

	private void DialogBox1End()
	{
		mDialogBox1End = true;
	}

	private void DialogBox1Tapped()
	{
		mDialogBoxTaps++;
		if (mDialogBoxTaps == 12)
		{
			AudioController.Play("CashRegister");
			mPlayer.Billing(0.02f);
		}
	}

	private void MessageBox1End()
	{
		mMessageBox1End = true;
	}

	private void LastVampReachedPos()
	{
		mLastEnemyReachedPos = true;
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
			Enemy lawyer = null;
			while (lawyer == null)
			{
				lawyer = EnemyManagementSystem.Instance.PutEnemyOnScreen(0, Pos + new Vector3(5f, 0f, 0f));
				yield return null;
			}
			lawyer.MoveTo(Pos + new Vector3(1.4f, 0f, 0f), ThrowerReachedPos);
			mCamera.FollowPlayerSecondsOfInterpolation = 1.5f;
			mCamera.FollowPlayerXOffset = 0.8f;
			mCamera.ZoomOutFollowPlayerXOffset = 0.8f;
			while (!mPlayerReachedPos || !mLawyerReachedPos)
			{
				yield return null;
			}
			mDialogBoxTaps = 0;
			DialogBox1.mExitDialogBoxCallbacks = null;
			DialogBox1.mTapDialogBoxCallbacks = null;
			DialogBox1.gameObject.SetActive(true);
			DialogBox1.RegisterExitCallback(DialogBox1End);
			DialogBox1.RegisterTapCallback(DialogBox1Tapped);
			DialogBox1.Show();
			while (!mDialogBox1End)
			{
				yield return null;
			}
			MessageBox1.mExitMessageBoxCallbacks = null;
			MessageBox1.gameObject.SetActive(true);
			MessageBox1.RegisterExitCallback(MessageBox1End);
			MessageBox1.Show();
			while (!mMessageBox1End)
			{
				yield return null;
			}
			mInGameGUIViewController.RestartTimer();
			mInGameGUIViewController.ActivateControls(true);
			mPlayer.DontAnswerToInput = false;
			mCamera.SetTempRestriction(9998f, 10001f);
			mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
			mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
			mCamera.FollowPlayerXOffset = 0.3f;
			mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
			mCamera.FollowPlayerYOffset = 0f;
			yield return new WaitForSeconds(1f);
			DidDialog = true;
		}
		else
		{
			while (mPlayer.Position.x < pos.x)
			{
				yield return null;
			}
			mCamera.SetTempRestriction(9998f, 10001f);
		}
		EnemyManagementSystem.Instance.ActivateOnScreenEnemies();
	}

	private void AllEnemiesDeadCallBack()
	{
		mCamera.ResetTempRestriction();
	}

	public override void Cleanup()
	{
		DialogBox1.MBLabel.GetComponent<UILabel>().text = string.Empty;
		DialogBox1.gameObject.SetActive(false);
		MessageBox1.MBLabel.GetComponent<UILabel>().text = string.Empty;
		MessageBox1.gameObject.SetActive(false);
		StopJob(mSceneJobId);
		mInGameGUIViewController.ActivateControls(true);
		mPlayer.DontAnswerToInput = false;
		mPlayer.ResetPlayer();
		mPlayer.FadeIn(10f);
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
		mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
		mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
		mCamera.FollowPlayerXOffset = 0.3f;
		mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
		mCamera.FollowPlayerYOffset = 0f;
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
	}
}
