using UnityEngine;

public class BossEnemyGenerator : Entity
{
	public Enemy Boss;

	public ManagedEnemyType[] EnemyTypes;

	public float DifficultyFactor = 1f;

	public float ChanceOfCollectable = 0.4f;

	public float ChanceOfAmmoCollectable = 0.1f;

	public float ChanceOfValuableCollectable = 0.6f;

	public int TotalNumEnemies = 20;

	public int SimultaneousEnemies = 4;

	public EnemyEmissionPlace EnemyEmissionSpot;

	private ActorCamera mCamera;

	private new void Start()
	{
		mCamera = GameObject.FindGameObjectWithTag("Actor Camera").GetComponent<ActorCamera>();
	}

	public void IssueEnemies()
	{
		EnemyManagementSystem.Instance.StopGeneratingEnemies();
		EnemyManagementSystem.Instance.Enemies = EnemyTypes;
		EnemyManagementSystem.Instance.AllEnemiesDeadCallBack = AllEnemiesDeadCallBack;
		EnemyManagementSystem.Instance.DifficultyFactor = DifficultyFactor;
		EnemyManagementSystem.Instance.ChanceOfCollectable = ChanceOfCollectable;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = ChanceOfAmmoCollectable;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = ChanceOfValuableCollectable;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(TotalNumEnemies, SimultaneousEnemies);
		EnemyManagementSystem.Instance.EnemyEmissionSpot = EnemyEmissionSpot;
		EnemyManagementSystem.Instance.GenerateEnemies();
	}

	public void StopEnemyGeneration()
	{
		EnemyManagementSystem.Instance.StopGeneratingEnemies();
	}

	private void AllEnemiesDeadCallBack()
	{
		if (Boss.CurrentEnergy() <= 0)
		{
			mCamera.ResetTempRestriction();
		}
	}
}
