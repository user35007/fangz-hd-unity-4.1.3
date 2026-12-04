using System;
using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Mortok : Enemy
{
	private const float TimeBetweenRuns = 5f;

	private const float MinTimeBetweenCoughs = 20f;

	public BoneAnimation Mortokv1;

	public BoneAnimation MortokTransformation;

	public BoneAnimation Mortokv2;

	public BossEnemyGenerator EnemyGenerator;

	public Collider EnemyCollider2;

	public Collider WeaponCollider2;

	public Collider ShotgunCollider2;

	private long mBlinkRedJobId;

	private UIFilledSprite mBossHealthBar;

	private bool mIsMoreVulnerable;

	private int mPlayerLayerMask;

	private float mLastTimeRan;

	private float mLastTimeCoughed;

	private AudioObject mDroneSound;

	private bool mDidViagra;

	private bool mIsMortokv2;

	private bool mDidDeath;

	public InGameGUIViewController InGameGUI;

	public GameObject LoadingUIIn;

	public void InactivateAllBoneAnimations()
	{
		ActorBA = Mortokv1;
		Mortokv1.gameObject.SetActive(false);
		Mortokv2.gameObject.SetActive(false);
		MortokTransformation.gameObject.SetActive(false);
		EnemyCollider.enabled = false;
		EnemyCollider2.enabled = false;
		StopJob(mBlinkJobId);
	}

	public void StopDroneSound()
	{
		if (mDroneSound != null)
		{
			mDroneSound.Stop();
		}
	}

	private void SetCachedTransforms()
	{
		mShadowTransform = mTransform.Find(ActorBA.name + "/Root/motion/shadow");
		mTorsoTransform = mTransform.Find(ActorBA.name + "/Root/motion/Body rotation/body/upperbody/torso");
		mHeadTransform = mTransform.Find(ActorBA.name + "/Root/motion/Body rotation/body/upperbody/head");
		mMotion = mTransform.Find(ActorBA.name + "/Root/motion");
		mLastMotionPos = mMotion.localPosition;
	}

	public void SetMortokV1()
	{
		mIsMoreVulnerable = false;
		AttackingXDistance = 2.2f;
		Energy = 5000;
		mCurrentEnergy = 5000;
		if (CurrentEnergyCallbacks != null)
		{
			CurrentEnergyCallbacks();
		}
		MeleeHitOffset = new Vector3(0f, 0f, -0.2f);
		BloodOffset = new Vector3(0f, 0.2f, -0.2f);
		EnemyCollider2.enabled = false;
		WeaponCollider2.enabled = false;
		ShotgunCollider2.enabled = false;
		mIsMortokv2 = false;
		mDidViagra = false;
		mLastTimeCoughed = Time.time;
		ActorBA = Mortokv1;
		Mortokv1.gameObject.SetActive(true);
		Mortokv2.gameObject.SetActive(false);
		MortokTransformation.gameObject.SetActive(false);
		FireblendAnim = "fireblend_v1";
		mDroneSound = AudioController.Play("Mortok Drone");
		SetCachedTransforms();
	}

	private void SetMortokTransition()
	{
		ActorBA = MortokTransformation;
		Mortokv1.gameObject.SetActive(false);
		Mortokv2.gameObject.SetActive(false);
		MortokTransformation.gameObject.SetActive(true);
	}

	private void SetMortokV2()
	{
		AttackingXDistance = 2.5f;
		MeleeHitOffset = new Vector3(0f, 0.5f, -0.2f);
		BloodOffset = new Vector3(0f, 0f, -0.2f);
		mIsMortokv2 = true;
		ActorBA = Mortokv2;
		Mortokv1.gameObject.SetActive(false);
		Mortokv2.gameObject.SetActive(true);
		MortokTransformation.gameObject.SetActive(false);
		FireblendAnim = "fireblend_v2";
		SetCachedTransforms();
	}

	private IEnumerator FadeOutDroneSound()
	{
		while (mDroneSound.volume > 0f)
		{
			mDroneSound.volume -= Time.deltaTime;
			if (mDroneSound.volume < 0f)
			{
				mDroneSound.volume = 0f;
			}
			yield return null;
		}
	}

	private IEnumerator FadeInDroneSound()
	{
		while (mDroneSound.volume < 0.7f)
		{
			mDroneSound.volume += Time.deltaTime;
			if (mDroneSound.volume > 0.7f)
			{
				mDroneSound.volume = 0.7f;
			}
			yield return null;
		}
	}

	protected override void Awake()
	{
		ActorBA = Mortokv1;
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		Mortokv1.RegisterUserTriggerDelegate(TriggerFired);
		Mortokv2.RegisterUserTriggerDelegate(TriggerFired);
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		CurrentEnergyCallbacks = (Action)Delegate.Combine(CurrentEnergyCallbacks, new Action(UpdateHealthBar));
		mBossHealthBar = GameObject.FindGameObjectWithTag("BossHealthBar").GetComponent<UIFilledSprite>();
		mBossHealthBar.fillAmount = 1f;
		mPlayerLayerMask = 1 << mPlayer.gameObject.layer;
		EnemyGenerator.Boss = this;
	}

	protected virtual void TriggerFired(UserTriggerEvent triggerEvent)
	{
		switch (triggerEvent.animationName)
		{
		case "cough1_1v1":
			AudioController.Play("Cough Small");
			break;
		case "viagra_v1":
		case "viagraslow_v1":
			StartJob(FadeInDroneSound());
			break;
		case "cough5_v1":
			switch (triggerEvent.frame)
			{
			case 5:
				AudioController.Play("Cough Small");
				break;
			case 17:
				AudioController.Play("Cough Large");
				God.Instance.ShakeCamera(0.1f, 0.1f);
				break;
			}
			break;
		case "walk":
			AudioController.Play("HeavyFootstep");
			God.Instance.ShakeCamera(0.07f, 0.07f);
			break;
		}
	}

	protected override IEnumerator MoveToCo(Vector3 pos, Action reachedDestinationCallback)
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
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("walktoidle_v1", PlayMode.StopAll)));
		mCurrentState = EnemyState.Idle;
		PlayAnimation(IdleAnim);
		if (reachedDestinationCallback != null)
		{
			reachedDestinationCallback();
		}
	}

	protected override IEnumerator EnemyBlink()
	{
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(0.5f, 2.5f));
			if ((mCurrentState == EnemyState.Idle || mCurrentState == EnemyState.Walk) && mIsMortokv2)
			{
				PlayAnimation("blink_v2");
			}
		}
	}

	protected override IEnumerator Idle()
	{
		mCurrentState = EnemyState.Idle;
		mGotEnraged = false;
		EnemyGenerator.IssueEnemies();
		PlayAnimation(IdleAnim);
		yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
		mLastPos = mTransform.position;
		if (IsPlayerCloseEnoughToAttack(0f))
		{
			if (mDidViagra)
			{
				StartJob(Attack(false, false));
			}
			else
			{
				StartJob(DoViagra());
			}
			yield break;
		}
		if (IsPlayerCloseEnoughToAttack(5f) && Time.time - mLastTimeRan > 5f)
		{
			mLastTimeRan = Time.time;
			StartJob(RunToPlayer());
			yield break;
		}
		FacePlayer();
		mIsWalking = true;
		ActorBA.StopAll();
		mAnimation.Stop();
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("idleToWalk_v1", PlayMode.StopAll)));
		PlayAnimation(WalkAnim, PlayMode.StopAll);
		if (mTransform.position.x < mPlayerTransform.position.x)
		{
			Vector3 destination = mPlayerTransform.position - mAttackingDistanceVec;
			mNavMeshAgent.SetDestination(destination);
		}
		else
		{
			Vector3 destination2 = mPlayerTransform.position + mAttackingDistanceVec;
			mNavMeshAgent.SetDestination(destination2);
		}
		yield return null;
		mNavMeshAgent.Resume();
		mCurrentState = EnemyState.Walk;
	}

	protected IEnumerator Idlev2()
	{
		mCurrentState = EnemyState.Idle;
		mGotEnraged = false;
		StopJob(mBlinkJobId);
		mBlinkJobId = StartJob(EnemyBlink(), true, true, false);
		EnemyGenerator.IssueEnemies();
		PlayAnimation("idle_v2");
		yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks * 2.5f, MaxTimeBetweenAttacks * 2.5f));
		mLastPos = mTransform.position;
		if (IsPlayerCloseEnoughToAttack(0f))
		{
			StartJob(AttackV2(false, false));
			yield break;
		}
		FacePlayer();
		mIsWalking = true;
		ActorBA.StopAll();
		mAnimation.Stop();
		PlayAnimation("walk", PlayMode.StopAll);
		if (mTransform.position.x < mPlayerTransform.position.x)
		{
			Vector3 destination = mPlayerTransform.position - mAttackingDistanceVec;
			mNavMeshAgent.SetDestination(destination);
		}
		else
		{
			Vector3 destination2 = mPlayerTransform.position + mAttackingDistanceVec;
			mNavMeshAgent.SetDestination(destination2);
		}
		yield return null;
		mNavMeshAgent.Resume();
		mCurrentState = EnemyState.Walk;
	}

	private IEnumerator RunToPlayer()
	{
		FacePlayer();
		mNavMeshAgent.speed = 0f;
		yield return StartCoroutine(PlayAnimationAndWait("walkToRun_v1", PlayMode.StopAll));
		AudioController.Play("Melee swoosh 08");
		PlayAnimation("runLoop_v1", PlayMode.StopAll);
		Vector3 position = Vector3.zero;
		position = ((!(mPlayer.Position.x > mTransform.position.x)) ? (mPlayerTransform.position + mAttackingDistanceVec) : (mPlayerTransform.position - mAttackingDistanceVec));
		mNavMeshAgent.SetDestination(position);
		yield return null;
		mNavMeshAgent.speed = 30f;
		mNavMeshAgent.Resume();
		while (mNavMeshAgent.remainingDistance > 0.1f)
		{
			yield return null;
		}
		mNavMeshAgent.speed = 0f;
		yield return StartCoroutine(PlayAnimationAndWait("runToIdle_v1", PlayMode.StopAll));
		if (IsPlayerCloseEnoughToAttack(0f))
		{
			if (mDidViagra)
			{
				mIsWalking = false;
				mCurrentState = EnemyState.Attacking;
				mAttackJobId = StartJob(Attack(true, false));
			}
			else if (IsPlayerCloseEnoughToAttack(0f))
			{
				mCurrentState = EnemyState.Attacking;
				StartJob(DoViagra());
			}
			yield break;
		}
		yield return StartCoroutine(PlayAnimationAndWait("runToWalk_v1", PlayMode.StopAll));
		FacePlayer();
		mIsWalking = true;
		ActorBA.StopAll();
		mAnimation.Stop();
		PlayAnimation(WalkAnim, PlayMode.StopAll);
		if (mTransform.position.x < mPlayerTransform.position.x)
		{
			Vector3 destination = mPlayerTransform.position - mAttackingDistanceVec;
			mNavMeshAgent.SetDestination(destination);
		}
		else
		{
			Vector3 destination2 = mPlayerTransform.position + mAttackingDistanceVec;
			mNavMeshAgent.SetDestination(destination2);
		}
		yield return null;
		mNavMeshAgent.Resume();
		mCurrentState = EnemyState.Walk;
	}

	private IEnumerator Cough()
	{
		mNavMeshAgent.speed = 0f;
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("walktoidle_v1", PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("cough1_1v1", PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("cough1toIdle_v1", PlayMode.StopAll)));
		PlayAnimation("idle_v1", PlayMode.StopAll);
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("cough5_v1", PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("cough5toIdle_v1", PlayMode.StopAll)));
		StartJob(Idle());
	}

	protected IEnumerator Attack(bool fromRun, bool fromWalk)
	{
		bool waited = mPlayer.IsKO();
		if (mPlayer.IsKO())
		{
			PlayAnimation(IdleAnim);
			mCurrentState = EnemyState.Idle;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop();
			}
			mNavMeshAgent.speed = 0f;
		}
		while (mPlayer.IsKO())
		{
			yield return new WaitForSeconds(0.2f);
		}
		if (waited)
		{
			yield return new WaitForSeconds(Random.Range(0f, MaxWaitToAttackTime));
		}
		mCurrentState = EnemyState.Attacking;
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		FacePlayer();
		switch (Random.Range(0, 3))
		{
		case 0:
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack1_1v1", PlayMode.StopAll)));
			AudioController.Play("Mortok Swoosh");
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack1_2_v1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack1_3_v1", PlayMode.StopAll)));
			break;
		case 1:
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_1_v1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_2_v1", PlayMode.StopAll)));
			AudioController.Play("Mortok Swoosh");
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_3_v1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_4_v1", PlayMode.StopAll)));
			AudioController.Play("Mortok Swoosh");
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_5_v1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_6_v1", PlayMode.StopAll)));
			break;
		case 2:
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_1_v1", PlayMode.StopAll)));
			AudioController.Play("Mortok Swoosh");
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_2_v1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_3_v1", PlayMode.StopAll)));
			break;
		}
		StartJob(Idle());
	}

	protected IEnumerator AttackV2(bool fromRun, bool fromWalk)
	{
		bool waited = mPlayer.IsKO();
		if (mPlayer.IsKO())
		{
			PlayAnimation("idle_v2");
			mCurrentState = EnemyState.Idle;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop();
			}
			mNavMeshAgent.speed = 0f;
		}
		while (mPlayer.IsKO())
		{
			yield return new WaitForSeconds(0.2f);
		}
		if (waited)
		{
			yield return new WaitForSeconds(Random.Range(0f, MaxWaitToAttackTime));
		}
		mCurrentState = EnemyState.Attacking;
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		FacePlayer();
		if (IsPlayerCloseEnoughToAttack(1.65f))
		{
			switch (Random.Range(0, 7))
			{
			case 0:
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_1_v2", PlayMode.StopAll)));
				AudioController.Play("Mortok Swoosh");
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_2_v2", PlayMode.StopAll)));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_3_v2", PlayMode.StopAll)));
				break;
			case 1:
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_1_v2", PlayMode.StopAll)));
				AudioController.Play("Mortok Swoosh");
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_2_v2", PlayMode.StopAll)));
				break;
			case 2:
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack4_1_v2", PlayMode.StopAll)));
				AudioController.Play("Mortok Swoosh");
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack4_2_v2", PlayMode.StopAll)));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack4_3_v2", PlayMode.StopAll)));
				break;
			case 3:
			case 4:
			case 5:
			case 6:
				AudioController.Play("Hiss");
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("bite1_1_v2", PlayMode.StopAll)));
				if (IsPlayerCloseEnoughToAttack(1.65f))
				{
					if (mPlayer.IsHittable())
					{
						AudioController.Play("Bite");
					}
					else
					{
						AudioController.Play("Snap");
					}
					mPlayer.Hit1Event((int)((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier));
				}
				else
				{
					AudioController.Play("Snap");
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("bite1_2_v2", PlayMode.StopAll)));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("bite1_3_v2", PlayMode.StopAll)));
				break;
			}
		}
		else
		{
			switch (Random.Range(0, 3))
			{
			case 0:
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_1_v2", PlayMode.StopAll)));
				AudioController.Play("Mortok Swoosh");
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_2_v2", PlayMode.StopAll)));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack2_3_v2", PlayMode.StopAll)));
				break;
			case 1:
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_1_v2", PlayMode.StopAll)));
				AudioController.Play("Mortok Swoosh");
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack3_2_v2", PlayMode.StopAll)));
				break;
			case 2:
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack4_1_v2", PlayMode.StopAll)));
				AudioController.Play("Mortok Swoosh");
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					mPlayer.SmashEvent((float)BiteEnergy * mDifficultyFactor * mDifficultySettingMultiplier, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				}
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack4_2_v2", PlayMode.StopAll)));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("attack4_3_v2", PlayMode.StopAll)));
				break;
			}
		}
		StartJob(Idlev2());
	}

	public override void MeleeHit(WeaponDamageInfo info)
	{
		if (!AbleToRespond())
		{
			return;
		}
		Vector3 position = info.Position;
		if (!base.Hittable)
		{
			return;
		}
		mBlinkRedJobId = StartJob(SingleBlinkRed());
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
		if (mIsMoreVulnerable)
		{
			Damage(info.Damage);
		}
		else
		{
			Damage(info.Damage / 2);
		}
		if (mCurrentEnergy <= 0)
		{
			WeaponCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			bool flag = info.HitType == MeleeHitType.KO || info.HitType == MeleeHitType.Downward;
			if (flag)
			{
				GameParticleController.Instance.CriticalHit(position, null);
			}
			mCurrentState = EnemyState.KO;
			StopAllJobs();
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			ActorBA.SetWholeMeshColor(Color.white);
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
		}
	}

	public override void ParticleCollision(WeaponDamageInfo info)
	{
		if (!AbleToRespond())
		{
			return;
		}
		Vector3 position = info.Position;
		if (!base.Hittable)
		{
			return;
		}
		mBlinkRedJobId = StartJob(SingleBlinkRed());
		position.x += mColliderXSize * mPlayerTransform.localScale.x * -1f;
		position.y += 0.6f;
		position.z -= 0.1f;
		if (info.CriticalHit)
		{
			GameParticleController.Instance.CriticalHit(position, null);
			info.Damage *= 2;
		}
		AudioController.Play("Bullet Hit");
		if (mIsMoreVulnerable)
		{
			Damage(info.Damage);
		}
		else
		{
			Damage(info.Damage / 2);
		}
		if (mCurrentEnergy <= 0)
		{
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			StopAllJobs();
			WeaponCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			FacePlayer();
			ActorBA.SetWholeMeshColor(Color.white);
			StartJob(DeathAnimation(info.Weapon, true, 0.2f, 0.05f));
		}
		else
		{
			StartJob(BloodDrops(info.HitType, true, true, true));
			if (!mIsDoingRageBite)
			{
				ActorBA.animation.Play(FireblendAnim);
			}
		}
	}

	public override void ChainsawCollision(WeaponDamageInfo info)
	{
		if (base.Hittable)
		{
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			if (mIsMoreVulnerable)
			{
				Damage(info.Damage);
			}
			else
			{
				Damage(info.Damage / 2);
			}
			StartJob(BloodDrops(info.HitType, true, true));
			if (!mIsGettingBurned)
			{
				mIsGettingBurned = true;
				StartJob(Chainsaw());
				StopJob(mBlinkRedJobId);
				mBlinkRedJobId = StartJob(BlinkRed(), true, true, false);
			}
		}
	}

	protected override IEnumerator Chainsaw()
	{
		if (mCurrentEnergy > 0)
		{
			while (mCurrentEnergy > 0)
			{
				if (Time.time - mLastTimeGotBurned > 0.3f)
				{
					StopJob(mBlinkRedJobId);
					break;
				}
				AudioController.Play("Bullet Hit");
				yield return new WaitForSeconds(0.1f);
			}
		}
		if (mCurrentEnergy <= 0)
		{
			ActorBA.SetWholeMeshColor(Color.white);
			mIsGettingBurned = false;
			WeaponCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			StopAllJobs();
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			StartJob(DeathAnimation(WeaponName.Chainsaw, true, 0.2f, 0.05f));
		}
		else
		{
			ActorBA.SetWholeMeshColor(Color.white);
			mIsGettingBurned = false;
		}
	}

	public new virtual void BirdHit(WeaponDamageInfo info)
	{
		if (base.Hittable)
		{
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			if (mIsMoreVulnerable)
			{
				Damage(info.Damage);
			}
			else
			{
				Damage(info.Damage / 2);
			}
			StartJob(BloodDrops(info.HitType, true, true));
			if (!mIsGettingBurned)
			{
				mIsGettingBurned = true;
				StartJob(Bird());
				StopJob(mBlinkRedJobId);
				mBlinkRedJobId = StartJob(BlinkRed(), true, true, false);
			}
		}
	}

	protected override IEnumerator Bird()
	{
		if (mCurrentEnergy > 0)
		{
			while (mCurrentEnergy > 0)
			{
				if (Time.time - mLastTimeGotBurned > 0.3f)
				{
					StopJob(mBlinkRedJobId);
					break;
				}
				yield return null;
			}
		}
		if (mCurrentEnergy <= 0)
		{
			ActorBA.SetWholeMeshColor(Color.white);
			mIsGettingBurned = false;
			WeaponCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			StopAllJobs();
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			StartJob(DeathAnimation(WeaponName.Bird, true, 0.2f, 0.05f));
		}
		else
		{
			ActorBA.SetWholeMeshColor(Color.white);
			mIsGettingBurned = false;
		}
	}

	private IEnumerator SingleBlinkRed()
	{
		Color red = Color.red;
		Color white = Color.white;
		ActorBA.SetWholeMeshColor(red);
		yield return new WaitForSeconds(0.034f);
		ActorBA.SetWholeMeshColor(white);
		yield return new WaitForSeconds(0.034f);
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

	public override void AirHit(WeaponDamageInfo info)
	{
		MeleeHit(info);
	}

	public override void FlamethrowerCollision(WeaponDamageInfo info)
	{
		ContinuousShotWeaponDamage(info, WeaponName.Bat);
	}

	public new virtual void PlasmaHit(WeaponDamageInfo info)
	{
		ContinuousShotWeaponDamage(info, WeaponName.Bat);
	}

	private void ContinuousShotWeaponDamage(WeaponDamageInfo info, WeaponName weaponForDeath)
	{
		if (base.Hittable)
		{
			mLastTimeGotBurned = Time.time;
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			if (mIsMoreVulnerable)
			{
				Damage(info.Damage);
			}
			else
			{
				Damage(info.Damage / 2);
			}
			if (!mIsGettingBurned)
			{
				mIsGettingBurned = true;
				StartJob(ContinuousShotWeaponDamageCo(weaponForDeath));
				StopJob(mBlinkRedJobId);
				mBlinkRedJobId = StartJob(BlinkRed(), true, true, false);
			}
		}
	}

	private IEnumerator ContinuousShotWeaponDamageCo(WeaponName weaponForDeath)
	{
		if (mCurrentEnergy > 0)
		{
			while (mCurrentEnergy > 0)
			{
				if (Time.time - mLastTimeGotBurned > 0.3f)
				{
					StopJob(mBlinkRedJobId);
					break;
				}
				yield return null;
			}
		}
		if (mCurrentEnergy <= 0)
		{
			ActorBA.SetWholeMeshColor(Color.white);
			mIsGettingBurned = false;
			WeaponCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			StopAllJobs();
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			StartJob(DeathAnimation(weaponForDeath, true, 0.2f, 0.05f));
		}
		else
		{
			ActorBA.SetWholeMeshColor(Color.white);
			mIsGettingBurned = false;
		}
	}

	public override void MissileCollision(WeaponDamageInfo info)
	{
		float num = Vector3.Magnitude(mTransform.position - info.Position);
		float num2 = Mathf.Clamp(num / 2f, 0f, 1f);
		float num3 = (float)info.Damage - (float)info.Damage * num2;
		if (mIsMoreVulnerable)
		{
			Damage(info.Damage);
		}
		else
		{
			Damage(info.Damage / 2);
		}
		if (base.Hittable)
		{
			StartJob(Missile());
		}
	}

	protected override IEnumerator Missile()
	{
		if (mCurrentEnergy <= 0)
		{
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			WeaponCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			mIsGettingBurned = false;
			StopAllJobs();
			StartJob(DeathAnimation(WeaponName.Bazooka, true, 0f, 0f));
		}
		yield break;
	}

	private IEnumerator ReplenishEnergy()
	{
		Energy = 30000;
		while (mCurrentEnergy < Energy)
		{
			mCurrentEnergy += (int)(30000f * Time.deltaTime);
			if (mCurrentEnergy > Energy)
			{
				mCurrentEnergy = Energy;
			}
			if (CurrentEnergyCallbacks != null)
			{
				CurrentEnergyCallbacks();
			}
			yield return null;
		}
	}

	protected override IEnumerator DeathAnimation(WeaponName weapon, bool KOMove, float camShakeTime, float camShakeDist)
	{
		if (!mDidDeath)
		{
			if (!mIsMortokv2)
			{
				ActorBA.StopAll();
				WeaponCollider.enabled = false;
				ShotgunCollider.enabled = false;
				StopJob(mBlinkRedJobId);
				ActorBA.SetWholeMeshColor(Color.white);
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("idleToWalk_v1")));
				yield return null;
				yield return null;
				SetMortokTransition();
				ActorBA.SetWholeMeshColor(Color.white);
				AudioController.Play("Mortok Scream", 1f, 0.5f);
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation1_v1_to_v2")));
				ActorBA.SetWholeMeshColor(Color.white);
				EnemyCollider.enabled = false;
				EnemyCollider2.enabled = true;
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation2_v1_to_v2")));
				StartJob(ReplenishEnergy());
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation3_v1_to_v2")));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation4_v1_to_v2")));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation5_v1_to_v2")));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation6_v1_to_v2")));
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("transformation7_v1_to_v2")));
				SetMortokV2();
				ActorBA.SetWholeMeshColor(Color.white);
				WeaponCollider2.enabled = true;
				ShotgunCollider2.enabled = true;
				mIsMoreVulnerable = true;
				StartJob(Idlev2());
			}
			else
			{
				mDidDeath = true;
				StopAllJobs();
				StartJob(StopEverythingAndPlayEndMovie(), true, false, false);
			}
		}
	}

	protected override void LateUpdate()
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
			if (!mIsMortokv2)
			{
				if (IsPlayerCloseEnoughToAttack(0f))
				{
					if (mDidViagra)
					{
						mIsWalking = false;
						mCurrentState = EnemyState.Attacking;
						if (Random.Range(0f, 1f) < 0.1f)
						{
							StartJob(DoViagra());
						}
						else
						{
							mAttackJobId = StartJob(Attack(false, true));
						}
					}
					else
					{
						mCurrentState = EnemyState.Attacking;
						StartJob(DoViagra());
					}
				}
				else if (IsPlayerCloseEnoughToAttack(5f) && Time.time - mLastTimeRan > 5f)
				{
					mLastTimeRan = Time.time;
					mIsWalking = false;
					mCurrentState = EnemyState.Attacking;
					mAttackJobId = StartJob(RunToPlayer());
				}
				else if (Time.time - mLastTimeCoughed > 20f)
				{
					mIsWalking = false;
					mCurrentState = EnemyState.Attacking;
					mLastTimeCoughed = Time.time;
					StartJob(Cough());
				}
			}
			else if (IsPlayerCloseEnoughToAttack(0f))
			{
				mIsWalking = false;
				mCurrentState = EnemyState.Attacking;
				mAttackJobId = StartJob(AttackV2(false, true));
			}
			break;
		}
		}
		mMotion.localPosition = Vector3.zero;
	}

	private IEnumerator DoViagra()
	{
		ActorBA.StopAll();
		mNavMeshAgent.speed = 0f;
		mDidViagra = true;
		StartJob(FadeOutDroneSound());
		yield return StartCoroutine(PlayAnimationAndWait("viagra_v1", PlayMode.StopAll));
		PlayAnimation("idle_v1", PlayMode.StopAll);
		yield return new WaitForSeconds(0.5f);
		StartJob(Idle());
	}

	protected override void IssueCollectable()
	{
		StartJob(IssueCollectableCo());
	}

	private IEnumerator IssueCollectableCo()
	{
		float randVal = 0f;
		for (int n = 0; n < 15; n++)
		{
			randVal = Random.Range(0f, 1f);
			EnemyManagementSystem.Instance.InstantiateValuableCollectable(mTorsoTransform.position + new Vector3(Random.Range(-1.4f, 1.4f), 0f, Random.Range(-1.5f, 0.8f)));
			yield return new WaitForSeconds(Random.Range(0.05f, 0.1f));
		}
		EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
		if (!EnemyManagementSystem.Instance.AreEnemiesOnScreen())
		{
			mCamera.ResetTempRestriction();
			mPlayer.StartArrowMovement();
		}
	}

	private void UpdateHealthBar()
	{
		mBossHealthBar.fillAmount = (float)CurrentEnergy() / (float)Energy;
	}

	public override void Initialize()
	{
		if (mCurrentState == EnemyState.Idle || mCurrentState == EnemyState.ControlledWalk || mCurrentState == EnemyState.KO)
		{
			ActorBA.GetComponent<BoneAnimation>().enabled = true;
			mRenderer.enabled = true;
			mNavMeshAgent.Resume();
			WeaponCollider.enabled = true;
			EnemyCollider.enabled = true;
			ShotgunCollider.enabled = true;
			mNavMeshAgent.speed = 0f;
			mLastPos = mTransform.position;
			mIsBeingAirHit = false;
			mIsKO = false;
			mIsWalking = true;
			mHittable = true;
			mIsSliding = false;
			mIsGettingEnraged = false;
			mGotEnraged = false;
			mIsDoingRageBite = false;
			mCurrentState = EnemyState.Idle;
			FacePlayer();
			StartJob(Idle());
		}
		base.Hittable = true;
	}

	private IEnumerator StopEverythingAndPlayEndMovie()
	{
		Time.timeScale = 0f;
		InGameGUI.ActivateControls(false);
		mPlayer.DontAnswerToInput = true;
		LoadingUIIn.GetComponent<FadeScreen>().TimeIndependent = true;
		LoadingUIIn.GetComponent<FadeScreen>().AlphaSpeed = 5f;
		LoadingUIIn.SetActive(true);
		StartCoroutine(SoundSwitch.FadeSoundCo(0.25f));
		InGameGUI.LoadingAboutToBegin();
		int level = DataManager.Instance.LastLevelPlayed;
		int sublevel = DataManager.Instance.LastSubLevelPlayed;
		float lastTime = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - lastTime < 0.6f)
		{
			yield return null;
		}
		AudioController.SetGlobalVolume(0f);
		Handheld.PlayFullScreenMovie("end.m4v", new Color(0f, 0f, 0f), FullScreenMovieControlMode.Hidden);
		Time.timeScale = 1f;
		DataManager.Instance.LastSubLevelPlayed = -1;
		DataManager.Instance.SaveGame();
		if (!DataManager.Instance.SavedTheWorld)
		{
			DataManager.Instance.SavedTheWorld = true;
			DataManager.Instance.EarnAchievement("grp.SavedTheWorld", 100.0);
		}
		yield return new WaitForSeconds(0.1f);
		God.Instance.LoadLevel("MainMenu");
	}

	public override void UnloadEverything()
	{
		StopJob(mBlinkRedJobId);
		base.UnloadEverything();
	}

	public void Cleanup()
	{
		StopJob(mBlinkRedJobId);
	}
}
