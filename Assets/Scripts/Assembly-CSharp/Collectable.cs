using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : Entity
{
	public int Energy;

	public int Cash;

	public float Ammo;

	public float MaxTimeOnScreen = 4f;

	private Player mPlayer;

	private MeshRenderer[] mRenderers;

	private Animation mAnimation;

	private long mTicTacJobId;

	private Transform mTransform;

	protected override void Awake()
	{
		base.Awake();
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mRenderers = GetComponentsInChildren<MeshRenderer>();
		mAnimation = GetComponentInChildren<Animation>();
		if (HUDRoot.go == null)
		{
			Object.Destroy(this);
		}
		else
		{
			mTransform = base.transform;
		}
	}

	public void Generate()
	{
		if (mAnimation != null)
		{
			mAnimation.Play();
		}
		mTicTacJobId = StartJob(TicTac());
	}

	public void Reset()
	{
		StopJob(mTicTacJobId);
	}

	public void OnTriggerEnter(Collider collider)
	{
		if (collider.gameObject.GetComponent<Player>() == null || mPlayer.Energy <= 0f || mPlayer.VariableEnergy <= 0f)
		{
			return;
		}
		if (Energy > 0)
		{
			AudioController.Play("Food Pickup");
			mPlayer.Energy += (int)((float)Energy / 100f / 2f * (float)DataManager.Instance.PlayerMaxEnergy);
			mPlayer.VariableEnergy = mPlayer.Energy;
		}
		if (Cash > 0)
		{
			GameParticleController.Instance.ShowScreenText((int)((float)Cash * (1f + (float)DataManager.Instance.CoinMultiplierLevel / 5f)), Color.white, 0f, mTransform);
			DataManager.Instance.NumberOfCoins += (int)((float)Cash * (1f + (float)DataManager.Instance.CoinMultiplierLevel / 5f) / 2f);
			DataManager.Instance.Gold += (int)((float)Cash * (1f + (float)DataManager.Instance.CoinMultiplierLevel / 5f) / 2f);
			AudioController.Play("Valuable Pickup");
		}
		if (Ammo > 0f)
		{
			AudioController.Play("Heavy firearm weapon in");
			List<InventoryWeapon> list = new List<InventoryWeapon>();
			for (int i = 0; i < DataManager.Instance.EquippedWeapons.Length; i++)
			{
				if (DataManager.Instance.EquippedWeapons[i] != WeaponName.Nada)
				{
					InventoryWeapon weapon = DataManager.Instance.GetWeapon(DataManager.Instance.EquippedWeapons[i]);
					WeaponType wType = weapon.WType;
					if (wType == WeaponType.FirearmContinuousShot || wType == WeaponType.FirearmPressAndRelease || wType == WeaponType.FirearmSingleShot)
					{
						list.Add(weapon);
					}
				}
			}
			int num = (int)((float)list.Count / 2f + 0.5f);
			for (int j = 0; j < num; j++)
			{
				int index = Random.Range(0, list.Count);
				DataManager.Instance.SetWeaponAmmo(list[index].Name, list[index].CurrentAmmo + (int)((float)list[index].MaxAmountOfAmmo[list[index].CurrentLevel - 1] * Ammo), mPlayer.WeaponBeingUsed == list[index].Name);
			}
		}
		StopJob(mTicTacJobId);
		ObjectPoolController.Destroy(base.gameObject);
	}

	private IEnumerator TicTac()
	{
		yield return new WaitForSeconds(MaxTimeOnScreen - 1f);
		for (float interval = 0.15f; interval > 0f; interval -= 0.3f * Time.deltaTime)
		{
			MeshRenderer[] array = mRenderers;
			foreach (MeshRenderer mr in array)
			{
				mr.enabled = !mr.enabled;
			}
			yield return new WaitForSeconds(interval);
		}
		ObjectPoolController.Destroy(base.gameObject);
	}
}
