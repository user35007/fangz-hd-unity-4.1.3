using System;
using UnityEngine;

public class CreditsViewController : Entity
{
	public GameObject AlexRibeiro;

	public GameObject ARDust;

	public GameObject BackButton;

	public GameObject ARHead;

	public GameObject AGHead;

	public GameObject GWLogo;

	private bool mHasInitialized;

	private void OnEnable()
	{
		if (!mHasInitialized)
		{
			mHasInitialized = true;
			Transform parent = AlexRibeiro.transform.Find("Root/Everything/LLeg/Foot");
			ARDust.transform.parent = parent;
			UIEventListener uIEventListener = UIEventListener.Get(BackButton);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(BackButtonClick));
			UIEventListener uIEventListener2 = UIEventListener.Get(ARHead);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(ARHeadClick));
			UIEventListener uIEventListener3 = UIEventListener.Get(AGHead);
			uIEventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener3.onClick, new UIEventListener.VoidDelegate(AGHeadClick));
			UIEventListener uIEventListener4 = UIEventListener.Get(GWLogo);
			uIEventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener4.onClick, new UIEventListener.VoidDelegate(GWLogoClick));
		}
	}

	private void BackButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Credits", "Main menu");
	}

	private void ARHeadClick(GameObject go)
	{
	}

	private void AGHeadClick(GameObject go)
	{
	}

	private void GWLogoClick(GameObject go)
	{
	}
}
