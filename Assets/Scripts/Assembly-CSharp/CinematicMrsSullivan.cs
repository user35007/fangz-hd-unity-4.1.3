using System.Collections;
using UnityEngine;

public class CinematicMrsSullivan : CinematicScene
{
	public Vector3 Pos;

	public bool UseX = true;

	public bool UseY = true;

	public bool UseZ = true;

	private InGameGUIViewController mInGameGUIViewController;

	private MrsSullivan mMrsSullivan;

	public ManagedEnemyType[] EnemyTypes;

	public float DifficultyFactor = 1f;

	public float ChanceOfCollectable = 0.4f;

	public float ChanceOfAmmoCollectable = 0.1f;

	public float ChanceOfValuableCollectable = 0.6f;

	public int TotalNumEnemies = 1;

	public int SimultaneousEnemies = 1;

	public DialogBox DialogBox1;

	private bool mPlayerReachedPos;

	private bool mMrsSullivanReachedPos;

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
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 0.2f;
			mCamera.SetCameraState(ActorCameraState.ZoomOutFollowingPlayer);
			mCamera.FollowPlayerYOffset = -0.35f;
		}
		mPlayerReachedPos = false;
		mMrsSullivanReachedPos = false;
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

	private void MrsSullivanReachedPos()
	{
		mMrsSullivanReachedPos = true;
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
			while (!mPlayerReachedPos)
			{
				yield return null;
			}
			mCamera.FollowPlayerSecondsOfInterpolation = 1.5f;
			mCamera.FollowPlayerXOffset = 1.3f;
			mCamera.ZoomOutFollowPlayerXOffset = 1.3f;
			mMrsSullivan = null;
			while (mMrsSullivan == null)
			{
				mMrsSullivan = (MrsSullivan)EnemyManagementSystem.Instance.PutEnemyOnScreen(0, Pos + new Vector3(5f, 0f, 0f));
				yield return null;
			}
			mInGameGUIViewController.ShowBossHealth();
			mMrsSullivan.MoveTo(Pos + new Vector3(2f, 0f, 0f), MrsSullivanReachedPos);
			while (!mMrsSullivanReachedPos)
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
			mInGameGUIViewController.RestartTimer();
			mCamera.SetTempRestriction(mPlayer.Position.x - 1.6f, mPlayer.Position.x + 2f);
			mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
			mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
			mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
			mCamera.FollowPlayerXOffset = 0.3f;
			mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
			mCamera.FollowPlayerYOffset = 0f;
			mPlayer.StopArrowMovement();
			mInGameGUIViewController.ActivateControls(true);
			mPlayer.DontAnswerToInput = false;
			yield return new WaitForSeconds(0.5f);
			DidDialog = true;
		}
		else
		{
			while (mPlayer.Position.x < pos.x)
			{
				yield return null;
			}
			mMrsSullivan = null;
			while (mMrsSullivan == null)
			{
				mMrsSullivan = (MrsSullivan)EnemyManagementSystem.Instance.PutEnemyOnScreen(0, Pos + new Vector3(5f, 0f, 0f));
				yield return null;
			}
			mCamera.SetTempRestriction(mPlayer.Position.x - 1.6f, mPlayer.Position.x + 2f);
			mInGameGUIViewController.ShowBossHealth();
		}
		mMrsSullivan.Initialize();
	}

	private void AllEnemiesDeadCallBack()
	{
	}

	public override void Cleanup()
	{
		DialogBox1.MBLabel.GetComponent<UILabel>().text = string.Empty;
		DialogBox1.gameObject.SetActive(false);
		StopJob(mSceneJobId);
		GameObject gameObject = GameObject.FindGameObjectWithTag("BossHealthBarContainer");
		gameObject.animation.Play("BossHealthReset");
		mPlayer.ResetPlayer();
		mPlayer.FadeIn(10f);
		mMrsSullivan.Cleanup();
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
		mCamera.OrthographicSizeSecondsOfInterpolationDivider = 1f;
		mCamera.FollowPlayerSecondsOfInterpolation = 0.35f;
		mCamera.FollowPlayerXOffset = 0.3f;
		mCamera.ZoomOutFollowPlayerXOffset = 0.3f;
		mCamera.FollowPlayerYOffset = 0f;
		mInGameGUIViewController.ActivateControls(true);
		mPlayer.DontAnswerToInput = false;
		mCamera.SetCameraState(ActorCameraState.FollowingPlayer);
	}
}
