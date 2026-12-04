using System.Collections;
using UnityEngine;

public class PlayTutorial : Entity
{
	public GameObject LoadingUIIn;

	protected override void Awake()
	{
		base.Awake();
	}

	private void OnEnable()
	{
		GetComponent<SubmenuTransition>().Active = DataManager.Instance.PlayedTutorial;
	}

	private void OnClick()
	{
		if (!DataManager.Instance.PlayedTutorial)
		{
			StartJob(LoadTutorial());
		}
	}

	private IEnumerator LoadTutorial()
	{
		LoadingUIIn.GetComponent<FadeScreen>().AlphaSpeed = 1f;
		LoadingUIIn.SetActive(true);
		StartJob(SoundSwitch.FadeSoundCo(1f), true, true, false);
		DataManager.Instance.LastLevelPlayed = 30;
		DataManager.Instance.LastSubLevelPlayed = 0;
		int level = DataManager.Instance.LastLevelPlayed;
		int sublevel = DataManager.Instance.LastSubLevelPlayed;
		yield return new WaitForSeconds(1.3f);
		DataManager.Instance.SaveGame();
		God.Instance.LoadLevel("level" + level + "." + sublevel);
		yield return null;
	}
}
