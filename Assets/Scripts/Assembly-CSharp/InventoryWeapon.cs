using System;
using UnityEngine;

[Serializable]
public class InventoryWeapon
{
	public WeaponName Name;

	public WeaponType WType;

	public string InsufficientStats;

	public string AnotherWeaponNeededToBeMaxedOut;

	public WeaponName PriorWeapon;

	public int RequiredFirepower;

	public int RequiredSpeed;

	public int RequiredStrength;

	public float MinTimeBetweenShots;

	public int[] NumShotsBeforeReload;

	public float ReloadIdleTime;

	public float TimeToIdle;

	public string NameTextual;

	public string[] Description;

	public int[] Price;

	public int AmmoPrice;

	public int[] MaxAmountOfAmmo;

	public int[] RoundsPerSecond;

	public int[] DamagePerRound;

	public float[] SlidePerRound;

	public float[] RangeX;

	public float[] RangeZ;

	public float[] CriticalHitChance;

	public float[] EnergySpentJumping;

	public bool Owned;

	public int CurrentAmmo;

	public int CurrentLevel;

	public int mCurrentShotNumber { get; set; }

	public bool IsCriticalHit()
	{
		if (CriticalHitChance != null)
		{
			float num = Random.Range(0f, 1f);
			if (num <= CriticalHitChance[CurrentLevel - 1])
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
