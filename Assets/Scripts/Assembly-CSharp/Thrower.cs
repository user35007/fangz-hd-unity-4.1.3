using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Thrower : Enemy
{
	public float BiteXDistance = 1f;

	public float BiteZDistance = 0.2f;

	public bool ThrowIfCloser = true;

	public bool BiteIfCloser = true;

	public int NumPreThrows;

	public float DelayBetweenPreThrows;

	public string PreThrowSound;

	public string PreThrowAnim;

	public string PreThrowLoopAnim;

	public bool PreThrowLoop;

	public float PreThrowLoopDuration;

	public string ThrowAnim;

	public string ThrowSound;

	public string EndOfThrowSound;

	public float EndOfThrowSoundDelay;

	public ThrowObjectType ThrowType;

	public GameObject ThrowLeft;

	public GameObject ThrowRight;

	public string ThrowRightTag;

	protected Transform mThrowLeftTransform;

	protected Transform mThrowRightTransform;

	protected ParticleSystem mThrowLeftPS;

	protected ParticleSystem mThrowRightPS;

	public string ThrowObjectParent;

	protected Transform mThrowObjectParent;

	public Vector3 ThrowObjectOffset;

	public string ThrowObjectThrowAnim;

	public string ThrowObjectImpactAnim;

	public string ThrowObjectToCheckCollision;

	protected Transform mThrowObjectToCheckCollision;

	public float ThrowSpeed;

	public float ThrowRange;

	public float DelayToThrow;

	protected int mPlayerLayerMask;

	public ThrowObject ObjectToThrow;

	protected bool mSetCloserDestination;

	protected override void Awake()
	{
		base.Awake();
		mThrowObjectParent = mTransform.Find(ActorBA.name + ThrowObjectParent);
		if (ThrowLeft != null)
		{
			mThrowLeftTransform = ThrowLeft.transform;
		}
		if (ThrowRight == null)
		{
			ThrowRight = GameObject.FindGameObjectWithTag(ThrowRightTag);
		}
		if (ThrowRight != null)
		{
			mThrowRightTransform = ThrowRight.transform;
			mThrowRightPS = ThrowRight.GetComponent<ParticleSystem>();
		}
		if (ThrowLeft != null)
		{
			mThrowLeftPS = ThrowLeft.GetComponent<ParticleSystem>();
		}
		mPlayerLayerMask = 1 << mPlayer.gameObject.layer;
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
			StartJob(DeathAnimation(info.Weapon, true, 0.2f, 0.05f));
			return;
		}
		StartJob(BloodDrops(info.HitType, true, true, true));
		if (mIsDoingRageBite)
		{
			return;
		}
		if (!mIsGettingEnraged)
		{
			StopJob(mSlideNaveMeshJobId);
			if (mNavMeshAgent.hasPath)
			{
				mNavMeshAgent.Resume();
				mSlideNaveMeshJobId = StartJob(SlideNavMesh(info.SlideForce * (0f - mPlayerTransform.localScale.x)));
			}
		}
		ActorBA.animation.Play(FireblendAnim);
	}

	protected override void LateUpdate()
	{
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
			if ((Time.time - mLastTimeSetPosition > TimeBetweenPathUpdates || mNavMeshAgent.remainingDistance <= 0.1f) && !mSetCloserDestination)
			{
				mLastTimeSetPosition = Time.time;
				if (mTransform.position.x < mPlayerTransform.position.x)
				{
					if (!Physics.Raycast(mPlayerTransform.position, Vector3.left, AttackingXDistance, 1 << LayerMask.NameToLayer("Clipped")))
					{
						Vector3 pos = mPlayerTransform.position - mAttackingDistanceVec;
						pos = CheckpointManager.Instance.GetInCheckpointDestination(pos);
						mNavMeshAgent.SetDestination(pos);
					}
					else
					{
						Vector3 pos2 = mPlayerTransform.position + mAttackingDistanceVec;
						pos2 = CheckpointManager.Instance.GetInCheckpointDestination(pos2);
						mNavMeshAgent.SetDestination(pos2);
					}
				}
				else if (!Physics.Raycast(mPlayerTransform.position, Vector3.right, AttackingXDistance, 1 << LayerMask.NameToLayer("Clipped")))
				{
					Vector3 pos3 = mPlayerTransform.position + mAttackingDistanceVec;
					pos3 = CheckpointManager.Instance.GetInCheckpointDestination(pos3);
					mNavMeshAgent.SetDestination(pos3);
				}
				else
				{
					Vector3 pos4 = mPlayerTransform.position - mAttackingDistanceVec;
					pos4 = CheckpointManager.Instance.GetInCheckpointDestination(pos4);
					mNavMeshAgent.SetDestination(pos4);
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
			if (IsPlayerCloseEnoughToAttack(0f) && ThrowIfCloser && CheckpointManager.Instance.IsInsideCheckpoint(mTransform.position))
			{
				mIsWalking = false;
				mCurrentState = EnemyState.Attacking;
				if (Mathf.Abs(mTransform.position.x - mPlayerTransform.position.x) <= BiteXDistance && Mathf.Abs(mTransform.position.z - mPlayerTransform.position.z) <= BiteZDistance && BiteIfCloser)
				{
					mAttackJobId = StartJob(Attack(false, BiteXDistance));
				}
				else
				{
					mAttackJobId = StartJob(Throw());
				}
				mSetCloserDestination = false;
				break;
			}
			if (IsPlayerCloseEnoughToAttack(0f))
			{
				if (Mathf.Abs(mTransform.position.x - mPlayerTransform.position.x) <= BiteXDistance && Mathf.Abs(mTransform.position.z - mPlayerTransform.position.z) <= BiteZDistance)
				{
					mIsWalking = false;
					mCurrentState = EnemyState.Attacking;
					mAttackJobId = StartJob(Attack(false, BiteXDistance));
					mSetCloserDestination = false;
				}
				break;
			}
			mSetCloserDestination = true;
			if (!ActorBA.IsPlaying(ActorBA.GetAnimationClipIndex(WalkAnim)))
			{
				FacePlayer();
				mIsWalking = true;
				ActorBA.StopAll();
				mAnimation.Stop();
				PlayAnimation(WalkAnim, PlayMode.StopAll);
			}
			Vector3 position2 = mPlayerTransform.position;
			mNavMeshAgent.SetDestination(position2);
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

	protected virtual IEnumerator Throw()
	{
		mNavMeshAgent.speed = 0f;
		if (mNavMeshAgent.hasPath)
		{
			mNavMeshAgent.Stop(true);
		}
		FacePlayer();
		if (!mPlayer.CanBeAttacked())
		{
			PlayAnimation(IdleAnim);
			mCurrentState = EnemyState.Idle;
		}
		while (!mPlayer.CanBeAttacked())
		{
			yield return new WaitForSeconds(0.2f);
		}
		mCurrentState = EnemyState.Attacking;
		StopJob(mBlinkJobId);
		if (!PreThrowLoop)
		{
			for (int i = 0; i < NumPreThrows; i++)
			{
				AudioController.Play(PreThrowSound);
				yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait(PreThrowAnim, PlayMode.StopAll)));
				PlayAnimation(IdleAnim);
				yield return new WaitForSeconds(DelayBetweenPreThrows);
			}
			Transform obj = mThrowLeftTransform;
			Transform parent = mThrowObjectParent;
			mThrowRightTransform.parent = parent;
			obj.parent = parent;
			if (ThrowType == ThrowObjectType.ParticleEffect)
			{
				StartJob(ActivateThrowObject(DelayToThrow));
			}
			StartJob(ThrowCollision(DelayToThrow, 1.3f, ThrowSpeed, ThrowRange));
		}
		else
		{
			AudioController.Play(PreThrowSound);
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait(PreThrowAnim, PlayMode.StopAll)));
			PlayAnimation(PreThrowLoopAnim);
			yield return new WaitForSeconds(PreThrowLoopDuration);
			PlayAnimation(ThrowAnim);
			yield return new WaitForSeconds(DelayToThrow);
			GameObject go = ObjectPoolController.Instantiate(ThrowRight, mThrowObjectParent.position + ThrowObjectOffset, Quaternion.identity);
			go.GetComponent<ThrowObjectDestroyer>().Initialize(5f);
			go.transform.localScale = mTransform.localScale;
			BoneAnimation ba = go.GetComponent<BoneAnimation>();
			ba.Play(ThrowObjectThrowAnim);
			ba.SetWholeMeshColor(Color.white);
			mThrowObjectToCheckCollision = go.transform.Find(ThrowObjectToCheckCollision);
			StartJob(ThrowCollisionWithObject(go, mThrowObjectToCheckCollision, 0.17f));
		}
		AudioController.Play(ThrowSound);
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait(ThrowAnim, PlayMode.StopAll)));
		StartJob(Idle());
	}

	private IEnumerator ActivateThrowObject(float delay)
	{
		yield return new WaitForSeconds(delay);
		if (mTransform.localScale.x == -1f)
		{
			mThrowRightTransform.position = mThrowObjectParent.position;
			ThrowRight.SetActive(true);
			mThrowRightPS.Play();
		}
		else
		{
			mThrowLeftTransform.position = mThrowObjectParent.position;
			ThrowLeft.SetActive(true);
			mThrowLeftPS.Play();
		}
		yield return null;
	}

	private IEnumerator ThrowCollision(float delay, float time, float speed, float maxRange)
	{
		yield return new WaitForSeconds(delay);
		float range = 0.01f;
		float startTime = Time.time;
		Vector3 dir = new Vector3(mTransform.localScale.x * -1f, 0f, 0f);
		while (Time.time - startTime < time)
		{
			bool hit = Physics.Raycast(mTransform.position, dir, range, mPlayerLayerMask);
			range += speed * Time.deltaTime;
			yield return null;
			if (hit && mPlayer.CanBeAttacked() && !mPlayer.Unhittable)
			{
				switch (ObjectToThrow)
				{
				case ThrowObject.Vomit:
					mPlayer.VomitKOEvent((int)((float)BiteEnergy * EnemyManagementSystem.Instance.DifficultyFactor * mDifficultySettingMultiplier));
					break;
				case ThrowObject.Cake:
					mPlayer.CakeKOEvent((int)((float)BiteEnergy * EnemyManagementSystem.Instance.DifficultyFactor * mDifficultySettingMultiplier));
					break;
				}
				break;
			}
			if (range > maxRange)
			{
				break;
			}
		}
	}

	private IEnumerator ThrowCollisionWithObject(GameObject throwObject, Transform collisionObject, float time)
	{
		float startTime = Time.time;
		Vector3 dir = new Vector3(0f - mTransform.localScale.x, 0f, 0f);
		GameObject go = null;
		bool hit = false;
		while (Time.time - startTime < time)
		{
			RaycastHit hitInfo;
			hit = Physics.Raycast(collisionObject.position, dir, out hitInfo, 1f, mPlayerLayerMask);
			yield return null;
			if (hit && mPlayer.CanBeAttacked() && !mPlayer.Unhittable)
			{
				go = ObjectPoolController.Instantiate(ThrowRight, new Vector3(hitInfo.point.x, throwObject.transform.position.y, throwObject.transform.position.z), Quaternion.identity);
				go.GetComponent<ThrowObjectDestroyer>().Initialize(2f);
				ObjectPoolController.Destroy(throwObject);
				BoneAnimation ba = go.GetComponent<BoneAnimation>();
				ba.SetWholeMeshColor(Color.white);
				go.transform.localScale = mTransform.localScale;
				ba.Play(ThrowObjectImpactAnim);
				switch (ObjectToThrow)
				{
				case ThrowObject.Vomit:
					mPlayer.VomitKOEvent((int)((float)BiteEnergy * EnemyManagementSystem.Instance.DifficultyFactor * mDifficultySettingMultiplier));
					break;
				case ThrowObject.Cake:
					mPlayer.CakeKOEvent((int)((float)BiteEnergy * EnemyManagementSystem.Instance.DifficultyFactor * mDifficultySettingMultiplier));
					break;
				}
				break;
			}
		}
		if (!hit || mPlayer.Unhittable)
		{
			AudioController.Play(EndOfThrowSound, 1f, EndOfThrowSoundDelay - time);
		}
		yield return new WaitForSeconds(0.5f);
	}

	public override void MeleeHit(WeaponDamageInfo info)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		base.MeleeHit(info);
	}

	public override void FlamethrowerCollision(WeaponDamageInfo info)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		base.FlamethrowerCollision(info);
	}

	public override void ChainsawCollision(WeaponDamageInfo info)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		base.ChainsawCollision(info);
	}

	public override void BirdHit(WeaponDamageInfo info)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		base.BirdHit(info);
	}

	public override void AirHit(WeaponDamageInfo info)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		base.AirHit(info);
	}

	public override void PlasmaHit(WeaponDamageInfo info)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		base.PlasmaHit(info);
	}

	protected override IEnumerator DeathAnimation(WeaponName weapon, bool KOMove, float camShakeTime, float camShakeDist)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		yield return StartCoroutine(StartJobAsCoroutine(base.DeathAnimation(weapon, KOMove, camShakeTime, camShakeDist)));
	}

	protected override IEnumerator HitAnimation(MeleeHitType hitType, float slideForce)
	{
		if (mThrowLeftPS != null)
		{
			mThrowLeftPS.Stop();
		}
		if (mThrowRightPS != null)
		{
			mThrowRightPS.Stop();
		}
		yield return StartCoroutine(StartJobAsCoroutine(base.HitAnimation(hitType, slideForce)));
	}

	public override void Initialize()
	{
		base.Initialize();
		mSetCloserDestination = false;
	}

	public override void LiteInitialize()
	{
		base.LiteInitialize();
		mSetCloserDestination = false;
	}
}
