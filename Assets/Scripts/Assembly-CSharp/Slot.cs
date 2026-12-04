using UnityEngine;

public class Slot : MonoBehaviour
{
	private int mIndexNumber;

	public SlotType SlotType;

	public WeaponName WeaponName;

	public UISprite Icon;

	public GameObject Glow;

	public GameObject OwnedLockIcon;

	public bool OwnedLockIconActive;

	private Color mTransparent;

	private Color mOpaque;

	private bool mGoingUp;

	private UIPanel mUIPanel;

	private Transform mParent;

	public int IndexNumber
	{
		get
		{
			return mIndexNumber;
		}
	}

	private void Awake()
	{
		Glow.active = false;
		Glow.GetComponent<UIWidget>().color = mTransparent;
		OwnedLockIcon.active = OwnedLockIconActive;
		mGoingUp = false;
		mTransparent = new Color(1f, 1f, 1f, 0f);
		mOpaque = new Color(1f, 1f, 1f, 1f);
	}

	private void Start()
	{
		mParent = base.transform.parent;
		mUIPanel = mParent.parent.GetComponent<UIPanel>();
	}

	public void SetWeapon(WeaponName weaponame, int index)
	{
		WeaponName = weaponame;
		mIndexNumber = index;
		Icon.spriteName = DataManager.Instance.GetWeaponIconString(weaponame);
		Icon.MakePixelPerfect();
	}

	public void Highlight()
	{
		mUIPanel.widgetsAreStatic = false;
		if (!Glow.active)
		{
			Glow.active = true;
		}
		mGoingUp = !mGoingUp;
		if (mGoingUp)
		{
			SlotInfo slotInfo = default(SlotInfo);
			slotInfo.pressed = true;
			slotInfo.s = this;
			if (mParent != null)
			{
				Slot[] componentsInChildren = mParent.GetComponentsInChildren<Slot>(true);
				int i = 0;
				for (int num = componentsInChildren.Length; i < num; i++)
				{
					Slot slot = componentsInChildren[i];
					if (slot != this && slot.mParent == mParent)
					{
						slot.Unglow();
					}
				}
			}
		}
		else
		{
			SlotInfo slotInfo2 = default(SlotInfo);
			slotInfo2.pressed = false;
			slotInfo2.s = this;
		}
		TweenColor tweenColor = TweenColor.Begin(Glow, 0.5f, (!mGoingUp) ? mTransparent : mOpaque);
		tweenColor.eventReceiver = base.gameObject;
		tweenColor.callWhenFinished = "FinishedTween";
	}

	public void OnClick()
	{
		mUIPanel.widgetsAreStatic = false;
		if (!Glow.active)
		{
			Glow.active = true;
		}
		mGoingUp = !mGoingUp;
		if (mGoingUp)
		{
			SlotInfo slotInfo = default(SlotInfo);
			slotInfo.pressed = true;
			slotInfo.s = this;
			mParent.SendMessage("SlotClicked", slotInfo, SendMessageOptions.DontRequireReceiver);
			if (mParent != null)
			{
				Slot[] componentsInChildren = mParent.GetComponentsInChildren<Slot>(true);
				int i = 0;
				for (int num = componentsInChildren.Length; i < num; i++)
				{
					Slot slot = componentsInChildren[i];
					if (slot != this && slot.mParent == mParent)
					{
						slot.Unglow();
					}
				}
			}
		}
		else
		{
			SlotInfo slotInfo2 = default(SlotInfo);
			slotInfo2.pressed = false;
			slotInfo2.s = this;
			mParent.SendMessage("SlotClicked", slotInfo2, SendMessageOptions.DontRequireReceiver);
		}
		TweenColor tweenColor = TweenColor.Begin(Glow, 0.5f, (!mGoingUp) ? mTransparent : mOpaque);
		tweenColor.eventReceiver = base.gameObject;
		tweenColor.callWhenFinished = "FinishedTween";
	}

	private void Unglow()
	{
		mGoingUp = false;
		if (Glow.active)
		{
			TweenColor tweenColor = TweenColor.Begin(Glow, 0.5f, (!mGoingUp) ? mTransparent : mOpaque);
			tweenColor.eventReceiver = base.gameObject;
			tweenColor.callWhenFinished = "FinishedTween";
		}
	}

	private void FinishedTween()
	{
		if (!mGoingUp)
		{
			Glow.active = false;
		}
		mUIPanel.widgetsAreStatic = true;
	}
}
