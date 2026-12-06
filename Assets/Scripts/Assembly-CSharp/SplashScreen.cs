using System;
using System.Collections;
using UnityEngine;

public class SplashScreen : MonoBehaviour
{
	public string levelToLoad = string.Empty;

	public Texture2D splashLogo;

	public float fadeSpeed = 0.5f;

	private float alpha = 1f;

	private Rect splashLogoPos = default(Rect);

	public bool forceLR32;

	public bool forceHR32;

	public bool forceLR43;

	public bool forceHR43;

	public bool forceNULL;

	public GameObject LoadingPanel;

	private void Awake()
	{
		Application.targetFrameRate = 60;
		GetComponent<Camera>().backgroundColor = new Color(0f, 0f, 0f, 1f);
	}

	private void Start()
	{
		if (DataManager.Instance.StartMainMenuInMap)
		{
			DataManager.Instance.StartMainMenuInMap = false;
		}
		DataManager.Instance.SaveGame();
		Resolution currentResolution = Screen.currentResolution;
		if (forceNULL)
		{
			splashLogo = null;
		}
		else
		{
			splashLogo = (Texture2D)Resources.Load("Materials/Boot/gw-logo-android", typeof(Texture2D));
		}
		splashLogoPos.x = 0f;
		splashLogoPos.y = 0f;
		splashLogoPos.width = Screen.width;
		splashLogoPos.height = Screen.height;
		if (DataManager.Instance.PlayIntro || Array.IndexOf(Environment.GetCommandLineArgs(), "-playintro") >= 0)
		{
			StartCoroutine(FadeMovieAndLoad());
		}
		else
		{
			StartCoroutine(FadeAndLoad());
		}
	}

	private void OnGUI()
	{
		if (splashLogo != null)
		{
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, Mathf.Clamp01(alpha));
			GUI.DrawTexture(splashLogoPos, splashLogo, ScaleMode.ScaleToFit);
		}
	}

	private IEnumerator FadeMovieAndLoad()
	{
		while (alpha > 0f)
		{
			alpha -= fadeSpeed * Time.deltaTime;
			yield return null;
		}
		Camera cam = base.camera;
		Color c = cam.backgroundColor;
		while (cam.backgroundColor.r > 0f)
		{
			c.r -= fadeSpeed * Time.deltaTime;
			c.g -= fadeSpeed * Time.deltaTime;
			c.b -= fadeSpeed * Time.deltaTime;
			if (c.r < 0f)
			{
				c.r = (c.g = (c.b = 0f));
			}
			cam.backgroundColor = c;
			yield return null;
		}
#if UNITY_ANDROID || UNITY_IPHONE
		Handheld.PlayFullScreenMovie("intro.m4v", new Color(0f, 0f, 0f), FullScreenMovieControlMode.CancelOnInput);
#else
		yield return StartCoroutine(DesktopMoviePlayer.Play("intro.ogv", true));
#endif
		UIFadeInPanel panel = LoadingPanel.AddComponent<UIFadeInPanel>();
		panel.FadeSpeed = 2f;
		DataManager.Instance.PlayIntro = false;
		DataManager.Instance.SaveGame();
		yield return new WaitForSeconds(0.5f);
		Resources.UnloadAsset(splashLogo);
		splashLogo = null;
		yield return new WaitForSeconds(0.1f);
		Application.LoadLevelAsync(levelToLoad);
		yield return null;
	}

	private IEnumerator FadeAndLoad()
	{
		while (alpha > 0f)
		{
			alpha -= fadeSpeed * Time.deltaTime;
			yield return null;
		}
		Camera cam = base.camera;
		Color c = cam.backgroundColor;
		while (cam.backgroundColor.r > 0f)
		{
			c.r -= fadeSpeed * Time.deltaTime;
			c.g -= fadeSpeed * Time.deltaTime;
			c.b -= fadeSpeed * Time.deltaTime;
			if (c.r < 0f)
			{
				c.r = (c.g = (c.b = 0f));
			}
			cam.backgroundColor = c;
			yield return null;
		}
		Resources.UnloadAsset(splashLogo);
		splashLogo = null;
		yield return new WaitForSeconds(0.1f);
		Application.LoadLevelAsync("MainMenu");
		yield return null;
	}
}
