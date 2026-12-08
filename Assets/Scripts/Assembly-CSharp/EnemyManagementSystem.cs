using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManagementSystem : Entity
{
	private static EnemyManagementSystem mInstance;

	public ManagedEnemyType[] Enemies;

	public EnemyEmissionPlace EnemyEmissionSpot;

	public bool EnemyRepositionInsteadOfSuicide = true;

	public bool EnemyRepositionSuicideImmediatelyIfNotVisible;

	public float EnemyChanceEnragedWhenRepositioned;

	public float EnemyChanceOfSpawnInRage;

	public Action AllEnemiesDeadCallBack;

	public GameObject[] FoodCollectables;

	public GameObject[] ValuableCollectables;

	public GameObject[] AmmoCollectables;

	public float LoopPause = 1f;

	public float FloorHeight = -1.140224f;

	public float LevelMinZ;

	public float LevelMaxZ;

	public float LevelMinZAttack;

	public float LevelMaxZAttack;

	public float PlayerZForLowerPlacement;

	public float PlayerZForUpperPlacement;

	public float DifficultyFactor = 1f;

	public float ChanceOfCollectable;

	public float ChanceOfAmmoCollectable;

	public float ChanceOfValuableCollectable;

	public int LowestEnemyEnergy;

	public Action DeadEnemyCallback;

	public Action EnemyRemovedCallback;

	public Action EmittedEnemyCallback;

	private float mDifficultyMultiplier = 1f;

	private float mKillTempCounter;

	private int mEnemyMultiplier;

	private int mMaxEnemiesOnScreen;

	private int mTotalEnemyCount;

	private Camera mActorCamera;

	private List<Enemy> mOnScreenEnemyList;

	private List<Enemy> mDyingEnemies;

	private Player mPlayer;

	private int mHittableLayersMask;

	private InGameGUIViewController mInGameGUIViewController;

	private long mGenerateEnemiesJobId;

	public static EnemyManagementSystem Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = UnityEngine.Object.FindObjectOfType(typeof(EnemyManagementSystem)) as EnemyManagementSystem;
				if (mInstance == null)
				{
					MonoBehaviour.print("An EMS needs to exist in the scene.");
				}
			}
			return mInstance;
		}
	}

	public int EnemyMultiplier
	{
		get
		{
			return mEnemyMultiplier;
		}
		set
		{
			mEnemyMultiplier = value;
		}
	}

	protected override void Start()
	{
		base.Start();
		mActorCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<Camera>();
		mOnScreenEnemyList = new List<Enemy>();
		mDyingEnemies = new List<Enemy>();
		mEnemyMultiplier = 1;
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mHittableLayersMask = 1 << LayerMask.NameToLayer("Clipped");
		if (LoopPause < 0.1f)
		{
			LoopPause = 0.1f;
		}
		switch (DataManager.Instance.DiffLevel)
		{
		case DifficultyLevel.Easy:
			mDifficultyMultiplier = 0.5f;
			break;
		case DifficultyLevel.Normal:
			mDifficultyMultiplier = 1f;
			break;
		case DifficultyLevel.Hard:
			mDifficultyMultiplier = 2f;
			break;
		case DifficultyLevel.Insane:
			mDifficultyMultiplier = 3f;
			break;
		}
	}

	public bool AreEnemiesOnScreen()
	{
		if (mOnScreenEnemyList != null)
		{
			return mOnScreenEnemyList.Count > 0;
		}
		return false;
	}

	private IEnumerator IncreaseEnemies()
	{
		while (true)
		{
			yield return new WaitForSeconds(40f);
			if (mMaxEnemiesOnScreen < 6)
			{
				mMaxEnemiesOnScreen++;
			}
		}
	}

	private IEnumerator IncreaseDifficulty()
	{
		while (true)
		{
			yield return new WaitForSeconds(60f);
			DifficultyFactor *= 1.03f;
		}
	}

	public void GenerateEnemies(int totalEnemyCount, int maxEnemiesOnScreen)
	{
		mPlayer.HideMovementArrow();
		mMaxEnemiesOnScreen = maxEnemiesOnScreen;
		mTotalEnemyCount = totalEnemyCount;
		mGenerateEnemiesJobId = StartJob(GenerateEnemiesCo());
	}

	public void SetNumberOfEnemies(int totalEnemyCount, int maxEnemiesOnScreen)
	{
		mPlayer.HideMovementArrow();
		mMaxEnemiesOnScreen = maxEnemiesOnScreen;
		mTotalEnemyCount = totalEnemyCount;
	}

	public int GetMaxEnemiesOnScreen()
	{
		return mMaxEnemiesOnScreen;
	}

	public void SetMaxEnemiesOnScreen(int numEnemies)
	{
		mMaxEnemiesOnScreen = numEnemies;
	}

	public void GenerateEnemies()
	{
		mGenerateEnemiesJobId = StartJob(GenerateEnemiesCo());
	}

	private Vector3 GetVerticalPos(int randType)
	{
		Vector3 result = ((!MoreEnemiesAtLeft()) ? mActorCamera.ScreenToWorldPoint(new Vector3(UnityEngine.Random.Range(0f, mActorCamera.pixelWidth / 2f), mActorCamera.pixelHeight / 2f, 0f)) : mActorCamera.ScreenToWorldPoint(new Vector3(UnityEngine.Random.Range(mActorCamera.pixelWidth / 2f, mActorCamera.pixelWidth), mActorCamera.pixelHeight / 2f, 0f)));
		result.y = FloorHeight;
		result.z = mPlayer.Position.z;
		if (mPlayer.Position.z > PlayerZForLowerPlacement && mPlayer.Position.z < PlayerZForUpperPlacement)
		{
			if (UnityEngine.Random.Range(0, 2) < 1)
			{
				result.z -= Enemies[randType].LowerZOffset;
			}
			else
			{
				result.z += Enemies[randType].UpperZOffset;
			}
		}
		else if (mPlayer.Position.z > PlayerZForLowerPlacement)
		{
			result.z -= Enemies[randType].LowerZOffset;
		}
		else if (mPlayer.Position.z < PlayerZForUpperPlacement)
		{
			result.z += Enemies[randType].UpperZOffset;
		}
		if (result.z < LevelMinZ || result.z > LevelMaxZ)
		{
			return GetSidePos(randType);
		}
		return result;
	}

	private Vector3 GetSidePos(int randType)
	{
		Vector3 result;
		if (MoreEnemiesAtLeft())
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
			result.x += Enemies[randType].SideOffset;
		}
		else
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(0f, mActorCamera.pixelHeight / 2f, 0f));
			result.x -= Enemies[randType].SideOffset;
		}
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 GetFrontPos(int randType)
	{
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			return GetBackPos(randType);
		}
		Vector3 result;
		if (mPlayer.transform.localScale.x == -1f)
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
			result.x += Enemies[randType].SideOffset;
		}
		else
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(0f, mActorCamera.pixelHeight / 2f, 0f));
			result.x -= Enemies[randType].SideOffset;
		}
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 GetFromRight(int randType)
	{
		Vector3 result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
		result.x += 2f;
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 GetBackPos(int randType)
	{
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			return GetFrontPos(randType);
		}
		Vector3 result;
		if (mPlayer.transform.localScale.x == 1f)
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
			result.x += Enemies[randType].SideOffset;
		}
		else
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(0f, mActorCamera.pixelHeight / 2f, 0f));
			result.x -= Enemies[randType].SideOffset;
		}
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 RepositionOutsideColliders(Vector3 pos)
	{
		return pos;
	}

	private Vector3 GetVerticalPos(Enemy e)
	{
		Vector3 result = ((!MoreEnemiesAtLeft()) ? mActorCamera.ScreenToWorldPoint(new Vector3(UnityEngine.Random.Range(0f, mActorCamera.pixelWidth / 2f), mActorCamera.pixelHeight / 2f, 0f)) : mActorCamera.ScreenToWorldPoint(new Vector3(UnityEngine.Random.Range(mActorCamera.pixelWidth / 2f, mActorCamera.pixelWidth), mActorCamera.pixelHeight / 2f, 0f)));
		result.y = FloorHeight;
		result.z = mPlayer.Position.z;
		if (mPlayer.Position.z > PlayerZForLowerPlacement && mPlayer.Position.z < PlayerZForUpperPlacement)
		{
			if (UnityEngine.Random.Range(0, 2) < 1)
			{
				result.z -= e.LowerZOffset;
			}
			else
			{
				result.z += e.UpperZOffset;
			}
		}
		else if (mPlayer.Position.z > PlayerZForLowerPlacement)
		{
			result.z -= e.LowerZOffset;
		}
		else if (mPlayer.Position.z < PlayerZForUpperPlacement)
		{
			result.z += e.UpperZOffset;
		}
		if (result.z < LevelMinZ)
		{
			result.z = LevelMinZ;
		}
		else if (result.z > LevelMaxZ)
		{
			result.z = LevelMaxZ;
		}
		return result;
	}

	private Vector3 GetSidePos(Enemy e)
	{
		Vector3 result;
		if (MoreEnemiesAtLeft())
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
			result.x += e.SideOffset;
		}
		else
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(0f, mActorCamera.pixelHeight / 2f, 0f));
			result.x -= e.SideOffset;
		}
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 GetFrontPos(Enemy e)
	{
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			return GetBackPos(e);
		}
		Vector3 result;
		if (mPlayer.transform.localScale.x == -1f)
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
			result.x += e.SideOffset;
		}
		else
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(0f, mActorCamera.pixelHeight / 2f, 0f));
			result.x -= e.SideOffset;
		}
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 GetFromRight(Enemy e)
	{
		Vector3 result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
		result.x += 2f;
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private Vector3 GetBackPos(Enemy e)
	{
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			return GetFrontPos(e);
		}
		Vector3 result;
		if (mPlayer.transform.localScale.x == 1f)
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(mActorCamera.pixelWidth, mActorCamera.pixelHeight / 2f, 0f));
			result.x += e.SideOffset;
		}
		else
		{
			result = mActorCamera.ScreenToWorldPoint(new Vector3(0f, mActorCamera.pixelHeight / 2f, 0f));
			result.x -= e.SideOffset;
		}
		result.y = FloorHeight;
		result.z = UnityEngine.Random.Range(LevelMinZ, LevelMaxZ);
		return result;
	}

	private IEnumerator GenerateEnemiesCo()
	{
		while (mTotalEnemyCount > 0)
		{
			if (mOnScreenEnemyList.Count < mMaxEnemiesOnScreen)
			{
				int randType = UnityEngine.Random.Range(0, Enemies.Length);
				Vector3 pos = Vector3.zero;
				switch (EnemyEmissionSpot)
				{
				default:
					pos = ((!(mPlayer.Position.z > PlayerZForLowerPlacement) && !(mPlayer.Position.z < PlayerZForUpperPlacement)) ? GetSidePos(randType) : ((UnityEngine.Random.Range(0, 2) != 0) ? GetSidePos(randType) : GetVerticalPos(randType)));
					pos.z = Mathf.Clamp(pos.z, LevelMinZ, LevelMaxZ);
					break;
				case EnemyEmissionPlace.FromFront:
					pos = GetFrontPos(randType);
					pos.z = Mathf.Clamp(pos.z, LevelMinZ, LevelMaxZ);
					break;
				case EnemyEmissionPlace.FromRight:
					pos = GetFromRight(randType);
					pos.z = Mathf.Clamp(pos.z, LevelMinZ, LevelMaxZ);
					break;
				case EnemyEmissionPlace.FromBack:
					pos = GetBackPos(randType);
					pos.z = Mathf.Clamp(pos.z, LevelMinZ, LevelMaxZ);
					break;
				case EnemyEmissionPlace.FromBottom:
				case EnemyEmissionPlace.FromTop:
					pos = GetVerticalPos(randType);
					pos.z = Mathf.Clamp(pos.z, LevelMinZ, LevelMaxZ);
					break;
				}
				GameObject enemy = ObjectPoolController.Instantiate(Enemies[randType].EnemyPrefab, pos, Quaternion.identity);
				if (enemy != null)
				{
					Enemy e = enemy.GetComponent<Enemy>();
					if (e != null)
					{
						e.SideOffset = Enemies[randType].SideOffset;
						e.LowerZOffset = Enemies[randType].LowerZOffset;
						e.UpperZOffset = Enemies[randType].UpperZOffset;
						if (EmittedEnemyCallback != null)
						{
							EmittedEnemyCallback();
						}
						e.EnemyDeadCallback = DeadEnemyCallback;
						e.EnemyRemovedCallback = EnemyRemovedCallback;
						e.RepositionInsteadOfSuicide = EnemyRepositionInsteadOfSuicide;
						e.RepositionOrSuicideImmediatelyIfNotVisible = EnemyRepositionSuicideImmediatelyIfNotVisible;
						if (!e.OverrideEMSChanceOfRepositionRage)
						{
							e.ChanceOfEnragedWhenRepositioned = EnemyChanceEnragedWhenRepositioned;
						}
						if (!e.OverrideEMSChanceOfSpawnInRage)
						{
							e.ChanceOfSpawnInRage = EnemyChanceOfSpawnInRage;
						}
						e.ChanceOfCollectable = ChanceOfCollectable;
						e.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
						e.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
						e.enabled = true;
						e.SetDifficultyFactor(DifficultyFactor);
						e.Initialize();
						mOnScreenEnemyList.Add(e);
					}
					mTotalEnemyCount--;
				}
			}
			yield return new WaitForSeconds(LoopPause);
		}
		while (mOnScreenEnemyList.Count > 0)
		{
			yield return null;
		}
		mPlayer.ResetMovementTimer();
		if (AllEnemiesDeadCallBack != null)
		{
			AllEnemiesDeadCallBack();
		}
	}

	public Enemy PutEnemyOnScreen(int enemyType, Vector3 pos)
	{
		pos.y = FloorHeight;
		GameObject gameObject = ObjectPoolController.Instantiate(Enemies[enemyType].EnemyPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			Enemy component = gameObject.GetComponent<Enemy>();
			component.LiteInitialize();
			component.ChanceOfCollectable = ChanceOfCollectable;
			component.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
			component.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
			if (component != null)
			{
				component.enabled = true;
				mOnScreenEnemyList.Add(component);
			}
			mTotalEnemyCount--;
			return component;
		}
		return null;
	}

	public void ActivateOnScreenEnemies()
	{
		foreach (Enemy mOnScreenEnemy in mOnScreenEnemyList)
		{
			mOnScreenEnemy.Initialize();
		}
		mGenerateEnemiesJobId = StartJob(GenerateEnemiesCo());
	}

	public void StopGeneratingEnemies()
	{
		StopJob(mGenerateEnemiesJobId);
	}

	private bool MoreEnemiesAtLeft()
	{
		int num = 0;
		foreach (Enemy mOnScreenEnemy in mOnScreenEnemyList)
		{
			if (mOnScreenEnemy.Position.x < mPlayer.Position.x)
			{
				num++;
			}
		}
		if (num >= mOnScreenEnemyList.Count - num)
		{
			return true;
		}
		return false;
	}

	public void Died(Enemy e)
	{
		if (e.EnemyDeadCallback != null)
		{
			e.EnemyDeadCallback();
			e.EnemyDeadCallback = null;
		}
		mKillTempCounter += mDifficultyMultiplier;
		if (Mathf.Approximately(Mathf.RoundToInt(mKillTempCounter), mKillTempCounter))
		{
			DataManager.Instance.Kills += (int)mKillTempCounter;
			DataManager.Instance.TotalKills += (int)mKillTempCounter;
			mKillTempCounter = 0f;
		}
		switch (mPlayer.WeaponBeingUsed)
		{
		case WeaponName.Katana:
			DataManager.Instance.KatanaTotalKills++;
			break;
		case WeaponName.Bat:
			DataManager.Instance.BatTotalKills++;
			break;
		case WeaponName.Flamethrower:
			DataManager.Instance.FlameTotalKills++;
			break;
		}
		DataManager.Instance.TotalPoints += (int)((float)(e.Points * EnemyMultiplier) * mDifficultyMultiplier);
		mInGameGUIViewController.AddScore((int)((float)e.Points * mDifficultyMultiplier));
		mInGameGUIViewController.AddToMultiplier();
		mPlayer.XP += (float)e.Energy / 50f / ((float)(DataManager.Instance.PlayerLevel + 1) / 3f);
		mOnScreenEnemyList.Remove(e);
		mDyingEnemies.Add(e);
	}

	public void GoneToHeaven(GameObject go)
	{
		Enemy component = go.GetComponent<Enemy>();
		component.ActorBA.animation.Stop();
		component.mCurrentState = EnemyState.KO;
		component.StopAllJobs();
		component.enabled = false;
		mDyingEnemies.Remove(component);
		go.GetComponent<NavMeshAgent>().enabled = false;
		ObjectPoolController.Destroy(go);
	}

	public void Reposition(Enemy e)
	{
		Vector3 zero = Vector3.zero;
		switch (EnemyEmissionSpot)
		{
		default:
			zero = ((!(mPlayer.Position.z > PlayerZForLowerPlacement) && !(mPlayer.Position.z < PlayerZForUpperPlacement)) ? GetSidePos(e) : ((UnityEngine.Random.Range(0, 2) != 0) ? GetSidePos(e) : GetVerticalPos(e)));
			zero.z = Mathf.Clamp(zero.z, LevelMinZ, LevelMaxZ);
			break;
		case EnemyEmissionPlace.FromFront:
			zero = GetFrontPos(e);
			zero.z = Mathf.Clamp(zero.z, LevelMinZ, LevelMaxZ);
			break;
		case EnemyEmissionPlace.FromRight:
			zero = GetFromRight(e);
			zero.z = Mathf.Clamp(zero.z, LevelMinZ, LevelMaxZ);
			break;
		case EnemyEmissionPlace.FromBack:
			zero = GetBackPos(e);
			zero.z = Mathf.Clamp(zero.z, LevelMinZ, LevelMaxZ);
			break;
		case EnemyEmissionPlace.FromBottom:
		case EnemyEmissionPlace.FromTop:
			zero = GetVerticalPos(e);
			zero.z = Mathf.Clamp(zero.z, LevelMinZ, LevelMaxZ);
			break;
		}
		e.SetPosition(zero);
		e.ResumeEnemyPursuit();
	}

	public void RemoveEnemy(Enemy e)
	{
		if (e.EnemyRemovedCallback != null)
		{
			e.EnemyRemovedCallback();
			e.EnemyRemovedCallback = null;
		}
		mOnScreenEnemyList.Remove(e);
		GoneToHeaven(e.gameObject);
	}

	public void RemoveAllEnemies()
	{
		StopJob(mGenerateEnemiesJobId);
		for (int num = mOnScreenEnemyList.Count - 1; num >= 0; num--)
		{
			mOnScreenEnemyList[num].EnemyRemovedCallback = null;
			RemoveEnemy(mOnScreenEnemyList[num]);
		}
		if (mOnScreenEnemyList.Count != 0)
		{
			Debug.LogWarning("Onscreen enemies list leak");
		}
		for (int num2 = mDyingEnemies.Count - 1; num2 >= 0; num2--)
		{
			mDyingEnemies[num2].EnemyRemovedCallback = null;
			GoneToHeaven(mDyingEnemies[num2].gameObject);
		}
		if (mDyingEnemies.Count != 0)
		{
			Debug.LogWarning("Dying enemies list leak");
		}
		mDyingEnemies.Clear();
	}

	// Cheat: run the normal melee-hit path on every enemy currently on screen,
	// so score, XP, drops and the death animations all behave like a weapon
	// kill. The spawner keeps running, unlike RemoveAllEnemies, which is used
	// when tearing a level down.
	public void KillAllOnScreenEnemies()
	{
		if (mOnScreenEnemyList == null)
		{
			return;
		}
		Enemy[] array = new Enemy[mOnScreenEnemyList.Count];
		mOnScreenEnemyList.CopyTo(array);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array[i].MeleeHit(new WeaponDamageInfo(999999, WeaponName.Axe));
			}
		}
	}

	private Vector3 CapCollectablePos(Vector3 pos)
	{
		if (pos.x < CheckpointManager.Instance.GetCurrentCheckpointMinX())
		{
			pos.x = CheckpointManager.Instance.GetCurrentCheckpointMinX();
		}
		else if (pos.x > CheckpointManager.Instance.GetCurrentCheckpointMaxX())
		{
			pos.x = CheckpointManager.Instance.GetCurrentCheckpointMaxX();
		}
		if (pos.z > LevelMaxZ)
		{
			pos.z = LevelMaxZ;
		}
		else if (pos.z < LevelMinZ + 0.5f)
		{
			pos.z = LevelMinZ + 0.5f;
		}
		return pos;
	}

	public void InstantiateFoodCollectable(Vector3 pos)
	{
		pos.y = FloorHeight;
		pos = CapCollectablePos(pos);
		GameObject gameObject = ObjectPoolController.Instantiate(FoodCollectables[UnityEngine.Random.Range(0, FoodCollectables.Length)], pos, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.GetComponent<Collectable>().Generate();
			gameObject.tag = "Collectable";
		}
	}

	public void InstantiateValuableCollectable(Vector3 pos)
	{
		pos.y = FloorHeight;
		pos = CapCollectablePos(pos);
		GameObject gameObject = ObjectPoolController.Instantiate(ValuableCollectables[UnityEngine.Random.Range(0, ValuableCollectables.Length)], pos, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.GetComponent<Collectable>().Generate();
			gameObject.tag = "Collectable";
		}
	}

	public void InstantiateAmmoCollectable(Vector3 pos)
	{
		pos.y = FloorHeight;
		pos = CapCollectablePos(pos);
		GameObject gameObject = ObjectPoolController.Instantiate(AmmoCollectables[UnityEngine.Random.Range(0, AmmoCollectables.Length)], pos, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.GetComponent<Collectable>().Generate();
			gameObject.tag = "Collectable";
		}
	}

	public void RemoveAllCollectables()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Collectable");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			gameObject.GetComponent<Collectable>().Reset();
			ObjectPoolController.Destroy(gameObject);
		}
	}

	public float GetMultiplierTimeOut()
	{
		if (mPlayer.GetWeaponType != WeaponType.Melee)
		{
			return (float)LowestEnemyEnergy / 50f;
		}
		return (float)LowestEnemyEnergy / 50f + 0.5f;
	}

	public void UnloadEverything()
	{
		RemoveAllEnemies();
		RemoveAllCollectables();
		for (int i = 0; i < Enemies.Length; i++)
		{
			Enemies[i] = null;
		}
		Enemies = null;
	}
}
