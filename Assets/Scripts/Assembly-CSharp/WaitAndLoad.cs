using System.Collections;
using UnityEngine;

public class WaitAndLoad : MonoBehaviour
{
	public float TimeToWait = 0.5f;

	public string LevelToLoad;

	private void Start()
	{
		StartCoroutine(LoadLevel());
	}

	private IEnumerator LoadLevel()
	{
		yield return new WaitForSeconds(TimeToWait);
		Application.LoadLevelAsync(LevelToLoad);
		yield return null;
	}
}
