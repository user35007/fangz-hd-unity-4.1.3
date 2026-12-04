using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Checkpoint))]
public class CinematicCheckpointVamptasiaRoom2 : CinematicScene
{
	private Checkpoint mCheckpoint;

	public GameObject Fade;

	public GameObject PinkLight;

	public GameObject BlueLight;

	public GameObject YellowLight;

	private InGameGUIViewController mInGameGUIViewController;

	private long mSceneJobId;

	private new void Start()
	{
		mCheckpoint = GetComponent<Checkpoint>();
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
	}

	public override void Scene()
	{
		mPlayer.StopArrowMovement();
		mSceneJobId = StartJob(SceneCo());
	}

	private IEnumerator SceneCo()
	{
		mInGameGUIViewController.RestartTimer();
		if (DataManager.Instance.MusicOn)
		{
			AudioController.Play("Tiki");
		}
		yield return new WaitForSeconds(1.5f);
		AudioController.Play("Switch Breaker 01");
		PinkLight.SetActive(true);
		PinkLight.animation.Play();
		yield return new WaitForSeconds(1f);
		AudioController.Play("Switch Breaker 02");
		BlueLight.SetActive(true);
		BlueLight.animation.Play();
		yield return new WaitForSeconds(1f);
		AudioController.Play("Switch Breaker 02");
		YellowLight.SetActive(true);
		YellowLight.animation.Play();
		EnemyManagementSystem.Instance.Enemies = mCheckpoint.EnemyTypes;
		EnemyManagementSystem.Instance.AllEnemiesDeadCallBack = null;
		EnemyManagementSystem.Instance.DifficultyFactor = mCheckpoint.DifficultyFactor;
		EnemyManagementSystem.Instance.ChanceOfCollectable = mCheckpoint.ChanceOfCollectable;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = mCheckpoint.ChanceOfAmmoCollectable;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = mCheckpoint.ChanceOfValuableCollectable;
		float SpawnMultiplier = 1f;
		if (DataManager.Instance.DiffLevel == DifficultyLevel.Easy)
		{
			SpawnMultiplier = 0.4f;
		}
		else if (DataManager.Instance.DiffLevel == DifficultyLevel.Normal)
		{
			SpawnMultiplier = 0.7f;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.25f * SpawnMultiplier;
		EnemyManagementSystem.Instance.GenerateEnemies(30000, 4);
		yield return new WaitForSeconds(30f);
		if (mPlayer.Energy <= 0f)
		{
			yield break;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.3f * SpawnMultiplier;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, 5);
		yield return new WaitForSeconds(30f);
		if (mPlayer.Energy <= 0f)
		{
			yield break;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.45f * SpawnMultiplier;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, 5);
		yield return new WaitForSeconds(22.5f);
		if (mPlayer.Energy <= 0f)
		{
			yield break;
		}
		EnemyManagementSystem.Instance.ChanceOfCollectable = 0.8f;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = 0.3f;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = 0f;
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.3f * SpawnMultiplier;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, 3);
		yield return new WaitForSeconds(10f);
		if (!(mPlayer.Energy <= 0f))
		{
			EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.2f * SpawnMultiplier;
			EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, 1);
			yield return new WaitForSeconds(5f);
			if (!(mPlayer.Energy <= 0f))
			{
				EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0f;
				EnemyManagementSystem.Instance.SetNumberOfEnemies(0, 0);
			}
		}
	}

	public void StopScene()
	{
		StopJob(mSceneJobId);
	}

	public override void Cleanup()
	{
		StopScene();
		Fade.SetActive(false);
		PinkLight.animation["Right light animation"].time = 0f;
		PinkLight.animation.Sample();
		PinkLight.animation.Stop();
		PinkLight.SetActive(false);
		BlueLight.animation["Center light animation"].time = 0f;
		BlueLight.animation.Sample();
		BlueLight.animation.Stop();
		BlueLight.SetActive(false);
		YellowLight.animation["Left light animation"].time = 0f;
		YellowLight.animation.Sample();
		YellowLight.animation.Stop();
		YellowLight.SetActive(false);
		if (DataManager.Instance.MusicOn)
		{
			AudioController.Stop("Tiki");
		}
		EnemyManagementSystem.Instance.ChanceOfCollectable = 0.3f;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = 0.3f;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = 0.3f;
		mInGameGUIViewController.StopTimer();
	}
}
