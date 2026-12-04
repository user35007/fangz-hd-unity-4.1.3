using UnityEngine;

public class WeaponDamageInfo
{
	public Vector3 Position { get; set; }

	public int Damage { get; set; }

	public bool CriticalHit { get; set; }

	public MeleeHitType HitType { get; set; }

	public float SlideForce { get; set; }

	public WeaponName Weapon { get; set; }

	public WeaponDamageInfo(int dam, WeaponName weapon)
	{
		Damage = dam;
		Weapon = weapon;
	}

	public WeaponDamageInfo(int dam, MeleeHitType hitType, float slideForce, WeaponName weapon)
	{
		Damage = dam;
		HitType = hitType;
		SlideForce = slideForce;
		Weapon = weapon;
	}

	public WeaponDamageInfo(Vector3 pos, int dam, WeaponName weapon)
	{
		Position = pos;
		Damage = dam;
		Weapon = weapon;
	}

	public WeaponDamageInfo(Vector3 pos, int dam, MeleeHitType hitType, float slideForce, WeaponName weapon)
	{
		Position = pos;
		Damage = dam;
		HitType = hitType;
		SlideForce = slideForce;
		Weapon = weapon;
	}

	public WeaponDamageInfo(Vector3 pos, int dam, bool criticalHit, WeaponName weapon)
	{
		Position = pos;
		Damage = dam;
		CriticalHit = criticalHit;
		Weapon = weapon;
	}

	public WeaponDamageInfo(Vector3 pos, int dam, float slide, bool criticalHit, WeaponName weapon)
	{
		Position = pos;
		Damage = dam;
		CriticalHit = criticalHit;
		Weapon = weapon;
		SlideForce = slide;
	}

	public WeaponDamageInfo(Vector3 pos, int dam, bool criticalHit, MeleeHitType hitType, float slideForce, WeaponName weapon)
	{
		Position = pos;
		Damage = dam;
		CriticalHit = criticalHit;
		HitType = hitType;
		SlideForce = slideForce;
		Weapon = weapon;
	}
}
