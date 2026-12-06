using System;
using System.Collections;
using UnityEngine;

public class DialogBox : Entity
{
	public GameObject MBLabel;

	public UISprite TalkerSprite;

	public string Name;

	public DialogBoxMessage[] Messages;

	public GameObject TapIconPanel;

	public GameObject TapIconContainer;

	public GameObject SkipButton;

	public Action mTapDialogBoxCallbacks;

	public Action mExitDialogBoxCallbacks;

	private long mJobId;

	private GameObject mGo;

	private int mCurrentTextIndex;

	private long mTalkerFadeInJobId;

	private Collider[] mColliders;

	private UIWidget[] mWidgets;

	private bool mEnding;

	private bool mSkipped;

	protected override void Awake()
	{
		base.Awake();
		mColliders = GetComponentsInChildren<Collider>(true);
		mWidgets = GetComponentsInChildren<UIWidget>(true);
		if (mWidgets.Length == 0)
		{
			Debug.LogError("Expected to find widgets to work with", this);
			base.enabled = false;
			return;
		}
		mGo = base.gameObject;
		mCurrentTextIndex = 0;
		UIEventListener uIEventListener = UIEventListener.Get(SkipButton);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnSkip));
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
		mEnding = false;
		mSkipped = false;
		TapIconPanel.GetComponent<UIPanel>().alpha = 0f;
		mCurrentTextIndex = 0;
		TypewriterEffectWithText typewriterEffectWithText = null;
		typewriterEffectWithText = MBLabel.GetComponent<TypewriterEffectWithText>();
		if (typewriterEffectWithText != null)
		{
			UnityEngine.Object.Destroy(typewriterEffectWithText);
		}
		typewriterEffectWithText = MBLabel.AddComponent<TypewriterEffectWithText>();
		typewriterEffectWithText.text = Messages[0].Text;
		MBLabel.transform.localPosition = Messages[0].TextLocalPosition;
		TalkerSprite.spriteName = Messages[0].TalkerSpriteName;
		TalkerSprite.MakePixelPerfect();
		TalkerSprite.color = new Color(1f, 1f, 1f, 0f);
		TalkerSprite.gameObject.transform.localPosition = Messages[0].TalkerSpriteLocalPos;
		mTalkerFadeInJobId = StartJob(FadeInTalkerSprite());
		mJobId = StartJob(TapCounter());
	}

	private void LeaveDialogBox()
	{
		IsOpen = false;
		mEnding = true;
		GetComponent<Collider>().enabled = false;
		StopJob(mJobId);
		if (mExitDialogBoxCallbacks != null)
		{
			mExitDialogBoxCallbacks();
		}
		mExitDialogBoxCallbacks = null;
		UIFadeInPanel component = mGo.GetComponent<UIFadeInPanel>();
		UIFadeOutPanel component2 = mGo.GetComponent<UIFadeOutPanel>();
		if (component != null)
		{
			NGUITools.Destroy(component);
		}
		if (component2 != null)
		{
			NGUITools.Destroy(component2);
		}
		mGo.GetComponent<UIPanel>().alpha = 1f;
		UIFadeOutPanel uIFadeOutPanel = mGo.AddComponent<UIFadeOutPanel>();
		uIFadeOutPanel.TimeIndependent = false;
		uIFadeOutPanel.DestroyGameObject = false;
		uIFadeOutPanel.FadeSpeed = 2f;
		uIFadeOutPanel.DestroyUIPanelAlpha = true;
		StopJob(mJobId);
		if (TapIconPanel.GetComponent<UIPanel>().alpha > 0f)
		{
			UIFadeInPanel component3 = TapIconPanel.GetComponent<UIFadeInPanel>();
			UIFadeOutPanel component4 = TapIconPanel.GetComponent<UIFadeOutPanel>();
			if (component3 != null)
			{
				NGUITools.Destroy(component3);
			}
			if (component4 != null)
			{
				NGUITools.Destroy(component4);
			}
			UIFadeOutPanel uIFadeOutPanel2 = TapIconPanel.AddComponent<UIFadeOutPanel>();
		}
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
			MBLabel.GetComponent<UILabel>().text = Messages[mCurrentTextIndex].Text;
			StopJob(mTalkerFadeInJobId);
			TalkerSprite.color = Color.white;
			return;
		}
		mCurrentTextIndex++;
		if (mCurrentTextIndex >= Messages.Length)
		{
			LeaveDialogBox();
			return;
		}
		if (mTapDialogBoxCallbacks != null)
		{
			mTapDialogBoxCallbacks();
		}
		StopJob(mJobId);
		if (TapIconPanel.GetComponent<UIPanel>().alpha > 0f)
		{
			UIFadeInPanel component2 = TapIconPanel.GetComponent<UIFadeInPanel>();
			UIFadeOutPanel component3 = TapIconPanel.GetComponent<UIFadeOutPanel>();
			if (component2 != null)
			{
				NGUITools.Destroy(component2);
			}
			if (component3 != null)
			{
				NGUITools.Destroy(component3);
			}
			UIFadeOutPanel uIFadeOutPanel = TapIconPanel.AddComponent<UIFadeOutPanel>();
		}
		mJobId = StartJob(TapCounter());
		MBLabel.GetComponent<UILabel>().text = string.Empty;
		TypewriterEffectWithText typewriterEffectWithText = MBLabel.AddComponent<TypewriterEffectWithText>();
		typewriterEffectWithText.text = Messages[mCurrentTextIndex].Text;
		MBLabel.transform.localPosition = Messages[mCurrentTextIndex].TextLocalPosition;
		TalkerSprite.spriteName = Messages[mCurrentTextIndex].TalkerSpriteName;
		TalkerSprite.MakePixelPerfect();
		TalkerSprite.gameObject.transform.localPosition = Messages[mCurrentTextIndex].TalkerSpriteLocalPos;
		if (!TalkerSprite.spriteName.Equals(Messages[mCurrentTextIndex - 1].TalkerSpriteName))
		{
			TalkerSprite.color = new Color(1f, 1f, 1f, 0f);
			mTalkerFadeInJobId = StartJob(FadeInTalkerSprite());
		}
	}

	private IEnumerator TapCounter()
	{
		yield return new WaitForSeconds(3f);
		UIFadeInPanel fip = TapIconPanel.GetComponent<UIFadeInPanel>();
		UIFadeOutPanel fop = TapIconPanel.GetComponent<UIFadeOutPanel>();
		if (fip != null)
		{
			NGUITools.Destroy(fip);
		}
		if (fop != null)
		{
			NGUITools.Destroy(fop);
		}
		TapIconPanel.AddComponent<UIFadeInPanel>();
	}

	private IEnumerator FadeInTalkerSprite()
	{
		float alpha = 0f;
		while (alpha < 1f)
		{
			alpha += Time.deltaTime;
			if (alpha > 1f)
			{
				alpha = 1f;
			}
			TalkerSprite.color = new Color(1f, 1f, 1f, alpha);
			yield return null;
		}
	}

	private IEnumerator FadeOutTalkerSprite()
	{
		float alpha = 1f;
		while (alpha > 0f)
		{
			alpha -= Time.deltaTime;
			if (alpha < 0f)
			{
				alpha = 0f;
			}
			TalkerSprite.color = new Color(1f, 1f, 1f, alpha);
			yield return null;
		}
	}

	public void RegisterExitCallback(Action exitCallback)
	{
		mExitDialogBoxCallbacks = (Action)Delegate.Combine(mExitDialogBoxCallbacks, exitCallback);
	}

	public void RegisterTapCallback(Action tapCallback)
	{
		mTapDialogBoxCallbacks = (Action)Delegate.Combine(mTapDialogBoxCallbacks, tapCallback);
	}

	public void OnSkip(GameObject go)
	{
		if (!mSkipped)
		{
			mSkipped = true;
			LeaveDialogBox();
		}
	}
}
