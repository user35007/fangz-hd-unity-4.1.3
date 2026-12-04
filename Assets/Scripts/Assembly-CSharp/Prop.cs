using System;
using UnityEngine;

public class Prop : Entity
{
	public int Energy;

	public bool Hittable;

	public bool PlayHitAnimation;

	private bool mInitPlayHitAnimation;

	public GameObject Sprite;

	public DestructionStage[] DestructionStages;

	private int mInitialId;

	private int mInitialEnergy;

	public GameObject PiecesFlying;

	public GameObject DestructionSmoke;

	private ParticleSystem mDestructionSmoke;

	public float TimeToDeactivateSmokeParticleSystem = 2f;

	public float TimeToDeactivatePiecesParticleSystem = 6f;

	public float ChanceOfCollectable = 0.3f;

	public float ChanceOfAmmoCollectable = 0.3f;

	public float ChanceOfValuableCollectable = 0.6f;

	public Vector3 CollectableOffset;

	private tk2dSprite mSprite;

	private Animation mAnim;

	private Transform mTransform;

	private Action mDestructionCallbacks;

	protected override void Start()
	{
		base.Start();
		if (Sprite != null)
		{
			mSprite = Sprite.GetComponent<tk2dSprite>();
			mInitialId = mSprite.spriteId;
			mInitPlayHitAnimation = PlayHitAnimation;
			mInitialEnergy = Energy;
			mAnim = mSprite.animation;
			mAnim["Prop Boing"].speed = 3f;
		}
		mTransform = base.transform;
		if (DestructionSmoke != null)
		{
			mDestructionSmoke = DestructionSmoke.GetComponent<ParticleSystem>();
		}
	}

	public void ResetProp()
	{
		mSprite.spriteId = mInitialId;
		Energy = mInitialEnergy;
		mAnim = mSprite.animation;
		mAnim["Prop Boing"].speed = 3f;
		PlayHitAnimation = mInitPlayHitAnimation;
		PiecesFlying.GetComponent<ParticleSystem>().Clear(true);
		PiecesFlying.SetActive(false);
		DestructionSmoke.GetComponent<ParticleSystem>().Clear(true);
		DestructionSmoke.SetActive(false);
	}

	private void IssueCollectable()
	{
		float num = Random.Range(0f, 1f);
		if (num < ChanceOfCollectable)
		{
			num = Random.Range(0f, 1f);
			if (num < ChanceOfValuableCollectable)
			{
				EnemyManagementSystem.Instance.InstantiateValuableCollectable(Sprite.transform.position + CollectableOffset);
			}
			else if (num < ChanceOfValuableCollectable + ChanceOfAmmoCollectable)
			{
				EnemyManagementSystem.Instance.InstantiateAmmoCollectable(Sprite.transform.position + CollectableOffset);
			}
			else
			{
				EnemyManagementSystem.Instance.InstantiateFoodCollectable(Sprite.transform.position + CollectableOffset);
			}
		}
	}

	public void ParticleCollision(WeaponDamageInfo info)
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
		if (PlayHitAnimation)
		{
			mAnim.Play("Prop Boing");
		}
	}

	public void WeaponCollision(WeaponDamageInfo info)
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
		if (PlayHitAnimation)
		{
			mAnim.Play("Prop Boing");
		}
	}

	public void FlamethrowerCollision(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
		}
		if (PlayHitAnimation)
		{
			mAnim.Play("Prop Boing");
		}
	}

	public void ChainsawCollision(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position + new Vector3(0f, -0.6f, 0f));
				info.Damage *= 2;
			}
			Damage(info.Damage);
			AudioController.Play("Chainsaw Prop Hit");
			GameParticleController.Instance.Sparks(info.Position + new Vector3(0f, -0.6f, 0f));
		}
		if (PlayHitAnimation)
		{
			mAnim.Play("Prop Boing");
		}
	}

	public void PlasmaHit(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			if (PlayHitAnimation)
			{
				mAnim.Play("Prop Boing");
			}
		}
	}

	public void BirdHit(WeaponDamageInfo info)
	{
		if (Hittable)
		{
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position);
				info.Damage *= 2;
			}
			Damage(info.Damage);
			if (PlayHitAnimation)
			{
				mAnim.Play("Prop Boing");
			}
		}
	}

	public void MeleeHit(WeaponDamageInfo info)
	{
		Vector3 position = info.Position;
		if (Hittable)
		{
			position.y++;
			position.z -= 0.5f;
			if (PlayHitAnimation)
			{
				mAnim.Play("Prop Boing");
			}
			AudioController.Play("Props Melee Hit");
			if (!info.CriticalHit)
			{
				GameParticleController.Instance.MeleeHit(position + new Vector3(0f, -0.6f, 0f));
			}
			else
			{
				GameParticleController.Instance.CriticalHit(position + new Vector3(0f, -0.6f, 0f));
				info.Damage *= 2;
			}
			Damage(info.Damage);
		}
	}

	public void LightsaberHit(WeaponDamageInfo info)
	{
		Vector3 position = info.Position;
		if (Hittable)
		{
			if (info.CriticalHit)
			{
				GameParticleController.Instance.CriticalHit(info.Position + new Vector3(0f, -0.6f, 0f));
				info.Damage *= 2;
			}
			Damage(info.Damage);
			position.y++;
			position.z -= 0.5f;
			if (PlayHitAnimation)
			{
				mAnim.Play("Prop Boing");
			}
			AudioController.Play("Lightsaber Clash");
			GameParticleController.Instance.Sparks(position);
			for (int i = 0; i < 3; i++)
			{
				Vector3 vector = position;
				vector.x += Random.Range(-0.1f, 0.1f);
				vector.y += Random.Range(-0.1f, 0.1f);
				GameParticleController.Instance.Sparks(vector + new Vector3(0f, -0.6f, 0f));
			}
		}
	}

	public void MissileCollision(WeaponDamageInfo info)
	{
		float num = Vector3.Magnitude(mTransform.position - info.Position);
		float num2 = Mathf.Clamp(num / 1.5f, 0f, 1.5f);
		float num3 = (float)info.Damage * num2;
		Damage((int)num3, false);
		if (Hittable)
		{
			Damage(info.Damage);
		}
		if (PlayHitAnimation)
		{
			mAnim.Play("Prop Boing");
		}
	}

	private void Damage(int damage, bool destructionSmoke = true)
	{
		if (Energy == 0)
		{
			return;
		}
		Energy -= damage;
		if (Energy <= 0)
		{
			if (mDestructionCallbacks != null)
			{
				mDestructionCallbacks();
			}
			Energy = 0;
			PlayHitAnimation = false;
			mSprite.spriteId = mSprite.GetSpriteIdByName(DestructionStages[DestructionStages.Length - 1].Image);
			AudioController.Play("Props Destroyed");
			PiecesFlying.SetActive(true);
			DestructionSmoke.SetActive(true);
			if (destructionSmoke)
			{
				mDestructionSmoke.Play();
			}
			IssueCollectable();
			return;
		}
		for (int num = DestructionStages.Length - 1; num >= 0; num--)
		{
			if (Energy < DestructionStages[num].Energy)
			{
				mSprite.spriteId = mSprite.GetSpriteIdByName(DestructionStages[DestructionStages.Length - 1].Image);
				break;
			}
		}
	}

	public void RegisterDestructionCallback(Action callback)
	{
		mDestructionCallbacks = (Action)Delegate.Combine(mDestructionCallbacks, callback);
	}
}
