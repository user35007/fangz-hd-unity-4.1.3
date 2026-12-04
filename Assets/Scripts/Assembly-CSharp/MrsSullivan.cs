using System;
using System.Collections;
using SmoothMoves;
using UnityEngine;

public class MrsSullivan : Enemy
{
	public BossEnemyGenerator EnemyGenerator;

	private long mBlinkRedJobId;

	private long mIdleJobId;

	private UIFilledSprite mBossHealthBar;

	private bool mIsDown;

	protected override void Start()
	{
		base.Start();
		ActorBA.RegisterUserTriggerDelegate(TriggerFired);
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		CurrentEnergyCallbacks = (Action)Delegate.Combine(CurrentEnergyCallbacks, new Action(UpdateHealthBar));
		mBossHealthBar = GameObject.FindGameObjectWithTag("BossHealthBar").GetComponent<UIFilledSprite>();
		mBossHealthBar.fillAmount = 1f;
		EnemyGenerator.Boss = this;
	}

	protected virtual void TriggerFired(UserTriggerEvent triggerEvent)
	{
		switch (triggerEvent.animationName)
		{
		case "walk":
			AudioController.Play("HeavyFootstep");
			God.Instance.ShakeCamera(0.05f, 0.05f);
			break;
		case "run":
			AudioController.Play("HeavyFootstep");
			God.Instance.ShakeCamera(0.05f, 0.07f);
			break;
		case "nails2":
			AudioController.Play("Filling");
			break;
		case "meat3":
		case "meat5":
			AudioController.Play("SullivanBite");
			break;
		case "meat4":
		case "meat6":
			AudioController.Play("Chew01");
			break;
		case "meat9":
			AudioController.Play("Chew02");
			break;
		case "meat7":
			AudioController.Play("Swallow");
			break;
		case "rage":
		case "death01":
			AudioController.Play("SullivanScream");
			break;
		}
	}

	protected override IEnumerator Idle()
	{
		mIsDown = false;
		mCurrentState = EnemyState.Idle;
		mGotEnraged = false;
		if (BlinkAnim != string.Empty)
		{
			StopJob(mBlinkJobId);
			mBlinkJobId = StartJob(EnemyBlink(), true, true, false);
		}
		switch (Random.Range(0, 6))
		{
		case 4:
			PlayAnimation(IdleAnim);
			yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
			EnemyGenerator.IssueEnemies();
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("nails1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("nails2", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("nails3", PlayMode.StopAll)));
			break;
		case 5:
			PlayAnimation(IdleAnim);
			yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
			EnemyGenerator.IssueEnemies();
			StopJob(mBlinkJobId);
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat2", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat3", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat4", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat5", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat6", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat7", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat8", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat9", PlayMode.StopAll)));
			break;
		}
		PlayAnimation(IdleAnim);
		yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
		mLastPos = mTransform.position;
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
		if (GetsEnragedAfterSomeTime && Time.time - mLastTimeBecameEnraged > TimeToGetEnraged && !mIsGettingEnraged)
		{
			mCurrentState = EnemyState.Walk;
			yield break;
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

	protected override IEnumerator Attack(bool noPreAttackLoop, float overrideXDistance)
	{
		if (!mGotEnraged)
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
			if (!IsPlayerCloseEnoughToAttack(0f))
			{
				FacePlayer();
				mIsWalking = true;
				mNavMeshAgent.Resume();
				ActorBA.StopAll();
				PlayAnimation(WalkAnim, PlayMode.StopAll);
				mCurrentState = EnemyState.Walk;
				yield break;
			}
			mCurrentState = EnemyState.Attacking;
			mNavMeshAgent.speed = 0f;
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Stop(true);
			}
			FacePlayer();
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("punch01", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("punch02", PlayMode.StopAll)));
			AudioController.Play("Melee swoosh 01");
			if (IsPlayerCloseEnoughToAttack(overrideXDistance))
			{
				mPlayer.SmashEvent(BiteEnergy, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("punch03", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("punch04", PlayMode.StopAll)));
			mNavMeshAgent.speed = 0f;
			mIdleJobId = StartJob(Idle());
			yield break;
		}
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		mIsDown = true;
		switch (Random.Range(0, 2))
		{
		case 0:
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("jump01_01", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("jump01_02", PlayMode.StopAll)));
			God.Instance.ShakeCamera(0.5f, 0.1f);
			AudioController.Play("SullivanSplat");
			if (IsPlayerCloseEnoughToAttack(overrideXDistance))
			{
				mPlayer.SmashEvent(BiteEnergy, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("jump01_03", PlayMode.StopAll)));
			yield return new WaitForSeconds(0.5f);
			mIsDown = false;
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("dizzy", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("dizzyend", PlayMode.StopAll)));
			break;
		case 1:
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("jump02_01", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("jump02_02", PlayMode.StopAll)));
			God.Instance.ShakeCamera(0.5f, 0.1f);
			AudioController.Play("SullivanSplat");
			if (IsPlayerCloseEnoughToAttack(overrideXDistance))
			{
				mPlayer.SmashEvent(BiteEnergy, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			}
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("jump02_03", PlayMode.StopAll)));
			yield return new WaitForSeconds(0.5f);
			mIsDown = false;
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("dizzy", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("dizzyend", PlayMode.StopAll)));
			break;
		}
		mGotEnraged = false;
		mLastTimeBecameEnraged = Time.time;
		mIdleJobId = StartJob(Idle());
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
		StopJob(mBlinkRedJobId);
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
		Damage(info.Damage);
		if (mCurrentEnergy <= 0)
		{
			WeaponCollider.enabled = false;
			EnemyCollider.enabled = false;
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
		StopJob(mBlinkRedJobId);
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
			FacePlayer();
			ActorBA.SetWholeMeshColor(Color.white);
			StartJob(DeathAnimation(info.Weapon, true, 0.2f, 0.05f));
		}
		else
		{
			StartJob(BloodDrops(info.HitType, true, true, true));
			if (!mIsDoingRageBite && !mIsDown)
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
			Damage(info.Damage);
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
					ActorBA.SetWholeMeshColor(Color.white);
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
			EnemyCollider.enabled = false;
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
			Damage(info.Damage);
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
					ActorBA.SetWholeMeshColor(Color.white);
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
			EnemyCollider.enabled = false;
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
			Damage(info.Damage);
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
					ActorBA.SetWholeMeshColor(Color.white);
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
			EnemyCollider.enabled = false;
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
		Damage((int)num3, false);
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
			EnemyCollider.enabled = false;
			ShotgunCollider.enabled = false;
			mCurrentState = EnemyState.KO;
			mIsGettingBurned = false;
			StopAllJobs();
			StartJob(DeathAnimation(WeaponName.Bazooka, true, 0f, 0f));
		}
		yield break;
	}

	protected override IEnumerator DeathAnimation(WeaponName weapon, bool KOMove, float camShakeTime, float camShakeDist)
	{
		if (!DataManager.Instance.MrsSullivan)
		{
			DataManager.Instance.MrsSullivan = true;
			DataManager.Instance.EarnAchievement("grp.MrsSullivan", 100.0);
		}
		EnemyManagementSystem.Instance.Died(this);
		GameObject healthBar = GameObject.FindGameObjectWithTag("BossHealthBarContainer");
		healthBar.animation.Play("BossHealthHide");
		int rand = 0;
		float distToPlayer = Vector3.Distance(mTransform.position, mPlayerTransform.position);
		bool higherImpact = false;
		ActorBA.StopAll();
		mAnimation.Stop();
		WeaponCollider.enabled = false;
		EnemyCollider.enabled = false;
		EnemyCollider.gameObject.SetActive(false);
		ShotgunCollider.enabled = false;
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("death01")));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("death02")));
		God.Instance.ShakeCamera(0.5f, 0.1f);
		AudioController.Play("SullivanSplat");
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("death03")));
		StopJob(mBlinkRedJobId);
		ActorBA.SetWholeMeshColor(Color.white);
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
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				mIsWalking = false;
				mCurrentState = EnemyState.Attacking;
				mAttackJobId = StartJob(Attack(false, 0f));
			}
			if (GetsEnragedAfterSomeTime && Time.time - mLastTimeBecameEnraged > TimeToGetEnraged && !mIsGettingEnraged)
			{
				ActorBA.SetWholeMeshColor(Color.white);
				BecomeEnraged();
			}
			break;
		}
		}
		mMotion.localPosition = Vector3.zero;
	}

	protected override void BecomeEnraged()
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
			StopJob(mAttackJobId);
			StopJob(mIdleJobId);
			StartJob(GetEnraged());
		}
	}

	protected override IEnumerator GetEnraged()
	{
		StopJob(mBlinkJobId);
		switch (Random.Range(0, 5))
		{
		case 0:
		case 1:
		case 2:
			EnemyGenerator.IssueEnemies();
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("rage", PlayMode.StopAll)));
			mCurrentState = EnemyState.Walk;
			mAnimation.Stop();
			PlayAnimation(WalkInRageAnim);
			mNavMeshAgent.Resume();
			mIsGettingEnraged = false;
			break;
		case 3:
			PlayAnimation(IdleAnim);
			yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
			EnemyGenerator.IssueEnemies();
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("nails1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("nails2", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("nails3", PlayMode.StopAll)));
			mBlinkJobId = StartJob(EnemyBlink());
			PlayAnimation(IdleAnim);
			yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
			mLastPos = mTransform.position;
			if (mTransform.position.x < mPlayerTransform.position.x)
			{
				Vector3 destination3 = mPlayerTransform.position - mAttackingDistanceVec;
				mNavMeshAgent.SetDestination(destination3);
			}
			else
			{
				Vector3 destination4 = mPlayerTransform.position + mAttackingDistanceVec;
				mNavMeshAgent.SetDestination(destination4);
			}
			yield return null;
			mIsGettingEnraged = false;
			mGotEnraged = false;
			mLastTimeBecameEnraged = Time.time;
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
			break;
		case 4:
			PlayAnimation(IdleAnim);
			yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
			EnemyGenerator.IssueEnemies();
			StopJob(mBlinkJobId);
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat1", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat2", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat3", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat4", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat5", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat6", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat7", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat8", PlayMode.StopAll)));
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("meat9", PlayMode.StopAll)));
			mBlinkJobId = StartJob(EnemyBlink());
			PlayAnimation(IdleAnim);
			yield return new WaitForSeconds(Random.Range(MinTimeBetweenAttacks, MaxTimeBetweenAttacks));
			mLastPos = mTransform.position;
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
			mIsGettingEnraged = false;
			mGotEnraged = false;
			mLastTimeBecameEnraged = Time.time;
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
			break;
		}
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
			EnemyManagementSystem.Instance.InstantiateValuableCollectable(mTorsoTransform.position + new Vector3(Random.Range(-1.4f, 1.4f), 0f, Random.Range(-0.8f, 0.8f)));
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

	public void Cleanup()
	{
		StopJob(mBlinkRedJobId);
	}
}
