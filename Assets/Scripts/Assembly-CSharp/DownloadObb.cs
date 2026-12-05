using System.Collections;
using UnityEngine;

public class DownloadObb : MonoBehaviour
{
	private string expPath;

	public Texture2D splashLogo;

	private Rect splashLogoPos = default(Rect);

	private void Awake()
	{
		if (!GooglePlayDownloader.RunningOnAndroid())
		{
			// Desktop/console: there are no OBB expansion files. Continue with
			// the same scene the Android build loads once the OBB is present.
			Application.LoadLevel("Intro");
			return;
		}
		expPath = GooglePlayDownloader.GetExpansionFilePath();
		if (expPath == null)
		{
			return;
		}
		string mainOBBPath = GooglePlayDownloader.GetMainOBBPath(expPath);
		if (mainOBBPath != null)
		{
			if (mainOBBPath != string.Empty)
			{
				Application.LoadLevel("Intro");
				return;
			}
			GooglePlayDownloader.FetchOBB();
			StartCoroutine(LoadLevel());
		}
		else
		{
			GooglePlayDownloader.FetchOBB();
			StartCoroutine(LoadLevel());
		}
	}

	private IEnumerator LoadLevel()
	{
		string mainPath;
		do
		{
			yield return new WaitForSeconds(1f);
			mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
		}
		while (mainPath == null);
		Application.LoadLevel("Intro");
	}
}
