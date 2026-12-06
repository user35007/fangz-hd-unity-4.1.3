using System;
using System.Collections;
using UnityEngine;

public class MessageBox : Entity
{
	public string ViewControllerTag;

	public GameObject MBLabel;

	public string Name;

	public string[] Text;

	public GameObject TapIcon;

	private GameObject mViewController;

	private long mJobId;

	private GameObject mGo;

	private int mCurrentTextIndex;

	public GameObject TapIconContainer;

	public Action mTapMessageBoxCallbacks;

	public Action mExitMessageBoxCallbacks;

	private Collider[] mColliders;

	private UIWidget[] mWidgets;

	private bool mEnding;

	protected override void Awake()
	{
		base.Awake();
		mColliders = GetComponentsInChildren<Collider>(true);
		mWidgets = GetComponentsInChildren<UIWidget>(true);
		if (mWidgets.Length == 0)
		{
			Debug.LogError("Expected to find widgets to work with", this);
			base.enabled = false;
		}
		else
		{
			mGo = base.gameObject;
			mCurrentTextIndex = 0;
		}
	}

	// Set while the box is on screen so desktop gamepad input can advance it.
	public bool IsOpen;

	public void Show()
	{
		IsOpen = true;
		Transform transform = base.transform;
		int i = 0;
		for (int childCount = transform.childCount; i < childCount; i++)
		{
			NGUITools.SetActive(transform.GetChild(i).gameObject, true);
		}
		int j = 0;
		for (int num = mColliders.Length; j < num; j++)
		{
			mColliders[j].enabled = true;
		}
		int k = 0;
		for (int num2 = mWidgets.Length; k < num2; k++)
		{
			UIWidget uIWidget = mWidgets[k];
			if (uIWidget != null)
			{
				uIWidget.alpha = 1f;
			}
		}
		GetComponent<UIPanel>().alpha = 1f;
		TapIcon.GetComponent<UIPanel>().alpha = 0f;
		TapIconContainer.SetActive(false);
		mEnding = false;
		mCurrentTextIndex = 0;
		mViewController = GameObject.FindGameObjectWithTag(ViewControllerTag);
		StopJob(mJobId);
		mJobId = StartJob(TapCounter());
		mGo = base.gameObject;
		mCurrentTextIndex = 0;
		TypewriterEffectWithText component = MBLabel.GetComponent<TypewriterEffectWithText>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		MBLabel.GetComponent<UILabel>().text = string.Empty;
		UIFadeInPanel component2 = TapIcon.GetComponent<UIFadeInPanel>();
		UIFadeOutPanel component3 = TapIcon.GetComponent<UIFadeOutPanel>();
		if (component2 != null)
		{
			NGUITools.Destroy(component2);
		}
		if (component3 != null)
		{
			NGUITools.Destroy(component3);
		}
		TapIcon.GetComponent<UIPanel>().alpha = 0f;
		TypewriterEffectWithText typewriterEffectWithText = MBLabel.AddComponent<TypewriterEffectWithText>();
		typewriterEffectWithText.text = Text[0];
	}

	public void OnClick()
	{
		if (mEnding)
		{
			return;
		}
		TypewriterEffectWithText component = MBLabel.GetComponent<TypewriterEffectWithText>();
		if (component != null)
		{
			NGUITools.Destroy(component);
			MBLabel.GetComponent<UILabel>().text = Text[mCurrentTextIndex];
			return;
		}
		StopJob(mJobId);
		UIFadeInPanel component2 = TapIcon.GetComponent<UIFadeInPanel>();
		UIFadeOutPanel component3 = TapIcon.GetComponent<UIFadeOutPanel>();
		if (component2 != null)
		{
			NGUITools.Destroy(component2);
		}
		if (component3 != null)
		{
			NGUITools.Destroy(component3);
		}
		UIFadeOutPanel uIFadeOutPanel = TapIcon.AddComponent<UIFadeOutPanel>();
		mJobId = StartJob(TapCounter());
		mCurrentTextIndex++;
		if (mCurrentTextIndex >= Text.Length)
		{
			IsOpen = false;
			mEnding = true;
			GetComponent<Collider>().enabled = false;
			StopJob(mJobId);
			if (mTapMessageBoxCallbacks != null)
			{
				mTapMessageBoxCallbacks();
			}
			if (mExitMessageBoxCallbacks != null)
			{
				mExitMessageBoxCallbacks();
			}
			mExitMessageBoxCallbacks = null;
			UIFadeInPanel component4 = mGo.GetComponent<UIFadeInPanel>();
			UIFadeOutPanel component5 = mGo.GetComponent<UIFadeOutPanel>();
			if (component4 != null)
			{
				NGUITools.Destroy(component4);
			}
			if (component5 != null)
			{
				NGUITools.Destroy(component5);
			}
			mGo.GetComponent<UIPanel>().alpha = 1f;
			UIFadeOutPanel uIFadeOutPanel2 = mGo.AddComponent<UIFadeOutPanel>();
			uIFadeOutPanel2.TimeIndependent = false;
			uIFadeOutPanel2.DestroyGameObject = false;
			uIFadeOutPanel2.FadeSpeed = 2f;
			uIFadeOutPanel2.DestroyUIPanelAlpha = true;
		}
		else
		{
			TypewriterEffectWithText typewriterEffectWithText = MBLabel.AddComponent<TypewriterEffectWithText>();
			typewriterEffectWithText.text = Text[mCurrentTextIndex];
			if (mTapMessageBoxCallbacks != null)
			{
				mTapMessageBoxCallbacks();
			}
		}
	}

	private IEnumerator TapCounter()
	{
		yield return new WaitForSeconds(3f);
		UIFadeInPanel fip = TapIcon.GetComponent<UIFadeInPanel>();
		UIFadeOutPanel fop = TapIcon.GetComponent<UIFadeOutPanel>();
		if (fip != null)
		{
			NGUITools.Destroy(fip);
		}
		if (fop != null)
		{
			NGUITools.Destroy(fop);
		}
		TapIconContainer.SetActive(true);
		TapIcon.AddComponent<UIFadeInPanel>();
	}

	public void RegisterExitCallback(Action exitCallback)
	{
		mExitMessageBoxCallbacks = (Action)Delegate.Combine(mExitMessageBoxCallbacks, exitCallback);
	}

	public void RegisterTapCallback(Action tapCallback)
	{
		mTapMessageBoxCallbacks = (Action)Delegate.Combine(mTapMessageBoxCallbacks, tapCallback);
	}

	public void Cleanup()
	{
		IsOpen = false;
		TypewriterEffectWithText component = MBLabel.GetComponent<TypewriterEffectWithText>();
		if (component != null)
		{
			NGUITools.Destroy(component);
			MBLabel.GetComponent<UILabel>().text = string.Empty;
		}
		if (mWidgets != null)
		{
			int i = 0;
			for (int num = mWidgets.Length; i < num; i++)
			{
				UIWidget uIWidget = mWidgets[i];
				if (uIWidget != null)
				{
					uIWidget.alpha = 0f;
				}
			}
		}
		Transform transform = base.transform;
		if (mColliders != null)
		{
			int j = 0;
			for (int num2 = mColliders.Length; j < num2; j++)
			{
				mColliders[j].enabled = false;
			}
		}
		if (transform != null)
		{
			int k = 0;
			for (int childCount = transform.childCount; k < childCount; k++)
			{
				NGUITools.SetActive(transform.GetChild(k).gameObject, false);
			}
		}
		mEnding = false;
	}
}
