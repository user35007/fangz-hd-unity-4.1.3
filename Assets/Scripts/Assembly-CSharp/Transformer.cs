using System;
using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Transformer : Enemy
{
	public BossEnemyGenerator EnemyGenerator;

	public float WalkSpeed = 1f;

	public float FlightSpeed = 1f;

	public ParticleSystem TakeoffRight;

	public ParticleSystem TakeoffLeft;

	public ParticleSystem Land;

	private long mBlinkRedJobId;

	private UIFilledSprite mBossHealthBar;

	private int mPlayerLayerMask;

	private string mCurrentAnimation;

	private string mCurrentAnimationState;

	private int mInitialEnergy;

	protected override void Awake()
	{
		base.Awake();
		mTorsoTransform = mTransform.Find(ActorBA.name + "/Root/motion/body/fridge");
		mHeadTransform = mTransform.Find(ActorBA.name + "/Root/motion/body/radio");
	}

	protected override void Start()
	{
		base.Start();
		ActorBA.RegisterUserTriggerDelegate(TriggerFired);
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
		case "join":
			switch (triggerEvent.frame)
			{
			case 5:
			case 9:
			case 10:
			case 23:
			case 29:
			case 36:
			case 42:
			case 49:
			case 53:
			case 56:
			case 63:
			case 77:
			case 83:
			case 86:
			case 90:
			case 98:
			case 104:
			case 109:
			case 111:
			case 115:
				AudioController.Play("Servo");
				break;
			case 16:
				AudioController.Play("Toc");
				break;
			case 27:
			case 44:
			case 101:
				AudioController.Play("LargerToc");
				break;
			}
			break;
		case "start_rotating_t1":
		case "start_rotating_t2":
			AudioController.Play("Servo");
			break;
		case "stop_rotating_t1":
		case "stop_rotating_t2":
			AudioController.Play("Servo");
			break;
		}
	}

	public void PlayIdleAnim()
	{
		PlayAnimation("idle_t1");
	}

	public void PlayPreJoinIdleAnim()
	{
		PlayAnimation("idle prejoin");
	}

	public IEnumerator JoinAnimation()
	{
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("join")));
	}

	protected override IEnumerator Idle()
	{
		mCurrentState = EnemyState.Idle;
		mGotEnraged = false;
		int rand = Random.Range(0, 3);
		if (rand >= 1)
		{
			EnemyGenerator.IssueEnemies();
		}
		mCurrentAnimation = IdleAnim;
		PlayAnimation(IdleAnim + "_" + mCurrentAnimationState);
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
		if (Random.Range(0, 2) == 0)
		{
			StartJob(FlyAttack());
		}
		else
		{
			StartJob(MovingArmsAttack());
		}
	}

	private IEnumerator MovingArmsAttack()
	{
		FacePlayer();
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("start_rotating_" + mCurrentAnimationState)));
		mCurrentAnimation = "rotating_loop";
		PlayAnimation("rotating_loop_" + mCurrentAnimationState);
		AudioObject ao00 = AudioController.Play("TransformerWhoosh", 1f, 0f);
		AudioObject ao1 = AudioController.Play("TransformerWhoosh", 1f, 0.125f);
		float TimeChasing = 0f;
		mNavMeshAgent.speed = WalkSpeed;
		mNavMeshAgent.Resume();
		mLastPos = mTransform.position;
		while (true)
		{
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
				mPlayer.SmashEvent(BiteEnergy, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
				mNavMeshAgent.Stop();
				mNavMeshAgent.speed = 0f;
				yield return new WaitForSeconds(1f);
				AudioController.Stop("TransformerWhoosh");
				break;
			}
			TimeChasing += Time.deltaTime;
			if (TimeChasing >= 5f)
			{
				AudioController.Stop("TransformerWhoosh");
				mNavMeshAgent.Stop();
				mNavMeshAgent.speed = 0f;
				break;
			}
			yield return null;
		}
		mCurrentAnimation = "stop_rotating";
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("stop_rotating_" + mCurrentAnimationState)));
		StartJob(Idle());
	}

	private IEnumerator FlyAttack()
	{
		FacePlayer();
		AudioController.Play("FlightTakeoff");
		AudioController.Play("FlightLoop", 1f, 1.271f);
		TakeoffLeft.Play();
		TakeoffRight.Play();
		WeaponCollider.enabled = false;
		ShotgunCollider.enabled = false;
		EnemyCollider.enabled = false;
		mCurrentAnimation = "takeoff";
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait("takeoff_" + mCurrentAnimationState)));
		mCurrentAnimation = "flying_loop";
		PlayAnimation("flying_loop_" + mCurrentAnimationState);
		float TimeChasing = 0f;
		mNavMeshAgent.speed = FlightSpeed;
		mNavMeshAgent.Resume();
		mLastPos = mTransform.position;
		while (true)
		{
			if (mTransform.position.x < mPlayerTransform.position.x)
			{
				mNavMeshAgent.SetDestination(mPlayerTransform.position);
			}
			else
			{
				mNavMeshAgent.SetDestination(mPlayerTransform.position);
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
			if (IsPlayerCloseEnoughToAttack(0.8f))
			{
				AudioController.Stop("FlightLoop");
				mNavMeshAgent.Stop();
				mNavMeshAgent.speed = 0f;
				break;
			}
			TimeChasing += Time.deltaTime;
			if (TimeChasing >= 5f)
			{
				AudioController.Stop("FlightLoop");
				mNavMeshAgent.Stop();
				mNavMeshAgent.speed = 0f;
				break;
			}
			yield return null;
		}
		AudioController.Play("FlightLand");
		mCurrentAnimation = "smash";
		PlayAnimation("smash_" + mCurrentAnimationState);
		yield return new WaitForSeconds(7f / 15f);
		AudioController.Play("CrashLand");
		Land.Play();
		God.Instance.ShakeCamera(0.1f, 0.1f);
		if (IsPlayerCloseEnoughToAttack(1f))
		{
			mPlayer.SmashEvent(BiteEnergy, new Vector3(0f - mTransform.localScale.x, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z));
			mNavMeshAgent.Stop();
			mNavMeshAgent.speed = 0f;
		}
		WeaponCollider.enabled = true;
		ShotgunCollider.enabled = true;
		EnemyCollider.enabled = true;
		yield return new WaitForSeconds(19f / 30f);
		StartJob(Idle());
	}

	private void TransitionT1toT2()
	{
		StartJob(SomeExplosions());
		float normalizedTime = ActorBA[mCurrentAnimation + "_t1"].normalizedTime;
		ActorBA.Stop(mCurrentAnimation + "_t1");
		ActorBA[mCurrentAnimation + "_t2"].normalizedTime = normalizedTime;
		mCurrentAnimationState = "t2";
		ActorBA.Play(mCurrentAnimation + "_t2");
	}

	private IEnumerator SomeExplosions()
	{
		int r = Random.Range(1, 4);
		for (int n = 0; n < r; n++)
		{
			Explosion();
			yield return new WaitForSeconds(Random.Range(0.5f, 1f));
		}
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
		int num = Random.Range(0, 4);
		int num2 = num;
		if (num2 == 1)
		{
			Sparks();
		}
		AudioController.Play("Props Melee Hit");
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
			float num3 = 0f;
			if (playerXDelta <= 0.65f)
			{
				num3 = 3.6f * (0.65f - playerXDelta) * mPlayerTransform.localScale.x * -1f;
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
		HitEffect();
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
		else if (!mIsDoingRageBite)
		{
			ActorBA.animation.Play(FireblendAnim);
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
			Sparks();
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
				AudioController.Play("Chainsaw Prop Hit");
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
			int num = Random.Range(0, 4);
			int num2 = num;
			if (num2 == 1)
			{
				Sparks();
			}
			Damage(info.Damage);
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
		Damage(info.Damage);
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
		if (!DataManager.Instance.PuttingTrashOut)
		{
			DataManager.Instance.PuttingTrashOut = true;
			DataManager.Instance.EarnAchievement("grp.PuttingTrashOut", 100.0);
		}
		AudioController.Stop("TransformerWhoosh");
		AudioController.Stop("FlightLoop");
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
		StopJob(mBlinkRedJobId);
		ActorBA.SetWholeMeshColor(Color.white);
		PlayAnimation("death");
		yield return new WaitForSeconds(7f / 15f);
		StartJob(SomeExplosions());
		God.Instance.ShakeCamera(0.5f, 0.1f);
		yield return new WaitForSeconds(3.5f);
		ActorBA.GetComponent<BoneAnimation>().enabled = false;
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
		if (CurrentEnergy() <= mInitialEnergy / 2 && mCurrentAnimationState != "t2")
		{
			TransitionT1toT2();
		}
	}

	private void Sparks()
	{
		int num = Random.Range(0, 4);
		float num2 = 0f;
		float num3 = 0f;
		Transform transform = null;
		if (num < 3)
		{
			num2 = Random.Range(TorsoRandomMinX, TorsoRandomMaxX);
			num3 = Random.Range(TorsoRandomMinY, TorsoRandomMaxY);
			transform = mTorsoTransform;
		}
		else
		{
			num2 = Random.Range(HeadRandomMinX, HeadRandomMaxX);
			num3 = Random.Range(HeadRandomMinY, HeadRandomMaxY);
			transform = mHeadTransform;
		}
		GameParticleController.Instance.Sparks(new Vector3(num2, num3, 0f) + BloodOffset, transform);
	}

	private void Explosion()
	{
		int num = Random.Range(0, 4);
		float num2 = 0f;
		float num3 = 0f;
		Transform transform = null;
		if (num < 3)
		{
			num2 = Random.Range(TorsoRandomMinX, TorsoRandomMaxX);
			num3 = Random.Range(TorsoRandomMinY, TorsoRandomMaxY);
			transform = mTorsoTransform;
		}
		else
		{
			num2 = Random.Range(HeadRandomMinX, HeadRandomMaxX);
			num3 = Random.Range(HeadRandomMinY, HeadRandomMaxY);
			transform = mHeadTransform;
		}
		AudioController.Play("Explosion");
		GameParticleController.Instance.Explosion(new Vector3(num2, num3, 0f) + BloodOffset, transform);
	}

	private void HitEffect()
	{
		switch (Random.Range(0, 2))
		{
		case 0:
			AudioController.Play("BulletHit");
			break;
		case 1:
			AudioController.Play("Ricochet");
			Sparks();
			break;
		}
	}

	public override void Initialize()
	{
		int num = mCurrentEnergy;
		base.Initialize();
		mCurrentEnergy = num;
		mNavMeshAgent.Stop();
		mNavMeshAgent.speed = 0f;
		mCurrentAnimationState = "t1";
		mInitialEnergy = CurrentEnergy();
		mCurrentState = EnemyState.Walk;
		StartJob(MovingArmsAttack());
	}

	public void DeactivateColliders()
	{
		WeaponCollider.enabled = false;
		ShotgunCollider.enabled = false;
		EnemyCollider.enabled = false;
	}

	public void ActivateColliders()
	{
		WeaponCollider.enabled = true;
		ShotgunCollider.enabled = true;
		EnemyCollider.enabled = true;
	}

	public void Cleanup()
	{
		StopJob(mBlinkRedJobId);
	}
}
