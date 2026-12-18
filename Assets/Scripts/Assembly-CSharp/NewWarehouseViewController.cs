using System;
using System.Collections;
using UnityEngine;

public class NewWarehouseViewController : Entity, IGUI
{
	public GameObject BackButton;

	public GameObject GoButton;

	public GameObject LoadingUIIn;

	public GameObject MessageBox;

	public EquippedWeaponSlot[] EquippedWeaponSlots;

	public StoreWeapon[] mStoreWeapons;

	public int CurrentlySelectedSlot;

	public UIDraggableCamera StoreItemsDraggableCamera;

	public GameObject WeaponStoreGrid;

	private UIGrid mGrid;

	public GameObject StoreWeaponPrefab;

	public GameObject StoreAmmoPrefab;

	public UILabel CoinsAvailableLabel;

	public UILabel XPPointsAvailableLabel;

	public GameObject StoreCamera;

	private int mObjectCounter = 4;

	private bool mIsReady;

	public bool IsReady()
	{
		return mIsReady;
	}

	public bool CanBeDisabled()
	{
		return false;
	}

	public void OnEnableCallback()
	{
		if (!DataManager.Instance.ShowedWarehouseDialogBox && DataManager.Instance.PlayedTutorial)
		{
			MessageBox.SetActive(true);
			MessageBox.GetComponent<MessageBox>().Show();
			DataManager.Instance.ShowedWarehouseDialogBox = true;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mGrid = WeaponStoreGrid.GetComponent<UIGrid>();
		DataManager instance = DataManager.Instance;
		instance.XPPointsAvailableChangedCallbacks = (Action)Delegate.Combine(instance.XPPointsAvailableChangedCallbacks, new Action(UpdateXP));
		DataManager instance2 = DataManager.Instance;
		instance2.CoinsChangedCallbacks = (Action)Delegate.Combine(instance2.CoinsChangedCallbacks, new Action(UpdateCoins));
		DataManager instance3 = DataManager.Instance;
		instance3.EquippedWeaponsChangedCallbacks = (Action)Delegate.Combine(instance3.EquippedWeaponsChangedCallbacks, new Action(UpdateEquippedWeapons));
		DataManager instance4 = DataManager.Instance;
		instance4.EquippedWeaponsChangedCallbacks = (Action)Delegate.Combine(instance4.EquippedWeaponsChangedCallbacks, new Action(UpdateStoreWeaponsEquipButton));
		UIEventListener uIEventListener = UIEventListener.Get(BackButton);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(BackButtonClick));
		UIEventListener uIEventListener2 = UIEventListener.Get(GoButton);
		uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(GoButtonClick));
		mStoreWeapons = GetComponentsInChildren<StoreWeapon>();
		FitWeaponPrices();
	}

	// A focused card scales its contents up by 5% about its centre, which pushes
	// the right-hand price column against the store frame and cuts the last
	// digit off a five-digit price. Nudge every weapon price column left (the
	// coin and the stat icons move with it) so the focused row still fits at
	// 16:9 and 4:3.
	private void FitWeaponPrices()
	{
		Vector3 offset = new Vector3(-18f, 0f, 0f);
		StoreWeapon[] weapons = GetComponentsInChildren<StoreWeapon>(true);
		foreach (StoreWeapon weapon in weapons)
		{
			if (weapon.WeaponPriceContainer != null)
			{
				weapon.WeaponPriceContainer.transform.localPosition += offset;
			}
		}
	}

	public new IEnumerator Start()
	{
		UpdateEquippedWeapons();
		HightlightWeaponBeingUsed();
		UpdateCoins();
		UpdateXP();
		yield return null;
		mIsReady = true;
		StoreCamera.GetComponent<UIDraggableCamera>().Scroll(5f);
		yield return null;
	}

	private void PutWeaponInGrid(WeaponName weapon, bool transparent)
	{
		GameObject gameObject = NGUITools.AddChild(WeaponStoreGrid, StoreWeaponPrefab);
		gameObject.transform.localScale = new Vector3(0.87f, 0.87f, 0.87f);
		gameObject.name = mObjectCounter.ToString("D2") + gameObject.name;
		mObjectCounter++;
	}

	private void PutAmmoInGrid(WeaponName weapon, bool transparent)
	{
		GameObject gameObject = NGUITools.AddChild(WeaponStoreGrid, StoreAmmoPrefab);
		gameObject.transform.localScale = new Vector3(0.87f, 0.87f, 0.87f);
		gameObject.name = mObjectCounter.ToString("D2") + gameObject.name;
		mObjectCounter++;
	}

	private void UpdateEquippedWeapons()
	{
		// A saved profile may list more equipped weapons than this scene has
		// visible slots, so only the slots that exist are filled. Extra saved
		// weapons beyond the five visible slots are ignored rather than
		// crashing the warehouse screen.
		int count = Mathf.Min(DataManager.Instance.EquippedWeapons.Length, EquippedWeaponSlots.Length);
		for (int i = 0; i < count; i++)
		{
			EquippedWeaponSlots[i].SetWeapon(DataManager.Instance.EquippedWeapons[i]);
		}
		for (int j = count; j < EquippedWeaponSlots.Length; j++)
		{
			EquippedWeaponSlots[j].SetWeapon(WeaponName.Nada);
		}
	}

	private void UpdateStoreWeaponsEquipButton()
	{
		for (int i = 0; i < mStoreWeapons.Length; i++)
		{
			mStoreWeapons[i].UpdateEquipUnequipButton();
		}
	}

	private void HightlightWeaponBeingUsed()
	{
		bool flag = false;
		for (int i = 0; i < EquippedWeaponSlots.Length; i++)
		{
			if (EquippedWeaponSlots[i].WeaponName == DataManager.Instance.WeaponBeingUsed)
			{
				DataManager.Instance.CurrentlySelectedEquippedWeaponIndex = EquippedWeaponSlots[i].Index;
				EquippedWeaponSlots[i].Highlight();
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			EquippedWeaponSlots[0].Highlight();
		}
	}

	private void HightlightFirstEquippedWeaponsSlot()
	{
		EquippedWeaponSlots[0].Highlight();
	}

	private void UpdateXP()
	{
		XPPointsAvailableLabel.text = DataManager.Instance.XPPointsAvailable.ToString("D2");
	}

	private void UpdateCoins()
	{
		CoinsAvailableLabel.text = DataManager.Instance.NumberOfCoins.ToString("D6");
	}

	private void BackButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Warehouse home GUI", "Map GUI");
	}

	private void GoButtonClick(GameObject go)
	{
		ActivateControls(false);
		LoadingUIIn.GetComponent<FadeScreen>().AlphaSpeed = 1f;
		LoadingUIIn.SetActive(true);
		StartJob(SoundSwitch.FadeSoundCo(1.5f), true, true, false);
		StopAllJobs();
		StartJob(LoadLevel());
	}

	public void ActivateControls(bool activate)
	{
		Collider[] componentsInChildren = base.gameObject.GetComponentsInChildren<Collider>();
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			collider.enabled = activate;
		}
	}

	private IEnumerator LoadLevel()
	{
		int level = DataManager.Instance.LastLevelPlayed;
		int sublevel = DataManager.Instance.LastSubLevelPlayed;
		yield return new WaitForSeconds(1.6f);
		DataManager.Instance.SaveGame();
		if (DataManager.Instance.SelectedSurvival)
		{
			God.Instance.LoadLevel("slevel" + level + ".0");
			yield break;
		}
		God.Instance.LoadLevel("level" + level + "." + sublevel);
	}
}
