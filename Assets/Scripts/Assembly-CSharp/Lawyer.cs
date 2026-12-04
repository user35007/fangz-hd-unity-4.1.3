using System;
using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Lawyer : Thrower
{
	public float MoneyPercentage = 0.05f;

	private AudioObject mScream;

	protected override void Start()
	{
		base.Start();
		ActorBA.RegisterUserTriggerDelegate(TriggerFired);
	}

	protected virtual void TriggerFired(UserTriggerEvent triggerEvent)
	{
		switch (triggerEvent.animationName)
		{
		case "billing5":
			switch (triggerEvent.frame)
			{
			case 0:
			case 11:
			case 15:
			case 19:
			case 23:
			case 28:
			case 32:
			case 37:
			case 41:
			case 46:
				if (mCurrentEnergy > 0 && mCurrentState != EnemyState.Hit)
				{
					AudioController.Play("KeyPress");
				}
				break;
			case 6:
				if (mCurrentEnergy > 0 && mCurrentState != EnemyState.Hit)
				{
					AudioController.Play("KeyPress");
					AudioController.Play("Print");
				}
				break;
			case 50:
				if (mCurrentEnergy > 0 && mCurrentState != EnemyState.Hit)
				{
					AudioController.Play("KeyPress");
					AudioController.Play("CashRegister");
					mPlayer.Billing(MoneyPercentage);
				}
				break;
			}
			break;
		}
	}

	protected override IEnumerator Attack(bool noPreAttackLoop, float overrideXDistance)
	{
		yield return StartCoroutine(StartJobAsCoroutine(Throw()));
	}

	protected override IEnumerator Throw()
	{
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		FacePlayer();
		bool waited = mPlayer.IsKO();
		if (mPlayer.IsKO())
		{
			PlayAnimation(IdleAnim);
			mCurrentState = EnemyState.Idle;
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
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("billing1", PlayMode.StopAll)));
		PlayAnimation("billing2", PlayMode.StopAll);
		mScream = AudioController.Play("Scream");
		yield return new WaitForSeconds(0.8925f);
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("billing3", PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("billing4", PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("billing5", PlayMode.StopAll)));
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("billing6", PlayMode.StopAll)));
		if (mCurrentEnergy > 0)
		{
			StartJob(Idle());
		}
	}

	public override void FlamethrowerCollision(WeaponDamageInfo info)
	{
		if (base.Hittable)
		{
			if (mScream != null)
			{
				mScream.Stop();
				mScream = null;
			}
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
				mIsGettingBurned = true;
				mAnimation.Stop();
				StartJob(Burn());
			}
		}
	}

	protected override IEnumerator Burn()
	{
		if (mCurrentEnergy > 0)
		{
			mAnimation[BurnAnim].normalizedTime = Random.Range(0f, 1f);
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
				go.transform.localScale = mTransform.localScale;
				go.GetComponent<SkeletonDeath>().Die(FireSkeleton, SkeletonScale);
				yield return new WaitForSeconds(7f / 30f);
				PlayAnimations(BurnoutAnim);
				yield return new WaitForSeconds(11f / 30f);
				ActorBA.GetComponent<BoneAnimation>().enabled = false;
				yield return new WaitForSeconds(2f);
				ObjectPoolController.Destroy(go);
			}
			mIsGettingBurned = false;
			IssueCollectable();
			EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
		}
		else
		{
			mCurrentState = EnemyState.Walk;
			mIsGettingBurned = false;
			mAnimation.Stop();
			PlayAnimation(WalkAnim);
			mNavMeshAgent.Resume();
		}
	}

	public override void PlasmaHit(WeaponDamageInfo info)
	{
		if (mScream != null)
		{
			mScream.Stop();
			mScream = null;
		}
		if (base.Hittable)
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
			mAnimation[PlasmaAnim].normalizedTime = Random.Range(0f, 1f);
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
				go.transform.localScale = mTransform.localScale;
				go.GetComponent<SkeletonDeath>().Die(PlasmaSkeleton, SkeletonScale);
				yield return new WaitForSeconds(7f / 30f);
				PlayAnimations(PlasmaoutAnim);
				yield return new WaitForSeconds(11f / 30f);
				ActorBA.GetComponent<BoneAnimation>().enabled = false;
				IssueCollectable();
				yield return new WaitForSeconds(2f);
				ObjectPoolController.Destroy(go);
			}
			mIsGettingBurned = false;
			EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
		}
		else
		{
			mCurrentState = EnemyState.Walk;
			mIsGettingBurned = false;
			mAnimation.Stop();
			PlayAnimation(WalkAnim);
			mNavMeshAgent.Resume();
		}
	}

	public new virtual void BirdHit(WeaponDamageInfo info)
	{
		if (mScream != null)
		{
			mScream.Stop();
			mScream = null;
		}
		if (base.Hittable)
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
				mIsGettingBurned = true;
				mAnimation.Stop();
				StartJob(Bird());
			}
		}
	}

	protected new virtual IEnumerator Bird()
	{
		if (mCurrentEnergy > 0)
		{
			AudioController.Play("Scream");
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

	public override void ChainsawCollision(WeaponDamageInfo info)
	{
		if (mScream != null)
		{
			mScream.Stop();
			mScream = null;
		}
		base.ChainsawCollision(info);
	}

	public override void MeleeHit(WeaponDamageInfo info)
	{
		if (mScream != null)
		{
			mScream.Stop();
			mScream = null;
		}
		base.MeleeHit(info);
	}

	public override void MissileCollision(WeaponDamageInfo info)
	{
		if (mScream != null)
		{
			mScream.Stop();
			mScream = null;
		}
		base.MissileCollision(info);
	}

	public override void AirHit(WeaponDamageInfo info)
	{
		if (mScream != null)
		{
			mScream.Stop();
			mScream = null;
		}
		base.AirHit(info);
	}
}
