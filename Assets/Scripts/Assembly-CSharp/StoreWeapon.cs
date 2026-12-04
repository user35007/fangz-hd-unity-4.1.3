using System;
using System.Collections;
using UnityEngine;

public class StoreWeapon : MonoBehaviour
{
	public GameObject BuyUpgradeButton;

	public GameObject BuyUpgradeButtonLabel;

	public GameObject EquipUnequipButton;

	public GameObject EquipUnequipButtonLabel;

	public GameObject WeaponNameLabel;

	public GameObject WeaponDescLabel;

	public GameObject WeaponPriceContainer;

	public GameObject WeaponPriceLabel;

	public UISprite WeaponIconSprite;

	public UISprite Background;

	public GameObject[] Level;

	public GameObject StatsPanel;

	public GameObject StatsSpeed;

	public GameObject StatsStrength;

	public GameObject StatsFirepower;

	public UILabel SpeedLabel;

	public UILabel StrengthLabel;

	public UILabel FirepowerLabel;

	public WeaponName StoreWeaponName;

	public UIDraggableCamera DraggableCamera;

	public bool Transparent;

	private WeaponName mWeaponName;

	private void Awake()
	{
		UIEventListener uIEventListener = UIEventListener.Get(BuyUpgradeButton);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(BuyUpgradeButtonPress));
		UIEventListener uIEventListener2 = UIEventListener.Get(EquipUnequipButton);
		uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(EquipUnequipButtonPress));
		SetWeapon(StoreWeaponName);
	}

	public void SetWeapon(WeaponName weaponName)
	{
		mWeaponName = weaponName;
		WeaponNameLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(weaponName).NameTextual;
		if (DataManager.Instance.IsWeaponOwned(weaponName))
		{
			if (DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel < 5)
			{
				WeaponDescLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(mWeaponName).Description[DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel];
			}
			else
			{
				WeaponDescLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(mWeaponName).Description[0];
			}
		}
		else
		{
			WeaponDescLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(mWeaponName).Description[DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel - 1];
		}
		if (DataManager.Instance.IsWeaponOwned(weaponName))
		{
			if (DataManager.Instance.GetWeapon(weaponName).CurrentLevel < 5)
			{
				WeaponPriceLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(weaponName).Price[DataManager.Instance.GetWeapon(weaponName).CurrentLevel].ToString("D5");
			}
			else
			{
				WeaponPriceLabel.GetComponent<UILabel>().text = "00000";
				WeaponPriceContainer.SetActive(false);
			}
		}
		else
		{
			WeaponPriceLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(weaponName).Price[DataManager.Instance.GetWeapon(weaponName).CurrentLevel - 1].ToString("D5");
		}
		WeaponIconSprite.spriteName = DataManager.Instance.GetWeaponIconString(weaponName);
		WeaponIconSprite.MakePixelPerfect();
		if (Transparent)
		{
			Background.color = new Color(1f, 1f, 1f, 0.3333f);
		}
		BuyUpgradeButton.GetComponent<UIDragCamera>().draggableCamera = DraggableCamera;
		EquipUnequipButton.GetComponent<UIDragCamera>().draggableCamera = DraggableCamera;
		SetLevel(DataManager.Instance.GetWeapon(weaponName).CurrentLevel);
		SetBuyUpgradeButton();
		SetEquipUnequipButton();
	}

	private void UpdateWeapon()
	{
		if (DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel < 5)
		{
			TypewriteLabel(WeaponDescLabel, DataManager.Instance.GetWeapon(mWeaponName).Description[DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel]);
		}
		else
		{
			TypewriteLabel(WeaponDescLabel, DataManager.Instance.GetWeapon(mWeaponName).Description[0]);
		}
		if (DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel < 5)
		{
			TypewriteLabel(WeaponPriceLabel, DataManager.Instance.GetWeapon(mWeaponName).Price[DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel].ToString("D5"));
			return;
		}
		WeaponPriceLabel.GetComponent<UILabel>().text = "00000";
		WeaponPriceContainer.SetActive(false);
	}

	private void SetBuyUpgradeButton()
	{
		if (DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			BuyUpgradeButtonLabel.GetComponent<UILabel>().text = "UPGRADE";
		}
		else
		{
			BuyUpgradeButtonLabel.GetComponent<UILabel>().text = "BUY";
		}
		if (DataManager.Instance.PlayerSpeedLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed || DataManager.Instance.PlayerStrengthLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength || DataManager.Instance.PlayerFirepowerLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower)
		{
			BuyUpgradeButton.SetActive(false);
			StatsPanel.SetActive(true);
			float num = 100f;
			if (DataManager.Instance.PlayerSpeedLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed)
			{
				StatsSpeed.SetActive(true);
				SpeedLabel.text = DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed.ToString("D1");
				Vector3 localPosition = StatsSpeed.transform.localPosition;
				StatsSpeed.transform.localPosition = new Vector3(localPosition.x, num, localPosition.z);
				num -= 80f;
			}
			else
			{
				StatsSpeed.SetActive(false);
			}
			if (DataManager.Instance.PlayerStrengthLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength)
			{
				Vector3 localPosition2 = StatsStrength.transform.localPosition;
				StatsStrength.transform.localPosition = new Vector3(localPosition2.x, num, localPosition2.z);
				num -= 80f;
				StatsStrength.SetActive(true);
				StrengthLabel.text = DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength.ToString("D1");
			}
			else
			{
				StatsStrength.SetActive(false);
			}
			if (DataManager.Instance.PlayerFirepowerLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower)
			{
				Vector3 localPosition3 = StatsFirepower.transform.localPosition;
				StatsFirepower.transform.localPosition = new Vector3(localPosition3.x, num, localPosition3.z);
				num -= 80f;
				StatsFirepower.SetActive(true);
				FirepowerLabel.text = DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower.ToString("D1");
			}
			else
			{
				StatsFirepower.SetActive(false);
			}
		}
		else
		{
			if (!BuyUpgradeButton.activeSelf)
			{
				StartCoroutine(ActivateBuyButton());
			}
			if (StatsPanel.activeSelf)
			{
				StatsPanel.SetActive(false);
			}
		}
		if (DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel == 5)
		{
			BuyUpgradeButton.SetActive(false);
		}
	}

	private void SetEquipUnequipButton()
	{
		if (DataManager.Instance.IsWeaponOwned(mWeaponName) && !DataManager.Instance.IsWeaponEquipped(mWeaponName))
		{
			EquipUnequipButtonLabel.GetComponent<UILabel>().text = "EQUIP";
		}
		else if (DataManager.Instance.IsWeaponOwned(mWeaponName) && DataManager.Instance.IsWeaponEquipped(mWeaponName))
		{
			EquipUnequipButtonLabel.GetComponent<UILabel>().text = "UNEQUIP";
		}
		if (!DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			EquipUnequipButton.SetActive(false);
		}
		else if (DataManager.Instance.PlayerSpeedLevel >= DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed && DataManager.Instance.PlayerStrengthLevel >= DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength && DataManager.Instance.PlayerFirepowerLevel >= DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower)
		{
			StartCoroutine(ActivateEquipButton());
		}
	}

	private IEnumerator ActivateEquipButton()
	{
		EquipUnequipButton.transform.parent.GetComponent<UIPanel>().widgetsAreStatic = false;
		yield return null;
		EquipUnequipButton.SetActive(true);
		yield return null;
		EquipUnequipButton.transform.parent.GetComponent<UIPanel>().widgetsAreStatic = true;
	}

	public void UpdateBuyUpgradeButton()
	{
		if (DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			TypewriteLabel(BuyUpgradeButtonLabel, "UPGRADE");
		}
		else
		{
			TypewriteLabel(BuyUpgradeButtonLabel, "BUY");
		}
		if (DataManager.Instance.PlayerSpeedLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed || DataManager.Instance.PlayerStrengthLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength || DataManager.Instance.PlayerFirepowerLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower)
		{
			BuyUpgradeButton.SetActive(false);
			StatsPanel.SetActive(true);
			float num = 100f;
			if (DataManager.Instance.PlayerSpeedLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed)
			{
				StatsSpeed.SetActive(true);
				SpeedLabel.text = DataManager.Instance.GetWeapon(mWeaponName).RequiredSpeed.ToString("D1");
				Vector3 localPosition = StatsSpeed.transform.localPosition;
				StatsSpeed.transform.localPosition = new Vector3(localPosition.x, num, localPosition.z);
				num -= 80f;
			}
			else
			{
				StatsSpeed.SetActive(false);
			}
			if (DataManager.Instance.PlayerStrengthLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength)
			{
				Vector3 localPosition2 = StatsStrength.transform.localPosition;
				StatsStrength.transform.localPosition = new Vector3(localPosition2.x, num, localPosition2.z);
				num -= 80f;
				StatsStrength.SetActive(true);
				StrengthLabel.text = DataManager.Instance.GetWeapon(mWeaponName).RequiredStrength.ToString("D1");
			}
			else
			{
				StatsStrength.SetActive(false);
			}
			if (DataManager.Instance.PlayerFirepowerLevel < DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower)
			{
				Vector3 localPosition3 = StatsFirepower.transform.localPosition;
				StatsFirepower.transform.localPosition = new Vector3(localPosition3.x, num, localPosition3.z);
				num -= 80f;
				StatsFirepower.SetActive(true);
				FirepowerLabel.text = DataManager.Instance.GetWeapon(mWeaponName).RequiredFirepower.ToString("D1");
			}
			else
			{
				StatsFirepower.SetActive(false);
			}
		}
		else
		{
			if (!BuyUpgradeButton.activeSelf)
			{
				StartCoroutine(ActivateBuyButton());
			}
			if (StatsPanel.activeSelf)
			{
				StatsPanel.SetActive(false);
			}
		}
		if (DataManager.Instance.GetWeapon(mWeaponName).CurrentLevel >= 5)
		{
			BuyUpgradeButton.SetActive(false);
		}
	}

	private IEnumerator ActivateBuyButton()
	{
		BuyUpgradeButton.transform.parent.GetComponent<UIPanel>().widgetsAreStatic = false;
		yield return null;
		BuyUpgradeButton.SetActive(true);
		yield return null;
		BuyUpgradeButton.transform.parent.GetComponent<UIPanel>().widgetsAreStatic = true;
	}

	public void UpdateEquipUnequipButton()
	{
		if (DataManager.Instance.IsWeaponOwned(mWeaponName) && !DataManager.Instance.IsWeaponEquipped(mWeaponName))
		{
			TypewriteLabel(EquipUnequipButtonLabel, "EQUIP");
		}
		else if (DataManager.Instance.IsWeaponOwned(mWeaponName) && DataManager.Instance.IsWeaponEquipped(mWeaponName))
		{
			TypewriteLabel(EquipUnequipButtonLabel, "UNEQUIP");
		}
	}

	private void SetLevel(int level)
	{
		for (int i = 0; i < level; i++)
		{
			Level[i].SetActive(true);
		}
		if (level < 5)
		{
			for (int j = level; j < 5; j++)
			{
				Level[j].SetActive(false);
			}
		}
	}

	private void TypewriteLabel(GameObject go, string newLabel)
	{
		UILabel component = go.GetComponent<UILabel>();
		string text = component.font.WrapText(newLabel, (float)component.lineWidth / component.cachedTransform.localScale.x, component.maxLineCount, false, UIFont.SymbolStyle.None);
		if (text.Equals(component.text))
		{
			return;
		}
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

	private void BuyUpgradeButtonPress(GameObject go)
	{
		InventoryWeapon weapon = DataManager.Instance.GetWeapon(mWeaponName);
		if (!weapon.Owned)
		{
			if (DataManager.Instance.NumberOfCoins >= weapon.Price[weapon.CurrentLevel - 1])
			{
				weapon.Owned = true;
				DataManager.Instance.NumberOfCoins -= weapon.Price[weapon.CurrentLevel - 1];
				if (weapon.WType != WeaponType.Melee)
				{
					weapon.CurrentAmmo = weapon.MaxAmountOfAmmo[0];
				}
				SetEquipUnequipButton();
				UpdateWeapon();
				UpdateBuyUpgradeButton();
				if (DataManager.Instance.WeaponInventoryChanged != null)
				{
					DataManager.Instance.WeaponInventoryChanged();
				}
			}
			return;
		}
		int num = weapon.CurrentLevel;
		if (num < 0)
		{
			num = 0;
		}
		else if (num > 4)
		{
			num = 4;
		}
		if (DataManager.Instance.NumberOfCoins >= weapon.Price[num])
		{
			DataManager.Instance.NumberOfCoins -= weapon.Price[num];
			weapon.CurrentLevel = Mathf.Min(weapon.CurrentLevel + 1, 5);
			SetLevel(weapon.CurrentLevel);
			UpdateWeapon();
			UpdateBuyUpgradeButton();
			if (DataManager.Instance.WeaponInventoryChanged != null)
			{
				DataManager.Instance.WeaponInventoryChanged();
			}
		}
	}

	private void EquipUnequipButtonPress(GameObject go)
	{
		if (DataManager.Instance.IsWeaponOwned(mWeaponName) && !DataManager.Instance.IsWeaponEquipped(mWeaponName))
		{
			DataManager.Instance.WeaponBeingUsed = mWeaponName;
			DataManager.Instance.EquipWeapon(mWeaponName, DataManager.Instance.CurrentlySelectedEquippedWeaponIndex);
		}
		else if (DataManager.Instance.IsWeaponOwned(mWeaponName) && DataManager.Instance.IsWeaponEquipped(mWeaponName))
		{
			DataManager.Instance.UnequipWeapon(mWeaponName);
		}
	}
}
