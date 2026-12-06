using System;
using System.Collections;
using UnityEngine;

public class God : Entity
{
	private static God mInstance;

	private ActorCamera mActorCamera;

	private tk2dSprite mLightning;

	private GameObject mLightningGO;

	private tk2dSprite mFade;

	private GameObject mFadeGO;

	private long mKaboomId;

	private long mFadeInJob;

	private long mFadeOutJob;

	public bool LoadingLevel;

	public Action LevelLoadingCallbacks;

	public static God Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = UnityEngine.Object.FindObjectOfType(typeof(God)) as God;
				if (mInstance == null)
				{
					MonoBehaviour.print("No God was found! Oh the disgrace of an atheist program!!!!");
				}
			}
			return mInstance;
		}
	}

	protected override void Start()
	{
		LoadingLevel = false;
		base.Start();
		GameObject gameObject = GameObject.FindGameObjectWithTag("Actor Camera");
		if (gameObject != null)
		{
			mActorCamera = gameObject.GetComponent<ActorCamera>();
		}
		else
		{
#if UNITY_EDITOR
			// The menu scene has no actor camera; only gameplay levels do.
			Debug.LogWarning("No actor camera found in this scene.");
#endif
		}
		mLightningGO = GameObject.FindGameObjectWithTag("Lightning");
		if (mLightningGO != null)
		{
			mLightning = mLightningGO.GetComponent<tk2dSprite>();
			mLightningGO.active = false;
		}
		else
		{
#if UNITY_EDITOR
			// Lightning only exists in gameplay levels.
			Debug.LogWarning("No lightning plane found in this scene.");
#endif
		}
		mFadeGO = GameObject.FindGameObjectWithTag("Fade");
		if (mFadeGO != null)
		{
			mFade = mFadeGO.GetComponent<tk2dSprite>();
			Color color = new Color(0f, 0f, 0f, 0f);
			mFade.color = color;
			mFadeGO.active = false;
		}
		else
		{
#if UNITY_EDITOR
			// Fade is optional in scenes that have nothing to fade from.
			Debug.LogWarning("No fade plane found in this scene.");
#endif
		}
	}

	public void ShakeCamera(float shakeTime, float shakeDistance)
	{
		if (mActorCamera != null)
		{
			mActorCamera.ShakeCamera(shakeTime, shakeDistance);
		}
	}

	public void SetCameraState(ActorCameraState state)
	{
		if (mActorCamera != null)
		{
			mActorCamera.SetCameraState(state);
		}
	}

	public void Lightning(int number, float delay)
	{
		StopJob(mKaboomId);
		mKaboomId = StartJob(Kaboom(number, delay));
	}

	private IEnumerator Kaboom(int number, float delay)
	{
		for (int n = 0; n < number; n++)
		{
			mLightningGO.active = true;
			Color c = Color.white;
			while (c.a < 1f)
			{
				c.a += 10f * Time.deltaTime;
				if (c.a > 1f)
				{
					c.a = 1f;
				}
				mLightning.color = c;
				yield return null;
			}
			while (c.a > 0f)
			{
				c.a -= 5f * Time.deltaTime;
				if (c.a < 0f)
				{
					c.a = 0f;
				}
				mLightning.color = c;
				yield return null;
			}
			mLightningGO.active = false;
			yield return new WaitForSeconds(delay);
		}
	}

	public void FadeIn(float timeToTake)
	{
		StopJob(mFadeOutJob);
		mFadeInJob = StartJob(FadeInCo(timeToTake));
	}

	private IEnumerator FadeInCo(float timeToTake)
	{
		float delta = 1f / timeToTake;
		Color initColor = mFade.color;
		mFadeGO.active = true;
		while (initColor.a > 0f)
		{
			initColor.a -= delta * Time.deltaTime;
			if (initColor.a < 0f)
			{
				initColor.a = 0f;
			}
			mFade.color = initColor;
			yield return null;
		}
		mFadeGO.active = false;
	}

	public void FadeOut(float timeToTake)
	{
		StopJob(mFadeInJob);
		mFadeOutJob = StartJob(FadeOutCo(timeToTake));
	}

	private IEnumerator FadeOutCo(float timeToTake)
	{
		float delta = 1f / timeToTake;
		Color initColor = mFade.color;
		mFadeGO.active = true;
		while (initColor.a < 1f)
		{
			initColor.a += delta * Time.deltaTime;
			if (initColor.a > 1f)
			{
				initColor.a = 1f;
			}
			mFade.color = initColor;
			yield return null;
		}
	}

	public void LoadLevel(string level)
	{
		LoadingLevel = true;
		UnloadEverything();
		if (LevelLoadingCallbacks != null)
		{
			LevelLoadingCallbacks();
		}
		StartJob(LoadLevelCo(level));
	}

	private IEnumerator LoadLevelCo(string level)
	{
		GC.Collect();
		yield return new WaitForSeconds(0.1f);
		Resources.UnloadUnusedAssets();
		yield return new WaitForSeconds(0.1f);
		yield return null;
		DataManager.Instance.LevelToLoad = level;
		DataManager.Instance.SaveGame();
		Application.LoadLevelAsync("levelLoader");
		yield return null;
	}

	public void UnloadEverything()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			gameObject.GetComponent<Player>().UnloadAnimations();
		}
		if (EnemyManagementSystem.Instance != null)
		{
			EnemyManagementSystem.Instance.UnloadEverything();
		}
		if (GameParticleController.Instance != null)
		{
			GameParticleController.Instance.UnloadEverything();
		}
		if (SoundSwitch.Instance != null)
		{
			SoundSwitch.Instance.UnloadEverything();
		}
		AtlasSwitch.Instance.UnloadEverything();
		if (CheckpointManager.Instance != null)
		{
			CheckpointManager.Instance.UnloadEverything();
		}
	}
}
