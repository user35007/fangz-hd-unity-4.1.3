using System;
using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Enemy : Actor
{
	public int Hash;

	public float AgentSpeed = 1f;

	public float AttackingXDistance = 1f;

	public float AttackingZDistance = 0.2f;

	public float AdditionalXDistance = 0.7f;

	public float AdditionalZDistance = 0.3f;

	public float RageJumpMaxDistance = 2f;

	public float PreAttackLoopTime = 0.2f;

	public float KOTime = 2f;

	public Vector3 MeleeHitOffset;

	public float TimeBetweenPathUpdates = 1f;

	public float MinTimeBetweenAttacks = 0.5f;

	public float MaxTimeBetweenAttacks = 1.5f;

	public float MaxWaitToAttackTime = 1f;

	public float StoppedEnragedTime = 1.5f;

	public bool GetsEnragedAfterSomeTime;

	public float TimeToGetEnraged = 5f;

	protected float mLastTimeBecameEnraged;

	public int Energy = 50;

	protected int mCurrentEnergy;

	public Action CurrentEnergyCallbacks;

	public float Mass = 1f;

	public int BiteEnergy = 10;

	protected int mPoints;

	public float ChanceOfCollectable = 0.3f;

	public float ChanceOfAmmoCollectable = 0.3f;

	public float ChanceOfValuableCollectable = 0.6f;

	public BoxCollider WeaponCollider;

	public Collider EnemyCollider;

	public BoxCollider ShotgunCollider;

	public float TorsoRandomMinX;

	public float TorsoRandomMaxX;

	public float TorsoRandomMinY;

	public float TorsoRandomMaxY;

	public float HeadRandomMinX;

	public float HeadRandomMaxX;

	public float HeadRandomMinY;

	public float HeadRandomMaxY;

	public float DistanceToSuicide = 5f;

	public bool RepositionOrSuicideImmediatelyIfNotVisible;

	public bool RepositionInsteadOfSuicide = true;

	public float ChanceOfEnragedWhenRepositioned;

	public bool OverrideEMSChanceOfRepositionRage;

	public float ChanceOfSpawnInRage;

	public bool OverrideEMSChanceOfSpawnInRage;

	public ActorCamera mCamera;

	private float mHalfAScreenXInWorldCoordinates;

	public string[] AirHit1Anim;

	public string[] AirHit2Anim;

	private int mAirHitNumber;

	public string[] AttackAnim;

	public string BlinkAnim;

	public string BurnAnim;

	public string[] BurnoutAnim;

	public string[] DefendAnim;

	public string[] DownwardAnim;

	public string[] Fall01Anim;

	public string[] Fall02Anim;

	public string FireblendAnim;

	public string[] GetupAnim;

	public float Getup1Offset;

	public string[] Getup2Anim;

	public float Getup2Offset;

	public string[] HitRestoreAnim;

	public string IdleAnim;

	public string[] KOAnim;

	public string[] KO2Anim;

	public string[] LeftwardAnim;

	public string PlasmaAnim;

	public string[] PlasmaoutAnim;

	public string[] PreAttackAnim;

	public string PreAttackLoopAnim;

	public string[] PreBurnAnim;

	public string[] PrePlasmaAnim;

	public string[] RageBiteAnim;

	public string[] RageJumpAnim;

	public string RageJumpLoopAnim;

	public string[] RightwardAnim;

	public string[] RiseAnim;

	public string SpecialMoveHitAnim;

	public string[] StopDefendAnim;

	public string WalkAnim;

	public string WalkInRageAnim;

	public DeathAnimation[] KODeaths;

	public DeathAnimation[] ChoppedDeaths;

	public DeathAnimation[] HigherImpactBlownDeaths;

	public DeathAnimation[] LowerImpactBlownDeaths;

	public string SkeletonTag;

	public GameObject SkeletonPrefab;

	public SkeletonType FireSkeleton;

	public SkeletonType PlasmaSkeleton = SkeletonType.Plasma;

	public float SkeletonScale = 1f;

	public Vector3 SkeletonOffset;

	public Vector3 BloodOffset;

	protected float mColliderXSize;

	protected Transform mTorsoTransform;

	protected Transform mHeadTransform;

	protected Transform mShadowTransform;

	protected float mShadowInitPosY;

	protected Vector3 mInitShadowScale;

	protected GameObject mPlayerGO;

	protected Transform mPlayerTransform;

	protected Player mPlayer;

	protected NavMeshAgent mNavMeshAgent;

	protected Vector3 mAttackingDistanceVec;

	protected Rigidbody mRigidBody;

	protected Renderer mRenderer;

	protected Transform mMotion;

	protected Vector3 mLastMotionPos;

	protected Vector3 mLastPos;

	protected float mLastTimeSetPosition;

	public EnemyState mCurrentState;

	public float SideOffset;

	public float LowerZOffset;

	public float UpperZOffset;

	protected float mInitialY;

	protected bool mIsWalking;

	protected bool mIsBeingAirHit;

	protected bool mIsKO;

	protected bool mAwoke;

	protected bool mIsSliding;

	protected bool mIsGettingEnraged;

	protected bool mGotEnraged;

	protected bool mIsDoingRageBite;

	protected bool mIsGettingBurned;

	protected float mLastTimeGotBurned;

	protected bool mHittable;

	public Action EnemyDeadCallback;

	public Action EnemyRemovedCallback;

	protected float mDifficultyFactor = 1f;

	protected float mDifficultySettingMultiplier = 1f;

	protected float mInitialWalkAnimSpeed;

	protected float mInitialWalkInRageAnimSpeed;

	protected long mAirHitJobId;

	protected long mBlinkJobId;

	protected long mSlideNaveMeshJobId;

	protected long mAttackJobId;

	protected long mSuicideJobId;

	protected float mLastTimePlayedFireblend;

	public int Points
	{
		get
		{
			return mPoints;
		}
	}

	protected bool Hittable
	{
		get
		{
			return mHittable;
		}
		set
		{
			mHittable = value;
			WeaponCollider.enabled = value;
			ShotgunCollider.enabled = value;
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
			mRigidBody.MovePosition(value);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mPlayerGO = GameObject.FindGameObjectWithTag("Player");
		mPlayerTransform = mPlayerGO.transform;
		mPlayer = mPlayerGO.GetComponent<Player>();
		mTransform = base.transform;
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		mMotion = mTransform.Find(ActorBA.name + "/Root/motion");
		mLastMotionPos = mMotion.localPosition;
		mLastPos = mTransform.position;
		mLastTimeSetPosition = Time.time;
		mCurrentState = EnemyState.Idle;
		mAttackingDistanceVec = new Vector3(AttackingXDistance * 0.9f, 0f, 0f);
		mColliderXSize = WeaponCollider.extents.x / 2f;
		mShadowTransform = mTransform.Find(ActorBA.name + "/Root/motion/shadow");
		mTorsoTransform = mTransform.Find(ActorBA.name + "/Root/motion/body/upperbody/torso");
		mHeadTransform = mTransform.Find(ActorBA.name + "/Root/motion/body/upperbody/head");
		mRigidBody = base.rigidbody;
		mRenderer = ActorBA.GetComponent<Renderer>();
		mNavMeshAgent = GetComponent<NavMeshAgent>();
		mNavMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
		mAwoke = true;
		for (int i = 0; i < KODeaths.Length; i++)
		{
			InitializeParticleEffects(KODeaths[i].ParticleEffects);
		}
		for (int j = 0; j < ChoppedDeaths.Length; j++)
		{
			InitializeParticleEffects(ChoppedDeaths[j].ParticleEffects);
		}
		for (int k = 0; k < HigherImpactBlownDeaths.Length; k++)
		{
			InitializeParticleEffects(HigherImpactBlownDeaths[k].ParticleEffects);
		}
		for (int l = 0; l < LowerImpactBlownDeaths.Length; l++)
		{
			InitializeParticleEffects(LowerImpactBlownDeaths[l].ParticleEffects);
		}
		SkeletonPrefab = GameObject.FindGameObjectWithTag(SkeletonTag);
		ApplyShrinkScale();
	}

	protected override void Start()
	{
		base.Start();
		mInitialY = mTransform.position.y;
		mShadowInitPosY = mShadowTransform.position.y;
		mInitShadowScale = mShadowTransform.localScale;
		mPoints = mCurrentEnergy / 10;
		float x = mCamera.camera.ViewportToScreenPoint(new Vector3(1f, 0f, 0f)).x;
		mHalfAScreenXInWorldCoordinates = (mCamera.camera.ScreenToWorldPoint(new Vector3(x, 0f, 0f)).x - mCamera.camera.ScreenToWorldPoint(new Vector3(0f, 0f, 0f)).x) / 2f;
		Hash = GetHashCode();
		switch (DataManager.Instance.DiffLevel)
		{
		case DifficultyLevel.Easy:
			mDifficultySettingMultiplier = 0.8f;
			break;
		case DifficultyLevel.Normal:
		case DifficultyLevel.Hard:
			mDifficultySettingMultiplier = 1f;
			break;
		case DifficultyLevel.Insane:
			mDifficultySettingMultiplier = 1.3f;
			break;
		}
	}

	public virtual void Initialize()
	{
		ApplyShrinkScale();
		if (mCurrentState == EnemyState.Idle || mCurrentState == EnemyState.ControlledWalk || mCurrentState == EnemyState.KO)
		{
			ActorBA.GetComponent<BoneAnimation>().enabled = true;
			mRenderer.enabled = true;
			mNavMeshAgent.Resume();
			WeaponCollider.enabled = true;
			EnemyCollider.enabled = true;
			ShotgunCollider.enabled = true;
			mNavMeshAgent.speed = AgentSpeed;
			if (mTransform.position.x < mPlayerTransform.position.x)
			{
				Vector3 vector = mPlayerTransform.position - mAttackingDistanceVec;
				if (this is Thrower)
				{
					vector = CheckpointManager.Instance.GetInCheckpointDestination(vector);
				}
				mNavMeshAgent.SetDestination(vector);
			}
			else
			{
				Vector3 vector2 = mPlayerTransform.position + mAttackingDistanceVec;
				if (this is Thrower)
				{
					vector2 = CheckpointManager.Instance.GetInCheckpointDestination(vector2);
				}
				mNavMeshAgent.SetDestination(vector2);
			}
			mLastPos = mTransform.position;
			mIsBeingAirHit = false;
			mIsKO = false;
			mIsWalking = true;
			mHittable = true;
			mIsSliding = false;
			mIsGettingEnraged = false;
			mGotEnraged = false;
			mIsDoingRageBite = false;
			mCurrentEnergy = (int)((float)Energy * mDifficultyFactor * mDifficultySettingMultiplier);
			mCurrentState = EnemyState.Walk;
			FacePlayer();
			float num = 1f;
			if (OverrideEMSChanceOfSpawnInRage)
			{
				if (DataManager.Instance.DiffLevel == DifficultyLevel.Easy)
				{
					num = 0.4f;
				}
				else if (DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
				{
					num = 0.7f;
				}
			}
			if (UnityEngine.Random.Range(0f, 1f) < ChanceOfSpawnInRage * num)
			{
				StopJob(mBlinkJobId);
				AudioController.Play("Hiss");
				PlayAnimation(WalkInRageAnim);
				mGotEnraged = true;
			}
			else
			{
				if (BlinkAnim != string.Empty)
				{
					StopJob(mBlinkJobId);
					mBlinkJobId = StartJob(EnemyBlink(), true, true, false);
				}
				PlayAnimation(WalkAnim);
			}
			mCurrentState = EnemyState.Walk;
			mLastTimeBecameEnraged = Time.time;
		}
		StopJob(mSuicideJobId);
		mSuicideJobId = StartJob(CheckIfIShouldKillMyself(), true, true, false);
		Hittable = true;
	}

	public virtual void LiteInitialize()
	{
		ApplyShrinkScale();
		ActorBA.GetComponent<BoneAnimation>().enabled = true;
		mRenderer.enabled = true;
		mNavMeshAgent.Resume();
		WeaponCollider.enabled = true;
		EnemyCollider.enabled = true;
		ShotgunCollider.enabled = true;
		mLastPos = mTransform.position;
		mIsBeingAirHit = false;
		mIsKO = false;
		mIsWalking = true;
		mHittable = true;
		mIsSliding = false;
		mIsGettingEnraged = false;
		mGotEnraged = false;
		mIsDoingRageBite = false;
		mCurrentEnergy = (int)((float)Energy * mDifficultyFactor * mDifficultySettingMultiplier);
		mCurrentState = EnemyState.ControlledWalk;
		PlayAnimation(WalkAnim);
		FacePlayer();
		if (BlinkAnim != string.Empty)
		{
			StopJob(mBlinkJobId);
			mBlinkJobId = StartJob(EnemyBlink(), true, true, false);
		}
		Hittable = true;
	}

	protected IEnumerator CheckIfIShouldKillMyself()
	{
		while (mCurrentEnergy > 0)
		{
			yield return new WaitForSeconds(1f);
			if (Vector3.Distance(mTransform.position, mPlayerTransform.position) > DistanceToSuicide && (mCurrentState == EnemyState.Walk || mCurrentState == EnemyState.WalkInRage))
			{
				if (RepositionInsteadOfSuicide)
				{
					mCurrentState = EnemyState.KO;
					EnemyManagementSystem.Instance.Reposition(this);
				}
				else
				{
					mCurrentState = EnemyState.KO;
					EnemyManagementSystem.Instance.RemoveEnemy(this);
				}
			}
		}
	}

	protected virtual IEnumerator EnemyBlink()
	{
		while (true)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2.5f));
			if (mCurrentState == EnemyState.Idle || mCurrentState == EnemyState.Walk)
			{
				PlayAnimation(BlinkAnim);
			}
		}
	}

	protected bool AbleToRespond()
	{
		if (mIsKO || mCurrentState == EnemyState.AirHit)
		{
			return false;
		}
		return true;
	}

	protected virtual bool IsPlayerCloseEnoughToAttack(float overrideXDistance)
	{
		float num = 0f;
		float num2 = 0f;
		if (mGotEnraged && DataManager.Instance.DiffLevel != DifficultyLevel.Easy && DataManager.Instance.DiffLevel != DifficultyLevel.Normal)
		{
			num = AdditionalXDistance;
			num2 = AdditionalZDistance;
		}
		if (overrideXDistance == 0f)
		{
			if (Mathf.Abs(mTransform.position.x - mPlayerTransform.position.x) <= AttackingXDistance + num && Mathf.Abs(mTransform.position.z - mPlayerTransform.position.z) <= AttackingZDistance + num2)
			{
				return true;
			}
			return false;
		}
		if (Mathf.Abs(mTransform.position.x - mPlayerTransform.position.x) <= overrideXDistance && Mathf.Abs(mTransform.position.z - mPlayerTransform.position.z) <= AttackingZDistance + num2)
		{
			return true;
		}
		return false;
	}

	protected void FacePlayer()
	{
		if (mTransform.position.x < mPlayerTransform.position.x)
		{
			mTransform.localScale = new Vector3(-1f, 1.414214f, 1f);
		}
		else
		{
			mTransform.localScale = new Vector3(1f, 1.414214f, 1f);
		}
	}

	protected virtual IEnumerator Attack(bool noPreAttackLoop, float overrideXDistance)
	{
		bool waited = !mPlayer.CanBeAttacked() && !mPlayer.IsJumping();
		if (!mPlayer.CanBeAttacked() && !mPlayer.IsJumping())
		{
			PlayAnimation(IdleAnim);
			mCurrentState = EnemyState.Idle;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop();
			}
			mNavMeshAgent.speed = 0f;
		}
		while (!mPlayer.CanBeAttacked() && !mPlayer.IsJumping())
		{
			yield return new WaitForSeconds(0.2f);
		}
		if (waited)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(0f, MaxWaitToAttackTime));
		}
		if (!IsPlayerCloseEnoughToAttack(0f))
		{
			FacePlayer();
			mIsWalking = true;
			mNavMeshAgent.Resume();
			PlayAnimation(WalkAnim);
			mCurrentState = EnemyState.Walk;
			yield break;
		}
		mCurrentState = EnemyState.Attacking;
		StopJob(mBlinkJobId);
		if (!mGotEnraged || string.IsNullOrEmpty(RageJumpLoopAnim) || DataManager.Instance.DiffLevel == DifficultyLevel.Easy || DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
		{
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			FacePlayer();
			if (!mGotEnraged)
			{
				AudioController.Play("Hiss");
				PlayAnimations(PreAttackAnim, PlayMode.StopAll);
				float animTime = GetAnimationsTime(PreAttackAnim);
				float lastTime = Time.time;
				while (Time.time - lastTime < animTime)
				{
					yield return null;
				}
				PlayAnimation(PreAttackLoopAnim, PlayMode.StopAll);
				lastTime = Time.time;
				while (Time.time - lastTime < PreAttackLoopTime)
				{
					yield return null;
				}
			}
			if (IsPlayerCloseEnoughToAttack(overrideXDistance))
			{
				if (mPlayer.IsHittable())
				{
					AudioController.Play("Bite");
				}
				else
				{
					AudioController.Play("Snap");
				}
				mPlayer.Hit1Event((int)((float)BiteEnergy * (1f + (mDifficultyFactor - 1f) / 2f) * mDifficultySettingMultiplier));
			}
			else
			{
				AudioController.Play("Snap");
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(AttackAnim, PlayMode.StopAll)));
			mNavMeshAgent.speed = 0f;
			StartJob(Idle());
		}
		else
		{
			mNavMeshAgent.speed = 7f;
			FacePlayer();
			AudioController.Play("Hiss");
			if (!IsPlayerCloseEnoughToAttack(0f))
			{
				PlayAnimations(RageJumpAnim, PlayMode.StopAll);
			}
			StartJob(RageBite());
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnims(RageJumpAnim)));
			if (!IsPlayerCloseEnoughToAttack(0f))
			{
				PlayAnimation(RageJumpLoopAnim, PlayMode.StopAll);
			}
		}
	}

	private IEnumerator RageBite()
	{
		mIsDoingRageBite = true;
		mGotEnraged = false;
		float distanceTraveled = 0f;
		Vector3 lastPos = mTransform.position;
		while (!IsPlayerCloseEnoughToAttack(0f))
		{
			mNavMeshAgent.SetDestination(mPlayerTransform.position);
			yield return null;
			distanceTraveled += Vector3.Distance(mTransform.position, lastPos);
			lastPos = mTransform.position;
			if (distanceTraveled > RageJumpMaxDistance)
			{
				break;
			}
		}
		mAnimation.Stop();
		StopJob(mAttackJobId);
		if (IsPlayerCloseEnoughToAttack(0f))
		{
			if (mPlayer.IsHittable())
			{
				AudioController.Play("Bite");
			}
			else
			{
				AudioController.Play("Snap");
			}
			mPlayer.Hit1Event((int)((float)BiteEnergy * (1f + (mDifficultyFactor - 1f) / 2f) * mDifficultySettingMultiplier));
		}
		else
		{
			AudioController.Play("Snap");
		}
		mNavMeshAgent.speed = 0f;
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(RageBiteAnim, PlayMode.StopAll)));
		mIsDoingRageBite = false;
		StartJob(Idle());
	}

	protected virtual IEnumerator Idle()
	{
		mCurrentState = EnemyState.Idle;
		mGotEnraged = false;
		if (BlinkAnim != string.Empty)
		{
			StopJob(mBlinkJobId);
			mBlinkJobId = StartJob(EnemyBlink(), true, true, false);
		}
		PlayAnimation(IdleAnim);
		yield return new WaitForSeconds(UnityEngine.Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
		mLastPos = mTransform.position;
		if (mTransform.position.x < mPlayerTransform.position.x)
		{
			Vector3 destination = mPlayerTransform.position - mAttackingDistanceVec;
			if (this is Thrower)
			{
				destination = CheckpointManager.Instance.GetInCheckpointDestination(destination);
			}
			mNavMeshAgent.SetDestination(destination);
		}
		else
		{
			Vector3 destination2 = mPlayerTransform.position + mAttackingDistanceVec;
			if (this is Thrower)
			{
				destination2 = CheckpointManager.Instance.GetInCheckpointDestination(destination2);
			}
			mNavMeshAgent.SetDestination(destination2);
		}
		yield return null;
		mNavMeshAgent.Resume();
		if (!IsPlayerCloseEnoughToAttack(0f))
		{
			FacePlayer();
			mIsWalking = true;
			ActorBA.StopAll();
			mAnimation.Stop();
			PlayAnimation(WalkAnim, PlayMode.StopAll);
		}
		mCurrentState = EnemyState.Walk;
	}

	protected virtual IEnumerator GetEnraged()
	{
		AudioController.Play("Hiss");
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(PreAttackAnim, PlayMode.StopAll)));
		PlayAnimation(PreAttackLoopAnim);
		yield return new WaitForSeconds(StoppedEnragedTime);
		mIsGettingEnraged = false;
		mCurrentState = EnemyState.Walk;
		mAnimation.Stop();
		PlayAnimation(WalkInRageAnim);
		mNavMeshAgent.Resume();
	}

	public void ResumeEnemyPursuit()
	{
		StopJob(mBlinkJobId);
		StopAllJobs();
		mIsKO = false;
		mGotEnraged = false;
		mIsSliding = false;
		Hittable = true;
		WeaponCollider.enabled = true;
		EnemyCollider.enabled = true;
		ShotgunCollider.enabled = true;
		mAnimation.Stop();
		float num = 1f;
		if (OverrideEMSChanceOfRepositionRage)
		{
			if (DataManager.Instance.DiffLevel == DifficultyLevel.Easy)
			{
				num = 0.4f;
			}
			else if (DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
			{
				num = 0.7f;
			}
		}
		if (UnityEngine.Random.Range(0f, 1f) < ChanceOfEnragedWhenRepositioned * num)
		{
			AudioController.Play("Hiss");
			PlayAnimation(WalkInRageAnim);
			mGotEnraged = true;
		}
		else
		{
			mBlinkJobId = StartJob(EnemyBlink());
			PlayAnimation(WalkAnim);
		}
		StartJob(ResumeEnemyPursuitCo());
	}

	private IEnumerator ResumeEnemyPursuitCo()
	{
		mNavMeshAgent.ResetPath();
		mNavMeshAgent.enabled = false;
		yield return null;
		mNavMeshAgent.enabled = true;
		Vector3 destination = mPlayerTransform.position;
		if (this is Thrower)
		{
			destination = CheckpointManager.Instance.GetInCheckpointDestination(destination);
		}
		mNavMeshAgent.SetDestination(destination);
		yield return null;
		mCurrentState = EnemyState.Walk;
		mNavMeshAgent.Resume();
	}

	public virtual void ParticleCollision(WeaponDamageInfo info)
	{
		if (!AbleToRespond())
		{
			return;
		}
		if (!mGotEnraged && !mIsDoingRageBite)
		{
			mCurrentState = EnemyState.Hit;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mGotEnraged = true;
			mIsGettingEnraged = true;
			StopJob(mBlinkJobId);
			FacePlayer();
			StopAllJobs();
			StartJob(GetEnraged());
		}
		Vector3 position = info.Position;
		if (!Hittable)
		{
			return;
		}
		position.x += mColliderXSize * mPlayerTransform.localScale.x * -1f;
		position.y += 0.6f;
		position.z -= 0.1f;
		if (info.CriticalHit)
		{
			GameParticleController.Instance.CriticalHit(position, null);
			info.Damage *= 2;
		}
		AudioController.Play("Bullet Hit");
		Damage(info.Damage);
		if (mCurrentEnergy <= 0)
		{
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			StopAllJobs();
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			StopJob(mBlinkJobId);
			FacePlayer();
			StopAllJobs();
			StartJob(DeathAnimation(info.Weapon, true, 0.2f, 0.05f));
			return;
		}
		StartJob(BloodDrops(info.HitType, true, true, true));
		if (mIsDoingRageBite)
		{
			return;
		}
		if (!mIsGettingEnraged && mCurrentState != EnemyState.Attacking)
		{
			StopJob(mSlideNaveMeshJobId);
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Resume();
				mSlideNaveMeshJobId = StartJob(SlideNavMesh(info.SlideForce / Mass * (0f - mPlayerTransform.localScale.x)));
			}
		}
		if (Time.time - mLastTimePlayedFireblend >= 0.05f)
		{
			mLastTimePlayedFireblend = Time.time;
			ActorBA.animation.Play(FireblendAnim);
		}
	}

	public virtual void WeaponCollision(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			GameParticleController.Instance.Sparks(info.Position);
			AudioController.Play("Ricochet");
		}
	}

	public virtual void FlamethrowerCollision(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			mCurrentState = EnemyState.Hit;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			if (!mIsGettingBurned)
			{
				StopJob(mBlinkJobId);
				StopAllJobs();
				AudioController.Play("Ignite");
				AudioController.Play("Hiss");
				mIsGettingBurned = true;
				mAnimation.Stop();
				StartJob(Burn());
			}
		}
	}

	protected virtual IEnumerator Burn()
	{
		if (mCurrentEnergy > 0)
		{
			mAnimation[BurnAnim].normalizedTime = UnityEngine.Random.Range(0f, 1f);
			PlayAnimation(BurnAnim);
			bool gotFirstTime = false;
			int firstTime = 0;
			while (true)
			{
				if (mCurrentEnergy <= 0)
				{
					if (!gotFirstTime)
					{
						gotFirstTime = true;
						firstTime = (int)Math.Truncate(mAnimation[BurnAnim].normalizedTime);
					}
					else if ((int)Math.Truncate(mAnimation[BurnAnim].normalizedTime) > firstTime)
					{
						break;
					}
				}
				if (Time.time - mLastTimeGotBurned > 1f)
				{
					break;
				}
				yield return null;
			}
		}
		if (mCurrentEnergy <= 0)
		{
			EnemyManagementSystem.Instance.Died(this);
			StopJob(mAttackJobId);
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			PlayAnimations(PreBurnAnim);
			yield return new WaitForSeconds(1f / 3f);
			GameObject go = ObjectPoolController.Instantiate(SkeletonPrefab, mTransform.position + SkeletonOffset, Quaternion.identity);
			if (go != null)
			{
				float num = CheatCodes.EnemyEffectScale;
				go.transform.localScale = mTransform.localScale * num;
				go.GetComponent<SkeletonDeath>().Die(FireSkeleton, SkeletonScale * num);
				yield return new WaitForSeconds(7f / 30f);
				PlayAnimations(BurnoutAnim);
				yield return new WaitForSeconds(11f / 30f);
				ActorBA.GetComponent<BoneAnimation>().enabled = false;
				yield return new WaitForSeconds(2f);
				ObjectPoolController.Destroy(go);
			}
			mIsGettingBurned = false;
			IssueCollectable();
			StopJob(mSuicideJobId);
			EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
		}
		else
		{
			mCurrentState = EnemyState.Walk;
			mIsGettingBurned = false;
			mAnimation.Stop();
			mGotEnraged = true;
			AudioController.Play("Hiss");
			PlayAnimation(WalkInRageAnim);
			mNavMeshAgent.Resume();
		}
	}

	public virtual void ChainsawCollision(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			mCurrentState = EnemyState.Hit;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			StartJob(BloodDrops(info.HitType, true, true));
			if (!mIsGettingBurned)
			{
				StopJob(mBlinkJobId);
				StopAllJobs();
				AudioController.Play("Hiss");
				mIsGettingBurned = true;
				mAnimation.Stop();
				ActorBA.StopAll();
				StartJob(Chainsaw());
			}
		}
	}

	protected virtual IEnumerator Chainsaw()
	{
		if (mCurrentEnergy > 0)
		{
			PlayAnimation(SpecialMoveHitAnim, PlayMode.StopAll);
			while (mCurrentEnergy > 0 && !(Time.time - mLastTimeGotBurned > 0.3f))
			{
				AudioController.Play("Bullet Hit");
				yield return new WaitForSeconds(0.1f);
			}
		}
		if (mCurrentEnergy <= 0)
		{
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			mIsGettingBurned = false;
			StopAllJobs();
			StartJob(DeathAnimation(WeaponName.Chainsaw, true, 0.2f, 0.05f));
		}
		else
		{
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(HitRestoreAnim, PlayMode.StopAll)));
			mCurrentState = EnemyState.Walk;
			mIsGettingBurned = false;
			mAnimation.Stop();
			PlayAnimation(WalkAnim);
			mNavMeshAgent.Resume();
		}
	}

	public virtual void PlasmaHit(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			mCurrentState = EnemyState.Hit;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			if (!mIsGettingBurned)
			{
				StopJob(mBlinkJobId);
				StopAllJobs();
				AudioController.Play("Ignite");
				AudioController.Play("Hiss");
				mIsGettingBurned = true;
				mAnimation.Stop();
				StartJob(Plasma());
			}
		}
	}

	private IEnumerator Plasma()
	{
		if (mCurrentEnergy > 0)
		{
			mAnimation[PlasmaAnim].normalizedTime = UnityEngine.Random.Range(0f, 1f);
			PlayAnimation(PlasmaAnim);
			bool gotFirstTime = false;
			int firstTime = 0;
			while (true)
			{
				if (mCurrentEnergy <= 0)
				{
					if (!gotFirstTime)
					{
						gotFirstTime = true;
						firstTime = (int)Math.Truncate(mAnimation[PlasmaAnim].normalizedTime);
					}
					else if ((int)Math.Truncate(mAnimation[PlasmaAnim].normalizedTime) > firstTime)
					{
						break;
					}
				}
				if (Time.time - mLastTimeGotBurned > 1f)
				{
					break;
				}
				yield return null;
			}
		}
		if (mCurrentEnergy <= 0)
		{
			EnemyManagementSystem.Instance.Died(this);
			StopJob(mAttackJobId);
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			PlayAnimations(PrePlasmaAnim);
			yield return new WaitForSeconds(1f / 3f);
			GameObject go = ObjectPoolController.Instantiate(SkeletonPrefab, mTransform.position + SkeletonOffset, Quaternion.identity);
			if (go != null)
			{
				float num = CheatCodes.EnemyEffectScale;
				go.transform.localScale = mTransform.localScale * num;
				go.GetComponent<SkeletonDeath>().Die(PlasmaSkeleton, SkeletonScale * num);
				yield return new WaitForSeconds(7f / 30f);
				PlayAnimations(PlasmaoutAnim);
				yield return new WaitForSeconds(11f / 30f);
				ActorBA.GetComponent<BoneAnimation>().enabled = false;
				IssueCollectable();
				yield return new WaitForSeconds(2f);
				ObjectPoolController.Destroy(go);
			}
			mIsGettingBurned = false;
			StopJob(mSuicideJobId);
			EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
		}
		else
		{
			mCurrentState = EnemyState.Walk;
			mIsGettingBurned = false;
			mAnimation.Stop();
			mGotEnraged = true;
			AudioController.Play("Hiss");
			PlayAnimation(WalkInRageAnim);
			mNavMeshAgent.Resume();
		}
	}

	public virtual void BirdHit(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			mCurrentState = EnemyState.Hit;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			StartJob(BloodDrops(info.HitType, true, true));
			if (!mIsGettingBurned)
			{
				StopJob(mBlinkJobId);
				StopAllJobs();
				AudioController.Play("Hiss");
				mIsGettingBurned = true;
				mAnimation.Stop();
				StartJob(Bird());
			}
		}
	}

	protected virtual IEnumerator Bird()
	{
		if (mCurrentEnergy > 0)
		{
			PlayAnimation(SpecialMoveHitAnim);
			while (mCurrentEnergy > 0 && !(Time.time - mLastTimeGotBurned > 0.3f))
			{
				yield return null;
			}
		}
		if (mCurrentEnergy <= 0)
		{
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			mIsGettingBurned = false;
			StopAllJobs();
			StartJob(DeathAnimation(WeaponName.Bird, true, 0.2f, 0.05f));
		}
		else
		{
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(HitRestoreAnim, PlayMode.StopAll)));
			mCurrentState = EnemyState.Walk;
			mIsGettingBurned = false;
			mAnimation.Stop();
			PlayAnimation(WalkAnim);
			mNavMeshAgent.Resume();
		}
	}

	protected float GetPlayerXDelta()
	{
		float num = 0f;
		if (mTransform.position.x < mPlayerTransform.position.x)
		{
			if (mPlayerTransform.localScale.x == 1f)
			{
				return mPlayerTransform.position.x - mTransform.position.x;
			}
			return 0f;
		}
		if (mPlayerTransform.localScale.x == -1f)
		{
			return mTransform.position.x - mPlayerTransform.position.x;
		}
		return 0f;
	}

	public virtual void MeleeHit(WeaponDamageInfo info)
	{
		if (!AbleToRespond())
		{
			return;
		}
		StopJob(mBlinkJobId);
		mCurrentState = EnemyState.Hit;
		mTransform.localScale = new Vector3(mPlayerTransform.localScale.x * -1f, 1.414214f, 1f);
		StopAllJobs();
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		Vector3 position = info.Position;
		if (!Hittable)
		{
			return;
		}
		position.x += mColliderXSize * mPlayerTransform.localScale.x * -1f + MeleeHitOffset.x;
		position.y += MeleeHitOffset.y;
		position.z += MeleeHitOffset.z;
		if (!info.CriticalHit)
		{
			if (info.Weapon != WeaponName.Bat)
			{
				StartJob(BloodDrops(info.HitType, info.Weapon == WeaponName.Club, true));
			}
			if (!mPlayer.LoveMode)
			{
				GameParticleController.Instance.MeleeHit(position, mTorsoTransform);
			}
			else
			{
				GameParticleController.Instance.LoveHit(position, null);
			}
		}
		else
		{
			if (info.Weapon != WeaponName.Bat)
			{
				StartJob(BloodDrops(info.HitType, info.Weapon == WeaponName.Club, true));
			}
			if (!mPlayer.LoveMode)
			{
				GameParticleController.Instance.CriticalHit(position, null);
			}
			else
			{
				GameParticleController.Instance.LoveHit(position, null);
			}
			info.Damage *= 2;
		}
		HitSound(info.Weapon);
		Damage(info.Damage);
		if (mCurrentEnergy <= 0)
		{
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			bool flag = info.HitType == MeleeHitType.KO || info.HitType == MeleeHitType.Downward;
			if (flag)
			{
				GameParticleController.Instance.CriticalHit(position, null);
			}
			StopAllJobs();
			StartJob(DeathAnimation(info.Weapon, flag, 0.25f, 0.1f));
		}
		else
		{
			float playerXDelta = GetPlayerXDelta();
			float num = 0f;
			if (playerXDelta <= 0.65f)
			{
				num = 3.6f * (0.65f - playerXDelta) * mPlayerTransform.localScale.x * -1f;
			}
			StartJob(HitAnimation(info.HitType, info.SlideForce / Mass + num));
		}
	}

	protected IEnumerator BloodDrops(MeleeHitType hitType, bool noExtraBlood, bool inCartoonPlane, bool halfTheInitialBlood = false)
	{
		int randVal = UnityEngine.Random.Range(0, 4);
		float randX = 0f;
		float randY = 0f;
		Transform parent = null;
		if (randVal < 3)
		{
			randX = UnityEngine.Random.Range(TorsoRandomMinX, TorsoRandomMaxX);
			randY = UnityEngine.Random.Range(TorsoRandomMinY, TorsoRandomMaxY);
			parent = mTorsoTransform;
		}
		else
		{
			randX = UnityEngine.Random.Range(HeadRandomMinX, HeadRandomMaxX);
			randY = UnityEngine.Random.Range(HeadRandomMinY, HeadRandomMaxY);
			parent = mHeadTransform;
		}
		if (!halfTheInitialBlood)
		{
			GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 6, 12, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
		}
		else
		{
			GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 3, 6, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
		}
		if (!noExtraBlood)
		{
			switch (hitType)
			{
			case MeleeHitType.Downward:
			{
				yield return new WaitForSeconds(0.1f);
				float dirX5 = UnityEngine.Random.Range(-0.05f, 0.05f);
				float dirY5 = -0.05f;
				randX += dirX5;
				randY += dirY5;
				GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 4, 10, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
				yield return new WaitForSeconds(0.1f);
				randX += dirX5;
				randY += dirY5;
				GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 2, 6, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
				break;
			}
			case MeleeHitType.Leftward:
			case MeleeHitType.Rightward:
			{
				yield return new WaitForSeconds(0.1f);
				float dirX4 = UnityEngine.Random.Range(-0.05f, 0.05f);
				float dirY4 = UnityEngine.Random.Range(-0.05f, 0.05f);
				randX += dirX4;
				randY += dirY4;
				GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 4, 10, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
				yield return new WaitForSeconds(0.1f);
				randX += dirX4;
				randY += dirY4;
				GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 2, 6, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
				break;
			}
			case MeleeHitType.KO:
			{
				yield return new WaitForSeconds(0.05f);
				float dirX3 = UnityEngine.Random.Range(-0.05f, 0.05f);
				float dirY3 = UnityEngine.Random.Range(-0.05f, 0.05f);
				randX += dirX3;
				randY += dirY3;
				GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 4, 10, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
				yield return new WaitForSeconds(0.05f);
				randX -= dirX3;
				randY -= dirY3;
				dirX3 = UnityEngine.Random.Range(-0.05f, 0.05f);
				dirY3 = UnityEngine.Random.Range(-0.05f, 0.05f);
				randX += dirX3;
				randY += dirY3;
				GameParticleController.Instance.Splat(-1f * (0f - mPlayerTransform.localScale.x), 3f * (0f - mPlayerTransform.localScale.x), 2f, 4f, 2, 6, new Vector3(randX, randY, 0f) + BloodOffset, parent, inCartoonPlane, CheatCodes.EnemyEffectScale);
				break;
			}
			}
		}
		yield return null;
	}

	protected virtual IEnumerator HitAnimation(MeleeHitType hitType, float slideForce)
	{
		string[] animName;
		switch (hitType)
		{
		case MeleeHitType.Leftward:
			animName = LeftwardAnim;
			break;
		case MeleeHitType.Rightward:
			animName = RightwardAnim;
			break;
		case MeleeHitType.Downward:
			animName = DownwardAnim;
			break;
		default:
			animName = LeftwardAnim;
			break;
		}
		if (hitType != MeleeHitType.KO)
		{
			PlayAnimations(animName, PlayMode.StopAll);
			StartJob(Slide(slideForce / Mass));
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnims(animName)));
			PlayAnimations(HitRestoreAnim, PlayMode.StopAll);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnims(HitRestoreAnim)));
		}
		else
		{
			yield return StartCoroutine(StartJobAsCoroutine(KOAnimation()));
		}
		mLastPos = mTransform.position;
		StartJob(Idle());
	}

	protected IEnumerator SlideNavMesh(float x)
	{
		mIsSliding = true;
		float friction = 8f;
		float endSpeed = 0.01f;
		if (x < 0f)
		{
			friction = 0f - friction;
			endSpeed = 0f - endSpeed;
		}
		Vector3 speed = new Vector3(x, 0f, 0f);
		float sum = 0f;
		if (x > 0f)
		{
			while (speed.x > endSpeed)
			{
				sum += speed.x * Time.deltaTime;
				mNavMeshAgent.Move(speed * Time.deltaTime);
				speed.x -= friction * Time.deltaTime;
				yield return null;
			}
		}
		else if (x < 0f)
		{
			while (speed.x < endSpeed)
			{
				sum += speed.x * Time.deltaTime;
				mNavMeshAgent.Move(speed * Time.deltaTime);
				speed.x -= friction * Time.deltaTime;
				yield return null;
			}
		}
		mIsSliding = false;
	}

	private IEnumerator Slide(float x)
	{
		float friction = 8f;
		float endSpeed = 0.01f;
		if (x < 0f)
		{
			friction = 0f - friction;
			endSpeed = 0f - endSpeed;
		}
		Vector3 speed = new Vector3(x, 0f, 0f);
		float sum = 0f;
		if (x > 0f)
		{
			while (speed.x > endSpeed)
			{
				sum += speed.x * Time.deltaTime;
				mRigidBody.MovePosition(mRigidBody.position + speed * Time.deltaTime);
				speed.x -= friction * Time.deltaTime;
				yield return null;
			}
		}
		else if (x < 0f)
		{
			while (speed.x < endSpeed)
			{
				sum += speed.x * Time.deltaTime;
				mRigidBody.MovePosition(mRigidBody.position + speed * Time.deltaTime);
				speed.x -= friction * Time.deltaTime;
				yield return null;
			}
		}
	}

	private IEnumerator KOAnimation()
	{
		int rand = UnityEngine.Random.Range(0, 2);
		WeaponCollider.enabled = false;
		EnemyCollider.enabled = false;
		ShotgunCollider.enabled = false;
		switch (rand)
		{
		case 0:
			Hittable = false;
			mIsKO = true;
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(KO2Anim, PlayMode.StopAll)));
			yield return new WaitForSeconds(KOTime);
			if (Getup2Offset > 0f)
			{
				mTransform.position += new Vector3(Getup2Offset, 0f, 0f) * mTransform.localScale.x;
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(Getup2Anim, PlayMode.StopAll)));
			mIsKO = false;
			Hittable = true;
			WeaponCollider.enabled = true;
			EnemyCollider.enabled = true;
			ShotgunCollider.enabled = true;
			break;
		case 1:
			Hittable = false;
			mIsKO = true;
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(KOAnim, PlayMode.StopAll)));
			yield return new WaitForSeconds(KOTime);
			if (Getup1Offset > 0f)
			{
				mTransform.position += new Vector3(Getup1Offset, 0f, 0f) * mTransform.localScale.x;
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(GetupAnim, PlayMode.StopAll)));
			mIsKO = false;
			Hittable = true;
			WeaponCollider.enabled = true;
			EnemyCollider.enabled = true;
			ShotgunCollider.enabled = true;
			break;
		}
	}

	protected virtual IEnumerator DeathAnimation(WeaponName weapon, bool KOMove, float camShakeTime, float camShakeDist)
	{
		EnemyManagementSystem.Instance.Died(this);
		StopJob(mAttackJobId);
		int rand = 0;
		float distToPlayer = Vector3.Distance(mTransform.position, mPlayerTransform.position);
		bool higherImpact = false;
		ActorBA.StopAll();
		mAnimation.Stop();
		WeaponCollider.enabled = false;
		EnemyCollider.enabled = false;
		ShotgunCollider.enabled = false;
		if (weapon == WeaponName.Bat || weapon == WeaponName.Club)
		{
			HitSound(weapon);
			AudioController.Play("Hiss");
			if (KOMove)
			{
				God.Instance.ShakeCamera(camShakeTime, camShakeDist);
			}
			Hittable = false;
			mIsKO = true;
			rand = UnityEngine.Random.Range(0, KODeaths.Length);
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(KODeaths[rand].AnimationNames, PlayMode.StopAll)));
		}
		else
		{
			switch (weapon)
			{
			case WeaponName.Bird:
			case WeaponName.Bazooka:
			{
				int rand3 = UnityEngine.Random.Range(0, 2);
				if (rand3 < 1)
				{
					KOMove = true;
					higherImpact = true;
				}
				else if (rand3 < 2)
				{
					KOMove = true;
					higherImpact = false;
				}
				break;
			}
			case WeaponName.Chainsaw:
			{
				int rand2 = UnityEngine.Random.Range(0, 3);
				if (rand2 < 1)
				{
					KOMove = true;
					higherImpact = true;
				}
				else if (rand2 < 2)
				{
					KOMove = true;
					higherImpact = false;
				}
				else
				{
					weapon = WeaponName.Katana;
					KOMove = true;
					rand = UnityEngine.Random.Range(0, KODeaths.Length + ChoppedDeaths.Length);
				}
				break;
			}
			case WeaponName.Sword:
			case WeaponName.Katana:
			case WeaponName.Axe:
			case WeaponName.Lightsaber:
				rand = ((UnityEngine.Random.Range(0, 3) >= 1) ? UnityEngine.Random.Range(KODeaths.Length, KODeaths.Length + ChoppedDeaths.Length) : UnityEngine.Random.Range(0, KODeaths.Length + ChoppedDeaths.Length));
				break;
			default:
				if (distToPlayer < 1.6f)
				{
					if (UnityEngine.Random.Range(0, 3) < 2)
					{
						rand = UnityEngine.Random.Range(0, KODeaths.Length + HigherImpactBlownDeaths.Length);
						higherImpact = true;
					}
					else
					{
						rand = UnityEngine.Random.Range(0, KODeaths.Length + LowerImpactBlownDeaths.Length);
						higherImpact = false;
					}
				}
				else if (UnityEngine.Random.Range(0, 3) < 2)
				{
					KOMove = false;
					rand = UnityEngine.Random.Range(0, KODeaths.Length + LowerImpactBlownDeaths.Length);
					higherImpact = false;
				}
				else
				{
					rand = UnityEngine.Random.Range(0, KODeaths.Length + HigherImpactBlownDeaths.Length);
					higherImpact = true;
				}
				break;
			}
			DeathAnimation[] deaths;
			if (rand < KODeaths.Length && !KOMove)
			{
				deaths = KODeaths;
			}
			else
			{
				if (weapon == WeaponName.Axe || weapon == WeaponName.Katana || weapon == WeaponName.Lightsaber || weapon == WeaponName.Sword)
				{
					deaths = ChoppedDeaths;
					rand -= KODeaths.Length;
				}
				else
				{
					deaths = ((!higherImpact) ? LowerImpactBlownDeaths : HigherImpactBlownDeaths);
					rand -= KODeaths.Length;
				}
				if (rand < 0)
				{
					rand = ((weapon == WeaponName.Axe || weapon == WeaponName.Katana || weapon == WeaponName.Lightsaber || weapon == WeaponName.Sword) ? UnityEngine.Random.Range(0, ChoppedDeaths.Length) : ((!higherImpact) ? UnityEngine.Random.Range(0, LowerImpactBlownDeaths.Length) : UnityEngine.Random.Range(0, HigherImpactBlownDeaths.Length)));
				}
				if (KOMove)
				{
					God.Instance.ShakeCamera(camShakeTime, camShakeDist);
				}
			}
			Hittable = false;
			mIsKO = true;
			if (rand < 0)
			{
				rand = 0;
			}
			else if (rand > deaths.Length - 1)
			{
				rand = deaths.Length - 1;
			}
			if (deaths[rand].DeathSound)
			{
				DeathSound(weapon);
			}
			if (deaths[rand].DoBloodSplats)
			{
				DeathBloodSplats();
			}
			if (deaths[rand].DoBloodEffects)
			{
				PlayBloodEffects(deaths[rand].BloodEffects);
				PlayParticleEffects(deaths[rand].ParticleEffects);
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(deaths[rand].AnimationNames, PlayMode.StopAll)));
		}
		ActorBA.GetComponent<BoneAnimation>().enabled = false;
		for (float interval = 0.12f; interval > 0f; interval -= 0.3f * Time.deltaTime)
		{
			mRenderer.enabled = !mRenderer.enabled;
			yield return new WaitForSeconds(interval);
		}
		mRenderer.enabled = false;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		IssueCollectable();
		StopJob(mSuicideJobId);
		EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
	}

	protected void DeathBloodSplats()
	{
		float x = UnityEngine.Random.RandomRange(TorsoRandomMinX, TorsoRandomMaxX);
		float y = UnityEngine.Random.RandomRange(TorsoRandomMinY, TorsoRandomMaxY);
		GameParticleController.Instance.Splat(1f * (0f - mPlayerTransform.localScale.x), 4f * (0f - mPlayerTransform.localScale.x), 2f, 1f, 0, 6, new Vector3(x, y, 0f), mTorsoTransform, true, CheatCodes.EnemyEffectScale);
		x = UnityEngine.Random.RandomRange(TorsoRandomMinX, TorsoRandomMaxX);
		y = UnityEngine.Random.RandomRange(TorsoRandomMinY, TorsoRandomMaxY);
		GameParticleController.Instance.Splat(1f * (0f - mPlayerTransform.localScale.x), 4f * (0f - mPlayerTransform.localScale.x), 1f, 5f, 2, 6, new Vector3(x, y, 0f), mTorsoTransform, true, CheatCodes.EnemyEffectScale);
		x = UnityEngine.Random.RandomRange(TorsoRandomMinX, TorsoRandomMaxX);
		y = UnityEngine.Random.RandomRange(TorsoRandomMinY, TorsoRandomMaxY);
		GameParticleController.Instance.Splat(1f * (0f - mPlayerTransform.localScale.x), 4f * (0f - mPlayerTransform.localScale.x), 1f, 5f, 0, 6, new Vector3(x, y, 0f), mTorsoTransform, true, CheatCodes.EnemyEffectScale);
		x = UnityEngine.Random.RandomRange(TorsoRandomMinX, TorsoRandomMaxX);
		y = UnityEngine.Random.RandomRange(TorsoRandomMinY, TorsoRandomMaxY);
		GameParticleController.Instance.Splat(1f * (0f - mPlayerTransform.localScale.x), 4f * (0f - mPlayerTransform.localScale.x), 1f, 5f, 2, 6, new Vector3(x, y, 0f), mTorsoTransform, true, CheatCodes.EnemyEffectScale);
	}

	protected void PlayBloodEffects(DeathBloodEffect[] effects)
	{
		for (int i = 0; i < effects.Length; i++)
		{
			StartJob(PlayBloodEffect(effects[i]));
		}
	}

	private IEnumerator PlayBloodEffect(DeathBloodEffect effect)
	{
		if (effect.Bone == null)
		{
			effect.Bone = mTransform.Find(ActorBA.name + "/" + effect.BoneString);
		}
		yield return new WaitForSeconds(effect.Delay);
		for (int j = 0; j < effect.NumSquirts; j++)
		{
			GameParticleController.Instance.Squirt(effect.Splat, effect.MinXForce * mTransform.localScale.x, effect.MaxXForce * mTransform.localScale.x, effect.MinYForce, effect.MaxYForce, effect.MinParticles, effect.MaxParticles, effect.SquirtEmissionRate, effect.SquirtEmissionTime, new Vector3(effect.Offset.x, effect.Offset.y, effect.Offset.z), effect.Bone, CheatCodes.EnemyEffectScale);
			AudioController.Play("Squirt");
			yield return new WaitForSeconds(effect.DelayBetweenSquirts);
		}
	}

	protected void InitializeParticleEffects(DeathParticleEffect[] effects)
	{
		for (int i = 0; i < effects.Length; i++)
		{
			effects[i].CPS = GameObject.FindGameObjectWithTag(effects[i].CPSTag);
		}
	}

	protected void PlayParticleEffects(DeathParticleEffect[] effects)
	{
		for (int i = 0; i < effects.Length; i++)
		{
			if (UnityEngine.Random.Range(0f, 1f) < effects[i].AppearancePercentage)
			{
				StartJob(PlayParticleEffect(effects[i]));
			}
		}
	}

	private IEnumerator PlayParticleEffect(DeathParticleEffect effect)
	{
		if (effect.Bone == null)
		{
			effect.Bone = mTransform.Find(ActorBA.name + "/" + effect.BoneString);
		}
		yield return new WaitForSeconds(effect.Delay);
		GameObject go = ObjectPoolController.Instantiate(effect.CPS, effect.Bone.position, Quaternion.Euler(new Vector3(270f, 180f, 180f)));
		if (go != null)
		{
			// Cheat code tinyterrors: gore and smoke match the shrunken enemy.
			// Unity 4 particles ignore the transform scale, so the instance's
			// start size and speed are set from the pooled effect's own values.
			float num = CheatCodes.EnemyEffectScale;
			go.transform.localScale = effect.CPS.transform.localScale;
			go.transform.localPosition += effect.Offset * num;
			ParticleSystem ps = go.GetComponent<ParticleSystem>();
			ParticleSystem[] componentsInChildren = effect.CPS.GetComponentsInChildren<ParticleSystem>(true);
			ParticleSystem[] componentsInChildren2 = go.GetComponentsInChildren<ParticleSystem>(true);
			for (int k = 0; k < componentsInChildren2.Length && k < componentsInChildren.Length; k++)
			{
				componentsInChildren2[k].startSize = componentsInChildren[k].startSize * num;
				componentsInChildren2[k].startSpeed = componentsInChildren[k].startSpeed * num;
			}
			for (int i = 0; i < UnityEngine.Random.Range(effect.MinParticles, effect.MaxParticles + 1); i++)
			{
				ps.Emit(new ParticleSystem.Particle
				{
					angularVelocity = 0f,
					color = ps.startColor,
					lifetime = ps.startLifetime,
					position = effect.Bone.position,
					randomSeed = (uint)UnityEngine.Random.Range(0, int.MaxValue),
					rotation = 0f,
					size = ps.startSize,
					startLifetime = ps.startLifetime,
					velocity = new Vector3(UnityEngine.Random.Range(effect.MinXForce * mTransform.localScale.x * num, effect.MaxXForce * mTransform.localScale.x * num), UnityEngine.Random.Range(effect.MinYForce * num, effect.MaxYForce * num), UnityEngine.Random.Range(-0.3f, 0.65f) * num)
				});
			}
			yield return new WaitForSeconds(4.5f);
			ObjectPoolController.Destroy(go);
		}
	}

	public virtual void LightsaberHit(WeaponDamageInfo info)
	{
		MeleeHit(info);
	}

	public virtual void MissileCollision(WeaponDamageInfo info)
	{
		StopJob(mBlinkJobId);
		mCurrentState = EnemyState.Hit;
		mAnimation.Stop();
		StopAllJobs();
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		float num = Vector3.Magnitude(mTransform.position - info.Position);
		float num2 = Mathf.Clamp(num / 2f, 0f, 1f);
		float num3 = (float)info.Damage - (float)info.Damage * num2;
		Damage((int)num3, false);
		if (Hittable)
		{
			StartJob(Missile());
		}
	}

	protected virtual IEnumerator Missile()
	{
		if (mCurrentEnergy <= 0)
		{
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			mIsGettingBurned = false;
			StopAllJobs();
			StartJob(DeathAnimation(WeaponName.Bazooka, true, 0f, 0f));
		}
		else
		{
			MeleeHitType mht = (MeleeHitType)UnityEngine.Random.Range(0, 4);
			StartJob(HitAnimation(mht, 0f));
		}
		yield break;
	}

	public virtual void AirHit(WeaponDamageInfo info)
	{
		if (mIsKO)
		{
			return;
		}
		EnemyCollider.enabled = false;
		HitSound(info.Weapon);
		Damage(info.Damage / 2);
		if (info.Weapon != WeaponName.Bat)
		{
			StartJob(BloodDrops(info.HitType, info.Weapon == WeaponName.Club, false));
		}
		if (!mPlayer.LoveMode)
		{
			GameParticleController.Instance.MeleeHit(mTorsoTransform.position + new Vector3(0f, 0f, -0.1f), mTorsoTransform);
		}
		else
		{
			GameParticleController.Instance.LoveHit(mTorsoTransform.position + new Vector3(0f, 0f, -0.1f), null);
		}
		if (mCurrentState != EnemyState.AirHit)
		{
			mTransform.localScale = new Vector3(mPlayerTransform.localScale.x * -1f, 1.414214f, 1f);
			StopAllJobs();
			mCurrentState = EnemyState.AirHit;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mNavMeshAgent.speed = 0f;
			PlayAnimations(RiseAnim, PlayMode.StopAll);
			float playerXDelta = GetPlayerXDelta();
			float num = 0f;
			if (playerXDelta <= 0.65f)
			{
				num = 0.5f * (0.65f - playerXDelta) * mPlayerTransform.localScale.x * -1f;
			}
			mAirHitJobId = StartJob(AirHitCo(mPlayer.Speed.x * mPlayerTransform.localScale.x * -1f + num, 6.5f));
		}
		else
		{
			StopJob(mAirHitJobId);
			if (mAirHitNumber % 2 == 0)
			{
				PlayAnimations(AirHit2Anim, PlayMode.StopAll);
			}
			else
			{
				PlayAnimations(AirHit1Anim, PlayMode.StopAll);
			}
			mAirHitNumber++;
			mAirHitJobId = StartJob(AirHitCo(mPlayer.Speed.x * 0.8f * mPlayerTransform.localScale.x * -1f, 4.5f));
		}
	}

	private IEnumerator AirHitCo(float xPower, float yPower)
	{
		float maxY = -0.15f;
		Vector3 newPos;
		while (true)
		{
			newPos = mTransform.position + new Vector3(xPower * Time.deltaTime, yPower * Time.deltaTime, 0f);
			if (newPos.y < mInitialY)
			{
				break;
			}
			if (newPos.y > maxY)
			{
				newPos.y = maxY;
			}
			mTransform.position = newPos;
			yPower -= 30f * Time.deltaTime;
			yield return null;
		}
		newPos.y = mInitialY;
		mTransform.position = newPos;
		mIsKO = true;
		mCurrentState = EnemyState.KO;
		mAirHitNumber = 0;
		WeaponCollider.enabled = false;
		ShotgunCollider.enabled = false;
		Hittable = false;
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(Fall01Anim, PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(Fall02Anim, PlayMode.StopAll)));
		if (mCurrentEnergy <= 0)
		{
			EnemyManagementSystem.Instance.Died(this);
			ActorBA.GetComponent<BoneAnimation>().enabled = false;
			yield return new WaitForSeconds(1.5f);
			for (float interval = 0.15f; interval > 0f; interval -= 0.3f * Time.deltaTime)
			{
				mRenderer.enabled = !mRenderer.enabled;
				yield return new WaitForSeconds(interval);
			}
			mRenderer.enabled = false;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			IssueCollectable();
			StopJob(mSuicideJobId);
			EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
		}
		else
		{
			yield return new WaitForSeconds(2f);
			if (Getup1Offset > 0f)
			{
				mTransform.position += new Vector3(Getup1Offset, 0f, 0f) * mTransform.localScale.x;
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(GetupAnim, PlayMode.StopAll)));
			mIsKO = false;
			Hittable = true;
			mLastPos = mTransform.position;
			StartJob(Idle());
		}
	}

	protected void Damage(int damage, bool destructionSmoke = true)
	{
		// Cheat code nosferatu: every enemy hit feeds Frank a little health.
		if (CheatCodes.Nosferatu && damage > 0 && mPlayer != null)
		{
			mPlayer.HealFromCheat(CheatCodes.NosferatuHeal);
		}
		if (mCurrentEnergy != 0)
		{
			// Cheat: onestake. Any positive hit takes the rest of the bar; the
			// caller's usual "energy <= 0" check then runs the normal death.
			if (CheatCodes.OneHitKills && damage > 0)
			{
				damage = mCurrentEnergy;
			}
			mCurrentEnergy -= damage;
			if (CurrentEnergyCallbacks != null)
			{
				CurrentEnergyCallbacks();
			}
		}
	}

	protected void DeathSound(WeaponName weapon)
	{
		AudioController.Play("Exploding");
	}

	protected void HitSound(WeaponName weapon)
	{
		switch (weapon)
		{
		case WeaponName.Axe:
			AudioController.Play("Axe Enemy Hit");
			break;
		case WeaponName.Bat:
			AudioController.Play("Bat Enemy Hit");
			break;
		case WeaponName.Chainsaw:
			break;
		case WeaponName.Club:
			AudioController.Play("Club Enemy Hit");
			break;
		case WeaponName.Flamethrower:
			break;
		case WeaponName.Katana:
			AudioController.Play("Katana Enemy Hit");
			break;
		case WeaponName.Lightsaber:
			AudioController.Play("Lightsaber Clash");
			break;
		case WeaponName.Sword:
			AudioController.Play("Sword Enemy Hit");
			break;
		case WeaponName.Bird:
		case WeaponName.Bowl:
		case WeaponName.Shotgun:
		case WeaponName.Machinegun:
		case WeaponName.Minigun:
		case WeaponName.Plasmagun:
			break;
		}
	}

	protected virtual void IssueCollectable()
	{
		// Cheat code midastouch: every kill leaves something worth money.
		if (CheatCodes.MidasTouch)
		{
			Debug.Log("[Cheat] midas drop");
			EnemyManagementSystem.Instance.InstantiateValuableCollectable(mTorsoTransform.position);
			return;
		}
		float num = UnityEngine.Random.Range(0f, 1f);
		if (num < ChanceOfCollectable)
		{
			num = UnityEngine.Random.Range(0f, 1f);
			if (num < ChanceOfValuableCollectable)
			{
				EnemyManagementSystem.Instance.InstantiateValuableCollectable(mTorsoTransform.position);
			}
			else if (num < ChanceOfValuableCollectable + ChanceOfAmmoCollectable)
			{
				EnemyManagementSystem.Instance.InstantiateAmmoCollectable(mTorsoTransform.position);
			}
			else
			{
				EnemyManagementSystem.Instance.InstantiateFoodCollectable(mTorsoTransform.position);
			}
		}
	}

	protected virtual void BecomeEnraged()
	{
		if (!mGotEnraged && !mIsDoingRageBite)
		{
			mCurrentState = EnemyState.Hit;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			mGotEnraged = true;
			mIsGettingEnraged = true;
			StopJob(mBlinkJobId);
			FacePlayer();
			StopAllJobs();
			StartJob(GetEnraged());
		}
	}

	protected virtual void LateUpdate()
	{
		if (Unloading)
		{
			return;
		}
		switch (mCurrentState)
		{
		case EnemyState.ControlledWalk:
		{
			Vector3 vector2 = mMotion.localPosition - mLastMotionPos;
			if (vector2.x <= 0f)
			{
				mLastMotionPos = mMotion.localPosition;
			}
			else
			{
				mLastMotionPos = mMotion.localPosition;
				vector2 = Vector3.zero;
			}
			if (Time.deltaTime != 0f)
			{
				mNavMeshAgent.speed = Mathf.Abs(vector2.x) * (1f / Time.deltaTime);
			}
			if (!mIsSliding)
			{
				if (mLastPos.x - mTransform.position.x > 0.01f)
				{
					mTransform.localScale = new Vector3(1f, 1.414214f, 1f);
				}
				else if (mLastPos.x - mNavMeshAgent.nextPosition.x < -0.01f)
				{
					mTransform.localScale = new Vector3(-1f, 1.414214f, 1f);
				}
			}
			mLastPos = mTransform.position;
			break;
		}
		case EnemyState.Walk:
		{
			Vector3 vector = mMotion.localPosition - mLastMotionPos;
			if (vector.x <= 0f)
			{
				mLastMotionPos = mMotion.localPosition;
			}
			else
			{
				mLastMotionPos = mMotion.localPosition;
				vector = Vector3.zero;
			}
			if (Time.deltaTime != 0f)
			{
				mNavMeshAgent.speed = Mathf.Abs(vector.x) * (1f / Time.deltaTime);
			}
			if (Time.time - mLastTimeSetPosition > TimeBetweenPathUpdates)
			{
				mLastTimeSetPosition = Time.time;
				if (mTransform.position.x < mPlayerTransform.position.x)
				{
					mNavMeshAgent.SetDestination(mPlayerTransform.position);
				}
				else
				{
					mNavMeshAgent.SetDestination(mPlayerTransform.position);
				}
			}
			if (!mIsSliding)
			{
				if (mLastPos.x - mTransform.position.x > 0.01f)
				{
					mTransform.localScale = new Vector3(1f, 1.414214f, 1f);
				}
				else if (mLastPos.x - mNavMeshAgent.nextPosition.x < -0.01f)
				{
					mTransform.localScale = new Vector3(-1f, 1.414214f, 1f);
				}
			}
			mLastPos = mTransform.position;
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				mIsWalking = false;
				mCurrentState = EnemyState.Attacking;
				mAttackJobId = StartJob(Attack(false, 0f));
			}
			if (GetsEnragedAfterSomeTime && Time.time - mLastTimeBecameEnraged > TimeToGetEnraged && !mIsGettingEnraged)
			{
				BecomeEnraged();
			}
			break;
		}
		case EnemyState.AirHit:
		{
			Vector3 position = mShadowTransform.position;
			position.y = mShadowInitPosY;
			mShadowTransform.position = position;
			mShadowTransform.localScale = (4f + mShadowInitPosY - mTransform.position.y) / 4f * mInitShadowScale;
			break;
		}
		}
		mMotion.localPosition = Vector3.zero;
	}

	private void OnDestroy()
	{
		StopJob(mBlinkJobId);
	}

	public void SetPosition(Vector3 pos)
	{
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		mTransform.position = pos;
	}

	public void MoveTo(Vector3 pos, Action reachedDestinationCallback)
	{
		if (pos.x > mTransform.position.x)
		{
			mTransform.localScale = new Vector3(-1f, mTransform.localScale.y, mTransform.localScale.z);
		}
		else if (pos.x < mTransform.position.x)
		{
			mTransform.localScale = new Vector3(1f, mTransform.localScale.y, mTransform.localScale.z);
		}
		StopAllJobs();
		StopJob(mBlinkJobId);
		mBlinkJobId = StartJob(EnemyBlink());
		PlayAnimation(WalkAnim);
		StartJob(MoveToCo(pos, reachedDestinationCallback));
	}

	protected virtual IEnumerator MoveToCo(Vector3 pos, Action reachedDestinationCallback)
	{
		NavMeshAgent agent = base.gameObject.GetComponent<NavMeshAgent>();
		agent.acceleration = 4000f;
		agent.angularSpeed = 0f;
		agent.baseOffset = -0.13f;
		agent.enabled = true;
		agent.SetDestination(pos);
		mCurrentState = EnemyState.ControlledWalk;
		yield return null;
		agent.Resume();
		while (agent.remainingDistance > 0.1f)
		{
			yield return null;
		}
		mCurrentState = EnemyState.Idle;
		PlayAnimation(IdleAnim);
		if (reachedDestinationCallback != null)
		{
			reachedDestinationCallback();
		}
	}

	public void Visible()
	{
	}

	public void Invisible()
	{
		EnemyManagementSystem instance = EnemyManagementSystem.Instance;
		if (!(instance != null) || God.Instance.LoadingLevel || mCurrentEnergy <= 0 || !base.enabled)
		{
			return;
		}
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop();
		}
		mIsKO = (mIsBeingAirHit = false);
		if (RepositionOrSuicideImmediatelyIfNotVisible)
		{
			if (RepositionInsteadOfSuicide)
			{
				mCurrentState = EnemyState.KO;
				instance.Reposition(this);
			}
			else
			{
				mCurrentState = EnemyState.KO;
				instance.RemoveEnemy(this);
			}
		}
	}

	public void SetDifficultyFactor(float diff)
	{
		mDifficultyFactor = diff;
		if (diff >= 1f)
		{
			ActorBA[WalkAnim].speed = 1f + (diff - 1f) / 10f;
			if (WalkInRageAnim != string.Empty)
			{
				ActorBA[WalkInRageAnim].speed = 1f + (diff - 1f) / 10f;
			}
		}
		else
		{
			ActorBA[WalkAnim].speed = 1f;
			if (WalkInRageAnim != string.Empty)
			{
				ActorBA[WalkInRageAnim].speed = 1f;
			}
		}
	}

	// Cheat code tinyterrors: shrink the visual roots only. The enemy root
	// carries the facing flip and the 1.414 vertical stretch, and the colliders
	// live on the root, so they must keep their size; the sprite hierarchy under
	// each BoneAnimation is safe to scale. Bosses keep several forms (Mortok v1,
	// v2 and the transformation), so every top-level form is cached and scaled.
	private Transform[] mShrinkVisualRoots;

	private Vector3[] mShrinkVisualScales;

	public void ApplyShrinkScale()
	{
		if (mShrinkVisualRoots == null)
		{
			CacheShrinkVisuals();
		}
		float num = CheatCodes.ShrinkEnemies ? CheatCodes.EnemyVisualScale : 1f;
		for (int i = 0; i < mShrinkVisualRoots.Length; i++)
		{
			if (mShrinkVisualRoots[i] != null)
			{
				mShrinkVisualRoots[i].localScale = mShrinkVisualScales[i] * num;
			}
		}
	}

	private void CacheShrinkVisuals()
	{
		BoneAnimation[] array = GetComponentsInChildren<BoneAnimation>(true);
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (IsTopLevelVisual(array[i].transform))
			{
				num++;
			}
		}
		mShrinkVisualRoots = new Transform[num];
		mShrinkVisualScales = new Vector3[num];
		int num2 = 0;
		for (int j = 0; j < array.Length; j++)
		{
			Transform transform = array[j].transform;
			if (IsTopLevelVisual(transform))
			{
				mShrinkVisualRoots[num2] = transform;
				mShrinkVisualScales[num2] = transform.localScale;
				num2++;
			}
		}
	}

	private static bool IsTopLevelVisual(Transform visual)
	{
		return visual.parent == null || visual.parent.GetComponentInParent<BoneAnimation>() == null;
	}

	private void OnDisable()
	{
		StopJob(mAttackJobId);
	}

	public override void UnloadEverything()
	{
		StopJob(mBlinkJobId);
		StopJob(mSuicideJobId);
		base.UnloadEverything();
	}

	public int CurrentEnergy()
	{
		return mCurrentEnergy;
	}
}
