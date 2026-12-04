using System;
using System.Collections;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
	public float DebugTime;

	public UILabel TipText;

	private int mLastTip;

	private int GetSublevel(string level)
	{
		return (int)char.GetNumericValue(level[level.Length - 1]);
	}

	private IEnumerator Start()
	{
		if (GetSublevel(DataManager.Instance.LevelToLoad) == 0)
		{
			DataManager.Instance.SaveGame();
		}
		yield return new WaitForSeconds(0.05f);
		GC.Collect();
		Resources.UnloadUnusedAssets();
		DataManager.Instance.ReportScores();
		DataManager.Instance.UpdateKillsAchievements();
		DataManager.Instance.CheckKillsAchievements();
		yield return new WaitForSeconds(0.1f);
		if (DebugTime == 0f)
		{
			AsyncOperation ao = Application.LoadLevelAsync(DataManager.Instance.LevelToLoad);
			StopCoroutine("FadeInText");
			StartCoroutine("FadeInText");
			float lastTime = Time.time;
			while (!ao.isDone)
			{
				if (Time.time - lastTime > 5f)
				{
					StopCoroutine("FadeInText");
					StartCoroutine("FadeInText");
					lastTime = Time.time;
				}
				yield return new WaitForSeconds(0.5f);
			}
			yield break;
		}
		StopCoroutine("FadeInText");
		StartCoroutine("FadeInText");
		float lastTime2 = Time.time;
		while (true)
		{
			if (Time.time - lastTime2 > 5f)
			{
				StopCoroutine("FadeInText");
				StartCoroutine("FadeInText");
				lastTime2 = Time.time;
			}
			yield return new WaitForSeconds(0.5f);
		}
	}

	private IEnumerator FadeInText()
	{
		int tip;
		for (tip = Random.Range(0, DataManager.Instance.Tips.Length); tip == mLastTip; tip = Random.Range(0, DataManager.Instance.Tips.Length))
		{
		}
		mLastTip = tip;
		if (TipText != null)
		{
			TipText.text = DataManager.Instance.Tips[tip];
			Color c = new Color(1f, 1f, 1f, 1f);
			TipText.color = c;
		}
		yield return null;
	}
}
