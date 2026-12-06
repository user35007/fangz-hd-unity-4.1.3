using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponShift : Entity
{
	private Animation mWeaponIconUpHiddenContainerAnim;

	private Animation mWeaponIconUpContainerAnim;

	private Animation mWeaponIconMiddleContainerAnim;

	private Animation mWeaponIconDownContainerAnim;

	private Animation mWeaponIconDownHiddenContainerAnim;

	private UISprite mWeaponIconUpHidden;

	private UISprite mWeaponIconUp;

	private UISprite mWeaponIconMiddle;

	private UISprite mWeaponIconDown;

	private UISprite mWeaponIconDownHidden;

	private int mNumberOfWeaponIcons = 5;

	private Animation[] mWeaponIconContainerAnimation;

	private Dictionary<WeaponName, int> mWeaponNameToIndex;

	private UISprite[] mWeaponIcon;

	private Player mPlayer;

	public float DragThreshold = 10f;

	private float mCurrentDragDelta;

	private bool mFlicked;

	private bool mIsSliding;

	private WeaponName mCurrentWeapon;

	public float TimeToEquipWeapon = 0.5f;

	private float mLastTimeShifted;

	private long mActivateWeaponJobId;

	protected override void Awake()
	{
		base.Awake();
		int num = 0;
		for (int i = 0; i < DataManager.Instance.EquippedWeapons.Length; i++)
		{
			if (DataManager.Instance.EquippedWeapons[i] != WeaponName.Nada)
			{
				num++;
			}
		}
		if (num == 1)
		{
			base.gameObject.SetActive(false);
		}
	}

	protected override void Start()
	{
		base.Start();
		mWeaponIconContainerAnimation = new Animation[mNumberOfWeaponIcons];
		for (int i = 0; i < mNumberOfWeaponIcons; i++)
		{
			mWeaponIconContainerAnimation[i] = GameObject.FindGameObjectWithTag("WeaponIconContainer" + i).GetComponent<Animation>();
		}
		mWeaponIcon = new UISprite[mNumberOfWeaponIcons];
		for (int j = 0; j < mNumberOfWeaponIcons; j++)
		{
			mWeaponIcon[j] = GameObject.FindGameObjectWithTag("WeaponIcon" + j).GetComponent<UISprite>();
		}
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mWeaponNameToIndex = new Dictionary<WeaponName, int>();
		RefreshWeaponNameToIndexList();
		mCurrentWeapon = mPlayer.WeaponBeingUsed;
		FillIconList(mCurrentWeapon);
		UIEventListener uIEventListener = UIEventListener.Get(GameObject.FindGameObjectWithTag("WeaponShiftButton"));
		uIEventListener.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uIEventListener.onDrag, new UIEventListener.VectorDelegate(Flick));
		UIEventListener uIEventListener2 = UIEventListener.Get(GameObject.FindGameObjectWithTag("WeaponShiftButton"));
		uIEventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener2.onPress, new UIEventListener.BoolDelegate(FlickEnd));
	}

	private void Flick(GameObject go, Vector2 vec)
	{
		if (!mPlayer.DontAnswerToInput)
		{
			mCurrentDragDelta += vec.y;
			if (mCurrentDragDelta > DragThreshold && !mFlicked)
			{
				mCurrentDragDelta = 0f;
				mFlicked = true;
				Slide(true);
				StopJob(mActivateWeaponJobId);
				mActivateWeaponJobId = StartJob(ActivateWeapon());
			}
			else if (mCurrentDragDelta < 0f - DragThreshold && !mFlicked)
			{
				mCurrentDragDelta = 0f;
				mFlicked = true;
				Slide(false);
				StopJob(mActivateWeaponJobId);
				mActivateWeaponJobId = StartJob(ActivateWeapon());
			}
		}
	}

	private void FlickEnd(GameObject go, bool pressed)
	{
		if (!mPlayer.DontAnswerToInput && !pressed)
		{
			if (mCurrentDragDelta < DragThreshold && mCurrentDragDelta > 0f - DragThreshold)
			{
				Slide(UICamera.lastHit.point.y <= -0.02515477f);
				StopJob(mActivateWeaponJobId);
				mActivateWeaponJobId = StartJob(ActivateWeapon());
			}
			mFlicked = false;
			mCurrentDragDelta = 0f;
		}
	}

	private IEnumerator ActivateWeapon()
	{
		mPlayer.WeaponChanged = true;
		if (mPlayer.IsIdlingOrRunning())
		{
			yield return new WaitForSeconds(TimeToEquipWeapon);
		}
		mPlayer.SwitchWeapon(mCurrentWeapon);
		yield return null;
	}

	public void SetWeaponViewerWeapon(WeaponName weaponName)
	{
	}

	public void SetWeapon(WeaponName weaponName)
	{
		mCurrentWeapon = weaponName;
		FillIconList(weaponName);
	}

	public void GamepadShift(bool up)
	{
		if (mPlayer == null || mPlayer.DontAnswerToInput)
		{
			return;
		}
		Slide(up);
		StopJob(mActivateWeaponJobId);
		mActivateWeaponJobId = StartJob(ActivateWeapon());
	}

	private void RefreshWeaponNameToIndexList()
	{
		mWeaponNameToIndex.Clear();
		for (int i = 0; i < mPlayer.EquippedWeapons.Length; i++)
		{
			mWeaponNameToIndex.Add(mPlayer.EquippedWeapons[i], i);
		}
	}

	private void FillIconList(WeaponName selectedWeapon)
	{
		int num = Mathf.FloorToInt((float)mNumberOfWeaponIcons / 2f);
		mWeaponIcon[num].spriteName = DataManager.Instance.GetWeaponIconString(selectedWeapon);
		mWeaponIcon[num].MakePixelPerfect();
		int num2 = mWeaponNameToIndex[selectedWeapon];
		for (int i = 0; i < num; i++)
		{
			mWeaponIcon[i].spriteName = DataManager.Instance.GetWeaponIconString(mPlayer.EquippedWeapons[GetPositiveIndex(num2 - num + i, mPlayer.EquippedWeapons.Length)]);
			mWeaponIcon[i].MakePixelPerfect();
		}
		for (int j = num + 1; j < mNumberOfWeaponIcons; j++)
		{
			mWeaponIcon[j].spriteName = DataManager.Instance.GetWeaponIconString(mPlayer.EquippedWeapons[GetPositiveIndex(num2 + j - num, mPlayer.EquippedWeapons.Length)]);
			mWeaponIcon[j].MakePixelPerfect();
		}
	}

	private int GetPositiveIndex(int value, int numItems)
	{
		if (value % numItems == 0)
		{
			return 0;
		}
		if (value >= 0)
		{
			return Mathf.Abs(value % numItems);
		}
		return numItems - Mathf.Abs(value % numItems);
	}

	private void Slide(bool Up)
	{
		string animName = "Slide Down";
		if (!Up)
		{
			mCurrentWeapon = mPlayer.EquippedWeapons[GetPositiveIndex(mWeaponNameToIndex[mCurrentWeapon] - 1, mPlayer.EquippedWeapons.Length)];
		}
		else
		{
			mCurrentWeapon = mPlayer.EquippedWeapons[GetPositiveIndex(mWeaponNameToIndex[mCurrentWeapon] + 1, mPlayer.EquippedWeapons.Length)];
			animName = "Slide Up";
		}
		StartJob(SlideCo(animName, Up));
	}

	private IEnumerator SlideCo(string animName, bool Up)
	{
		mIsSliding = true;
		for (int i = 0; i < mWeaponIconContainerAnimation.Length; i++)
		{
			mWeaponIconContainerAnimation[i].Play(animName);
		}
		yield return new WaitForSeconds(mWeaponIconContainerAnimation[0][animName].length / mWeaponIconContainerAnimation[0][animName].speed);
		FillIconList(mCurrentWeapon);
		for (int j = 0; j < mWeaponIconContainerAnimation.Length; j++)
		{
			mWeaponIconContainerAnimation[j].Play("Back to Normal");
		}
		yield return new WaitForSeconds(mWeaponIconContainerAnimation[0]["Back to Normal"].length / mWeaponIconContainerAnimation[0]["Back to Normal"].speed);
		mIsSliding = false;
	}
}
