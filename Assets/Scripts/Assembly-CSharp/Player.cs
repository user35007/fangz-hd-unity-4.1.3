using System;
using System.Collections;
using System.Collections.Generic;
using SmoothMoves;
using UnityEngine;

public class Player : Actor
{
	private delegate IEnumerator SingleShotDelegate();

	private delegate void SingleShotCancelDelegate();

	private delegate void ContinuousShotDelegate();

	private delegate void PressReleaseShotDelegate();

	private delegate void CancelShotDelegate(bool b);

	private delegate IEnumerator PressReleaseWorkerDelegate();

	public Vector3 Speed = new Vector3(1f, 0f, 1f);

	private Vector3 mOriginalSpeed;

	private float mPoseTimeDivider;

	public int serialInt;

	public string BaseCakeImpact;

	public string BaseVomitImpact;

	public string BaseDeath01;

	public string BaseDeath02;

	public string BaseDeathTwitch;

	public string BaseFall01;

	public string BaseFall02;

	public string BaseFall02Death;

	public string BaseGetup;

	public string BaseHit1;

	public string BaseHit2;

	public string BaseIdle;

	public string BaseIdleToRun;

	public string BaseJumpDown;

	public string BaseJumpUp;

	public string BaseKo1;

	public string BaseKo2;

	public string BaseLand;

	public string BaseRun;

	public string BaseRunSlow;

	public string BaseRunToIdle;

	public string BaseSpecialMoveFlareLoop;

	public string BaseSpecialMoveFlareStart;

	public string BaseSpecialMoveStart;

	public string BaseSpecialMoveStop1;

	public string BaseSpecialMoveStop2;

	public string BaseSpin;

	public string BaseStartJump;

	public string BaseStopHit1;

	public string BaseStopHit2;

	public string Blink;

	public string Breath;

	private string mWeaponDeath01;

	private string mWeaponDeath02;

	private string mWeaponDeathLoop;

	private string mWeaponDeathTwitch;

	private string mWeaponFall01;

	private string mWeaponFall02;

	private string mWeaponFall02Death;

	private string mWeaponGetup;

	private string mWeaponHit1;

	private string mWeaponHit2;

	private string mWeaponIdle;

	private string mWeaponIdleToRun;

	private string mWeaponJumpDown;

	private string mWeaponJumpUp;

	private string mWeaponKo1;

	private string mWeaponKo2;

	private string mWeaponKoLoop;

	private string mWeaponLand;

	private string mWeaponRun;

	private string mWeaponRunSlow;

	private string mWeaponRunToIdle;

	private string mWeaponStartJump;

	private string mWeaponStopHit1;

	private string mWeaponStopHit2;

	private string mWeaponInIdle;

	private string mWeaponInRun;

	private HashSet<string> mLoadedAnimations;

	public Weapon[] AllWeapons;

	public WeaponName[] EquippedWeapons;

	public bool LoveMode;

	public string BulletCollisionPlaneLeftTag;

	public string BulletCollisionPlaneRightTag;

	public string BulletCollisionPlaneCenterLeftTag;

	public string BulletCollisionPlaneRightLeftTag;

	public string BulletCollisionPlaneLeftLeftTag;

	public string BulletCollisionPlaneCenterRightTag;

	public string BulletCollisionPlaneRightRightTag;

	public string BulletCollisionPlaneLeftRightTag;

	public Transform BulletCollisionPlaneLeft;

	public Transform BulletCollisionPlaneRight;

	public Transform BulletCollisionPlaneCenterLeft;

	public Transform BulletCollisionPlaneRightLeft;

	public Transform BulletCollisionPlaneLeftLeft;

	public Transform BulletCollisionPlaneCenterRight;

	public Transform BulletCollisionPlaneRightRight;

	public Transform BulletCollisionPlaneLeftRight;

	public Transform TextTransform;

	private WeaponName mWeaponBeingUsed;

	private InventoryWeapon mInventoryWeaponBeingUsed;

	private List<WeaponChangeRequest> mWeaponChangeRequestList;

	private bool mIsProcessingWeaponChangeRequest;

	private long mAnimRunJobId;

	private long mAnimStopRunJobId;

	private long mMovingJobId;

	private long mStopMovingJobId;

	private long mPlayerBlinkJobId;

	private Dictionary<WeaponName, int> mWeaponNameToIndex;

	private bool mIsHitButtonPressed;

	private bool mHitButton;

	private float mLastTimeHitButtonPressed;

	public float HitButtonPressMaxTime = 0.3f;

	private WeaponShift mWeaponShift;

	public bool WeaponChanged;

	private GameObject mAmmoPanelContainer;

	private GameObject mAmmoIcon;

	private UILabel mAmmoLabel;

	private float mLastTimePuffing;

	private bool mStartedPuffing;

	private Transform mFirearm;

	private Transform mHeadTransform;

	private bool mIsReloading;

	private long mContinuousShotJobId;

	private long mContinuousShotSoundsJobId;

	private long mStopContinuousShotJobId;

	private float mStopContinuousAnimationTime;

	private long mMinigunDamageAndAmmoJobId;

	private long mMachinegunDamageAndAmmoJobId;

	private long mFlamethrowerDamageAndAmmoJobId;

	private long mChainsawDamageAndAmmoJobId;

	private long mEmptyFirearmJobId;

	private AudioObject[] mAudioObject;

	private float mStartWarmupTime;

	private bool mReadyToShoot;

	private long mWarmupReleaseWeaponJobId;

	private long mShootReleaseWeaponJobId;

	private Transform mFirearmTip;

	private bool HitSomething;

	private Vector3 HitPos;

	private int mHittableLayersMask;

	private int mEnemyWeaponLayerMask;

	private int mShotgunHittableLayersMask;

	private int mPlayerLayer;

	private int mEnemyLayer;

	private DataManager mDataManager;

	private int mEnergyRecoveryRate;

	private UIFilledSprite mXPBar;

	private UIFilledSprite mEnergyBar;

	private UIFilledSprite mVariableEnergyBar;

	public float MinEnergy;

	[HideInInspector]
	public float InitialY;

	public bool Unhittable;

	private long mEnergyRecoveryJobId;

	private bool mGettingHit;

	public float CheckForHitsMinInterval = 0.2f;

	private float mLastTimeCheckForHitsRaycast;

	private RaycastHit mHitInfoCache;

	public bool DontAnswerToInput;

	private float mLastTimeMoved;

	private bool mShowingArrow;

	private Animation mArrowMovementAnim;

	private long mArrowMovementJobId;

	private Action mPlayerDeathDelegates;

	private InGameGUIViewController mInGameGUIViewController;

	private bool mDirectionWheelDeadZoneEnabled;

	private float mDeadZoneAngleDelta = 10f;

	public float Gravity = 18f;

	public float JumpPower = 6f;

	public float SpinJumpPower = 4f;

	public float TimeBeforeSpin = 0.1f;

	public float MinHeight = 0.5890425f;

	public float MaxHeight = 2.4f;

	private float mDeltaHeight;

	private Transform mShadowTransform;

	private Transform mShadowSpriteTransform;

	private float mInitShadowPosY;

	private Vector3 mInitShadowScale;

	private Transform mFrankTransform;

	private Vector3 mInitFrankScale;

	private float mYMovement = -0.16333f;

	private bool mIsDirectionWheelPressed;

	private Transform mMotion;

	private Vector3 mLastMotionPos;

	private Camera mCamera;

	public float TimeBetweenEachAirStrike = 0.2f;

	private float mLastTimeAirStroke;

	public float MinHeightToAirStrike = 1f;

	private bool mStrokeEnemyInLastHit;

	private int mCurrentNumberOfSwings;

	private bool mHasAirStriken;

	private float mLastTimeHit;

	private long mBoingJobId;

	private long mBlinkRedJobId;

	private SingleShotDelegate SingleShotWorker;

	private SingleShotCancelDelegate SingleShotCancelWorker;

	private long SingleShotWorkerJobId;

	private bool SingleShotKillable = true;

	private ContinuousShotDelegate ContinuousShotPressWorker;

	private ContinuousShotDelegate ContinuousShotStopPressWorker;

	private PressReleaseWorkerDelegate PressWorker;

	private PressReleaseWorkerDelegate ReleaseWorker;

	private CancelShotDelegate CancelPressReleaseWorker;

	private long mPressWorkerJobId;

	private int mDirectionWheelTouchId;

	private bool mIsMoving;

	private bool mIsIdling;

	private bool mIsAttacking;

	private bool mIsAirAttacking;

	private bool mIsFiring;

	private bool mIsStartShooting;

	private bool mIsStopShooting;

	private bool mIsJumping;

	private bool mIsJumpingHigher;

	private bool mIsSpinning;

	private bool mIsKO;

	private bool mIsHit;

	private bool mIsDead;

	private bool mBeingSmashedInAir;

	public WeaponName WeaponBeingUsed
	{
		get
		{
			return mWeaponBeingUsed;
		}
	}

	public int WeaponDamage
	{
		get
		{
			int num = mInventoryWeaponBeingUsed.DamagePerRound[mInventoryWeaponBeingUsed.CurrentLevel - 1];
			if (CheatCodes.Giant)
			{
				num = Mathf.RoundToInt((float)num * CheatCodes.GiantDamageScale);
			}
			if (CheatCodes.FullMoon)
			{
				num = Mathf.RoundToInt((float)num * CheatCodes.FullMoonDamageScale);
			}
			return num;
		}
	}

	public WeaponType GetWeaponType
	{
		get
		{
			return mInventoryWeaponBeingUsed.WType;
		}
	}

	public float WeaponSlide
	{
		get
		{
			return mInventoryWeaponBeingUsed.SlidePerRound[mInventoryWeaponBeingUsed.CurrentLevel - 1];
		}
	}

	public float Energy
	{
		get
		{
			return mDataManager.PlayerEnergy;
		}
		set
		{
			mDataManager.PlayerEnergy = value;
			if (mDataManager.PlayerEnergy > (float)mDataManager.PlayerMaxEnergy)
			{
				mDataManager.PlayerEnergy = mDataManager.PlayerMaxEnergy;
			}
			if (mDataManager.PlayerEnergy < MinEnergy)
			{
				mDataManager.PlayerEnergy = MinEnergy;
			}
		}
	}

	public float JumpEnergy
	{
		get
		{
			return mDataManager.PlayerJumpEnergy;
		}
		set
		{
			mDataManager.PlayerJumpEnergy = value;
			if (mDataManager.PlayerJumpEnergy > (float)mDataManager.PlayerMaxEnergy)
			{
				mDataManager.PlayerJumpEnergy = mDataManager.PlayerMaxEnergy;
			}
			if (JumpEnergy >= (float)mDataManager.PlayerMaxEnergy * 0.3f * mInventoryWeaponBeingUsed.EnergySpentJumping[mInventoryWeaponBeingUsed.CurrentLevel - 1] / ((float)DataManager.Instance.BunnyFeetLevel / 6f + 1f))
			{
				mEnergyBar.color = new Color(1f, 1f, 1f, 1f);
			}
			else
			{
				mEnergyBar.color = new Color(0.4f, 0.4f, 0.4f, 1f);
			}
			mEnergyBar.fillAmount = 0.1f + mDataManager.PlayerJumpEnergy / (float)mDataManager.PlayerMaxEnergy * 0.9f;
		}
	}

	public float XP
	{
		get
		{
			return mDataManager.PlayerXP;
		}
		set
		{
			mDataManager.PlayerXP = value;
			if (mDataManager.PlayerXP > 40f)
			{
				mDataManager.PlayerXP = 0f;
				mDataManager.XPPointsAvailable++;
				AudioController.Play("Level Up", 1f, 0.5f);
				GameParticleController.Instance.LevelUp();
			}
			mXPBar.fillAmount = mDataManager.PlayerXP / 40f;
		}
	}

	public Vector3 Position
	{
		get
		{
			return mTransform.position;
		}
		set
		{
			mTransform.position = value;
		}
	}

	public float VariableEnergy
	{
		get
		{
			return mDataManager.PlayerVariableEnergy;
		}
		set
		{
			mDataManager.PlayerVariableEnergy = value;
			if (mDataManager.PlayerVariableEnergy > (float)mDataManager.PlayerMaxEnergy)
			{
				mDataManager.PlayerVariableEnergy = mDataManager.PlayerMaxEnergy;
			}
			if (mDataManager.PlayerVariableEnergy < MinEnergy)
			{
				mDataManager.PlayerVariableEnergy = MinEnergy;
			}
			mVariableEnergyBar.fillAmount = mDataManager.PlayerVariableEnergy / (float)mDataManager.PlayerMaxEnergy;
		}
	}

	public Weapon GetWeapon(WeaponName weaponName)
	{
		return AllWeapons[mWeaponNameToIndex[weaponName]];
	}

	private IEnumerator StartEnergyRecovery()
	{
		while (JumpEnergy < (float)mDataManager.PlayerMaxEnergy)
		{
			JumpEnergy += (float)mEnergyRecoveryRate * Time.deltaTime;
			if (JumpEnergy > (float)mDataManager.PlayerMaxEnergy)
			{
				JumpEnergy = mDataManager.PlayerMaxEnergy;
			}
			yield return null;
		}
	}

	public void RegisterPlayerDeathCallback(Action callback)
	{
		mPlayerDeathDelegates = (Action)Delegate.Combine(mPlayerDeathDelegates, callback);
	}

	public void UnregisterPlayerDeathCallback(Action callback)
	{
		mPlayerDeathDelegates = (Action)Delegate.Remove(mPlayerDeathDelegates, callback);
	}

	private void NotifyPlayerDead()
	{
		HideMovementArrow();
		StopJob(mArrowMovementJobId);
		mInGameGUIViewController.ActivateControls(false);
		StartJob(PresentDeathMenu());
		mPlayerDeathDelegates();
	}

	private IEnumerator PresentDeathMenu()
	{
		yield return new WaitForSeconds(2f);
		if (!mInGameGUIViewController.DeathMenu.activeSelf)
		{
			mInGameGUIViewController.DeathMenu.SetActive(true);
			if (mInGameGUIViewController.DeathMenu.GetComponent<DeathMenuViewController>() != null)
			{
				mInGameGUIViewController.DeathMenu.GetComponent<DeathMenuViewController>().Show();
			}
			else if (mInGameGUIViewController.DeathMenu.GetComponent<DeathMenuSurvivalViewController>() != null)
			{
				mInGameGUIViewController.DeathMenu.GetComponent<DeathMenuSurvivalViewController>().Show();
			}
		}
	}

	private void AnimationTriggerCallback(UserTriggerEvent ute)
	{
		switch (ute.animationName)
		{
		case "base run":
			AudioController.Play("Footstep");
			break;
		}
	}

	private void SetAmmoPanelValue(int ammo)
	{
		string text = mDataManager.GetWeapon(mWeaponBeingUsed).MaxAmountOfAmmo[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1].ToString();
		mAmmoLabel.text = ammo.ToString("D" + text.Length) + "/" + text;
	}

	public void ApplySizeScale()
	{
		if (mFrankTransform == null)
		{
			mFrankTransform = mTransform.Find("Frank");
			if (mFrankTransform == null)
			{
				return;
			}
			mInitFrankScale = mFrankTransform.localScale;
		}
		float num = 1f;
		if (CheatCodes.Giant)
		{
			num = CheatCodes.GiantVisualScale;
		}
		else if (CheatCodes.Shrink)
		{
			num = CheatCodes.ShrinkVisualScale;
		}
		mFrankTransform.localScale = mInitFrankScale * num;
	}

	private void SetWeaponBeingUsed(WeaponName weapon)
	{
		mWeaponBeingUsed = weapon;
		mInventoryWeaponBeingUsed = DataManager.Instance.GetWeapon(mWeaponBeingUsed);
		DataManager.Instance.WeaponBeingUsed = weapon;
		mWeaponDeath01 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponDeath01;
		mWeaponDeath02 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponDeath02;
		mWeaponDeathLoop = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponDeathLoop;
		mWeaponDeathTwitch = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponDeathTwitch;
		mWeaponFall01 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponFall01;
		mWeaponFall02 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponFall02;
		mWeaponFall02Death = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponFall02Death;
		mWeaponGetup = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponGetup;
		mWeaponHit1 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponHit1;
		mWeaponHit2 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponHit2;
		mWeaponIdle = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponIdle;
		mWeaponIdleToRun = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponIdleToRun;
		mWeaponJumpDown = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponJumpDown;
		mWeaponJumpUp = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponJumpUp;
		mWeaponKo1 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponKo1;
		mWeaponKo2 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponKo2;
		mWeaponKoLoop = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponKOLoop;
		mWeaponLand = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponLand;
		mWeaponRun = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponRun;
		mWeaponRunSlow = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponRunSlow;
		mWeaponRunToIdle = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponRunToIdle;
		mWeaponStartJump = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponStartJump;
		mWeaponStopHit1 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponStopHit1;
		mWeaponStopHit2 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.WeaponStopHit2;
		mWeaponInIdle = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.IdleWeaponIn;
		mWeaponInRun = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BaseAnimations.RunWeaponIn;
	}

	public void SwitchWeapon(WeaponName weapon)
	{
		if (weapon == WeaponBeingUsed)
		{
			mWeaponChangeRequestList.Clear();
			WeaponChanged = false;
			return;
		}
		if (mWeaponChangeRequestList.Count == 0)
		{
			mWeaponChangeRequestList.Add(new WeaponChangeRequest(weapon, Time.time));
		}
		else if (weapon == mWeaponChangeRequestList[0].weaponName)
		{
			mWeaponChangeRequestList.Clear();
			mWeaponChangeRequestList.Add(new WeaponChangeRequest(weapon, Time.time));
		}
		else
		{
			mWeaponChangeRequestList.Add(new WeaponChangeRequest(weapon, Time.time));
		}
		if (IsIdlingOrRunning() && !mIsProcessingWeaponChangeRequest && !mIsFiring)
		{
			ProcessWeaponChangeRequest();
		}
	}

	public bool IsIdlingOrRunning()
	{
		return !mIsAttacking && !mIsAirAttacking && !mIsFiring && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead;
	}

	private bool ProcessWeaponChangeRequest()
	{
		if (mWeaponChangeRequestList.Count > 0)
		{
			mIsProcessingWeaponChangeRequest = true;
			if (mWeaponBeingUsed != WeaponName.Nada)
			{
				WeaponType wType = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType;
				if (wType == WeaponType.FirearmContinuousShot)
				{
					StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
					StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop);
				}
			}
			StartJob(ProcessWeaponChangeRequestCo(), true, true, false);
			return true;
		}
		return false;
	}

	private IEnumerator ProcessWeaponChangeRequestCo()
	{
		while (mWeaponChangeRequestList.Count > 0)
		{
			StopJob(mContinuousShotJobId);
			List<WeaponChangeRequest> tmpList = new List<WeaponChangeRequest>(mWeaponChangeRequestList);
			mWeaponChangeRequestList.Clear();
			for (int n = 0; n < tmpList.Count; n++)
			{
				if (n != tmpList.Count - 1 && !(Time.time - tmpList[n].time < 0.5f))
				{
					continue;
				}
				if (n == tmpList.Count - 1)
				{
					if (AllWeapons[mWeaponNameToIndex[tmpList[n].weaponName]].BackgroundSound != string.Empty)
					{
						AudioController.Play(AllWeapons[mWeaponNameToIndex[tmpList[n].weaponName]].BackgroundSound);
					}
					if (AllWeapons[mWeaponNameToIndex[tmpList[n].weaponName]].WeaponInSound != string.Empty)
					{
						AudioController.Play(AllWeapons[mWeaponNameToIndex[tmpList[n].weaponName]].WeaponInSound);
					}
				}
				if (mIsMoving)
				{
					float animTime = ActorBA[mWeaponRun].time;
					StopAnimation(mWeaponRun);
					mAnimation[mWeaponRun].time = animTime;
					mAnimation.Play(mWeaponRun);
				}
				else
				{
					StopAnimation(mWeaponIdle);
				}
				if (mWeaponBeingUsed != WeaponName.Nada)
				{
					StopAnimation(mWeaponInIdle);
					StopAnimation(mWeaponInRun);
					StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
					StopJob(mStopContinuousShotJobId);
					if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BackgroundSound != string.Empty)
					{
						AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BackgroundSound);
					}
					StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
				}
				mLastTimePuffing = Time.time;
				mStartedPuffing = false;
				ChooseWeaponDelegate(tmpList[n].weaponName);
				yield return StartCoroutine(StartJobAsCoroutine(SwitchWeaponCo(tmpList[n].weaponName)));
				if (n != tmpList.Count - 1)
				{
					continue;
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
				{
					if (mIsHitButtonPressed)
					{
						ContinuousShotFire();
					}
				}
				else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && mIsHitButtonPressed)
				{
					WarmupReleaseWeapon();
				}
			}
		}
		mIsProcessingWeaponChangeRequest = false;
		WeaponChanged = false;
		yield return null;
	}

	private IEnumerator SwitchWeaponCo(WeaponName weaponName)
	{
		SetWeaponBeingUsed(weaponName);
		AmmoPanelAnimation();
		if (mIsMoving)
		{
			PlayAnimation(mWeaponInRun);
			PlayAnimation(mWeaponRun);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mWeaponInRun)));
			if (mIsMoving && !mIsJumping && !mIsJumpingHigher && !mIsAttacking && !mIsAirAttacking && !mIsHit && !mIsKO && !mIsDead)
			{
				PlayAnimation(mWeaponRun);
			}
		}
		else
		{
			PlayAnimation(mWeaponInIdle);
			PlayAnimation(mWeaponIdle);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mWeaponInIdle)));
			if (!mIsMoving && !mIsJumping && !mIsJumpingHigher && !mIsAttacking && !mIsAirAttacking && !mIsHit && !mIsKO && !mIsDead)
			{
				ActorBA[BaseIdle].time = 0f;
				ActorBA[mWeaponIdle].time = 0f;
				PlayAnimation(BaseIdle);
				PlayAnimation(mWeaponIdle);
			}
		}
		mFirearmTip = mTransform.Find("Frank/Root/Motion/Everything/Weapon front");
	}

	private void DirectionWheelPressed(GameObject go, bool pressed)
	{
		if (!DontAnswerToInput && !(Energy <= 0f) && !(VariableEnergy <= 0f))
		{
			if (pressed)
			{
				mDirectionWheelTouchId = UICamera.currentTouchID;
			}
			if (pressed || UICamera.currentTouchID == mDirectionWheelTouchId)
			{
				mIsDirectionWheelPressed = pressed;
				DirectionWheel(pressed);
			}
		}
	}

	private void DirectionWheelDragged(GameObject go, Vector2 drag)
	{
		if (!DontAnswerToInput && !(Energy <= 0f) && !(VariableEnergy <= 0f) && UICamera.currentTouchID == mDirectionWheelTouchId)
		{
			mIsDirectionWheelPressed = true;
			DirectionWheel(true);
		}
	}

	private void DirectionWheel(bool pressed)
	{
		if (DragSpin.TargetAngle > 180f)
		{
			mLastTimeMoved = Time.time;
			if (mShowingArrow)
			{
				HideMovementArrow();
			}
		}
		if (!mIsMoving && !mIsJumping && !mIsAttacking && !mIsHit && !mIsKO && !mIsDead && pressed)
		{
			StopJob(mStopMovingJobId);
			StopJob(mAnimStopRunJobId);
			mMovingJobId = StartJob(Moving());
		}
		else if (mIsMoving && !mIsJumping && !mIsAttacking && !mIsHit && !mIsKO && !mIsDead && !pressed)
		{
			mIsMoving = false;
			StopJob(mMovingJobId);
			StopJob(mAnimRunJobId);
			mStopMovingJobId = StartJob(StopMoving());
		}
	}

	public void HideMovementArrow()
	{
		mShowingArrow = false;
		mInGameGUIViewController.ArrowMovement.SetActive(false);
	}

	public void StopArrowMovement()
	{
		HideMovementArrow();
		StopJob(mArrowMovementJobId);
	}

	private IEnumerator ShowMovementArrowCo()
	{
		while (true)
		{
			if (Time.time - mLastTimeMoved > 6f && !mShowingArrow && (!EnemyManagementSystem.Instance.AreEnemiesOnScreen() & !DontAnswerToInput))
			{
				mShowingArrow = true;
				mArrowMovementAnim.Rewind();
				mInGameGUIViewController.ArrowMovement.SetActive(true);
			}
			yield return new WaitForSeconds(3f);
		}
	}

	public void ResetMovementTimer()
	{
		mLastTimeMoved = Time.time;
	}

	public void JumpButtonPressed(GameObject go, bool pressed)
	{
		if (DontAnswerToInput || Energy <= 0f || VariableEnergy <= 0f)
		{
			return;
		}
		if (pressed && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead)
		{
			float jumpCost = (float)mDataManager.PlayerMaxEnergy * 0.3f * mInventoryWeaponBeingUsed.EnergySpentJumping[mInventoryWeaponBeingUsed.CurrentLevel - 1] / ((float)DataManager.Instance.BunnyFeetLevel / 6f + 1f);
			if (CheatCodes.FullyChargedJump || JumpEnergy >= jumpCost)
			{
				mIsIdling = false;
				mIsJumping = true;
				mIsMoving = false;
				mIsAttacking = false;
				StopAllJobs();
				if (!CheatCodes.FullyChargedJump)
				{
					JumpEnergy -= jumpCost;
				}
				StopJob(mEnergyRecoveryJobId);
				StartJob(Jump(false, JumpPower));
			}
		}
		else if (pressed && mIsJumping && !mIsJumpingHigher && !mIsAirAttacking && !mIsHit && !mIsKO && !mIsDead)
		{
			mIsJumpingHigher = true;
			mIsIdling = false;
			mIsMoving = false;
			StartJob(JumpHigher(TimeBeforeSpin));
		}
	}

	private void EnqueueDesktopClick()
	{
		if (mDesktopAttackClicks.Count >= 2)
		{
			mDesktopAttackClicks.Dequeue();
		}
		mDesktopAttackClicks.Enqueue(Time.time);
	}

	private bool DesktopAttackBusy()
	{
		return mIsAttacking || mIsFiring || mIsAirAttacking || mIsJumping || mIsJumpingHigher || mIsHit || mIsKO || mIsDead || mIsProcessingWeaponChangeRequest || WeaponChanged || DontAnswerToInput;
	}

	private bool DesktopAttackPress()
	{
		WeaponType weaponType = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType;
		if (weaponType == WeaponType.FirearmSingleShot && mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo <= 0)
		{
			// Empty magazine: the tap only plays the dry sound and may auto-switch,
			// so let it through once instead of retrying every frame.
			AttackButtonPressed(base.gameObject, true);
			return true;
		}
		bool wasBusy = DesktopAttackBusy();
		bool wasAttacking = mIsAttacking;
		bool wasAirAttacking = mIsAirAttacking;
		float previousHitTime = mLastTimeHitButtonPressed;
		AttackButtonPressed(base.gameObject, true);
		switch (weaponType)
		{
		case WeaponType.FirearmSingleShot:
			return mLastTimeHitButtonPressed != previousHitTime;
		case WeaponType.FirearmContinuousShot:
			return mIsFiring;
		default:
			return (!wasAttacking && mIsAttacking) || (!wasAirAttacking && mIsAirAttacking) || !wasBusy;
		}
	}

	private void AttackButtonPressed(GameObject go, bool pressed)
	{
		if ((DontAnswerToInput || Energy <= 0f || VariableEnergy <= 0f || WeaponChanged) && pressed)
		{
			if (WeaponChanged)
			{
				mIsHitButtonPressed = true;
			}
			return;
		}
		switch (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType)
		{
		case WeaponType.Melee:
			if (pressed)
			{
				mIsHitButtonPressed = true;
				mHitButton = true;
				mLastTimeHitButtonPressed = Time.time;
				if (!mIsAttacking && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest)
				{
					mIsMoving = false;
					mIsIdling = false;
					StopAllJobs();
					SetPlayerOrientation();
					StartJob(AttackInit());
				}
				else if (!mIsAttacking && mIsJumping && !mIsJumpingHigher && !mIsAirAttacking && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest)
				{
					StartJob(AirAttack());
				}
			}
			else
			{
				mIsHitButtonPressed = false;
			}
			break;
		case WeaponType.FirearmSingleShot:
			if (pressed)
			{
				mIsHitButtonPressed = true;
				if (mIsFiring || mIsAttacking || mIsJumping || mIsJumpingHigher || mIsHit || mIsKO || mIsDead || mIsProcessingWeaponChangeRequest)
				{
					if (UICamera.padDiagnostics)
					{
						Debug.Log("SHOT rejected busy fire=" + mIsFiring + " atk=" + mIsAttacking + " jump=" + mIsJumping + " hit=" + mIsHit + " wcr=" + mIsProcessingWeaponChangeRequest);
					}
					break;
				}
				if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
				{
					SingleShotFire();
					mDataManager.SetWeaponAmmo(mWeaponBeingUsed, mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo - 1);
					break;
				}
				AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
				if (DataManager.Instance.AutoWeapon)
				{
					WeaponName mostPowerfulWeaponWithAmmo = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
					if (mostPowerfulWeaponWithAmmo != WeaponName.Nada && mostPowerfulWeaponWithAmmo != WeaponName.Bowl)
					{
						SwitchWeapon(mostPowerfulWeaponWithAmmo);
						mWeaponShift.SetWeapon(mostPowerfulWeaponWithAmmo);
					}
				}
			}
			else
			{
				mIsHitButtonPressed = false;
			}
			break;
		case WeaponType.FirearmContinuousShot:
			if (pressed)
			{
				mHitButton = true;
				mIsHitButtonPressed = true;
				if (!mIsAttacking && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest && !mIsFiring)
				{
					ContinuousShotFire();
				}
				break;
			}
			mHitButton = false;
			mIsHitButtonPressed = false;
			StopJob(mEmptyFirearmJobId);
			if (mIsFiring && !mIsStopShooting && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest)
			{
				if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
				{
					StopContinuousShot();
				}
				else if (ContinuousShotStopPressWorker != null)
				{
					mIsFiring = false;
					ContinuousShotStopPressWorker();
					if (!mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest)
					{
						ProcessWeaponChangeRequest();
					}
				}
			}
			else if (!mIsProcessingWeaponChangeRequest && !mIsStopShooting)
			{
				mIsFiring = false;
			}
			break;
		case WeaponType.FirearmPressAndRelease:
			if (pressed)
			{
				mHitButton = true;
				mIsHitButtonPressed = true;
				if (!mIsAttacking && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest && !mIsFiring && !mIsStartShooting)
				{
					WarmupReleaseWeapon();
				}
			}
			else
			{
				mHitButton = false;
				mIsHitButtonPressed = false;
				if (mIsFiring && !mIsStartShooting && !mIsStopShooting && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest)
				{
					ShootReleaseWeapon();
				}
			}
			break;
		case WeaponType.MeleeContinuous:
			break;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mWeaponNameToIndex = new Dictionary<WeaponName, int>();
		for (int i = 0; i < AllWeapons.Length; i++)
		{
			mWeaponNameToIndex.Add(AllWeapons[i].Name, i);
		}
		ActorBA.RegisterUserTriggerDelegate(AnimationTriggerCallback);
		BulletCollisionPlaneLeft = GameObject.FindGameObjectWithTag(BulletCollisionPlaneLeftTag).transform;
		BulletCollisionPlaneRight = GameObject.FindGameObjectWithTag(BulletCollisionPlaneRightTag).transform;
		BulletCollisionPlaneCenterLeft = GameObject.FindGameObjectWithTag(BulletCollisionPlaneCenterLeftTag).transform;
		BulletCollisionPlaneRightLeft = GameObject.FindGameObjectWithTag(BulletCollisionPlaneRightLeftTag).transform;
		BulletCollisionPlaneLeftLeft = GameObject.FindGameObjectWithTag(BulletCollisionPlaneLeftLeftTag).transform;
		BulletCollisionPlaneCenterRight = GameObject.FindGameObjectWithTag(BulletCollisionPlaneCenterRightTag).transform;
		BulletCollisionPlaneRightRight = GameObject.FindGameObjectWithTag(BulletCollisionPlaneRightRightTag).transform;
		BulletCollisionPlaneLeftRight = GameObject.FindGameObjectWithTag(BulletCollisionPlaneLeftRightTag).transform;
		GameObject gameObject = GameObject.FindGameObjectWithTag("DirectionWheel");
		if (gameObject != null)
		{
			UIEventListener uIEventListener = UIEventListener.Get(gameObject);
			uIEventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener.onPress, new UIEventListener.BoolDelegate(DirectionWheelPressed));
			UIEventListener uIEventListener2 = UIEventListener.Get(gameObject);
			uIEventListener2.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uIEventListener2.onDrag, new UIEventListener.VectorDelegate(DirectionWheelDragged));
		}
		gameObject = GameObject.FindGameObjectWithTag("JumpButton");
		if (gameObject != null)
		{
			UIEventListener uIEventListener3 = UIEventListener.Get(gameObject);
			uIEventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener3.onPress, new UIEventListener.BoolDelegate(JumpButtonPressed));
		}
		gameObject = GameObject.FindGameObjectWithTag("AttackButton");
		if (gameObject != null)
		{
			UIEventListener uIEventListener4 = UIEventListener.Get(gameObject);
			uIEventListener4.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener4.onPress, new UIEventListener.BoolDelegate(AttackButtonPressed));
		}
		mShadowTransform = mTransform.Find("Frank/Root/Motion/Shadow");
		mShadowSpriteTransform = mTransform.Find("Frank/Root/Motion/Shadow/Shadow_Sprite");
		mInitShadowPosY = mShadowTransform.position.y;
		mInitShadowScale = mShadowSpriteTransform.localScale;
		mDeltaHeight = MaxHeight - MinHeight;
		mMotion = mTransform.Find("Frank/Root/Motion");
		mLastMotionPos = Vector3.zero;
		ApplySizeScale();
		gameObject = GameObject.FindGameObjectWithTag("WeaponShiftButton");
		if (gameObject != null)
		{
			mWeaponShift = gameObject.GetComponent<WeaponShift>();
		}
		mAmmoPanelContainer = GameObject.FindGameObjectWithTag("AmmoPanel");
		mAmmoIcon = GameObject.FindGameObjectWithTag("AmmoSprite");
		mAnimation = ActorBA.animation;
		mFirearm = mTransform.Find("Frank/Root/Motion/Everything/Upper part/Left arm/Weapon");
		mFirearmTip = mTransform.Find("Frank/Root/Motion/Everything/Weapon front");
		mHeadTransform = mTransform.Find("Frank/Root/Motion/Everything/Upper part/Head");
		mDataManager = DataManager.Instance;
		DataManager dataManager = mDataManager;
		dataManager.AmmoLevelListener = (DataManager.AmmoLevelChange)Delegate.Combine(dataManager.AmmoLevelListener, new DataManager.AmmoLevelChange(SetAmmoPanelValue));
		mHittableLayersMask = (1 << LayerMask.NameToLayer("Props")) | (1 << LayerMask.NameToLayer("EnemyWeaponCollider"));
		mShotgunHittableLayersMask = (1 << LayerMask.NameToLayer("Props")) | (1 << LayerMask.NameToLayer("EnemyShotgunCollider"));
		mEnemyLayer = LayerMask.NameToLayer("Enemies");
		mEnemyWeaponLayerMask = 1 << LayerMask.NameToLayer("EnemyWeaponCollider");
		mPlayerLayer = base.gameObject.layer;
		mXPBar = GameObject.FindGameObjectWithTag("XPBar").GetComponent<UIFilledSprite>();
		mEnergyBar = GameObject.FindGameObjectWithTag("EnergyBar").GetComponent<UIFilledSprite>();
		mVariableEnergyBar = GameObject.FindGameObjectWithTag("TempEnergyBar").GetComponent<UIFilledSprite>();
		mEnergyRecoveryRate = (int)(1f + (float)mDataManager.PlayerStaminaLevel * 0.25f + (float)mDataManager.PlayerSpeedLevel * 0.125f + (float)mDataManager.PlayerStrengthLevel * 0.125f);
		mEnergyBar.fillAmount = mDataManager.PlayerJumpEnergy / (float)mDataManager.PlayerMaxEnergy;
		mVariableEnergyBar.fillAmount = mDataManager.PlayerVariableEnergy / (float)mDataManager.PlayerMaxEnergy;
		XP = mDataManager.PlayerXP;
		Speed += Speed * mDataManager.PlayerSpeedLevel * 0.1f / 10f;
		mOriginalSpeed = Speed;
		mPoseTimeDivider = 1f + (float)mDataManager.PlayerSpeedLevel * 0.1f / 10f;
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<Camera>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		HudControls.Apply();
		InitialY = mTransform.position.y;
	}

	private void AmmoPanelAnimation()
	{
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType != WeaponType.Melee)
		{
			mAmmoIcon.SetActive(true);
			mAmmoPanelContainer.SetActive(true);
			int length = mDataManager.GetWeapon(mWeaponBeingUsed).MaxAmountOfAmmo[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1].ToString().Length;
			mAmmoPanelContainer.animation.Play("WeaponSlot" + length + "Digits");
			SetAmmoPanelValue(mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo);
		}
		else
		{
			if (mAmmoPanelContainer != null)
			{
				mAmmoPanelContainer.SetActive(false);
			}
			mAmmoIcon.SetActive(false);
		}
	}

	protected void LoadAnimation(string s)
	{
		if (!mLoadedAnimations.Contains(s))
		{
			mLoadedAnimations.Add(s);
			if (s != null && s != string.Empty)
			{
				AnimationClip clip = (AnimationClip)Resources.Load("Frank anims/" + s, typeof(UIAtlas));
				ActorBA.animation.AddClip(clip, s);
			}
		}
	}

	protected void LoadAnims()
	{
		LoadAnimation(BaseCakeImpact);
		LoadAnimation(BaseVomitImpact);
		LoadAnimation(BaseDeath01);
		LoadAnimation(BaseDeath02);
		LoadAnimation(BaseDeathTwitch);
		LoadAnimation(BaseFall01);
		LoadAnimation(BaseFall02);
		LoadAnimation(BaseFall02Death);
		LoadAnimation(BaseGetup);
		LoadAnimation(BaseHit1);
		LoadAnimation(BaseHit2);
		LoadAnimation(BaseIdle);
		LoadAnimation(BaseIdleToRun);
		LoadAnimation(BaseJumpDown);
		LoadAnimation(BaseJumpUp);
		LoadAnimation(BaseKo1);
		LoadAnimation(BaseKo2);
		LoadAnimation(BaseLand);
		LoadAnimation(BaseRun);
		LoadAnimation(BaseRunSlow);
		LoadAnimation(BaseRunToIdle);
		LoadAnimation(BaseSpin);
		LoadAnimation(BaseStartJump);
		LoadAnimation(BaseStopHit1);
		LoadAnimation(BaseStopHit2);
		LoadAnimation(Blink);
		LoadAnimation(Breath);
		WeaponName[] equippedWeapons = EquippedWeapons;
		foreach (WeaponName key in equippedWeapons)
		{
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.IdleWeaponIn);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.RunWeaponIn);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponDeath01);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponDeath02);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponDeathLoop);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponDeathTwitch);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponFall01);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponFall02);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponFall02Death);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponGetup);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponHit1);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponHit2);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponIdle);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponIdleToRun);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponJumpDown);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponJumpUp);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponKo1);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponKo2);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponKOLoop);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponLand);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponRun);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponRunSlow);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponRunToIdle);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponStartJump);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponStopHit1);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponStopHit2);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponStopStrikeBack);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponStopStrikeFront);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.AdditionalRunBaseLoop);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.IdleShootingBaseLoop);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.PositioningAnimation);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.ReadyToShoot);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.Shoot);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.ShootFlame);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.ShootingToIdle);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.ShootReload);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.StartShooting);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.StopShooting);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.StopShootingNonMoving);
			string[] randomIdleRunAnimation = AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.RandomIdleRunAnimation;
			foreach (string s in randomIdleRunAnimation)
			{
				LoadAnimation(s);
			}
			string[] randomKODeadAnimation = AllWeapons[mWeaponNameToIndex[key]].FireArmAnimations.RandomKODeadAnimation;
			foreach (string s2 in randomKODeadAnimation)
			{
				LoadAnimation(s2);
			}
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing01_1);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing01_2);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing02_1);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing02_2);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.StopStrikeBack);
			LoadAnimation(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.StopStrikeFront);
			MeleeWeaponSwing[] meleeSwings = AllWeapons[mWeaponNameToIndex[key]].MeleeSwings;
			foreach (MeleeWeaponSwing meleeWeaponSwing in meleeSwings)
			{
				WeaponAnimation[] anim_Pose = meleeWeaponSwing.Anim_Pose;
				foreach (WeaponAnimation weaponAnimation in anim_Pose)
				{
					LoadAnimation(weaponAnimation.Anim);
					string[] concurrentAnimations = weaponAnimation.ConcurrentAnimations;
					foreach (string s3 in concurrentAnimations)
					{
						LoadAnimation(s3);
					}
				}
				WeaponAnimation[] anim_PreSwing = meleeWeaponSwing.Anim_PreSwing;
				foreach (WeaponAnimation weaponAnimation2 in anim_PreSwing)
				{
					LoadAnimation(weaponAnimation2.Anim);
					string[] concurrentAnimations2 = weaponAnimation2.ConcurrentAnimations;
					foreach (string s4 in concurrentAnimations2)
					{
						LoadAnimation(s4);
					}
				}
				WeaponAnimation[] anim_StopStriking = meleeWeaponSwing.Anim_StopStriking;
				foreach (WeaponAnimation weaponAnimation3 in anim_StopStriking)
				{
					LoadAnimation(weaponAnimation3.Anim);
					string[] concurrentAnimations3 = weaponAnimation3.ConcurrentAnimations;
					foreach (string s5 in concurrentAnimations3)
					{
						LoadAnimation(s5);
					}
				}
				WeaponAnimation[] anim_Swing = meleeWeaponSwing.Anim_Swing;
				foreach (WeaponAnimation weaponAnimation4 in anim_Swing)
				{
					LoadAnimation(weaponAnimation4.Anim);
					string[] concurrentAnimations4 = weaponAnimation4.ConcurrentAnimations;
					foreach (string s6 in concurrentAnimations4)
					{
						LoadAnimation(s6);
					}
				}
			}
		}
	}

	public void SetAnimSpeed(string s)
	{
		if (s != string.Empty)
		{
			ActorBA.animation[s].speed = ActorBA.animation[s].speed * (1f + (float)mDataManager.PlayerSpeedLevel * 0.1f / 10f);
		}
	}

	protected void SetAnimationSpeed()
	{
		SetAnimSpeed(BaseGetup);
		SetAnimSpeed(BaseIdleToRun);
		SetAnimSpeed(BaseRun);
		SetAnimSpeed(BaseRunToIdle);
		SetAnimSpeed(BaseStartJump);
		WeaponName[] equippedWeapons = EquippedWeapons;
		foreach (WeaponName key in equippedWeapons)
		{
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.IdleWeaponIn);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.RunWeaponIn);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponGetup);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponIdleToRun);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponLand);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].BaseAnimations.WeaponRun);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing01_1);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing01_2);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing02_1);
			SetAnimSpeed(AllWeapons[mWeaponNameToIndex[key]].MeleeAttackAnimations.MeleeWeaponAirSwing02_2);
			MeleeWeaponSwing[] meleeSwings = AllWeapons[mWeaponNameToIndex[key]].MeleeSwings;
			foreach (MeleeWeaponSwing meleeWeaponSwing in meleeSwings)
			{
				WeaponAnimation[] anim_Pose = meleeWeaponSwing.Anim_Pose;
				foreach (WeaponAnimation weaponAnimation in anim_Pose)
				{
					SetAnimSpeed(weaponAnimation.Anim);
					string[] concurrentAnimations = weaponAnimation.ConcurrentAnimations;
					foreach (string animSpeed in concurrentAnimations)
					{
						SetAnimSpeed(animSpeed);
					}
				}
				WeaponAnimation[] anim_PreSwing = meleeWeaponSwing.Anim_PreSwing;
				foreach (WeaponAnimation weaponAnimation2 in anim_PreSwing)
				{
					SetAnimSpeed(weaponAnimation2.Anim);
					string[] concurrentAnimations2 = weaponAnimation2.ConcurrentAnimations;
					foreach (string animSpeed2 in concurrentAnimations2)
					{
						SetAnimSpeed(animSpeed2);
					}
				}
				WeaponAnimation[] anim_Swing = meleeWeaponSwing.Anim_Swing;
				foreach (WeaponAnimation weaponAnimation3 in anim_Swing)
				{
					SetAnimSpeed(weaponAnimation3.Anim);
					string[] concurrentAnimations3 = weaponAnimation3.ConcurrentAnimations;
					foreach (string animSpeed3 in concurrentAnimations3)
					{
						SetAnimSpeed(animSpeed3);
					}
				}
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		mWeaponChangeRequestList = new List<WeaponChangeRequest>();
		mLoadedAnimations = new HashSet<string>();
		List<WeaponName> list = new List<WeaponName>();
		for (int i = 0; i < DataManager.Instance.EquippedWeapons.Length; i++)
		{
			if (DataManager.Instance.EquippedWeapons[i] != WeaponName.Nada)
			{
				list.Add(DataManager.Instance.EquippedWeapons[i]);
			}
		}
		EquippedWeapons = list.ToArray();
		LoadAnims();
		ActorBA.RebuildAnimationDictionary();
		SetAnimationSpeed();
		if (mAmmoPanelContainer != null)
		{
			mAmmoLabel = mAmmoPanelContainer.GetComponent<ResolutionObjectChooser>().ChosenObject.GetComponentInChildren<UILabel>();
		}
		AmmoPanelAnimation();
		mWeaponBeingUsed = WeaponName.Nada;
		if (Array.Exists(EquippedWeapons, (WeaponName element) => element.Equals(DataManager.Instance.WeaponBeingUsed)))
		{
			SwitchWeapon(DataManager.Instance.WeaponBeingUsed);
		}
		else
		{
			SwitchWeapon(EquippedWeapons[EquippedWeapons.Length / 2]);
		}
		StartJob(Idle());
		StartJob(WeaponIdleRunAnimations(), true, true, false);
		if (Energy <= 0f || VariableEnergy <= 0f)
		{
			Energy = 10f;
			VariableEnergy = 10f;
		}
		JumpEnergy = DataManager.Instance.PlayerMaxEnergy;
		mLastTimeMoved = Time.time;
		mArrowMovementAnim = mInGameGUIViewController.ArrowMovement.animation;
		if (mInGameGUIViewController.ShowMovementArrow)
		{
			StartArrowMovement();
		}
		AllWeapons[mWeaponNameToIndex[WeaponName.Bazooka]].FireArmAnimations.ShootingObject = GameObject.FindGameObjectWithTag(AllWeapons[mWeaponNameToIndex[WeaponName.Bazooka]].FireArmAnimations.ShootingObjectTag);
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
		God instance = God.Instance;
		instance.LevelLoadingCallbacks = (Action)Delegate.Combine(instance.LevelLoadingCallbacks, new Action(UnloadEverything));
	}

	public void StartArrowMovement()
	{
		mLastTimeMoved = Time.time;
		mArrowMovementJobId = StartJob(ShowMovementArrowCo(), true, true, false);
	}

	public bool IsMoving()
	{
		return mIsMoving;
	}

	public bool IsMeleeMovingAttacking()
	{
		return (mIsAttacking && mWeaponBeingUsed == WeaponName.Katana) || (mIsAttacking && mWeaponBeingUsed == WeaponName.Lightsaber);
	}

	private IEnumerator Idle()
	{
		StopJob(mPlayerBlinkJobId);
		mPlayerBlinkJobId = StartJob(PlayerBlink(), true, true, false);
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop);
		}
		mIsMoving = false;
		mIsIdling = true;
		mIsAttacking = false;
		mIsAirAttacking = false;
		Player player = this;
		Player player2 = this;
		bool flag = false;
		player2.mIsJumpingHigher = false;
		player.mIsJumping = flag;
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmSingleShot || AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.Melee)
		{
			PlayAnimation(BaseIdle);
			PlayAnimation(mWeaponIdle);
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsFiring)
			{
				PlayAnimation(BaseIdle);
				PlayAnimation(mWeaponIdle);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			}
			else
			{
				PlayAnimation(BaseIdle);
				PlayAnimation(mWeaponIdle);
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease)
		{
			if (mIsFiring)
			{
				PlayAnimation(BaseIdle);
				PlayAnimation(mWeaponIdle);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			}
			else
			{
				PlayAnimation(BaseIdle);
				PlayAnimation(mWeaponIdle);
			}
		}
		if (!mIsProcessingWeaponChangeRequest && !mIsFiring)
		{
			ProcessWeaponChangeRequest();
		}
		yield return null;
	}

	// Cheat: bloodrush. Only horizontal travel is scaled, so animation timing,
	// attack ranges and jump height still match the rest of the game.
	private float MoveSpeedScale()
	{
		return CheatCodes.SuperSpeed ? 1.8f : 1f;
	}

	private IEnumerator Moving()
	{
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			if (!mIsFiring && AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop != string.Empty)
			{
				mAnimation.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop);
			}
		}
		mAnimRunJobId = StartJob(AnimRun());
		mIsIdling = false;
		mIsMoving = true;
		mLastTimePuffing = Time.time;
		mStartedPuffing = false;
		if (!mIsProcessingWeaponChangeRequest && !mIsFiring)
		{
			ProcessWeaponChangeRequest();
		}
		while (true)
		{
			SetPlayerOrientation();
			float moveScale = MoveSpeedScale();
			Vector3 totalSpeed = ClampMove(new Vector3
			{
				x = Speed.x * moveScale * Time.deltaTime * (0f - Mathf.Sin(DragSpin.TargetAngle * ((float)Math.PI / 180f))),
				y = -0.1f,
				z = Speed.z * moveScale * Time.deltaTime * Mathf.Cos(DragSpin.TargetAngle * ((float)Math.PI / 180f))
			});
			mController.Move(totalSpeed);
			if (!mStartedPuffing && mWeaponBeingUsed != WeaponName.Bowl && !mIsFiring)
			{
				if (Time.time - mLastTimePuffing > 2f)
				{
					mStartedPuffing = true;
					PlayAnimation(Breath);
				}
			}
			else
			{
				mLastTimePuffing = Time.time;
			}
			if (totalSpeed.x > 0f)
			{
				mLastTimeMoved = Time.time;
				if (mShowingArrow)
				{
					HideMovementArrow();
				}
			}
			yield return null;
		}
	}

	public void MoveTo(Vector3 pos, Action reachedDestinationCallback)
	{
		mIsFiring = false;
		mIsStartShooting = false;
		mIsStopShooting = false;
		if (pos.x > mTransform.position.x)
		{
			mTransform.localScale = new Vector3(-1f, mTransform.localScale.y, mTransform.localScale.z);
		}
		else if (pos.x < mTransform.position.x)
		{
			mTransform.localScale = new Vector3(1f, mTransform.localScale.y, mTransform.localScale.z);
		}
		StopJob(mPlayerBlinkJobId);
		StopJob(mBlinkRedJobId);
		StopAllJobs();
		if (!mIsMoving)
		{
			ActorBA.Stop(BaseRunToIdle);
			ActorBA.Stop(mWeaponRunToIdle);
			ActorBA.Stop(BaseIdle);
			ActorBA.Stop(mWeaponIdle);
			ActorBA.Stop(Blink);
			PlayAnimation(BaseRun);
			PlayAnimation(mWeaponRun);
			mIsMoving = true;
		}
		StartJob(MoveToCo(pos, reachedDestinationCallback));
	}

	protected IEnumerator MoveToCo(Vector3 pos, Action reachedDestinationCallback)
	{
		NavMeshAgent agent = base.gameObject.AddComponent<NavMeshAgent>();
		agent.speed = 1.5f;
		agent.acceleration = 4000f;
		agent.angularSpeed = 0f;
		agent.baseOffset = -0.13f;
		agent.enabled = true;
		agent.SetDestination(pos);
		agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
		yield return null;
		float lastX = Position.x;
		while (agent.remainingDistance > 0.1f)
		{
			if (Position.x < lastX)
			{
				mTransform.localScale = new Vector3(1f, mTransform.localScale.y, mTransform.localScale.z);
			}
			else if (Position.x > lastX)
			{
				mTransform.localScale = new Vector3(-1f, mTransform.localScale.y, mTransform.localScale.z);
			}
			lastX = Position.x;
			yield return null;
		}
		mIsDirectionWheelPressed = false;
		mIsMoving = false;
		Player player = this;
		Player player2 = this;
		bool flag = false;
		player2.mIsStopShooting = false;
		player.mIsFiring = flag;
		StopJob(mMovingJobId);
		StopJob(mAnimRunJobId);
		StartJob(StopMoving());
		UnityEngine.Object.Destroy(agent);
		if (reachedDestinationCallback != null)
		{
			reachedDestinationCallback();
		}
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
	}

	private IEnumerator StopMoving()
	{
		StopAnimation(Breath);
		yield return StartCoroutine(StartJobAsCoroutine(AnimStopRun(), out mAnimStopRunJobId));
		StartJob(Idle());
	}

	private IEnumerator JumpHigher(float time)
	{
		yield return new WaitForSeconds(time);
		StopAllJobs();
		mIsSpinning = true;
		StartJob(Jump(true, SpinJumpPower));
	}

	private IEnumerator Jump(bool JumpHigher, float power)
	{
		bool reachedAppex = false;
		bool wasFiring = mIsFiring;
		bool wasStartShooting = mIsStartShooting;
		Player player = this;
		Player player2 = this;
		bool flag = false;
		player2.mIsFiring = false;
		player.mIsStartShooting = flag;
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, true);
		StopAnimation(Breath);
		if (!JumpHigher)
		{
			if (mIsStopShooting)
			{
				mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
			}
			PlayAnimation(BaseStartJump, PlayMode.StopAll);
			PlayAnimation(mWeaponStartJump);
			AudioController.Play("Takeoff");
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop != string.Empty)
			{
				mAnimation.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop);
			}
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
			{
				if (wasFiring)
				{
					if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
					{
						StopContinuousShot(true);
					}
					else if (ContinuousShotStopPressWorker != null)
					{
						mIsFiring = false;
						ContinuousShotStopPressWorker();
					}
				}
			}
			else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmSingleShot)
			{
				if (wasFiring && SingleShotCancelWorker != null)
				{
					SingleShotCancelWorker();
				}
			}
			else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && (wasFiring || wasStartShooting))
			{
				ResetPressReleaseWeapon();
			}
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseStartJump)));
			PlayAnimation(BaseJumpUp);
			PlayAnimation(mWeaponJumpUp);
			mYMovement = power;
		}
		else if (mYMovement > 0f)
		{
			StopAnimation(mWeaponJumpUp);
			PlayAnimation(BaseSpin, PlayMode.StopAll);
			AudioController.Play("Swirl");
			mYMovement = power;
		}
		bool playedJumpDownAnim = false;
		while (true)
		{
			SetPlayerOrientation();
			Vector3 totalSpeed = default(Vector3);
			if (mIsDirectionWheelPressed)
			{
				float moveScale = MoveSpeedScale();
				if (!mIsAirAttacking)
				{
					totalSpeed.x = Speed.x * moveScale * Time.deltaTime * (0f - Mathf.Sin(DragSpin.TargetAngle * ((float)Math.PI / 180f)));
					totalSpeed.z = Speed.z * moveScale * Time.deltaTime * Mathf.Cos(DragSpin.TargetAngle * ((float)Math.PI / 180f));
				}
				else
				{
					totalSpeed.x = Speed.x * Time.deltaTime * (0f - Mathf.Sin(DragSpin.TargetAngle * ((float)Math.PI / 180f))) / Math.Abs(Speed.x * Time.deltaTime * (0f - Mathf.Sin(DragSpin.TargetAngle * ((float)Math.PI / 180f)))) * (Speed.x * Time.deltaTime);
				}
			}
			if (!mIsAirAttacking || !reachedAppex)
			{
				totalSpeed.y = mYMovement * Time.deltaTime;
			}
			totalSpeed = ClampMove(totalSpeed);
			mController.Move(totalSpeed);
			if (mController.isGrounded)
			{
				break;
			}
			if ((!JumpHigher || mYMovement < 0f) && (!mIsAirAttacking || !reachedAppex))
			{
				mYMovement -= Gravity * Time.deltaTime;
			}
			else if (JumpHigher && mYMovement > 0f && (!mIsAirAttacking || !reachedAppex))
			{
				mYMovement -= Gravity / 2f * Time.deltaTime;
			}
			if (mYMovement < 0f && !playedJumpDownAnim)
			{
				reachedAppex = true;
				if (!mIsAirAttacking && !mHasAirStriken)
				{
					mIsSpinning = false;
					playedJumpDownAnim = true;
					PlayAnimation(BaseJumpDown);
					PlayAnimation(mWeaponJumpDown);
					if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop != string.Empty)
					{
						mAnimation.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop);
					}
				}
			}
			yield return null;
		}
		mIsJumping = false;
		mHasAirStriken = false;
		mEnergyRecoveryJobId = StartJob(StartEnergyRecovery(), true, true, false);
		yield return null;
		PlayAnimation(BaseLand);
		PlayAnimation(mWeaponLand);
		AudioController.Play("Land");
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseLand)));
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
		mIsJumping = false;
		mIsJumpingHigher = false;
		if (mIsDirectionWheelPressed && !mIsMoving)
		{
			mMovingJobId = StartJob(Moving());
		}
		else if (!mIsMoving)
		{
			StartJob(Idle());
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot && mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
		{
			MonoBehaviour.print("Calling continuous shot from jump");
			ContinuousShotFire();
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
		{
			WarmupReleaseWeapon();
		}
	}

	private IEnumerator AttackInit()
	{
		mIsAttacking = true;
		mHitButton = false;
		float strikePoseTime = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[0].PoseTime / mPoseTimeDivider;
		StopAnimation(Breath);
		while (true)
		{
			mLastMotionPos = Vector3.zero;
			float lastMovementDirection = DragSpin.TargetAngle;
			yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[0].Anim_PreSwing)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[0].Anim_Swing)));
			float lastTime = Time.time;
			while (!mHitButton && Time.time - lastTime < strikePoseTime)
			{
				if (base.IsPaused)
				{
					lastTime += Time.deltaTime;
				}
				yield return null;
			}
			if (!mHitButton || AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings.Length <= 1)
			{
				break;
			}
			mHitButton = false;
			if (((lastMovementDirection <= 180f && DragSpin.TargetAngle > 180f) || (lastMovementDirection >= 180f && DragSpin.TargetAngle < 180f)) && mWeaponChangeRequestList != null)
			{
				if (mWeaponChangeRequestList.Count == 0)
				{
					if (Time.time - lastTime < strikePoseTime)
					{
						yield return new WaitForSeconds(strikePoseTime - (Time.time - lastTime));
					}
					SetPlayerOrientation();
					continue;
				}
				SetPlayerOrientation();
				yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[0].Anim_StopStriking)));
				mIsAttacking = false;
				if (mIsDirectionWheelPressed && !mIsMoving)
				{
					mMovingJobId = StartJob(Moving());
				}
				else if (!mIsMoving)
				{
					StartJob(Idle());
				}
				yield break;
			}
			StartJob(AttackRe(1));
			yield break;
		}
		yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[0].Anim_StopStriking)));
		mIsAttacking = false;
		if (mIsDirectionWheelPressed && !mIsMoving)
		{
			mMovingJobId = StartJob(Moving());
		}
		else if (!mIsMoving)
		{
			StartJob(Idle());
		}
	}

	private IEnumerator AttackRe(int position)
	{
		mIsAttacking = true;
		mHitButton = false;
		float strikePoseTime = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].PoseTime / mPoseTimeDivider;
		float lastMovementDirection = DragSpin.TargetAngle;
		yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_PreSwing)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_Swing)));
		float lastTime = Time.time;
		if (position < AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings.Length - 1)
		{
			if (!mHitButton)
			{
				StartJob(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_Pose));
			}
			while (!mHitButton && Time.time - lastTime < strikePoseTime)
			{
				if (base.IsPaused)
				{
					lastTime += Time.deltaTime;
				}
				yield return null;
			}
		}
		else
		{
			mHitButton = false;
			StartJob(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_Pose));
			while (Time.time - lastTime < strikePoseTime)
			{
				if (base.IsPaused)
				{
					lastTime += Time.deltaTime;
				}
				yield return null;
			}
		}
		if (mHitButton && position < AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings.Length - 1)
		{
			mHitButton = false;
			if ((lastMovementDirection <= 180f && DragSpin.TargetAngle > 180f) || (lastMovementDirection >= 180f && DragSpin.TargetAngle < 180f))
			{
				if (Time.time - mLastTimeHitButtonPressed < HitButtonPressMaxTime)
				{
					if (mWeaponChangeRequestList == null)
					{
						yield break;
					}
					if (mWeaponChangeRequestList.Count == 0)
					{
						if (Time.time - lastTime < strikePoseTime)
						{
							StartJob(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_Pose));
							yield return new WaitForSeconds(strikePoseTime - (Time.time - lastTime));
						}
						SetPlayerOrientation();
						StartJob(AttackInit());
						yield break;
					}
					SetPlayerOrientation();
					yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_StopStriking)));
					mIsAttacking = false;
					if (mIsDirectionWheelPressed && !mIsMoving)
					{
						mMovingJobId = StartJob(Moving());
					}
					else if (!mIsMoving)
					{
						StartJob(Idle());
					}
				}
				else
				{
					yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_StopStriking)));
					mIsAttacking = false;
					if (mIsDirectionWheelPressed && !mIsMoving)
					{
						mMovingJobId = StartJob(Moving());
					}
					else if (!mIsMoving)
					{
						StartJob(Idle());
					}
				}
			}
			else if (position + 1 < AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings.Length)
			{
				StartJob(AttackRe(position + 1));
			}
			else
			{
				StartJob(AttackInit());
			}
		}
		else
		{
			yield return StartCoroutine(StartJobAsCoroutine(PlayWeaponAnimations(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeSwings[position].Anim_StopStriking)));
			mIsAttacking = false;
			if (mIsDirectionWheelPressed && !mIsMoving)
			{
				mMovingJobId = StartJob(Moving());
			}
			else if (!mIsMoving)
			{
				StartJob(Idle());
			}
		}
	}

	private IEnumerator AirAttack()
	{
		if (mHasAirStriken || !(mYMovement > 0f))
		{
			yield break;
		}
		mIsAirAttacking = true;
		while (true)
		{
			if (mTransform.position.y < MinHeightToAirStrike)
			{
				yield return null;
				continue;
			}
			if ((mCurrentNumberOfSwings < AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MaxSwingsWhileInAirWithoutHittingEnemy || mStrokeEnemyInLastHit) && mCurrentNumberOfSwings < 8 + DataManager.Instance.FatWingsLevel / 2)
			{
				if (mHitButton)
				{
					mHitButton = false;
					mHasAirStriken = true;
					if (mCurrentNumberOfSwings % 2 == 0)
					{
						PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing01_1, PlayMode.StopAll);
						yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing01_1)));
						int rand = UnityEngine.Random.Range(0, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.Swing01Sound.Length);
						string swingSound = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.Swing01Sound[rand];
						AudioController.Play(swingSound);
						PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing01_2);
						mStrokeEnemyInLastHit = AirHit(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.AirSwing01Range);
						yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing01_2)));
					}
					else
					{
						PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing02_1, PlayMode.StopAll);
						yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing02_1)));
						int rand2 = UnityEngine.Random.Range(0, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.Swing02Sound.Length);
						string swingSound2 = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.Swing02Sound[rand2];
						AudioController.Play(swingSound2);
						PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing02_2);
						mStrokeEnemyInLastHit = AirHit(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.AirSwing02Range);
						yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MeleeAttackAnimations.MeleeWeaponAirSwing02_2)));
					}
					mCurrentNumberOfSwings++;
					yield return null;
					continue;
				}
				mIsAirAttacking = false;
				break;
			}
			mIsAirAttacking = false;
			break;
		}
		mCurrentNumberOfSwings = 0;
		mIsAirAttacking = false;
	}

	private bool AirHit(float range)
	{
		RaycastHit[] array = Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.2f, mTransform.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), range, mEnemyWeaponLayerMask);
		if (array.Length > 0)
		{
			RaycastHit[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit raycastHit = array2[i];
				raycastHit.collider.SendMessageUpwards("AirHit", new WeaponDamageInfo(raycastHit.point, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), MeleeHitType.AirHit, 2f * mTransform.localScale.x * -1f, mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
			}
		}
		return array.Length > 0;
	}

	private IEnumerator WeaponKODeadAnimations(float time)
	{
		if (time == 0f)
		{
			time = float.MaxValue;
		}
		float lastTime = Time.time;
		while (Time.time - lastTime < time)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.MinRandomKODeadInterval, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.MaxRandomKODeadInterval));
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomKODeadAnimation.Length > 0)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomAnimationSound.Length > 0)
				{
					int soundNumber = UnityEngine.Random.Range(0, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomAnimationSound.Length);
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomAnimationSound[soundNumber]);
				}
				int animNumber = UnityEngine.Random.Range(0, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomKODeadAnimation.Length);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomKODeadAnimation[animNumber]);
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomKODeadAnimation[animNumber])));
			}
		}
	}

	private IEnumerator KO(string baseImpactAnim)
	{
		mIsKO = true;
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, true);
		bool wasPlayingStopShootingAnim = ActorBA.IsPlaying(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
		if (mIsStopShooting)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
			MonoBehaviour.print(ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time);
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime > 0f && wasPlayingStopShootingAnim)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
		}
		StopAnimation(Breath);
		PlayAnimation(baseImpactAnim, PlayMode.StopAll);
		PlayAnimation(mWeaponKo1);
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsFiring)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime == 0f)
				{
					if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
					{
						StopContinuousShot();
					}
					else if (ContinuousShotStopPressWorker != null)
					{
						mIsFiring = false;
						ContinuousShotStopPressWorker();
					}
				}
				else if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
				{
					StopContinuousShot(true);
				}
				else if (ContinuousShotStopPressWorker != null)
				{
					mIsFiring = false;
					ContinuousShotStopPressWorker();
				}
			}
			else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime > 0f && wasPlayingStopShootingAnim && AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving != string.Empty)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving].time = mStopContinuousAnimationTime;
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmSingleShot)
		{
			if (mIsFiring && SingleShotCancelWorker != null)
			{
				SingleShotCancelWorker();
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && (mIsFiring || mIsStartShooting))
		{
			ResetPressReleaseWeapon();
		}
		Player player = this;
		Player player2 = this;
		Player player3 = this;
		Player player4 = this;
		Player player5 = this;
		Player player6 = this;
		bool flag = false;
		player6.mIsAttacking = false;
		player.mIsStartShooting = (player2.mIsStopShooting = (player3.mIsFiring = (player4.mIsIdling = (player5.mIsMoving = flag))));
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(baseImpactAnim)));
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
		PlayAnimation(BaseKo2, PlayMode.StopAll);
		PlayAnimation(mWeaponKo2);
		if (Energy <= 0f || VariableEnergy <= 0f)
		{
			mIsDead = true;
			NotifyPlayerDead();
			yield break;
		}
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseKo2)));
		PlayAnimation(mWeaponKoLoop);
		yield return StartCoroutine(StartJobAsCoroutine(WeaponKODeadAnimations(1f)));
		PlayAnimation(BaseGetup, PlayMode.StopAll);
		PlayAnimation(mWeaponGetup);
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseGetup)));
		mIsKO = false;
		mGettingHit = false;
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
		if (mIsDirectionWheelPressed && !mIsMoving)
		{
			mMovingJobId = StartJob(Moving());
		}
		else if (!mIsMoving)
		{
			StartJob(Idle());
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
			{
				ContinuousShotFire();
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
		{
			WarmupReleaseWeapon();
		}
	}

	private IEnumerator Death()
	{
		mIsKO = true;
		mIsDead = true;
		if (mIsStopShooting)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
		}
		StopAnimation(Breath);
		PlayAnimation(BaseDeath01, PlayMode.StopAll);
		PlayAnimation(mWeaponDeath01);
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsFiring)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime == 0f)
				{
					if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
					{
						StopContinuousShot();
					}
					else if (ContinuousShotStopPressWorker != null)
					{
						mIsFiring = false;
						ContinuousShotStopPressWorker();
					}
				}
				else if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
				{
					StopContinuousShot(true);
				}
				else if (ContinuousShotStopPressWorker != null)
				{
					mIsFiring = false;
					ContinuousShotStopPressWorker();
				}
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmSingleShot)
		{
			if (mIsFiring && SingleShotCancelWorker != null)
			{
				SingleShotCancelWorker();
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && (mIsFiring || mIsStartShooting))
		{
			ResetPressReleaseWeapon();
		}
		Player player = this;
		Player player2 = this;
		Player player3 = this;
		Player player4 = this;
		Player player5 = this;
		Player player6 = this;
		bool flag = false;
		player6.mIsAttacking = false;
		player.mIsStartShooting = (player2.mIsStopShooting = (player3.mIsFiring = (player4.mIsIdling = (player5.mIsMoving = flag))));
		NotifyPlayerDead();
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseDeath01)));
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
		PlayAnimation(BaseDeath02, PlayMode.StopAll);
		PlayAnimation(mWeaponDeath02);
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseDeath02)));
		PlayAnimation(mWeaponDeathLoop);
		StartJob(WeaponKODeadAnimations(0f));
		while (true)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 3f));
			PlayAnimation(BaseDeathTwitch);
			PlayAnimation(mWeaponDeathTwitch);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseDeathTwitch)));
			PlayAnimation(mWeaponDeathLoop);
		}
	}

	private IEnumerator Smashed(bool dead)
	{
		mIsKO = true;
		bool wasPlayingStopShootingAnim = ActorBA.IsPlaying(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
		if (mIsStopShooting)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
			MonoBehaviour.print(ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time);
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime > 0f && wasPlayingStopShootingAnim)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
		}
		PlayAnimation(BaseFall01, PlayMode.StopAll);
		PlayAnimation(mWeaponFall01);
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsFiring)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime == 0f)
				{
					if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
					{
						StopContinuousShot();
					}
					else if (ContinuousShotStopPressWorker != null)
					{
						mIsFiring = false;
						ContinuousShotStopPressWorker();
					}
				}
				else if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
				{
					StopContinuousShot(true);
				}
				else if (ContinuousShotStopPressWorker != null)
				{
					mIsFiring = false;
					ContinuousShotStopPressWorker();
				}
			}
			else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime > 0f && wasPlayingStopShootingAnim)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving].time = mStopContinuousAnimationTime;
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmSingleShot)
		{
			if (mIsFiring && SingleShotCancelWorker != null)
			{
				SingleShotCancelWorker();
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && (mIsFiring || mIsStartShooting))
		{
			ResetPressReleaseWeapon();
		}
		mBeingSmashedInAir = true;
		Player player = this;
		Player player2 = this;
		Player player3 = this;
		Player player4 = this;
		Player player5 = this;
		Player player6 = this;
		Player player7 = this;
		Player player8 = this;
		Player player9 = this;
		Player player10 = this;
		bool flag = false;
		player10.mIsJumpingHigher = false;
		player.mIsStartShooting = (player2.mIsStopShooting = (player3.mIsFiring = (player4.mIsIdling = (player5.mIsAirAttacking = (player6.mIsAttacking = (player7.mIsSpinning = (player8.mIsMoving = (player9.mIsJumping = flag))))))));
		mYMovement = 6f;
		while (true)
		{
			Vector3 totalSpeed = ClampMove(new Vector3
			{
				x = Speed.x * Time.deltaTime * mTransform.localScale.x,
				y = mYMovement * Time.deltaTime
			}, true);
			mController.Move(totalSpeed);
			if (mController.isGrounded)
			{
				break;
			}
			mYMovement -= Gravity * Time.deltaTime;
			yield return null;
		}
		mIsJumping = false;
		mHasAirStriken = false;
		yield return null;
		mBeingSmashedInAir = false;
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
		if (!dead)
		{
			PlayAnimation(BaseFall02, PlayMode.StopAll);
			PlayAnimation(mWeaponFall02);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseFall02)));
			PlayAnimation(mWeaponKoLoop);
			yield return StartCoroutine(StartJobAsCoroutine(WeaponKODeadAnimations(1f)));
			StopAnimation(mWeaponKoLoop);
			PlayAnimation(BaseGetup, PlayMode.StopAll);
			PlayAnimation(mWeaponGetup);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseGetup)));
			mIsKO = false;
			mGettingHit = false;
			if (mIsDirectionWheelPressed && !mIsMoving)
			{
				mMovingJobId = StartJob(Moving());
			}
			else if (!mIsMoving)
			{
				StartJob(Idle());
			}
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
			{
				if (mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
				{
					ContinuousShotFire();
				}
			}
			else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
			{
				WarmupReleaseWeapon();
			}
			yield break;
		}
		NotifyPlayerDead();
		PlayAnimation(BaseFall02Death, PlayMode.StopAll);
		PlayAnimation(mWeaponFall02Death);
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseFall02Death)));
		PlayAnimation(mWeaponDeathLoop);
		while (true)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 3f));
			PlayAnimation(BaseDeathTwitch);
			PlayAnimation(mWeaponDeathTwitch);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseDeathTwitch)));
			PlayAnimation(mWeaponDeathLoop);
		}
	}

	private IEnumerator Hit(bool front)
	{
		mIsHit = true;
		bool wasPlayingStopShootingAnim = ActorBA.IsPlaying(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
		if (mIsStopShooting)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime > 0f && wasPlayingStopShootingAnim)
		{
			mStopContinuousAnimationTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time;
		}
		StopAnimation(Breath);
		if (front)
		{
			PlayAnimation(BaseHit2, PlayMode.StopAll);
			PlayAnimation(mWeaponHit2);
		}
		else
		{
			PlayAnimation(BaseHit1, PlayMode.StopAll);
			PlayAnimation(mWeaponHit1);
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsFiring)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime == 0f)
				{
					if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
					{
						StopContinuousShot();
					}
					else if (ContinuousShotStopPressWorker != null)
					{
						mIsFiring = false;
						ContinuousShotStopPressWorker();
					}
				}
				else if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
				{
					StopContinuousShot(true);
				}
				else if (ContinuousShotStopPressWorker != null)
				{
					mIsFiring = false;
					ContinuousShotStopPressWorker();
				}
			}
			else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime > 0f && wasPlayingStopShootingAnim && AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving != string.Empty)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving].time = mStopContinuousAnimationTime;
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmSingleShot)
		{
			if (mIsFiring && SingleShotCancelWorker != null)
			{
				SingleShotCancelWorker();
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && (mIsFiring || mIsStartShooting))
		{
			ResetPressReleaseWeapon();
		}
		Player player = this;
		Player player2 = this;
		Player player3 = this;
		Player player4 = this;
		Player player5 = this;
		Player player6 = this;
		bool flag = false;
		player6.mIsAttacking = false;
		player.mIsStartShooting = (player2.mIsStopShooting = (player3.mIsFiring = (player4.mIsIdling = (player5.mIsMoving = flag))));
		if (front)
		{
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseHit2)));
		}
		else
		{
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseHit1)));
		}
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
		if (front)
		{
			PlayAnimation(BaseStopHit2, PlayMode.StopAll);
			PlayAnimation(mWeaponStopHit2);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseStopHit2)));
		}
		else
		{
			PlayAnimation(BaseStopHit1, PlayMode.StopAll);
			PlayAnimation(mWeaponStopHit1);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseStopHit1)));
		}
		mIsHit = false;
		mGettingHit = false;
		if (mIsDirectionWheelPressed && !mIsMoving)
		{
			mMovingJobId = StartJob(Moving());
		}
		else if (!mIsMoving)
		{
			StartJob(Idle());
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot)
		{
			if (mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
			{
				ContinuousShotFire();
			}
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmPressAndRelease && mIsHitButtonPressed && !mIsFiring && !mIsProcessingWeaponChangeRequest)
		{
			WarmupReleaseWeapon();
		}
	}

	private IEnumerator AnimRun()
	{
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingToIdle);
		if (ActorBA.IsPlaying(mWeaponInIdle))
		{
			float animTime = ActorBA[mWeaponInIdle].time;
			StopAnimation(mWeaponInIdle);
			ActorBA[mWeaponInRun].time = animTime;
			PlayAnimation(mWeaponInRun);
		}
		PlayAnimation(BaseIdleToRun);
		PlayAnimation(mWeaponIdleToRun);
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseIdleToRun)));
		PlayAnimation(BaseRun);
		PlayAnimation(mWeaponRun);
	}

	private IEnumerator AnimStopRun()
	{
		if (ActorBA.IsPlaying(mWeaponInRun))
		{
			float animTime = ActorBA[mWeaponInRun].time;
			StopAnimation(mWeaponInRun);
			ActorBA[mWeaponInIdle].time = animTime;
			PlayAnimation(mWeaponInIdle);
		}
		PlayAnimation(BaseRunToIdle);
		PlayAnimation(mWeaponRunToIdle);
		yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(BaseRunToIdle)));
	}

	protected void SetPlayerOrientation()
	{
		if ((mDirectionWheelDeadZoneEnabled && DragSpin.TargetAngle > mDeadZoneAngleDelta && DragSpin.TargetAngle < 180f - mDeadZoneAngleDelta && mTransform.localScale.x != 1f) || (!mDirectionWheelDeadZoneEnabled && DragSpin.TargetAngle > 0.1f && DragSpin.TargetAngle < 179.9f && mTransform.localScale.x != 1f))
		{
			Vector3 localScale = new Vector3
			{
				x = Mathf.Abs(mTransform.localScale.x),
				y = 1.4142135f,
				z = 1f
			};
			mTransform.localScale = localScale;
		}
		else if ((DragSpin.TargetAngle > 180f + mDeadZoneAngleDelta && DragSpin.TargetAngle < 360f - mDeadZoneAngleDelta && mTransform.localScale.x != -1f) || (!mDirectionWheelDeadZoneEnabled && DragSpin.TargetAngle > 180.1f && mTransform.localScale.x != -1f))
		{
			Vector3 localScale2 = new Vector3
			{
				x = Mathf.Abs(mTransform.localScale.x) * -1f,
				y = 1.4142135f,
				z = 1f
			};
			mTransform.localScale = localScale2;
		}
	}

	private IEnumerator PlayWeaponAnimations(WeaponAnimation[] weaponAnims)
	{
		InventoryWeapon iwbu = DataManager.Instance.GetWeapon(mWeaponBeingUsed);
		WeaponName wbu = mWeaponBeingUsed;
		ActorBA.animation.Stop();
		for (int n = 0; n < weaponAnims.Length; n++)
		{
			if (weaponAnims[n].SwingSound != string.Empty)
			{
				AudioController.Play(weaponAnims[n].SwingSound);
			}
			if (weaponAnims[n].GruntSound != string.Empty)
			{
				AudioController.Play(weaponAnims[n].GruntSound);
			}
			if (weaponAnims[n].AnimTime == 0f)
			{
				PlayAnimation(weaponAnims[n].Anim);
				for (int m = 0; m < weaponAnims[n].ConcurrentAnimations.Length; m++)
				{
					PlayAnimation(weaponAnims[n].ConcurrentAnimations[m]);
				}
				if (weaponAnims[n].CollisionDelay == 0f)
				{
					if (weaponAnims[n].Collide)
					{
						RaycastHit[] hits = Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), weaponAnims[n].CollisionRange + 0.4f, mHittableLayersMask);
						RaycastHit[] array = hits;
						for (int i = 0; i < array.Length; i++)
						{
							RaycastHit hitInfo = array[i];
							if (wbu == WeaponName.Lightsaber)
							{
								hitInfo.collider.SendMessageUpwards("LightsaberHit", new WeaponDamageInfo(hitInfo.point, WeaponDamage, iwbu.IsCriticalHit(), weaponAnims[n].HitType, weaponAnims[n].SlideForce * mTransform.localScale.x * -1f, wbu), SendMessageOptions.DontRequireReceiver);
							}
							else
							{
								hitInfo.collider.SendMessageUpwards("MeleeHit", new WeaponDamageInfo(hitInfo.point, WeaponDamage, iwbu.IsCriticalHit(), weaponAnims[n].HitType, weaponAnims[n].SlideForce * mTransform.localScale.x * -1f, wbu), SendMessageOptions.DontRequireReceiver);
							}
						}
					}
					yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(weaponAnims[n].Anim)));
					continue;
				}
				yield return new WaitForSeconds(mAnimation[weaponAnims[n].Anim].length / mAnimation[weaponAnims[n].Anim].speed * weaponAnims[n].CollisionDelay);
				if (weaponAnims[n].Collide)
				{
					RaycastHit[] hits2 = Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), weaponAnims[n].CollisionRange + 0.4f, mHittableLayersMask);
					RaycastHit[] array2 = hits2;
					for (int j = 0; j < array2.Length; j++)
					{
						RaycastHit hitInfo2 = array2[j];
						if (wbu == WeaponName.Lightsaber)
						{
							hitInfo2.collider.SendMessageUpwards("LightsaberHit", new WeaponDamageInfo(hitInfo2.point, WeaponDamage, iwbu.IsCriticalHit(), weaponAnims[n].HitType, weaponAnims[n].SlideForce * mTransform.localScale.x * -1f, wbu), SendMessageOptions.DontRequireReceiver);
						}
						else
						{
							hitInfo2.collider.SendMessageUpwards("MeleeHit", new WeaponDamageInfo(hitInfo2.point, WeaponDamage, iwbu.IsCriticalHit(), weaponAnims[n].HitType, weaponAnims[n].SlideForce * mTransform.localScale.x * -1f, wbu), SendMessageOptions.DontRequireReceiver);
						}
					}
				}
				yield return new WaitForSeconds(mAnimation[weaponAnims[n].Anim].length / mAnimation[weaponAnims[n].Anim].speed * (1f - weaponAnims[n].CollisionDelay));
			}
			else
			{
				PlayAnimation(weaponAnims[n].Anim);
				for (int k = 0; k < weaponAnims[n].ConcurrentAnimations.Length; k++)
				{
					PlayAnimation(weaponAnims[n].ConcurrentAnimations[k]);
				}
				yield return new WaitForSeconds(weaponAnims[n].AnimTime);
			}
		}
		yield return null;
	}

	private IEnumerator PlayerBlink()
	{
		while (true)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2.5f));
			if (!mIsAttacking && !mIsAirAttacking && (!mIsFiring || mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo <= 0) && !mIsMoving && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest && mWeaponBeingUsed != WeaponName.Bazooka)
			{
				PlayAnimation(Blink);
			}
		}
	}

	private IEnumerator WeaponIdleRunAnimations()
	{
		while (true)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.MinRandomIdleRunInterval, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.MaxRandomIdleRunInterval));
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomIdleRunAnimation.Length > 0 && !mIsAttacking && !mIsAirAttacking && !mIsFiring && !mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead && !mIsProcessingWeaponChangeRequest)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomAnimationSound.Length > 0)
				{
					int soundNumber = UnityEngine.Random.Range(0, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomAnimationSound.Length);
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomAnimationSound[soundNumber]);
				}
				int animNumber = UnityEngine.Random.Range(0, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomIdleRunAnimation.Length);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomIdleRunAnimation[animNumber]);
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.RandomIdleRunAnimation[animNumber])));
			}
		}
	}

	private void SingleShotFire()
	{
		if (!(Time.time - mLastTimeHitButtonPressed > AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MinTimeBetweenShots))
		{
			if (UICamera.padDiagnostics)
			{
				Debug.Log("SHOT blocked dt=" + (Time.time - mLastTimeHitButtonPressed).ToString("F2") + " min=" + AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MinTimeBetweenShots.ToString("F2"));
			}
			return;
		}
		mLastTimeHitButtonPressed = Time.time;
		if (UICamera.padDiagnostics)
		{
			Debug.Log("SHOT fired w=" + mWeaponBeingUsed + " ammo=" + mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo);
		}
		StartJob(SingleShotFireCo());
		if (SingleShotWorker != null)
		{
			if (SingleShotKillable)
			{
				SingleShotWorkerJobId = StartJob(SingleShotWorker());
			}
			else
			{
				SingleShotWorkerJobId = StartJob(SingleShotWorker(), true, true, false);
			}
		}
		else
		{
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
		}
	}

	private IEnumerator SingleShotFireCo()
	{
		mIsFiring = true;
		if (mInventoryWeaponBeingUsed.NumShotsBeforeReload != null)
		{
			AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].NumShotsBeforeReload = mInventoryWeaponBeingUsed.NumShotsBeforeReload[mInventoryWeaponBeingUsed.CurrentLevel - 1];
		}
		if (mIsMoving)
		{
			StopAnimation(Breath);
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber < AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].NumShotsBeforeReload - 1)
			{
				mIsReloading = false;
				AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber++;
				StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
				StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootTime == 0f)
				{
					yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot)));
				}
				else
				{
					yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootTime);
				}
			}
			else
			{
				mIsReloading = true;
				AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber = 0;
				StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
				StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReload);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReload);
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReloadTime == 0f)
				{
					yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReload)));
				}
				else
				{
					yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReloadTime);
				}
			}
			mLastTimePuffing = Time.time;
			mStartedPuffing = false;
		}
		else if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber < AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].NumShotsBeforeReload - 1)
		{
			mIsReloading = false;
			AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber++;
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootTime == 0f)
			{
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot)));
			}
			else
			{
				yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootTime);
			}
		}
		else
		{
			mIsReloading = true;
			AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber = 0;
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReload);
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReload);
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootFlame);
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReloadTime == 0f)
			{
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReload)));
			}
			else
			{
				yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootReloadTime);
			}
		}
		mIsFiring = false;
		if (!mIsProcessingWeaponChangeRequest)
		{
			ProcessWeaponChangeRequest();
		}
	}

	private void ContinuousShotFire()
	{
		if (Time.time - mLastTimeHitButtonPressed > AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].MinTimeBetweenShots)
		{
			mLastTimeHitButtonPressed = Time.time;
			if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
			{
				mIsFiring = true;
				StopJob(mStopContinuousShotJobId);
				mContinuousShotJobId = StartJob(ContinuousShotFireCo());
			}
			if (ContinuousShotPressWorker != null)
			{
				ContinuousShotPressWorker();
			}
		}
	}

	private IEnumerator ContinuousShotFireCo()
	{
		mIsStopShooting = false;
		if (mIsMoving)
		{
			StopAnimation(Breath);
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
			mIsStartShooting = true;
			float initTime = Time.time;
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DelayBeforeLoop == 0f)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound != string.Empty)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound, 0.1f);
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound != string.Empty)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
				}
			}
			else
			{
				mContinuousShotSoundsJobId = StartJob(ContinuousShotSounds());
			}
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.PositioningAnimation);
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting != string.Empty)
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting);
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting)));
			}
			mIsStartShooting = false;
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DelayBeforeLoop == 0f)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.NumberOfShotsInLoop == 0)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
				}
				else
				{
					StopSound(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShotSoundMinTime);
					StartSound(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.NumberOfShotsInLoop, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IntervalBetweenShots);
				}
			}
			if (!mIsMoving)
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			}
			else
			{
				StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.AdditionalRunBaseLoop);
			}
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
			mLastTimePuffing = Time.time;
			mStartedPuffing = false;
		}
		else
		{
			mIsStartShooting = true;
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.PositioningAnimation);
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DelayBeforeLoop == 0f)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound != string.Empty)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound, 0.1f);
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound != string.Empty)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
				}
			}
			else
			{
				mContinuousShotSoundsJobId = StartJob(ContinuousShotSounds());
			}
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting != string.Empty)
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting);
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting)));
			}
			mIsStartShooting = false;
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DelayBeforeLoop == 0f)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.NumberOfShotsInLoop == 0)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
				}
				else
				{
					StopSound(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShotSoundMinTime);
					StartSound(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.NumberOfShotsInLoop, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IntervalBetweenShots);
				}
			}
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
		}
		yield return null;
	}

	private IEnumerator ContinuousShotSounds()
	{
		AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound);
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound != string.Empty)
		{
			AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
		}
		AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, 1f, AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DelayBeforeLoop);
		yield return null;
	}

	private void StopContinuousShot(bool nonMoving = false)
	{
		StopJob(mContinuousShotJobId);
		StopJob(mContinuousShotSoundsJobId);
		mStopContinuousShotJobId = StartJob(StopContinuousShotFireCo(nonMoving));
		if (ContinuousShotStopPressWorker != null)
		{
			ContinuousShotStopPressWorker();
		}
	}

	private IEnumerator StopContinuousShotFireCo(bool nonMoving)
	{
		mIsStartShooting = false;
		mIsFiring = true;
		float StopShootingStarted = 0f;
		if (mIsMoving)
		{
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving != string.Empty)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving].time = mStopContinuousAnimationTime;
			}
			if (mIsStopShooting)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time = mStopContinuousAnimationTime;
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving].time = mStopContinuousAnimationTime;
			}
			else
			{
				mIsStopShooting = true;
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopStartSoundWhenStopping && AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound != string.Empty)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound, 0.05f);
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.NumberOfShotsInLoop == 0)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, 0.1f);
				}
				else
				{
					StopSound(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShotSoundMinTime);
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound != string.Empty)
				{
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound);
				}
			}
			if (!nonMoving)
			{
				StopShootingStarted = Time.time;
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
			}
			else
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			}
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime == 0f)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting != string.Empty)
				{
					yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting)));
				}
			}
			else
			{
				yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime);
			}
			mIsStopShooting = false;
		}
		else
		{
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving != string.Empty)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving].time = mStopContinuousAnimationTime;
			}
			if (mIsStopShooting)
			{
				ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].time = mStopContinuousAnimationTime;
			}
			else
			{
				mIsStopShooting = true;
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopStartSoundWhenStopping && AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound != string.Empty)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound, 0.05f);
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.NumberOfShotsInLoop == 0)
				{
					AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, 0.1f);
				}
				else
				{
					StopSound(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShotSoundMinTime);
				}
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound != string.Empty)
				{
					AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingSound);
				}
			}
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			if (!nonMoving)
			{
				StopShootingStarted = Time.time;
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
			}
			else
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingNonMoving);
			}
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime == 0f)
			{
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting)));
			}
			else
			{
				yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime);
			}
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			mIsStopShooting = false;
		}
		mIsFiring = false;
		if (mIsJumping || mIsJumpingHigher || mIsHit || mIsKO || mIsDead)
		{
			yield break;
		}
		if (!mIsProcessingWeaponChangeRequest)
		{
			ProcessWeaponChangeRequest();
		}
		if (mIsProcessingWeaponChangeRequest)
		{
			yield break;
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType == WeaponType.FirearmContinuousShot && mHitButton)
		{
			ContinuousShotFire();
		}
		else
		{
			if (!(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingToIdle != string.Empty))
			{
				yield break;
			}
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting != string.Empty)
			{
				float waitTime = ActorBA[AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting].length - (Time.time - StopShootingStarted) - AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShootingTime;
				if (waitTime > 0f)
				{
					yield return new WaitForSeconds(waitTime);
				}
			}
			if (!mIsMoving)
			{
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop != string.Empty)
				{
					StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
				}
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingToIdle);
			}
		}
	}

	private void WarmupReleaseWeapon()
	{
		if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
		{
			mWarmupReleaseWeaponJobId = StartJob(WarmupReleaseWeaponCo());
			mPressWorkerJobId = StartJob(PressWorker());
			mDataManager.SetWeaponAmmo(mWeaponBeingUsed, mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo - 1);
			return;
		}
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
		if (DataManager.Instance.AutoWeapon)
		{
			WeaponName mostPowerfulWeaponWithAmmo = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
			if (mostPowerfulWeaponWithAmmo != WeaponName.Nada && mostPowerfulWeaponWithAmmo != WeaponName.Bowl)
			{
				SwitchWeapon(mostPowerfulWeaponWithAmmo);
				mWeaponShift.SetWeapon(mostPowerfulWeaponWithAmmo);
			}
		}
	}

	private IEnumerator WarmupReleaseWeaponCo()
	{
		mIsFiring = true;
		mIsStartShooting = false;
		mStartWarmupTime = Time.time;
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound);
		PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting);
		yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingTime);
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ReadyToShootSound);
		PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ReadyToShoot);
		yield return null;
	}

	private void ShootReleaseWeapon()
	{
		mIsStartShooting = true;
		mIsFiring = true;
		if (Time.time - mStartWarmupTime > AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingTime + 0.3f)
		{
			AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ReadyToShootSound, 0.1f);
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
			mShootReleaseWeaponJobId = StartJob(ShootReleaseWeaponCo());
			StartJob(ReleaseWorker());
		}
		else
		{
			ResetPressReleaseWeapon();
		}
	}

	private void ResetPressReleaseWeapon()
	{
		mIsFiring = false;
		mIsStartShooting = false;
		StopJob(mWarmupReleaseWeaponJobId);
		AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingSound, 0.1f);
		AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ReadyToShootSound, 0.1f);
		AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, 0.1f);
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShooting);
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ReadyToShoot);
		StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
		if (!mIsJumping && !mIsJumpingHigher && !mIsHit && !mIsKO && !mIsDead)
		{
			if (!mIsMoving)
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingToIdle);
			}
			else
			{
				PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
			}
		}
		if (CancelPressReleaseWorker != null)
		{
			StopJob(mPressWorkerJobId);
			CancelPressReleaseWorker(true);
		}
		if (!mIsProcessingWeaponChangeRequest)
		{
			ProcessWeaponChangeRequest();
		}
	}

	private IEnumerator ShootReleaseWeaponCo()
	{
		PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
		yield return new WaitForSeconds(2.6f);
		mIsFiring = false;
		mIsStartShooting = false;
		if (mIsJumping || mIsJumpingHigher || mIsHit || mIsKO || mIsDead)
		{
			yield break;
		}
		if (!mIsProcessingWeaponChangeRequest)
		{
			StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.Shoot);
			if (ProcessWeaponChangeRequest())
			{
				yield break;
			}
		}
		if (mIsProcessingWeaponChangeRequest)
		{
			yield break;
		}
		if (mHitButton)
		{
			WarmupReleaseWeapon();
		}
		else if (!mIsMoving)
		{
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop != string.Empty)
			{
				StopAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.IdleShootingBaseLoop);
			}
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingToIdle);
		}
		else
		{
			PlayAnimation(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StopShooting);
		}
	}

	// Cheat codes tinyterrors / fullmoon: enemy bites, cakes, vomit and smashes
	// land softer under tinyterrors and hit twice as hard under fullmoon.
	private static float ScaleEnemyDamage(float energy)
	{
		float num = energy;
		if (CheatCodes.ShrinkEnemies)
		{
			num = (float)Mathf.RoundToInt(num * CheatCodes.EnemyDamageScale);
		}
		if (CheatCodes.FullMoon)
		{
			num *= CheatCodes.FullMoonDamageScale;
		}
		if (num == energy)
		{
			return energy;
		}
		num = Mathf.Max(1f, num);
		Debug.Log("[Cheat] enemy damage " + energy + " -> " + num);
		return num;
	}

	// Cheat code nosferatu: every point of damage Frank lands feeds him a little.
	public void HealFromCheat(float energy)
	{
		VariableEnergy = Mathf.Min((float)DataManager.Instance.PlayerMaxEnergy, VariableEnergy + energy);
		Energy = VariableEnergy;
		Debug.Log("[Cheat] nosferatu heal " + energy + " energy=" + VariableEnergy);
	}

	// Cheat codes garlic / givemeblood: absorb enemy damage before it can knock
	// the player out. Invincible ignores it completely; unlimited health still
	// spends it but never lets the bar reach zero.
	private bool CheatAbsorbsDamage(float energy)
	{
		if (CheatCodes.Invincible)
		{
			return true;
		}
		if (CheatCodes.UnlimitedHealth)
		{
			VariableEnergy = Mathf.Max(1f, VariableEnergy - energy);
			Energy = VariableEnergy;
			return true;
		}
		return false;
	}

	public void CakeKOEvent(int energy)
	{
		energy = (int)ScaleEnemyDamage(energy);
		if (CheatAbsorbsDamage(energy))
		{
			return;
		}
		if (!mGettingHit && !mIsJumping && !mIsJumpingHigher && !mIsKO && !Unhittable)
		{
			PadRumble.Hit(energy);
			mGettingHit = true;
			VariableEnergy -= energy;
			Energy = VariableEnergy;
			StopAllJobs();
			AudioController.Play("Splot");
			StartJob(KO(BaseCakeImpact));
		}
	}

	public void VomitKOEvent(int energy)
	{
		energy = (int)ScaleEnemyDamage(energy);
		if (CheatAbsorbsDamage(energy))
		{
			return;
		}
		if (!mGettingHit && !mIsJumping && !mIsJumpingHigher && !mIsKO && !Unhittable)
		{
			PadRumble.Hit(energy);
			mGettingHit = true;
			VariableEnergy -= energy;
			Energy = VariableEnergy;
			StopAllJobs();
			AudioController.Play("Splot");
			StartJob(KO(BaseVomitImpact));
		}
	}

	public void DeathEvent()
	{
		StopJob(mEnergyRecoveryJobId);
		Energy = VariableEnergy;
		StopAllJobs();
		StartJob(Death());
	}

	private bool IsLightsaberEquipped()
	{
		for (int i = 0; i < EquippedWeapons.Length; i++)
		{
			if (EquippedWeapons[i] == WeaponName.Lightsaber)
			{
				return true;
			}
		}
		return false;
	}

	public void SmashEvent(float energy, Vector3 scale)
	{
		energy = ScaleEnemyDamage(energy);
		if (CheatAbsorbsDamage(energy))
		{
			return;
		}
		if (!Unhittable && (!IsLightsaberEquipped() || (!mIsJumping && !mIsJumpingHigher && !mIsKO && !mIsDead && !Unhittable)))
		{
			PadRumble.Hit(energy);
			mInGameGUIViewController.HideMultiplier();
			mTransform.localScale = scale;
			VariableEnergy -= energy;
			Energy = VariableEnergy;
			AudioController.Play("Grunt");
			StartJob(BloodPouring());
			mLastTimeHit = Time.time;
			StopAllJobs();
			if (Energy > 0f)
			{
				StartJob(Smashed(false));
			}
			else
			{
				StartJob(Smashed(true));
			}
		}
	}

	public void SmashDeathEvent()
	{
		if (!Unhittable)
		{
			StopJob(mEnergyRecoveryJobId);
			Energy = VariableEnergy;
			StopAllJobs();
			StartJob(Smashed(true));
		}
	}

	private IEnumerator BloodPouring()
	{
		AudioController.Play("Squirt");
		Vector3 minusZ = new Vector3(0f, 0.1f, -0.1f);
		GameParticleController.Instance.Splat(-1.5f * (0f - mTransform.localScale.x), 1.5f * (0f - mTransform.localScale.x), 1f, 4f, 6, 12, minusZ, mHeadTransform, true);
		yield return new WaitForSeconds(0.05f);
		AudioController.Play("Squirt");
		Vector3 randVec = new Vector3(UnityEngine.Random.Range(-0.1f, 0.1f), UnityEngine.Random.Range(-0.1f, 0.1f), 0f);
		GameParticleController.Instance.Splat(-1.5f * (0f - mTransform.localScale.x), 1.5f * (0f - mTransform.localScale.x), 1f, 4f, 6, 12, randVec + minusZ, mHeadTransform, true);
	}

	public bool IsHittable()
	{
		return !mGettingHit && !mIsJumping && !mIsJumpingHigher && !mIsKO && !(Time.time - mLastTimeHit < 1f);
	}

	public bool IsKO()
	{
		return mIsKO;
	}

	public void MakePlayerUnhittable()
	{
		Unhittable = true;
	}

	public void MakePlayerHittable()
	{
		Unhittable = false;
	}

	public void Hit1Event(float energy)
	{
		energy = ScaleEnemyDamage(energy);
		if (CheatAbsorbsDamage(energy))
		{
			return;
		}
		if (!mIsJumping && !mIsJumpingHigher && !mIsKO && !mIsDead && !Unhittable)
		{
			PadRumble.Hit(energy);
			mInGameGUIViewController.HideMultiplier();
			VariableEnergy -= energy;
			Energy = VariableEnergy;
			AudioController.Play("Grunt");
			StartJob(BloodPouring());
			mLastTimeHit = Time.time;
			if (Energy <= 0f || VariableEnergy <= 0f)
			{
				DeathEvent();
				return;
			}
			StopJob(mBoingJobId);
			StopJob(mBlinkRedJobId);
			mBoingJobId = StartJob(Boing(), true, true, false);
		}
	}

	private IEnumerator BlinkRed()
	{
		Color red = Color.red;
		Color white = Color.white;
		while (true)
		{
			ActorBA.SetWholeMeshColor(red);
			yield return new WaitForSeconds(0.034f);
			ActorBA.SetWholeMeshColor(white);
			yield return new WaitForSeconds(0.034f);
		}
	}

	private IEnumerator Boing(bool DecreaseSpeed = true)
	{
		Transform trans = ActorBA.transform;
		Vector3 currentScale = trans.localScale;
		if (DecreaseSpeed)
		{
			Speed /= 2f;
		}
		mBlinkRedJobId = StartJob(BlinkRed(), true, true, false);
		for (int counter = 0; counter < 5; counter++)
		{
			Vector3 decreaseXScale = new Vector3(-3.5f, 1.5f, 0f);
			while (trans.localScale.x > 0.9f)
			{
				currentScale += decreaseXScale * Time.deltaTime;
				if (currentScale.x < 0.9f)
				{
					currentScale.x = 0.9f;
				}
				if (currentScale.y > 1.1f)
				{
					currentScale.y = 1.1f;
				}
				trans.localScale = currentScale;
				yield return null;
			}
			Vector3 increaseXScale = new Vector3(3.5f, -1.5f, 0f);
			while (trans.localScale.x < 1.1f)
			{
				currentScale += increaseXScale * Time.deltaTime;
				if (currentScale.x > 1.1f)
				{
					currentScale.x = 1.1f;
				}
				if (currentScale.y < 0.9f)
				{
					currentScale.y = 0.9f;
				}
				trans.localScale = currentScale;
				yield return null;
			}
		}
		if (trans.localScale.x < 0f)
		{
			trans.localScale = new Vector3(-1f, 1f, 1f);
		}
		else
		{
			trans.localScale = new Vector3(1f, 1f, 1f);
		}
		StopJob(mBlinkRedJobId);
		ActorBA.SetWholeMeshColor(Color.white);
		Speed = mOriginalSpeed;
		yield return null;
	}

	public void FadeOut(float speed)
	{
		StartJob(FadeOutCo(speed));
	}

	private IEnumerator FadeOutCo(float speed)
	{
		Color c = Color.white;
		while (c.a > 0f)
		{
			c.a -= speed * Time.deltaTime;
			if (c.a < 0f)
			{
				c.a = 0f;
			}
			ActorBA.SetWholeMeshColor(c);
			yield return null;
		}
	}

	public void FadeIn(float speed)
	{
		StartJob(FadeInCo(speed));
	}

	private IEnumerator FadeInCo(float speed)
	{
		Color c = Color.white;
		c.a = 0f;
		while (c.a < 1f)
		{
			c.a += speed * Time.deltaTime;
			if (c.a > 1f)
			{
				c.a = 1f;
			}
			ActorBA.SetWholeMeshColor(c);
			yield return null;
		}
	}

	public void SetPlayerToNormalColor()
	{
		ActorBA.SetWholeMeshColor(Color.white);
	}

	public void Hit2Event(int energy)
	{
		if (CheatAbsorbsDamage(energy))
		{
			return;
		}
		if (!mIsJumping && !mIsJumpingHigher && !mIsKO && !mIsDead)
		{
			PadRumble.Hit(energy);
			VariableEnergy -= energy;
			Energy = VariableEnergy;
			AudioController.Play("Grunt");
			mLastTimeHit = Time.time;
			if (Energy <= 0f || VariableEnergy <= 0f)
			{
				DeathEvent();
				return;
			}
			StopJob(mBoingJobId);
			StopJob(mBlinkRedJobId);
			mBoingJobId = StartJob(Boing(false), true, true, false);
		}
	}

	// Desktop fallback: mirrors DirectionWheelPressed() and the on-screen
	// buttons so keyboard and Xbox 360 controller can play without touch.
	private bool mDesktopWheelPressed;

	private bool mDesktopPadJump;

	private bool mDesktopPadAttack;

	private readonly Queue<float> mDesktopAttackClicks = new Queue<float>();

	private bool mDesktopWheelStopping;

	private void OnDisable()
	{
		PadRumble.Stop();
		if (Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android)
		{
			UICamera.gamepadMenuMode = true;
		}
	}

	private void Update()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
		{
			return;
		}
		PadRumble.Update();
		bool pauseOpen = Time.timeScale < 0.01f;
		bool deathOpen = mInGameGUIViewController != null && mInGameGUIViewController.DeathMenu != null && mInGameGUIViewController.DeathMenu.activeSelf;
		bool dialogOpen = UICamera.ActiveDialog() != null;
		bool menuOpen = pauseOpen || deathOpen || dialogOpen;
		UICamera.gamepadMenuMode = menuOpen;
		if (!menuOpen)
		{
			CheatCodes.ReadInput();
		}
		CheatCodes.Update(this);
		bool left = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
		bool right = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
		bool up = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);
		bool down = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
		float kx = (right ? 1f : 0f) - (left ? 1f : 0f);
		float ky = (up ? 1f : 0f) - (down ? 1f : 0f);
		float padX = Input.GetAxisRaw("PadHorizontal");
		float padY = Input.GetAxisRaw("PadVertical");
		float dpadX = Input.GetAxisRaw("PadDpadHorizontal");
		float dpadY = Input.GetAxisRaw("PadDpadVertical");
		if (Mathf.Abs(dpadX) > Mathf.Abs(padX))
		{
			padX = dpadX;
		}
		if (Mathf.Abs(dpadY) > Mathf.Abs(padY))
		{
			padY = dpadY;
		}
		if (menuOpen)
		{
			kx = 0f;
			ky = 0f;
		}
		else if (Mathf.Abs(padX) > 0.3f || Mathf.Abs(padY) > 0.3f)
		{
			kx = padX;
			ky = padY;
		}
		bool pressed = Mathf.Abs(kx) > 0.05f || Mathf.Abs(ky) > 0.05f;
		bool canMove = !DontAnswerToInput && !(Energy <= 0f) && !(VariableEnergy <= 0f);
		if (menuOpen)
		{
			mDesktopAttackClicks.Clear();
			if (mDesktopWheelPressed)
			{
				mDesktopWheelPressed = false;
				mIsDirectionWheelPressed = false;
				mDesktopWheelStopping = true;
				DirectionWheel(false);
			}
		}
		else if (pressed)
		{
			mDesktopWheelStopping = false;
			if (!mDesktopWheelPressed)
			{
				if (canMove)
				{
					if (UICamera.padDiagnostics)
					{
						Debug.Log("PAD MOVE True x=" + kx.ToString("F2") + " y=" + ky.ToString("F2"));
					}
					mDesktopWheelPressed = true;
				}
			}
			if (mDesktopWheelPressed && canMove)
			{
				// Keep re-asserting the direction, exactly like a finger held on
				// the wheel (DirectionWheelDragged). An attack, jump or hit stops
				// the walk, so without this the keyboard direction stays "down"
				// but the player never starts walking again until the key is
				// released and pressed once more.
				mIsDirectionWheelPressed = true;
				DirectionWheel(true);
			}
		}
		else if (mDesktopWheelPressed)
		{
			if (UICamera.padDiagnostics)
			{
				Debug.Log("PAD MOVE False x=" + kx.ToString("F2") + " y=" + ky.ToString("F2"));
			}
			mDesktopWheelPressed = false;
			mIsDirectionWheelPressed = false;
			// A swing or a shot refuses to stop the walk, so keep asking
			// until the player actually stands still. Otherwise a key released
			// mid-attack leaves Frank walking on his own.
			mDesktopWheelStopping = true;
			DirectionWheel(false);
		}
		if (mDesktopWheelStopping && !pressed)
		{
			if (mIsMoving)
			{
				DirectionWheel(false);
			}
			else
			{
				mDesktopWheelStopping = false;
			}
		}
		if (menuOpen)
		{
			return;
		}
		if (UICamera.selectedObject != null)
		{
			UICamera.selectedObject = null;
		}
		if (mInGameGUIViewController != null && !DontAnswerToInput && PadMenuButton.Pressed())
		{
			if (UICamera.padDiagnostics)
			{
				Debug.Log("PAD PAUSE");
			}
			mInGameGUIViewController.PauseButtonOnClick(base.gameObject);
			if (mInGameGUIViewController.PauseMenu != null)
			{
				PauseMenuViewController component = mInGameGUIViewController.PauseMenu.GetComponent<PauseMenuViewController>();
				if (component != null && component.ResumeButton != null)
				{
					UICamera.selectedObject = component.ResumeButton;
				}
			}
			return;
		}
		WeaponType desktopWeaponType = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].WType;
		bool unityLeftButton = Input.GetMouseButton(0);
		bool unityRightButton = Input.GetMouseButton(1);
		bool leftButton = unityLeftButton || DesktopMouse.LeftHeld;
		bool rightButton = unityRightButton || DesktopMouse.RightHeld;
		// Touchpad buttons on some laptops only arrive as window messages; a click
		// that is pressed and released between two frames is never "held", so count
		// the message downs as clicks. Unity's own state drives real mice.
		int leftClicks = DesktopMouse.TakeLeftClicks();
		int rightClicks = DesktopMouse.TakeRightClicks();
		if (!DesktopMouse.HookActive)
		{
			if (Input.GetMouseButtonDown(0))
			{
				leftClicks++;
			}
			if (Input.GetMouseButtonDown(1))
			{
				rightClicks++;
			}
		}
		bool jumpPressed = Input.GetKey(KeyCode.JoystickButton0) || Input.GetKey(KeyCode.Period) || rightButton || rightClicks > 0;
		if (jumpPressed != mDesktopPadJump)
		{
			if (UICamera.padDiagnostics)
			{
				Debug.Log("PAD JUMP " + jumpPressed);
			}
			mDesktopPadJump = jumpPressed;
			JumpButtonPressed(base.gameObject, jumpPressed);
		}
		if (leftClicks > 2)
		{
			leftClicks = 2;
		}
		// Space is the comfortable keyboard attack for a left hand that is also
		// resting on WASD; some laptop touchpad drivers drop button presses
		// entirely while a movement key is held, so a key is the only reliable
		// way to walk and attack at the same time.
		bool attackPressed = Input.GetKey(KeyCode.JoystickButton2) || Input.GetKey(KeyCode.JoystickButton1) || Input.GetKey(KeyCode.Comma) || Input.GetKey(KeyCode.Space);
		if (desktopWeaponType == WeaponType.FirearmContinuousShot)
		{
			// Holding is the fire button for automatic weapons.
			bool held = attackPressed || leftButton;
			if (held != mDesktopPadAttack)
			{
				if (UICamera.padDiagnostics)
				{
					Debug.Log("PAD ATTACK " + held);
				}
				mDesktopPadAttack = held;
				AttackButtonPressed(base.gameObject, held);
			}
		}
		else
		{
			if (attackPressed != mDesktopPadAttack)
			{
				if (UICamera.padDiagnostics)
				{
					Debug.Log("PAD ATTACK " + attackPressed);
				}
				mDesktopPadAttack = attackPressed;
				if (attackPressed)
				{
					EnqueueDesktopClick();
				}
				else
				{
					AttackButtonPressed(base.gameObject, false);
				}
			}
			for (int i = 0; i < leftClicks; i++)
			{
				if (UICamera.padDiagnostics)
				{
					Debug.Log("PAD CLICK left");
				}
				EnqueueDesktopClick();
			}
		}
		// Replay queued clicks as soon as the weapon can act again: one attack per
		// frame, dropped when it is older than a full shotgun-style reload cycle.
		while (mDesktopAttackClicks.Count > 0)
		{
			float clickTime = mDesktopAttackClicks.Peek();
			if (Time.time - clickTime > 3f)
			{
				mDesktopAttackClicks.Dequeue();
				continue;
			}
			if (DesktopAttackBusy() || !DesktopAttackPress())
			{
				break;
			}
			if (UICamera.padDiagnostics)
			{
				Debug.Log("PAD ATTACK queued x" + mDesktopAttackClicks.Count + " after " + (Time.time - clickTime).ToString("F2") + "s");
			}
			mDesktopAttackClicks.Dequeue();
			AttackButtonPressed(base.gameObject, false);
			break;
		}
		if (mWeaponShift != null && mWeaponShift.gameObject.activeInHierarchy && !DontAnswerToInput)
		{
			if (Input.GetKeyDown(KeyCode.JoystickButton5) || Input.GetKeyDown(KeyCode.Slash))
			{
				if (UICamera.padDiagnostics)
				{
					Debug.Log("PAD WEAPON NEXT");
				}
				mWeaponShift.GamepadShift(true);
			}
			if (Input.GetKeyDown(KeyCode.JoystickButton4))
			{
				if (UICamera.padDiagnostics)
				{
					Debug.Log("PAD WEAPON PREV");
				}
				mWeaponShift.GamepadShift(false);
			}
		}
	}

	private void LateUpdate()
	{
		Vector3 position = mShadowTransform.position;
		position.y = mInitShadowPosY;
		mShadowTransform.position = position;
		if (mIsJumping || mIsJumpingHigher || mBeingSmashedInAir)
		{
			mShadowSpriteTransform.localScale = (MaxHeight + 3f - mTransform.position.y) / (mDeltaHeight + 3f) * mInitShadowScale;
		}
		Vector3 motion = mMotion.localPosition - mLastMotionPos;
		if (!mIsJumping && !mIsJumpingHigher)
		{
			motion.y = -0.1f;
		}
		if (motion.x < 0f)
		{
			mLastMotionPos = mMotion.localPosition;
			motion = ClampMove(new Vector3(motion.x * mTransform.localScale.x, motion.y, motion.z));
			mController.Move(motion);
		}
		else
		{
			motion.x = (motion.z = 0f);
			mController.Move(motion);
		}
		mMotion.localPosition = Vector3.zero;
	}

	private Vector3 ClampMove(Vector3 moveDelta, bool beingSmashed = false)
	{
		Vector3 vector = mCamera.WorldToViewportPoint(mTransform.position);
		if (!beingSmashed)
		{
			if (vector.x < 0.1f && mTransform.localScale.x == 1f)
			{
				return new Vector3(0f, moveDelta.y, moveDelta.z);
			}
			if (vector.x > 0.9f && mTransform.localScale.x == -1f)
			{
				return new Vector3(0f, moveDelta.y, moveDelta.z);
			}
			return moveDelta;
		}
		if (vector.x < 0.1f)
		{
			return new Vector3(0f, moveDelta.y, moveDelta.z);
		}
		if (vector.x > 0.9f)
		{
			return new Vector3(0f, moveDelta.y, moveDelta.z);
		}
		return moveDelta;
	}

	private void ChooseWeaponDelegate(WeaponName weapon)
	{
		switch (weapon)
		{
		case WeaponName.Shotgun:
			SingleShotWorker = ShotgunShot;
			SingleShotCancelWorker = null;
			SingleShotKillable = true;
			break;
		case WeaponName.Revolver:
			SingleShotWorker = RevolverShot;
			SingleShotCancelWorker = RevolverShotCancel;
			SingleShotKillable = true;
			break;
		case WeaponName.Pistol:
			SingleShotWorker = PistolShot;
			SingleShotCancelWorker = null;
			SingleShotKillable = true;
			break;
		case WeaponName.Bazooka:
			SingleShotWorker = BazookaShot;
			SingleShotCancelWorker = null;
			SingleShotKillable = false;
			break;
		case WeaponName.Bird:
			SingleShotWorker = BirdShot;
			SingleShotCancelWorker = BirdShotCancel;
			SingleShotKillable = false;
			break;
		case WeaponName.Bowl:
			SingleShotWorker = BowlShot;
			SingleShotCancelWorker = BowlShotCancel;
			SingleShotKillable = false;
			break;
		case WeaponName.Minigun:
			ContinuousShotPressWorker = MinigunPressedFire;
			ContinuousShotStopPressWorker = MinigunStopPressingFire;
			break;
		case WeaponName.Machinegun:
			ContinuousShotPressWorker = MachinegunPressedFire;
			ContinuousShotStopPressWorker = MachinegunStopPressingFire;
			break;
		case WeaponName.Flamethrower:
			ContinuousShotPressWorker = FlamethrowerPressedFire;
			ContinuousShotStopPressWorker = FlamethrowerStopPressingFire;
			break;
		case WeaponName.Chainsaw:
			ContinuousShotPressWorker = ChainsawPressedFire;
			ContinuousShotStopPressWorker = ChainsawStopPressingFire;
			break;
		case WeaponName.Plasmagun:
			PressWorker = PlasmagunPress;
			ReleaseWorker = PlasmagunRelease;
			CancelPressReleaseWorker = PlasmagunCancelPress;
			break;
		case WeaponName.Lightsaber:
			break;
		}
	}

	private int RecalculateDamage(int Damage, float dist)
	{
		if (dist > 2.5f)
		{
			return Damage / 3;
		}
		if (dist > 1.3f)
		{
			return Damage / 2;
		}
		return Damage;
	}

	private bool GetPropComponent(Transform trans)
	{
		Prop component = trans.gameObject.GetComponent<Prop>();
		if (component == null)
		{
			if (trans.parent != null)
			{
				return GetPropComponent(trans.parent);
			}
			return false;
		}
		return true;
	}

	private void SendShotgunMessages(RaycastHit[] hitInfo, float xVel, Transform bulletCollisionPlaneLeft, Transform bulletCollisionPlaneRight)
	{
		if (hitInfo.Length > 0)
		{
			RaycastHitComparer comparer = new RaycastHitComparer();
			Array.Sort(hitInfo, comparer);
			InventoryWeapon weapon = DataManager.Instance.GetWeapon(WeaponName.Shotgun);
			int damage = weapon.DamagePerRound[weapon.CurrentLevel - 1];
			float slide = weapon.SlidePerRound[weapon.CurrentLevel - 1];
			float num = 0.5f;
			if (xVel > 0f)
			{
				if (hitInfo.Length > 3)
				{
					bulletCollisionPlaneLeft.position = new Vector3(hitInfo[2].point.x - num, BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
					bulletCollisionPlaneRight.position = new Vector3(hitInfo[2].point.x + num, BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
					for (int i = 0; i < 3; i++)
					{
						hitInfo[i].collider.SendMessageUpwards("ParticleCollision", new WeaponDamageInfo(hitInfo[2].point, RecalculateDamage(damage, Mathf.Abs(mTransform.position.x - hitInfo[i].point.x)), slide, weapon.IsCriticalHit(), WeaponName.Nada), SendMessageOptions.DontRequireReceiver);
						if (GetPropComponent(hitInfo[0].transform))
						{
							break;
						}
					}
					return;
				}
				bulletCollisionPlaneLeft.position = new Vector3(hitInfo[hitInfo.Length - 1].point.x - num, BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
				bulletCollisionPlaneRight.position = new Vector3(hitInfo[hitInfo.Length - 1].point.x + num, BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
				for (int j = 0; j < hitInfo.Length; j++)
				{
					RecalculateDamage(damage, Mathf.Abs(mTransform.position.x - hitInfo[j].point.x));
					hitInfo[j].collider.SendMessageUpwards("ParticleCollision", new WeaponDamageInfo(hitInfo[hitInfo.Length - 1].point, RecalculateDamage(damage, Mathf.Abs(mTransform.position.x - hitInfo[j].point.x)), slide, weapon.IsCriticalHit(), WeaponName.Nada), SendMessageOptions.DontRequireReceiver);
					if (GetPropComponent(hitInfo[0].transform))
					{
						break;
					}
				}
				return;
			}
			if (hitInfo.Length > 3)
			{
				bulletCollisionPlaneLeft.position = new Vector3(hitInfo[hitInfo.Length - 3].point.x - num, BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
				bulletCollisionPlaneRight.position = new Vector3(hitInfo[hitInfo.Length - 3].point.x + num, BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
				for (int num2 = hitInfo.Length - 1; num2 > hitInfo.Length - 4; num2--)
				{
					hitInfo[num2].collider.SendMessageUpwards("ParticleCollision", new WeaponDamageInfo(hitInfo[hitInfo.Length - 3].point, RecalculateDamage(damage, Mathf.Abs(mTransform.position.x - hitInfo[num2].point.x)), slide, weapon.IsCriticalHit(), WeaponName.Nada), SendMessageOptions.DontRequireReceiver);
					if (GetPropComponent(hitInfo[0].transform))
					{
						break;
					}
				}
				return;
			}
			bulletCollisionPlaneLeft.position = new Vector3(hitInfo[0].point.x - num, BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
			bulletCollisionPlaneRight.position = new Vector3(hitInfo[0].point.x + num, BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
			for (int num3 = hitInfo.Length - 1; num3 >= 0; num3--)
			{
				hitInfo[num3].collider.SendMessageUpwards("ParticleCollision", new WeaponDamageInfo(hitInfo[0].point, RecalculateDamage(damage, Mathf.Abs(mTransform.position.x - hitInfo[num3].point.x)), slide, weapon.IsCriticalHit(), WeaponName.Nada), SendMessageOptions.DontRequireReceiver);
				if (GetPropComponent(hitInfo[0].transform))
				{
					break;
				}
			}
		}
		else
		{
			bulletCollisionPlaneLeft.position = new Vector3(50000f * (0f - mTransform.localScale.x), BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
			bulletCollisionPlaneRight.position = new Vector3(50000f * (0f - mTransform.localScale.x), BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
		}
	}

	private IEnumerator ShotgunShot()
	{
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
		Vector3 frontDir = new Vector3(1f * (0f - mTransform.localScale.x), 0f, 0f);
		Vector3 rightDir = new Vector3(Mathf.Cos(-0.17453292f) * (0f - mTransform.localScale.x), 0f, Mathf.Sin(-0.17453292f) * (0f - mTransform.localScale.x));
		Vector3 leftDir = new Vector3(Mathf.Cos(0.17453292f) * (0f - mTransform.localScale.x), 0f, Mathf.Sin(0.17453292f) * (0f - mTransform.localScale.x));
		RaycastHit[] hitInfoFront = Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), frontDir, mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1] + Mathf.Abs(mTransform.position.x - mFirearmTip.position.x), mShotgunHittableLayersMask);
		RaycastHit[] hitInfoLeft = Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), leftDir, mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1] + Mathf.Abs(mTransform.position.x - mFirearmTip.position.x), mShotgunHittableLayersMask);
		RaycastHit[] hitInfoRight = Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), rightDir, mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1] + Mathf.Abs(mTransform.position.x - mFirearmTip.position.x), mShotgunHittableLayersMask);
		SendShotgunMessages(hitInfoFront, frontDir.x, BulletCollisionPlaneCenterLeft, BulletCollisionPlaneCenterRight);
		SendShotgunMessages(hitInfoLeft, leftDir.x, BulletCollisionPlaneLeftLeft, BulletCollisionPlaneLeftRight);
		SendShotgunMessages(hitInfoRight, rightDir.x, BulletCollisionPlaneRightLeft, BulletCollisionPlaneRightRight);
		GameParticleController.Instance.ShotgunBlast();
		if (AllWeapons[mWeaponNameToIndex[WeaponName.Shotgun]].mCurrentShotNumber == 0)
		{
			yield return new WaitForSeconds(0.6f);
			InventoryWeapon shotgun = DataManager.Instance.GetWeapon(WeaponName.Shotgun);
			for (int i = 0; i < shotgun.NumShotsBeforeReload[shotgun.CurrentLevel - 1]; i++)
			{
				GameParticleController.Instance.ShotgunShell();
				yield return new WaitForSeconds(0.1f);
			}
			AudioController.Play(AllWeapons[mWeaponNameToIndex[WeaponName.Shotgun]].FireArmAnimations.ReloadSound);
		}
		yield return null;
	}

	private IEnumerator RevolverShot()
	{
		AudioController.Play("Revolver arm");
		yield return new WaitForSeconds(2f / 15f);
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
		CheckForHits();
		GameParticleController.Instance.RevolverBlast();
		yield return null;
	}

	private void RevolverShotCancel()
	{
		StopJob(SingleShotWorkerJobId);
	}

	private IEnumerator PistolShot()
	{
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
		CheckForHits();
		GameParticleController.Instance.PistolBlast();
		yield return null;
	}

	private IEnumerator BazookaShot()
	{
		Vector3 offset = AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingObjectOffset;
		offset.x *= 0f - mTransform.localScale.x;
		GameObject go = ((!(mTransform.localScale.x < 0f)) ? ObjectPoolController.Instantiate(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingObject, mFirearmTip.position + offset, Quaternion.identity) : ObjectPoolController.Instantiate(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingObject, mFirearmTip.position + offset, Quaternion.identity));
		if (go != null)
		{
			Transform goTransform = go.transform;
			goTransform.localScale = new Vector3(0f - mTransform.localScale.x, goTransform.localScale.y, goTransform.localScale.z);
			goTransform.parent = mFirearm;
			go.SetActive(true);
			BazookaMissile bm = go.GetComponent<BazookaMissile>();
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
			bm.Blast(mHittableLayersMask, WeaponDamage, mTransform.position.z, mTransform.localScale.x * -1f);
			yield return new WaitForSeconds(0.03f);
			GameParticleController.Instance.BazookaBlast();
			yield return new WaitForSeconds(0.04f);
			goTransform.parent = null;
			goTransform.eulerAngles = new Vector3(goTransform.eulerAngles.x, goTransform.eulerAngles.y, 0f);
			if (goTransform.localScale.x > 0f)
			{
				bm.Smoke.transform.localScale = new Vector3(-1f, 0f, 0f);
			}
			else
			{
				bm.Smoke.transform.localScale = new Vector3(1f, 0f, 0f);
			}
		}
		yield return new WaitForSeconds(0.93f);
		if (mWeaponBeingUsed == WeaponName.Bazooka && mIsFiring && AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].mCurrentShotNumber == 0)
		{
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ReloadSound);
		}
		yield return new WaitForSeconds(1.2f);
		if (go != null)
		{
			ObjectPoolController.Destroy(go);
		}
	}

	private IEnumerator BirdShot()
	{
		yield return new WaitForSeconds(0.1f);
		AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound);
		GameParticleController.Instance.BirdShockwave();
		float lastTime = Time.time;
		while (Time.time - lastTime < 2.1f)
		{
			Collider[] cols = Physics.OverlapSphere(mTransform.position, 2f, mHittableLayersMask);
			Collider[] array = cols;
			foreach (Collider col in array)
			{
				col.SendMessageUpwards("BirdHit", new WeaponDamageInfo(col.gameObject.transform.position, WeaponDamage, false, mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
			}
			yield return new WaitForSeconds(0.1f);
		}
		yield return null;
	}

	private void BirdShotCancel()
	{
		StopJob(SingleShotWorkerJobId);
		if (GameParticleController.Instance.DoingBirdShockWave)
		{
			AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.ShootingSound, 0.1f);
			GameParticleController.Instance.BirdShockwaveStop();
			GameParticleController.Instance.DoingBirdShockWave = false;
		}
	}

	private IEnumerator BowlShot()
	{
		InventoryWeapon bowl = DataManager.Instance.GetWeapon(WeaponName.Bowl);
		yield return new WaitForSeconds(0.3f);
		AudioController.Play("Bowl chew01");
		VariableEnergy += (float)bowl.DamagePerRound[bowl.CurrentLevel - 1] / 3f;
		Energy = VariableEnergy;
		yield return new WaitForSeconds(5f / 6f);
		AudioController.Play("Bowl chew02");
		VariableEnergy += (float)bowl.DamagePerRound[bowl.CurrentLevel - 1] / 3f;
		Energy = VariableEnergy;
		yield return new WaitForSeconds(1.1333333f);
		AudioController.Play("Bowl burp");
		VariableEnergy += (float)bowl.DamagePerRound[bowl.CurrentLevel - 1] / 3f;
		Energy = VariableEnergy;
	}

	private void BowlShotCancel()
	{
		StopJob(SingleShotWorkerJobId);
	}

	private IEnumerator EmptyContinuousShotFirearm()
	{
		mIsFiring = true;
		WeaponName weapon;
		while (true)
		{
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
			if (DataManager.Instance.AutoWeapon)
			{
				weapon = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
				if (weapon != WeaponName.Nada && weapon != WeaponName.Bowl)
				{
					break;
				}
			}
			yield return new WaitForSeconds(0.3f);
		}
		SwitchWeapon(weapon);
		mWeaponShift.SetWeapon(weapon);
	}

	private void CheckForHits()
	{
		RaycastHit hitInfo;
		if (Time.time - mLastTimeCheckForHitsRaycast > CheckForHitsMinInterval || mHitInfoCache.transform == null)
		{
			if (!AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].AlwaysRaycastFromOrigin)
			{
				HitSomething = Physics.Raycast(new Vector3(mFirearmTip.position.x, mFirearmTip.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), out hitInfo, mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1], mHittableLayersMask);
			}
			else
			{
				HitSomething = Physics.Raycast(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), out hitInfo, mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1] + Mathf.Abs(mTransform.position.x - mFirearmTip.position.x), mHittableLayersMask);
			}
			mHitInfoCache = hitInfo;
			mLastTimeCheckForHitsRaycast = Time.time;
		}
		else
		{
			hitInfo = mHitInfoCache;
			if (hitInfo.transform != null)
			{
				HitSomething = true;
			}
		}
		if (HitSomething)
		{
			HitPos = hitInfo.point;
			BulletCollisionPlaneLeft.position = new Vector3(HitPos.x - 0.3f, BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
			BulletCollisionPlaneRight.position = new Vector3(HitPos.x + 0.3f, BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
			if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].AlwaysRaycastFromOrigin)
			{
				if (mTransform.localScale.x > 0f)
				{
					if (HitPos.x > mFirearmTip.position.x)
					{
						HitPos.x = mFirearmTip.position.x;
					}
				}
				else if (HitPos.x < mFirearmTip.position.x)
				{
					HitPos.x = mFirearmTip.position.x;
				}
			}
			switch (mWeaponBeingUsed)
			{
			case WeaponName.Chainsaw:
				hitInfo.collider.SendMessageUpwards("ChainsawCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
				break;
			case WeaponName.Flamethrower:
				hitInfo.collider.SendMessageUpwards("FlamethrowerCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
				break;
			case WeaponName.Machinegun:
			case WeaponName.Minigun:
			case WeaponName.Pistol:
			case WeaponName.Revolver:
			{
				float num = 0f;
				num = (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].AlwaysRaycastFromOrigin ? (Mathf.Abs(mTransform.position.x - HitPos.x) - 0.3f) : (Mathf.Abs(mFirearmTip.position.x - HitPos.x) - 0.3f));
				if (mWeaponBeingUsed == WeaponName.Machinegun || mWeaponBeingUsed == WeaponName.Pistol)
				{
					StartJob(DelayedMessage(hitInfo.collider, num / 10f, "ParticleCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed)), true, true, false);
				}
				else
				{
					StartJob(DelayedMessage(hitInfo.collider, num / 14f, "ParticleCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed)), true, true, false);
				}
				break;
			}
			default:
				hitInfo.collider.SendMessageUpwards("WeaponCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
				break;
			}
		}
		else
		{
			BulletCollisionPlaneLeft.transform.position = new Vector3(50000f * (0f - mTransform.localScale.x), BulletCollisionPlaneLeft.position.y, BulletCollisionPlaneLeft.position.z);
			BulletCollisionPlaneRight.transform.position = new Vector3(50000f * (0f - mTransform.localScale.x), BulletCollisionPlaneRight.position.y, BulletCollisionPlaneRight.position.z);
		}
	}

	private IEnumerator DelayedMessage(Component comp, float time, string message, object value)
	{
		yield return new WaitForSeconds(time);
		comp.SendMessageUpwards(message, value, SendMessageOptions.DontRequireReceiver);
	}

	private void CheckForAllHits()
	{
		RaycastHit[] array = (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].AlwaysRaycastFromOrigin ? Physics.RaycastAll(new Vector3(mTransform.position.x + mTransform.localScale.x * 0.4f, mFirearmTip.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1] + Mathf.Abs(mTransform.position.x - mFirearmTip.position.x), mHittableLayersMask) : Physics.RaycastAll(new Vector3(mFirearmTip.position.x, mFirearmTip.position.y, mTransform.position.z), new Vector3(0f - mTransform.localScale.x, 0f, 0f), mDataManager.GetWeapon(mWeaponBeingUsed).RangeX[mDataManager.GetWeapon(mWeaponBeingUsed).CurrentLevel - 1], mHittableLayersMask));
		if (array.Length > 0)
		{
			if (mWeaponBeingUsed == WeaponName.Chainsaw)
			{
				Speed = mOriginalSpeed / 5f;
			}
			for (int i = 0; i < array.Length; i++)
			{
				HitPos = array[i].point;
				if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].AlwaysRaycastFromOrigin)
				{
					if (mTransform.localScale.x > 0f)
					{
						if (HitPos.x > mFirearmTip.position.x)
						{
							HitPos.x = mFirearmTip.position.x;
						}
					}
					else if (HitPos.x < mFirearmTip.position.x)
					{
						HitPos.x = mFirearmTip.position.x;
					}
				}
				switch (mWeaponBeingUsed)
				{
				case WeaponName.Chainsaw:
					array[i].collider.SendMessageUpwards("ChainsawCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
					break;
				case WeaponName.Flamethrower:
					array[i].collider.SendMessageUpwards("FlamethrowerCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
					break;
				default:
					array[i].collider.SendMessageUpwards("WeaponCollision", new WeaponDamageInfo(HitPos, WeaponDamage, mInventoryWeaponBeingUsed.IsCriticalHit(), mWeaponBeingUsed), SendMessageOptions.DontRequireReceiver);
					break;
				}
			}
		}
		else if (mWeaponBeingUsed == WeaponName.Chainsaw)
		{
			Speed = mOriginalSpeed;
		}
	}

	private IEnumerator ContinuousShotFirearmDamageAndAmmo()
	{
		DataManager dm = mDataManager;
		InventoryWeapon iw = mDataManager.GetWeapon(mWeaponBeingUsed);
		float delay = 1f / (float)iw.RoundsPerSecond[iw.CurrentLevel - 1];
		while (iw.CurrentAmmo > 0)
		{
			if (mWeaponBeingUsed == WeaponName.Flamethrower || mWeaponBeingUsed == WeaponName.Plasmagun || mWeaponBeingUsed == WeaponName.Chainsaw)
			{
				CheckForAllHits();
			}
			else
			{
				CheckForHits();
			}
			dm.SetWeaponAmmo(mWeaponBeingUsed, iw.CurrentAmmo - 1);
			if (iw.CurrentAmmo <= 0)
			{
				mHitButton = false;
				mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
				StopContinuousShot();
				break;
			}
			yield return new WaitForSeconds(delay);
		}
	}

	private void MinigunPressedFire()
	{
		if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
		{
			CheckForHits();
			GameParticleController.Instance.StartMinigunTrail();
			mMinigunDamageAndAmmoJobId = StartJob(ContinuousShotFirearmDamageAndAmmo());
		}
		else if (DataManager.Instance.AutoWeapon)
		{
			WeaponName mostPowerfulWeaponWithAmmo = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
			if (mostPowerfulWeaponWithAmmo != WeaponName.Nada && mostPowerfulWeaponWithAmmo != WeaponName.Bowl)
			{
				AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
				SwitchWeapon(mostPowerfulWeaponWithAmmo);
				mWeaponShift.SetWeapon(mostPowerfulWeaponWithAmmo);
			}
			else
			{
				mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
			}
		}
		else
		{
			mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
		}
	}

	private void MinigunStopPressingFire()
	{
		GameParticleController.Instance.StopMinigunTrail();
		StopJob(mMinigunDamageAndAmmoJobId);
	}

	private void MachinegunPressedFire()
	{
		if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
		{
			CheckForHits();
			GameParticleController.Instance.StartMachinegunTrail();
			mMachinegunDamageAndAmmoJobId = StartJob(ContinuousShotFirearmDamageAndAmmo());
		}
		else if (DataManager.Instance.AutoWeapon)
		{
			WeaponName mostPowerfulWeaponWithAmmo = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
			if (mostPowerfulWeaponWithAmmo != WeaponName.Nada && mostPowerfulWeaponWithAmmo != WeaponName.Bowl)
			{
				AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
				SwitchWeapon(mostPowerfulWeaponWithAmmo);
				mWeaponShift.SetWeapon(mostPowerfulWeaponWithAmmo);
			}
			else
			{
				mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
			}
		}
		else
		{
			mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
		}
	}

	private void MachinegunStopPressingFire()
	{
		GameParticleController.Instance.StopMachinegunTrail();
		StopJob(mMachinegunDamageAndAmmoJobId);
	}

	private void FlamethrowerPressedFire()
	{
		if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
		{
			mFlamethrowerDamageAndAmmoJobId = StartJob(ContinuousShotFirearmDamageAndAmmo());
		}
		else if (DataManager.Instance.AutoWeapon)
		{
			WeaponName mostPowerfulWeaponWithAmmo = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
			if (mostPowerfulWeaponWithAmmo != WeaponName.Nada && mostPowerfulWeaponWithAmmo != WeaponName.Bowl)
			{
				AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
				SwitchWeapon(mostPowerfulWeaponWithAmmo);
				mWeaponShift.SetWeapon(mostPowerfulWeaponWithAmmo);
			}
			else
			{
				mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
			}
		}
		else
		{
			mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
		}
	}

	private void FlamethrowerStopPressingFire()
	{
		StopJob(mFlamethrowerDamageAndAmmoJobId);
	}

	private void ChainsawPressedFire()
	{
		if (mDataManager.GetWeapon(mWeaponBeingUsed).CurrentAmmo > 0)
		{
			mChainsawDamageAndAmmoJobId = StartJob(ContinuousShotFirearmDamageAndAmmo());
		}
		else if (DataManager.Instance.AutoWeapon)
		{
			WeaponName mostPowerfulWeaponWithAmmo = DataManager.Instance.GetMostPowerfulWeaponWithAmmo();
			if (mostPowerfulWeaponWithAmmo != WeaponName.Nada && mostPowerfulWeaponWithAmmo != WeaponName.Bowl)
			{
				AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.DryShootingSound);
				SwitchWeapon(mostPowerfulWeaponWithAmmo);
				mWeaponShift.SetWeapon(mostPowerfulWeaponWithAmmo);
			}
			else
			{
				mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
			}
		}
		else
		{
			mEmptyFirearmJobId = StartJob(EmptyContinuousShotFirearm());
		}
	}

	private void ChainsawStopPressingFire()
	{
		Speed = mOriginalSpeed;
		StopJob(mChainsawDamageAndAmmoJobId);
	}

	private IEnumerator PlasmagunPress()
	{
		yield return new WaitForSeconds(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].FireArmAnimations.StartShootingTime);
		GameParticleController.Instance.PlasmagunBallLoop(false);
	}

	private IEnumerator PlasmagunRelease()
	{
		GameParticleController.Instance.PlasmagunStopBallLoop();
		GameParticleController.Instance.PlasmagunBallLoop(true, 2.3999999f, mHittableLayersMask);
		yield return new WaitForSeconds(2.6f);
		PlasmagunFinishPress();
	}

	private void PlasmagunCancelPress(bool midshotCancel)
	{
		if (midshotCancel)
		{
			AudioController.Play("Plasmagun shot cancel");
		}
		GameParticleController.Instance.PlasmagunStopBallLoop();
	}

	private void PlasmagunFinishPress()
	{
		GameParticleController.Instance.PlasmagunStopBallLoop();
	}

	private void StartSound(string soundName, int numConcorrentSounds, float interval)
	{
		mAudioObject = new AudioObject[numConcorrentSounds];
		for (int i = 0; i < numConcorrentSounds; i++)
		{
			mAudioObject[i] = AudioController.Play(soundName, 1f, (float)i * interval);
		}
	}

	private void StopSound(float minTime)
	{
		if (mAudioObject == null)
		{
			return;
		}
		for (int i = 0; i < mAudioObject.Length; i++)
		{
			if (mAudioObject[i] != null)
			{
				if (i > 0 && mAudioObject[i].audio.time < minTime)
				{
					mAudioObject[i].Stop();
				}
				mAudioObject[i].audio.loop = false;
				mAudioObject[i] = null;
			}
		}
		mAudioObject = null;
	}

	public bool CanBeAttacked()
	{
		if (mGettingHit || mIsJumping || mIsJumpingHigher || mIsKO || mIsDead)
		{
			return false;
		}
		return true;
	}

	public bool IsJumping()
	{
		return mIsJumping || mIsJumpingHigher;
	}

	public void Billing(float moneyPercentage)
	{
		int num = (int)((float)mDataManager.NumberOfCoins * moneyPercentage);
		if (num > 0)
		{
			GameParticleController.Instance.Billing(mTransform.position + new Vector3(0f, 1.2f, -0.3f));
			GameParticleController.Instance.ShowPlayerMoney(-num, Color.red, 0f, TextTransform);
			mDataManager.NumberOfCoins -= num;
		}
	}

	public void ResetPlayer()
	{
		StopArrowMovement();
		ActorBA.StopAll();
		ActorBA.animation.Stop();
		StopAllJobs();
		mIsDead = false;
		mIsKO = false;
		mGettingHit = false;
		mIsFiring = false;
		mIsStartShooting = (mIsStopShooting = (mIsFiring = (mIsIdling = (mIsMoving = (mIsAttacking = false)))));
		MakePlayerHittable();
		Physics.IgnoreLayerCollision(mPlayerLayer, mEnemyLayer, false);
		NavMeshAgent component = GetComponent<NavMeshAgent>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		if (AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BackgroundSound != string.Empty)
		{
			AudioController.Stop(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BackgroundSound);
			AudioController.Play(AllWeapons[mWeaponNameToIndex[mWeaponBeingUsed]].BackgroundSound);
		}
		MachinegunStopPressingFire();
		MinigunStopPressingFire();
		PlasmagunCancelPress(false);
		FlamethrowerStopPressingFire();
		BirdShotCancel();
		SetPlayerToNormalColor();
		StartJob(Idle());
	}

	private new void UnloadEverything()
	{
		StopAllJobs();
		StopArrowMovement();
		StopJob(mPlayerBlinkJobId);
		StopJob(mBlinkRedJobId);
		StopJob(mBoingJobId);
		StopJob(mArrowMovementJobId);
		StopJob(mEnergyRecoveryJobId);
		StopJob(SingleShotWorkerJobId);
		UnityEngine.Object.Destroy(ActorBA.GetComponent<SkinnedMeshRenderer>().sharedMesh);
		ActorBA.GetComponent<SkinnedMeshRenderer>().sharedMesh = null;
	}
}
