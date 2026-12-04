using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Checkpoint))]
public class CinematicCheckpointVamptasiaRoom : CinematicScene
{
	private Checkpoint mCheckpoint;

	public GameObject Fade;

	public GameObject PinkLight;

	public GameObject BlueLight;

	public GameObject YellowLight;

	public float Multiplier = 1f;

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
		AudioController.Play("Switch Breaker 01");
		Fade.SetActive(true);
		yield return new WaitForSeconds(1f);
		mInGameGUIViewController.RestartTimer();
		if (DataManager.Instance.MusicOn)
		{
			AudioController.Play("Ownage");
		}
		yield return new WaitForSeconds(9f);
		AudioController.Play("Switch Breaker 01");
		PinkLight.SetActive(true);
		yield return new WaitForSeconds(1f);
		AudioController.Play("Switch Breaker 02");
		BlueLight.SetActive(true);
		yield return new WaitForSeconds(1f);
		AudioController.Play("Switch Breaker 02");
		YellowLight.SetActive(true);
		yield return new WaitForSeconds(0.55f);
		PinkLight.animation.Play();
		yield return new WaitForSeconds(1.5f);
		BlueLight.animation.Play();
		yield return new WaitForSeconds(1f);
		YellowLight.animation.Play();
		yield return new WaitForSeconds(6f);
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
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.15f * Multiplier * SpawnMultiplier;
		EnemyManagementSystem.Instance.GenerateEnemies(30000, (int)(3f * Multiplier));
		yield return new WaitForSeconds(21.5f);
		if (mPlayer.Energy <= 0f)
		{
			yield break;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.2f * Multiplier * SpawnMultiplier;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, (int)(3f * Multiplier));
		yield return new WaitForSeconds(23.5f);
		if (mPlayer.Energy <= 0f)
		{
			yield break;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.25f * Multiplier * SpawnMultiplier;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, (int)(4f * Multiplier));
		yield return new WaitForSeconds(30.75f);
		if (mPlayer.Energy <= 0f)
		{
			yield break;
		}
		EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.45f * Multiplier * SpawnMultiplier;
		EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, (int)(6f * Multiplier));
		yield return new WaitForSeconds(11f);
		if (!(mPlayer.Energy <= 0f))
		{
			EnemyManagementSystem.Instance.EnemyChanceOfSpawnInRage = 0.15f * Multiplier * SpawnMultiplier;
			EnemyManagementSystem.Instance.SetNumberOfEnemies(30000, (int)(3f * Multiplier));
			yield return new WaitForSeconds(15f);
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
			AudioController.Stop("Ownage");
		}
		mInGameGUIViewController.StopTimer();
	}
}
