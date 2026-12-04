using System;

[Serializable]
public class Weapon
{
	public WeaponName Name;

	public WeaponType WType;

	public string BackgroundSound;

	public string WeaponInSound;

	public WeaponBaseAnimations BaseAnimations;

	public MeleeWeaponAttackAnimations MeleeAttackAnimations;

	public FirearmAnimations FireArmAnimations;

	public MeleeWeaponSwing[] MeleeSwings;

	public int MaxSwingsWhileInAirWithoutHittingEnemy = 2;

	public float MinTimeBetweenShots;

	public int NumShotsBeforeReload;

	public float ReloadIdleTime;

	public float TimeToIdle;

	public bool AlwaysRaycastFromOrigin;

	public int mCurrentShotNumber { get; set; }
}
