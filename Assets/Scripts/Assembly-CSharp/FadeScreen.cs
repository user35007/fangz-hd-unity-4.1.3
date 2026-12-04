using System;
using System.Collections;
using UnityEngine;

public class FadeScreen : Entity
{
	public bool TimeIndependent = true;

	private bool mFadeOut;

	private bool mDestroyOnEnd;

	public bool SetTimeScale;

	public float FadeOutTimeScale = 1f;

	public float DelayTime;

	public float AlphaSpeed = 0.5f;

	public float TargetAlphaIn = 1f;

	public GameObject FadeSprite;

	public GameObject FadePanel;

	public GameObject ExtraFadePanel;

	public bool FadeInOnStart;

	public bool FadeOutOnStart;

	private Action mAfterFadeOut;

	private Camera mCamera;

	public bool UseStartInsteadOfEnable;

	private long mFadeCoJobId;

	private long mFadeTimeDependentCoJobId;

	private new void Awake()
	{
		base.Awake();
		mCamera = GetComponentInChildren<Camera>();
		if (mCamera != null)
		{
			float num = Screen.width;
			float num2 = Screen.height;
			if (num / num2 > 1.7777778f)
			{
				float num3 = num2 * 1.7777778f;
				float num4 = num - num3;
				float num5 = num4 / num;
				mCamera.rect = new Rect(num5 / 2f, 0f, 1f - num5, 1f);
			}
		}
	}

	private void Initialize()
	{
		foreach (Transform item in FadePanel.transform)
		{
			UISprite[] componentsInChildren = item.gameObject.GetComponentsInChildren<UISprite>();
			foreach (UISprite uISprite in componentsInChildren)
			{
				uISprite.color = new Color(1f, 1f, 1f, 1f);
			}
		}
		if (ExtraFadePanel != null)
		{
			foreach (Transform item2 in ExtraFadePanel.transform)
			{
				UISprite[] componentsInChildren2 = item2.gameObject.GetComponentsInChildren<UISprite>();
				foreach (UISprite uISprite2 in componentsInChildren2)
				{
					uISprite2.color = new Color(1f, 1f, 1f, 1f);
				}
			}
		}
		if (FadeInOnStart)
		{
			FadeIn();
		}
		if (FadeOutOnStart)
		{
			FadeOut(true);
		}
	}

	private void OnEnable()
	{
		if (!UseStartInsteadOfEnable)
		{
			Initialize();
		}
	}

	private new void Start()
	{
		if (UseStartInsteadOfEnable)
		{
			Initialize();
		}
	}

	public void Cleanup()
	{
		if (base.gameObject.activeSelf)
		{
			if (TimeIndependent)
			{
				StopJob(mFadeCoJobId);
			}
			else
			{
				StopJob(mFadeTimeDependentCoJobId);
			}
			FadePanel.GetComponent<UIPanel>().alpha = 0f;
			if (ExtraFadePanel != null)
			{
				ExtraFadePanel.GetComponent<UIPanel>().alpha = 0f;
			}
			FadeSprite.GetComponent<tk2dSprite>().color = new Color(0f, 0f, 0f, 0f);
		}
	}

	public void FadeOut(bool destroyOnEnd)
	{
		mFadeOut = true;
		mDestroyOnEnd = destroyOnEnd;
		if (TimeIndependent)
		{
			StopJob(mFadeCoJobId);
			mFadeCoJobId = StartJob(FadeCo());
		}
		else
		{
			StopJob(mFadeTimeDependentCoJobId);
			mFadeTimeDependentCoJobId = StartJob(FadeTimeDependentCo());
		}
	}

	public void FadeOut(bool destroyOnEnd, Action afterFadeOut)
	{
		mFadeOut = true;
		mAfterFadeOut = afterFadeOut;
		mDestroyOnEnd = destroyOnEnd;
		if (TimeIndependent)
		{
			StopJob(mFadeCoJobId);
			mFadeCoJobId = StartJob(FadeCo());
		}
		else
		{
			StopJob(mFadeTimeDependentCoJobId);
			mFadeTimeDependentCoJobId = StartJob(FadeTimeDependentCo());
		}
	}

	public void FadeIn()
	{
		mFadeOut = false;
		if (TimeIndependent)
		{
			StopJob(mFadeCoJobId);
			mFadeCoJobId = StartJob(FadeCo());
		}
		else
		{
			StopJob(mFadeTimeDependentCoJobId);
			mFadeTimeDependentCoJobId = StartJob(FadeTimeDependentCo());
		}
	}

	private IEnumerator FadeCo()
	{
		if (mFadeOut)
		{
			yield return null;
			float lastTimeDelay = Time.realtimeSinceStartup;
			while (Time.realtimeSinceStartup - lastTimeDelay < DelayTime)
			{
				yield return null;
			}
		}
		float alphaSpeed = AlphaSpeed;
		if (mFadeOut)
		{
			if (FadePanel != null)
			{
				FadePanel.AddComponent<UIFadeOutPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			if (ExtraFadePanel != null)
			{
				ExtraFadePanel.AddComponent<UIFadeOutPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			alphaSpeed = 0f - alphaSpeed;
		}
		else
		{
			if (FadePanel != null)
			{
				FadePanel.AddComponent<UIFadeInPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			if (ExtraFadePanel != null)
			{
				ExtraFadePanel.AddComponent<UIFadeInPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			alphaSpeed = Mathf.Abs(alphaSpeed);
		}
		tk2dSprite fs = FadeSprite.GetComponent<tk2dSprite>();
		Color c = fs.color;
		float lastTime = Time.realtimeSinceStartup;
		while (true)
		{
			c.a += alphaSpeed * (Time.realtimeSinceStartup - lastTime);
			lastTime = Time.realtimeSinceStartup;
			if (c.a < 0f)
			{
				c.a = 0f;
				fs.color = c;
				break;
			}
			if (c.a > TargetAlphaIn)
			{
				c.a = TargetAlphaIn;
				fs.color = c;
				break;
			}
			fs.color = c;
			yield return null;
		}
		if (mFadeOut)
		{
			if (SetTimeScale)
			{
				Time.timeScale = FadeOutTimeScale;
			}
			if (mDestroyOnEnd)
			{
				NGUITools.Destroy(base.gameObject);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
			if (mAfterFadeOut != null)
			{
				mAfterFadeOut();
			}
		}
	}

	private IEnumerator FadeTimeDependentCo()
	{
		yield return null;
		if (mFadeOut)
		{
			yield return new WaitForSeconds(DelayTime);
		}
		float alphaSpeed = AlphaSpeed;
		if (mFadeOut)
		{
			if (FadePanel != null)
			{
				FadePanel.AddComponent<UIFadeOutPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			if (ExtraFadePanel != null)
			{
				ExtraFadePanel.AddComponent<UIFadeOutPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			alphaSpeed = 0f - alphaSpeed;
		}
		else
		{
			if (FadePanel != null)
			{
				FadePanel.AddComponent<UIFadeInPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			if (ExtraFadePanel != null)
			{
				ExtraFadePanel.AddComponent<UIFadeInPanel>().FadeSpeed = AlphaSpeed * (1f / TargetAlphaIn) * 1.1f;
			}
			alphaSpeed = Mathf.Abs(alphaSpeed);
		}
		tk2dSprite fs = FadeSprite.GetComponent<tk2dSprite>();
		Color c = fs.color;
		while (true)
		{
			c.a += alphaSpeed * Time.deltaTime;
			if (c.a < 0f)
			{
				c.a = 0f;
				fs.color = c;
				break;
			}
			if (c.a > TargetAlphaIn)
			{
				c.a = TargetAlphaIn;
				fs.color = c;
				break;
			}
			fs.color = c;
			yield return null;
		}
		if (mFadeOut)
		{
			if (SetTimeScale)
			{
				Time.timeScale = FadeOutTimeScale;
			}
			if (mDestroyOnEnd)
			{
				NGUITools.Destroy(base.gameObject);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
			if (mAfterFadeOut != null)
			{
				mAfterFadeOut();
			}
		}
	}
}
