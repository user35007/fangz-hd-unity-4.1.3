using System;
using UnityEngine;

public class EquippedWeaponSlot : MonoBehaviour
{
	public EquippedWeaponSlotType SlotType;

	public int Index;

	public WeaponName WeaponName;

	public UISprite Icon;

	public GameObject Glow;

	public GameObject SpeedIcon;

	public GameObject StaminaIcon;

	public int MinStamina;

	public int MinSpeed;

	private Color mTransparent;

	private Color mOpaque;

	private bool mGoingUp;

	private UIPanel mUIPanel;

	private Transform mParent;

	private void Awake()
	{
		Glow.SetActive(false);
		Glow.GetComponent<UIWidget>().color = mTransparent;
		mGoingUp = false;
		mTransparent = new Color(1f, 1f, 1f, 0f);
		mOpaque = new Color(1f, 1f, 1f, 1f);
		mParent = base.transform.parent;
		mUIPanel = mParent.GetComponent<UIPanel>();
		DataManager instance = DataManager.Instance;
		instance.StaminaLevelCallbacks = (Action)Delegate.Combine(instance.StaminaLevelCallbacks, new Action(StaminaSpeedChange));
		DataManager instance2 = DataManager.Instance;
		instance2.SpeedLevelCallbacks = (Action)Delegate.Combine(instance2.SpeedLevelCallbacks, new Action(StaminaSpeedChange));
	}

	public void SetWeapon(WeaponName weaponame)
	{
		WeaponName = weaponame;
		if (WeaponName != WeaponName.Nada)
		{
			Icon.spriteName = DataManager.Instance.GetWeaponIconString(weaponame);
		}
		else
		{
			Icon.spriteName = "Weapon slot";
		}
		if (DataManager.Instance.PlayerStaminaLevel >= MinStamina && DataManager.Instance.PlayerSpeedLevel >= MinSpeed && Icon.color.a <= 1f)
		{
			Icon.color = new Color(1f, 1f, 1f, 1f);
			if (StaminaIcon != null)
			{
				FadeOutPanel(StaminaIcon.GetComponent<UIPanel>());
			}
			if (SpeedIcon != null)
			{
				FadeOutPanel(SpeedIcon.GetComponent<UIPanel>());
			}
		}
		else if (DataManager.Instance.PlayerStaminaLevel >= MinStamina && Icon.color.a < 1f)
		{
			if (StaminaIcon != null)
			{
				FadeOutPanel(StaminaIcon.GetComponent<UIPanel>());
			}
		}
		else if (DataManager.Instance.PlayerSpeedLevel >= MinSpeed && Icon.color.a < 1f && SpeedIcon != null)
		{
			FadeOutPanel(SpeedIcon.GetComponent<UIPanel>());
		}
	}

	private void FadeOutPanel(UIPanel panel)
	{
		if (!(panel == null))
		{
			panel.widgetsAreStatic = false;
			UIFadeOutPanel component = panel.GetComponent<UIFadeOutPanel>();
			if (component == null)
			{
				component = panel.gameObject.AddComponent<UIFadeOutPanel>();
				component.InactivateGameObject = true;
			}
		}
	}

	public void Highlight()
	{
		mUIPanel.widgetsAreStatic = false;
		if (!Glow.activeSelf)
		{
			Glow.SetActive(true);
		}
		mGoingUp = !mGoingUp;
		if (mGoingUp)
		{
			EquippedWeaponSlotInfo equippedWeaponSlotInfo = default(EquippedWeaponSlotInfo);
			equippedWeaponSlotInfo.pressed = true;
			equippedWeaponSlotInfo.s = this;
			if (mParent != null)
			{
				EquippedWeaponSlot[] componentsInChildren = mParent.GetComponentsInChildren<EquippedWeaponSlot>(true);
				int i = 0;
				for (int num = componentsInChildren.Length; i < num; i++)
				{
					EquippedWeaponSlot equippedWeaponSlot = componentsInChildren[i];
					if (equippedWeaponSlot != this && equippedWeaponSlot.mParent == mParent)
					{
						equippedWeaponSlot.Unglow();
					}
				}
			}
		}
		else
		{
			EquippedWeaponSlotInfo equippedWeaponSlotInfo2 = default(EquippedWeaponSlotInfo);
			equippedWeaponSlotInfo2.pressed = false;
			equippedWeaponSlotInfo2.s = this;
		}
		TweenColor tweenColor = TweenColor.Begin(Glow, 0.25f, (!mGoingUp) ? mTransparent : mOpaque);
		tweenColor.eventReceiver = base.gameObject;
		tweenColor.callWhenFinished = "FinishedTween";
	}

	public void OnClick()
	{
		DataManager.Instance.WeaponBeingUsed = WeaponName;
		AudioController.Play("Button Tap");
		if (DataManager.Instance.PlayerStaminaLevel < MinStamina || DataManager.Instance.PlayerSpeedLevel < MinSpeed)
		{
			return;
		}
		DataManager.Instance.CurrentlySelectedEquippedWeaponIndex = Index;
		mUIPanel.widgetsAreStatic = false;
		if (!Glow.activeSelf)
		{
			Glow.SetActive(true);
		}
		if (mGoingUp)
		{
			return;
		}
		mGoingUp = true;
		EquippedWeaponSlotInfo equippedWeaponSlotInfo = default(EquippedWeaponSlotInfo);
		equippedWeaponSlotInfo.pressed = true;
		equippedWeaponSlotInfo.s = this;
		mParent.SendMessage("SlotClicked", equippedWeaponSlotInfo, SendMessageOptions.DontRequireReceiver);
		if (mParent != null)
		{
			EquippedWeaponSlot[] componentsInChildren = mParent.GetComponentsInChildren<EquippedWeaponSlot>(true);
			int i = 0;
			for (int num = componentsInChildren.Length; i < num; i++)
			{
				EquippedWeaponSlot equippedWeaponSlot = componentsInChildren[i];
				if (equippedWeaponSlot != this && equippedWeaponSlot.mParent == mParent)
				{
					equippedWeaponSlot.Unglow();
				}
			}
		}
		TweenColor tweenColor = TweenColor.Begin(Glow, 0.25f, mOpaque);
		tweenColor.eventReceiver = base.gameObject;
		tweenColor.callWhenFinished = "FinishedTween";
	}

	private void Unglow()
	{
		mGoingUp = false;
		if (Glow.activeSelf)
		{
			TweenColor tweenColor = TweenColor.Begin(Glow, 0.25f, mTransparent);
			tweenColor.eventReceiver = base.gameObject;
			tweenColor.callWhenFinished = "FinishedTween";
		}
	}

	private void FinishedTween()
	{
		if (!mGoingUp)
		{
			Glow.SetActive(false);
		}
		mUIPanel.widgetsAreStatic = true;
	}

	private void StaminaSpeedChange()
	{
		if (DataManager.Instance.PlayerStaminaLevel >= MinStamina && DataManager.Instance.PlayerSpeedLevel >= MinSpeed && Icon.color.a < 1f)
		{
			DataManager.Instance.EquipWeapon(WeaponName.Nada, Index);
		}
		else if (DataManager.Instance.PlayerStaminaLevel >= MinStamina && Icon.color.a < 1f)
		{
			if (StaminaIcon != null)
			{
				FadeOutPanel(StaminaIcon.GetComponent<UIPanel>());
			}
		}
		else if (DataManager.Instance.PlayerSpeedLevel >= MinSpeed && Icon.color.a < 1f && SpeedIcon != null)
		{
			FadeOutPanel(SpeedIcon.GetComponent<UIPanel>());
		}
	}
}
