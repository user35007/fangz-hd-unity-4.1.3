using UnityEngine;

public class CinematicStopTimerVamptasiaRoom2 : CinematicScene
{
	public GameObject Fade;

	public GameObject PinkLight;

	public GameObject BlueLight;

	public GameObject YellowLight;

	private InGameGUIViewController mInGameGUIViewController;

	public override void Scene()
	{
		mInGameGUIViewController = GameObject.FindGameObjectWithTag("InGameGUIViewController").GetComponent<InGameGUIViewController>();
		mInGameGUIViewController.StopTimer();
		DeathMenuViewController component = mInGameGUIViewController.DeathMenu.GetComponent<DeathMenuViewController>();
		component.ContinueCallback = ResetVamptasiaRoomOne;
		component.RestartCallback = ResetVamptasiaRoomOne;
	}

	private void ResetVamptasiaRoomOne()
	{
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
		AudioController.Stop("Tiki");
		EnemyManagementSystem.Instance.ChanceOfCollectable = 0.3f;
		EnemyManagementSystem.Instance.ChanceOfAmmoCollectable = 0.3f;
		EnemyManagementSystem.Instance.ChanceOfValuableCollectable = 0.3f;
		mInGameGUIViewController.StopTimer();
		((CinematicCheckpointVamptasiaRoom2)Object.FindObjectOfType(typeof(CinematicCheckpointVamptasiaRoom2))).StopScene();
	}

	public override void Cleanup()
	{
	}
}
