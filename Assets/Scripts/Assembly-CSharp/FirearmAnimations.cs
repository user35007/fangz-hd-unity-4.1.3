using System;
using UnityEngine;

[Serializable]
public class FirearmAnimations
{
	public string PositioningAnimation;

	public string IdleShootingBaseLoop;

	public string AdditionalRunBaseLoop;

	public string ShootingToIdle;

	public string[] RandomIdleRunAnimation;

	public float MinRandomIdleRunInterval = 1f;

	public float MaxRandomIdleRunInterval = 3f;

	public string[] RandomKODeadAnimation;

	public float MinRandomKODeadInterval = 0.5f;

	public float MaxRandomKODeadInterval = 1f;

	public string[] RandomAnimationSound;

	public string StartShooting;

	public string StartShootingSound;

	public float StartShootingTime;

	public string ReadyToShoot;

	public string ReadyToShootSound;

	public string Shoot;

	public string ShootFlame;

	public float ShootTime;

	public string ShootingSound;

	public string DryShootingSound;

	public float DelayBeforeLoop;

	public float IntervalBetweenShots;

	public int NumberOfShotsInLoop;

	public float ShotSoundMinTime;

	public string StopShooting;

	public string StopShootingNonMoving;

	public float StopShootingTime;

	public string StopShootingSound;

	public bool StopStartSoundWhenStopping;

	public string ShootReload;

	public float ShootReloadTime;

	public string ReloadSound;

	public string ShootingObjectTag;

	public GameObject ShootingObject;

	public Vector3 ShootingObjectOffset;
}
