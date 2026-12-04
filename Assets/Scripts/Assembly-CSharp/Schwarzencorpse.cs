using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Schwarzencorpse : Enemy
{
	private long mBlinkRedJobId;

	protected override void Start()
	{
		base.Start();
		ActorBA.RegisterUserTriggerDelegate(TriggerFired);
	}

	protected virtual void TriggerFired(UserTriggerEvent triggerEvent)
	{
		switch (triggerEvent.animationName)
		{
		case "walk":
			AudioController.Play("HeavyFootstep");
			God.Instance.ShakeCamera(0.05f, 0.05f);
			break;
		case "attack00":
			switch (triggerEvent.frame)
			{
			case 5:
				AudioController.Play("Rip00");
				break;
			case 12:
				AudioController.Play("Rip01");
				break;
			case 22:
				AudioController.Play("Rip02");
				break;
			}
			break;
		case "attack02":
			AudioController.Play("HeavyBash");
			God.Instance.ShakeCamera(0.05f, 0.05f);
			break;
		case "attack03":
			switch (triggerEvent.frame)
			{
			case 0:
				AudioController.Play("Rip01");
				break;
			case 10:
				AudioController.Play("Rip00");
				break;
			}
			break;
		case "falldown02":
		case "death02":
		case "death03":
			AudioController.Play("HeavyFootstep");
			God.Instance.ShakeCamera(0.05f, 0.05f);
			break;
		}
	}

	protected override IEnumerator Attack(bool noPreAttackLoop, float overrideXDistance)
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
		if (IsPlayerCloseEnoughToAttack(overrideXDistance))
		{
			mPlayer.SmashEvent((int)((float)BiteEnergy * (1f + (mDifficultyFactor - 1f) / 2f) * mDifficultySettingMultiplier), new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
		}
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(AttackAnim, PlayMode.StopAll)));
		mNavMeshAgent.speed = 0f;
		StartJob(Idle());
	}

	public override void MeleeHit(WeaponDamageInfo info)
	{
		if (!AbleToRespond())
		{
			return;
		}
		mTransform.localScale = new Vector3(mPlayerTransform.localScale.x * -1f, 1.414214f, 1f);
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
			PlayAnimation(SpecialMoveHitAnim);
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
			PlayAnimation(SpecialMoveHitAnim);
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
		EnemyManagementSystem.Instance.Died(this);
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
			base.Hittable = false;
			mIsKO = true;
			rand = Random.Range(0, KODeaths.Length);
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsAndWait(KODeaths[rand].AnimationNames, PlayMode.StopAll)));
		}
		else
		{
			switch (weapon)
			{
			case WeaponName.Bird:
			case WeaponName.Bazooka:
			{
				int rand3 = Random.Range(0, 2);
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
				int rand2 = Random.Range(0, 3);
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
					rand = Random.Range(0, KODeaths.Length + ChoppedDeaths.Length);
				}
				break;
			}
			case WeaponName.Sword:
			case WeaponName.Katana:
			case WeaponName.Axe:
			case WeaponName.Lightsaber:
				rand = ((Random.Range(0, 3) >= 1) ? Random.Range(KODeaths.Length, KODeaths.Length + ChoppedDeaths.Length) : Random.Range(0, KODeaths.Length + ChoppedDeaths.Length));
				break;
			default:
				if (distToPlayer < 1.6f)
				{
					if (Random.Range(0, 3) < 2)
					{
						rand = Random.Range(0, KODeaths.Length + HigherImpactBlownDeaths.Length);
						higherImpact = true;
					}
					else
					{
						rand = Random.Range(0, KODeaths.Length + LowerImpactBlownDeaths.Length);
						higherImpact = false;
					}
				}
				else if (Random.Range(0, 3) < 2)
				{
					KOMove = false;
					rand = Random.Range(0, KODeaths.Length + LowerImpactBlownDeaths.Length);
					higherImpact = false;
				}
				else
				{
					rand = Random.Range(0, KODeaths.Length + HigherImpactBlownDeaths.Length);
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
					rand = ((weapon == WeaponName.Axe || weapon == WeaponName.Katana || weapon == WeaponName.Lightsaber || weapon == WeaponName.Sword) ? Random.Range(0, ChoppedDeaths.Length) : ((!higherImpact) ? Random.Range(0, LowerImpactBlownDeaths.Length) : Random.Range(0, HigherImpactBlownDeaths.Length)));
				}
				if (KOMove)
				{
					God.Instance.ShakeCamera(camShakeTime, camShakeDist);
				}
			}
			base.Hittable = false;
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
		EnemyManagementSystem.Instance.GoneToHeaven(base.gameObject);
	}

	public override void UnloadEverything()
	{
		StopJob(mBlinkRedJobId);
		base.UnloadEverything();
	}
}
