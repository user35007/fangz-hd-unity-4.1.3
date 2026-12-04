using System.Collections;
using UnityEngine;

public class CinematicSurvival : CinematicScene
{
	private InGameGUIViewController mInGameGUIViewController;

	public ManagedEnemyType[] EnemyTypes;

	public float DifficultyFactor = 1f;

	public float ChanceOfCollectable = 0.4f;

	public float ChanceOfAmmoCollectable = 0.3f;

	public float ChanceOfValuableCollectable = 0.3f;

	public float ChanceOfSpawningInRage;

	public float ChanceOfEnragedWhenRepositioned = 0.2f;

	public int TotalNumEnemies = 10000000;

	public int SimultaneousEnemies = 2;

	private ActorCamera mCamera;

	private long mSceneJobId;

	public override void Scene()
	{
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
		mSceneJobId = StartJob(SceneCo());
	}

	private IEnumerator SceneCo()
	{
		yield return new WaitForSeconds(1.5f);
		EnemyManagementSystem.Instance.Enemies = EnemyTypes;
		EnemyManagementSystem.Instance.AllEnemiesDeadCallBack = AllEnemiesDeadCallBack;
		EnemyManagementSystem.Instance.DifficultyFactor = DifficultyFactor;
		EnemyManagementSystem.Instance.ChanceOfCollectable = ChanceOfCollectable;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
		float SpawnMultiplier = 1f;
		if (DataManager.Instance.DiffLevel == DifficultyLevel.Easy)
		{
			SpawnMultiplier = 0.4f;
		}
		else if (DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
		{
			SpawnMultiplier = 0.7f;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = ChanceOfSpawningInRage * SpawnMultiplier;
		EnemyManagementSystem.Instance.EnemyChanceEnragedWhenRepositioned = ChanceOfEnragedWhenRepositioned;
		EnemyManagementSystem.Instance.GenerateEnemies(TotalNumEnemies, SimultaneousEnemies);
		EnemyManagementSystem ems = EnemyManagementSystem.Instance;
		float lastTimeIncreaseEnemies = Time.time;
		while (mPlayer.Energy > 0f)
		{
			ems.DifficultyFactor += 1f / 180f * Time.deltaTime;
			if (ems.EnemyChanceOfSpawnInRage != 1f)
			{
				if (ems.EnemyChanceOfSpawnInRage + 0.0033333334f * Time.deltaTime < 1f)
				{
					ems.EnemyChanceOfSpawnInRage += 0.0033333334f * Time.deltaTime;
				}
				else
				{
					ems.EnemyChanceOfSpawnInRage = 1f;
				}
			}
			if (ems.EnemyChanceEnragedWhenRepositioned != 1f)
			{
				if (ems.EnemyChanceEnragedWhenRepositioned + 0.0033333334f * Time.deltaTime < 1f)
				{
					ems.EnemyChanceEnragedWhenRepositioned += 0.0033333334f * Time.deltaTime;
				}
				else
				{
					ems.EnemyChanceEnragedWhenRepositioned = 1f;
				}
			}
			if (Time.time - lastTimeIncreaseEnemies > 30f && ems.GetMaxEnemiesOnScreen() < 8)
			{
				ems.SetMaxEnemiesOnScreen(ems.GetMaxEnemiesOnScreen() + 1);
				lastTimeIncreaseEnemies = Time.time;
			}
			yield return null;
		}
	}

	private void AllEnemiesDeadCallBack()
	{
	}

	public override void Cleanup()
	{
		StopJob(mSceneJobId);
	}
}
