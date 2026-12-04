using System;
using System.Collections;
using UnityEngine;

public class MapViewController : Entity
{
	public GameObject[] LevelSelectors;

	public GameObject[] LevelLocks;

	public GameObject LevelName;

	public GameObject BackButton;

	public GameObject ForwardButton;

	public UISprite MapTitle;

	private GameObject[] mPanels;

	private Animation[] mLocksAnimation;

	private int mLastLevelClicked = -1;

	private float[] mLastTimeClicked;

	private bool mHasInitialized;

	private bool mHasUnlocked;

	private void OnEnable()
	{
		if (!mHasInitialized)
		{
			mHasInitialized = true;
			mPanels = new GameObject[LevelSelectors.Length];
			for (int i = 0; i < LevelSelectors.Length; i++)
			{
				UIEventListener uIEventListener = UIEventListener.Get(LevelSelectors[i]);
				uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnClick));
				mPanels[i] = LevelSelectors[i].GetComponentInChildren<UIPanel>().gameObject;
			}
			if (DataManager.Instance.MaxLevelUnlocked >= 0)
			{
				for (int j = 0; j < DataManager.Instance.MaxLevelUnlocked; j++)
				{
					LevelLocks[j].GetComponent<UIPanel>().alpha = 0f;
				}
				for (int k = DataManager.Instance.MaxLevelUnlocked; k < LevelLocks.Length; k++)
				{
					LevelLocks[k].SetActive(true);
					LevelLocks[k].GetComponent<UIPanel>().alpha = 1f;
				}
			}
			mLocksAnimation = new Animation[LevelLocks.Length];
			for (int l = 0; l < LevelLocks.Length; l++)
			{
				mLocksAnimation[l] = LevelLocks[l].GetComponentInChildren<Animation>();
			}
			mLastTimeClicked = new float[LevelLocks.Length];
			ChangeLabel(LevelName, DataManager.Instance.GetLevelName(DataManager.Instance.MaxLevelUnlocked));
			UIEventListener uIEventListener2 = UIEventListener.Get(BackButton);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(BackButtonClick));
			UIEventListener uIEventListener3 = UIEventListener.Get(ForwardButton);
			uIEventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener3.onClick, new UIEventListener.VoidDelegate(ForwardButtonClick));
			if (!mHasUnlocked)
			{
				mHasUnlocked = true;
				StartJob(SelectAndUnlock());
			}
		}
		if (DataManager.Instance.SelectedSurvival)
		{
			MapTitle.spriteName = "Survival title";
			MapTitle.MakePixelPerfect();
		}
		else
		{
			MapTitle.spriteName = "Campaign title";
			MapTitle.MakePixelPerfect();
		}
	}

	private IEnumerator SelectAndUnlock()
	{
		for (int i = 0; i < mPanels.Length; i++)
		{
			if (i != DataManager.Instance.MaxLevelUnlocked && mPanels[i].GetComponent<UIPanel>().alpha > 0f)
			{
				UIFadeOutPanel fop = mPanels[i].GetComponent<UIFadeOutPanel>();
				if (fop == null)
				{
					mPanels[i].AddComponent<UIFadeOutPanel>();
				}
				UIFadeInPanel fip = mPanels[i].GetComponent<UIFadeInPanel>();
				if (fip != null)
				{
					NGUITools.Destroy(fip);
				}
			}
		}
		DataManager.Instance.LastLevelPlayed = DataManager.Instance.MaxLevelUnlocked;
		DataManager.Instance.LastSubLevelPlayed = 0;
		DataManager.Instance.LastCheckPoint = 0;
		UIFadeOutPanel fop2 = mPanels[DataManager.Instance.MaxLevelUnlocked].GetComponent<UIFadeOutPanel>();
		if (fop2 != null)
		{
			NGUITools.Destroy(fop2);
		}
		UIFadeInPanel fip2 = mPanels[DataManager.Instance.MaxLevelUnlocked].GetComponent<UIFadeInPanel>();
		if (fip2 == null)
		{
			mPanels[DataManager.Instance.MaxLevelUnlocked].AddComponent<UIFadeInPanel>();
		}
		yield return new WaitForSeconds(0.2f);
		mLocksAnimation[DataManager.Instance.MaxLevelUnlocked].Play("Lock open");
		AudioController.Play("Lock open");
		yield return new WaitForSeconds(0.5f);
		UIFadeInPanel fipLock = LevelLocks[DataManager.Instance.MaxLevelUnlocked].GetComponent<UIFadeInPanel>();
		if (fipLock != null)
		{
			NGUITools.Destroy(fipLock);
		}
		UIFadeOutPanel fopLock = LevelLocks[DataManager.Instance.MaxLevelUnlocked].GetComponent<UIFadeOutPanel>();
		if (fopLock == null)
		{
			LevelLocks[DataManager.Instance.MaxLevelUnlocked].AddComponent<UIFadeOutPanel>();
		}
	}

	public void OnClick(GameObject go)
	{
		int num = 0;
		for (int i = 0; i < LevelSelectors.Length; i++)
		{
			if (go == LevelSelectors[i])
			{
				num = i;
				break;
			}
		}
		if (num == mLastLevelClicked && !(Time.time - mLastTimeClicked[num] > 0.5f))
		{
			return;
		}
		mLastLevelClicked = num;
		mLastTimeClicked[num] = Time.time;
		if (num <= DataManager.Instance.MaxLevelUnlocked)
		{
			DataManager.Instance.LastLevelPlayed = num;
			DataManager.Instance.LastSubLevelPlayed = 0;
			DataManager.Instance.LastCheckPoint = 0;
			ChangeLabel(LevelName, DataManager.Instance.GetLevelName(num));
			AudioController.Play("Button Tap");
			for (int j = 0; j < LevelSelectors.Length; j++)
			{
				if (LevelSelectors[j] != go)
				{
					if (mPanels[j].GetComponent<UIPanel>().alpha > 0f)
					{
						UIFadeInPanel component = mPanels[j].GetComponent<UIFadeInPanel>();
						if (component != null)
						{
							NGUITools.Destroy(component);
						}
						UIFadeOutPanel component2 = mPanels[j].GetComponent<UIFadeOutPanel>();
						if (component2 == null)
						{
							mPanels[j].AddComponent<UIFadeOutPanel>();
						}
					}
				}
				else
				{
					UIFadeOutPanel component3 = mPanels[j].GetComponent<UIFadeOutPanel>();
					if (component3 != null)
					{
						NGUITools.Destroy(component3);
					}
					UIFadeInPanel component4 = mPanels[j].GetComponent<UIFadeInPanel>();
					if (component4 == null)
					{
						mPanels[j].AddComponent<UIFadeInPanel>();
					}
				}
			}
		}
		else
		{
			mLocksAnimation[num].Play("Lock shake");
			AudioController.Play("Lock shake");
		}
	}

	private void ChangeLabel(GameObject go, string newLabel, bool typewritter = true)
	{
		UILabel component = go.GetComponent<UILabel>();
		string text = component.font.WrapText(newLabel, (float)component.lineWidth / component.cachedTransform.localScale.x, component.maxLineCount, false, UIFont.SymbolStyle.None);
		if (text.Equals(component.text))
		{
			return;
		}
		if (typewritter)
		{
			TypewriterEffectWithText component2 = go.GetComponent<TypewriterEffectWithText>();
			if (component2 != null)
			{
				if (!newLabel.Equals(component2.text))
				{
					NGUITools.Destroy(component2);
					component2 = go.AddComponent<TypewriterEffectWithText>();
					component2.text = newLabel;
				}
			}
			else
			{
				component2 = go.AddComponent<TypewriterEffectWithText>();
				component2.text = newLabel;
			}
		}
		else
		{
			TypewriterEffectWithText component3 = go.GetComponent<TypewriterEffectWithText>();
			if (component3 != null)
			{
				NGUITools.Destroy(component3);
			}
			component.text = newLabel;
		}
	}

	private void BackButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Map GUI", "Main menu");
	}

	private void ForwardButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Map GUI", "Warehouse home GUI");
	}
}
