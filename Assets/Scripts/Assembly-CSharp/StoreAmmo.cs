using System;
using UnityEngine;

public class StoreAmmo : MonoBehaviour
{
	public GameObject BuyButton;

	public GameObject WeaponNameLabel;

	public GameObject WeaponDescLabel;

	public GameObject WeaponPriceContainer;

	public GameObject WeaponPriceLabel;

	public UISprite WeaponIconSprite;

	public UISprite Background;

	public UILabel AmmoAmmount;

	public WeaponName StoreWeaponName;

	public UIDraggableCamera DraggableCamera;

	public bool Transparent;

	private WeaponName mWeaponName;

	private void Awake()
	{
		UIEventListener uIEventListener = UIEventListener.Get(BuyButton);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(BuyUpgradeButtonPress));
		DataManager instance = DataManager.Instance;
		instance.AmmoLevelListener = (DataManager.AmmoLevelChange)Delegate.Combine(instance.AmmoLevelListener, new DataManager.AmmoLevelChange(AmmoLevelChanged));
		DataManager instance2 = DataManager.Instance;
		instance2.WeaponInventoryChanged = (Action)Delegate.Combine(instance2.WeaponInventoryChanged, new Action(WeaponInventoryChanged));
		SetWeapon(StoreWeaponName);
	}

	public void SetWeapon(WeaponName weaponName)
	{
		mWeaponName = weaponName;
		if (weaponName != WeaponName.Bird && weaponName != WeaponName.Bowl && weaponName != WeaponName.Chainsaw && weaponName != WeaponName.Flamethrower)
		{
			WeaponNameLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(weaponName).NameTextual + " AMMO";
		}
		else
		{
			switch (weaponName)
			{
			case WeaponName.Bowl:
				WeaponNameLabel.GetComponent<UILabel>().text = "BEANS";
				break;
			case WeaponName.Bird:
				WeaponNameLabel.GetComponent<UILabel>().text = "BIRD FOOD";
				break;
			case WeaponName.Chainsaw:
				WeaponNameLabel.GetComponent<UILabel>().text = "CHAINSAW FUEL";
				break;
			case WeaponName.Flamethrower:
				WeaponNameLabel.GetComponent<UILabel>().text = "FLAMETHROWER FUEL";
				break;
			}
		}
		if (DataManager.Instance.IsWeaponOwned(weaponName))
		{
			WeaponDescLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(mWeaponName).MaxAmountOfAmmo[0] + " round ammo pack. You'll only be charged for the exact ammount you purchase.";
		}
		else if (weaponName != WeaponName.Bird && weaponName != WeaponName.Bowl)
		{
			WeaponDescLabel.GetComponent<UILabel>().text = "You need to have a " + DataManager.Instance.GetWeapon(weaponName).NameTextual.ToLower() + " to be able to purchase ammo for it.";
		}
		else
		{
			switch (weaponName)
			{
			case WeaponName.Bowl:
				WeaponDescLabel.GetComponent<UILabel>().text = "You need to buy a bowl before you're able to purchase beans.";
				break;
			case WeaponName.Bird:
				WeaponDescLabel.GetComponent<UILabel>().text = "You need to get a bird before you're able to buy bird food.";
				break;
			}
		}
		if (DataManager.Instance.IsWeaponOwned(weaponName))
		{
			WeaponPriceLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(weaponName).AmmoPrice.ToString("D5");
			WeaponPriceContainer.SetActive(true);
		}
		else
		{
			WeaponPriceContainer.SetActive(false);
		}
		if (DataManager.Instance.IsWeaponOwned(weaponName))
		{
			BuyButton.SetActive(true);
		}
		else
		{
			BuyButton.SetActive(false);
		}
		if (DataManager.Instance.IsWeaponOwned(weaponName))
		{
			AmmoAmmount.gameObject.SetActive(true);
			InventoryWeapon weapon = DataManager.Instance.GetWeapon(mWeaponName);
			AmmoAmmount.text = weapon.CurrentAmmo + "/" + weapon.MaxAmountOfAmmo[weapon.CurrentLevel - 1];
		}
		else
		{
			AmmoAmmount.gameObject.SetActive(false);
		}
		if (mWeaponName != WeaponName.Bowl && mWeaponName != WeaponName.Bird && mWeaponName != WeaponName.Chainsaw)
		{
			WeaponIconSprite.spriteName = DataManager.Instance.GetAmmoIconString(weaponName);
		}
		else if (mWeaponName == WeaponName.Bird)
		{
			WeaponIconSprite.spriteName = "Bird food icon";
		}
		else if (mWeaponName == WeaponName.Bowl)
		{
			WeaponIconSprite.spriteName = "Beans icon";
		}
		else if (mWeaponName == WeaponName.Chainsaw)
		{
			WeaponIconSprite.spriteName = "Flamethrower ammo icon";
		}
		WeaponIconSprite.MakePixelPerfect();
		if (Transparent)
		{
			Background.color = new Color(1f, 1f, 1f, 0.3333f);
		}
		BuyButton.GetComponent<UIDragCamera>().draggableCamera = DraggableCamera;
	}

	private void UpdateWeapon()
	{
		if (mWeaponName != WeaponName.Bird && mWeaponName != WeaponName.Bowl)
		{
			WeaponNameLabel.GetComponent<UILabel>().text = DataManager.Instance.GetWeapon(mWeaponName).NameTextual + " AMMO";
		}
		else if (mWeaponName == WeaponName.Bowl)
		{
			WeaponNameLabel.GetComponent<UILabel>().text = "BEANS";
		}
		else if (mWeaponName == WeaponName.Bird)
		{
			WeaponNameLabel.GetComponent<UILabel>().text = "BIRD FOOD";
		}
		if (DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			TypewriteLabel(WeaponDescLabel, DataManager.Instance.GetWeapon(mWeaponName).MaxAmountOfAmmo[0] + " round ammo pack. You'll only be charged for the exact ammount you purchase.");
		}
		else if (mWeaponName != WeaponName.Bird && mWeaponName != WeaponName.Bowl && mWeaponName != WeaponName.Flamethrower && mWeaponName != WeaponName.Chainsaw)
		{
			TypewriteLabel(WeaponDescLabel, "You need to have a " + DataManager.Instance.GetWeapon(mWeaponName).NameTextual.ToLower() + " to be able to purchase ammo for it.");
		}
		else if (mWeaponName == WeaponName.Bowl)
		{
			TypewriteLabel(WeaponDescLabel, "You need to buy a bowl before you're able to purchase beans.");
		}
		else if (mWeaponName == WeaponName.Bird)
		{
			TypewriteLabel(WeaponDescLabel, "You need to get a bird before you're able to buy bird food.");
		}
		else if (mWeaponName == WeaponName.Flamethrower || mWeaponName == WeaponName.Chainsaw)
		{
			TypewriteLabel(WeaponDescLabel, "You need to have a " + DataManager.Instance.GetWeapon(mWeaponName).NameTextual.ToLower() + " to be able to purchase fuel for it.");
		}
		if (DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			TypewriteLabel(WeaponPriceLabel, DataManager.Instance.GetWeapon(mWeaponName).AmmoPrice.ToString("D5"));
			WeaponPriceContainer.SetActive(true);
		}
		else
		{
			WeaponPriceContainer.SetActive(false);
		}
		if (DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			BuyButton.SetActive(true);
		}
		else
		{
			BuyButton.SetActive(false);
		}
		if (DataManager.Instance.IsWeaponOwned(mWeaponName))
		{
			AmmoAmmount.gameObject.SetActive(true);
			InventoryWeapon weapon = DataManager.Instance.GetWeapon(mWeaponName);
			AmmoAmmount.text = weapon.CurrentAmmo + "/" + weapon.MaxAmountOfAmmo[weapon.CurrentLevel - 1];
		}
		else
		{
			AmmoAmmount.gameObject.SetActive(false);
		}
	}

	private void UpdateEquipUnequipButton()
	{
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
		int num = (int)((float)DataManager.Instance.NumberOfCoins / ((float)weapon.AmmoPrice / (float)weapon.MaxAmountOfAmmo[0]));
		if (num > weapon.MaxAmountOfAmmo[weapon.CurrentLevel - 1] - weapon.CurrentAmmo)
		{
			num = weapon.MaxAmountOfAmmo[weapon.CurrentLevel - 1] - weapon.CurrentAmmo;
		}
		DataManager.Instance.NumberOfCoins -= (int)((float)num * ((float)weapon.AmmoPrice / (float)weapon.MaxAmountOfAmmo[0]));
		DataManager.Instance.SetWeaponAmmo(mWeaponName, weapon.CurrentAmmo + num);
	}

	private void AmmoLevelChanged(int ammo)
	{
		InventoryWeapon weapon = DataManager.Instance.GetWeapon(mWeaponName);
		AmmoAmmount.text = weapon.CurrentAmmo + "/" + weapon.MaxAmountOfAmmo[weapon.CurrentLevel - 1];
	}

	private void WeaponInventoryChanged()
	{
		UpdateWeapon();
	}
}
