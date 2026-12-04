using System;
using UnityEngine;

public class StoreStats : MonoBehaviour
{
	public StatType Stats;

	public GameObject TrainButton;

	public GameObject XPPrice;

	public UILabel StatsNameLabel;

	public UILabel StatsDescLabel;

	public UISprite WeaponIconSprite;

	public UISprite Background;

	public GameObject[] Level;

	private WeaponName mWeaponName;

	private void Awake()
	{
		UIEventListener uIEventListener = UIEventListener.Get(TrainButton);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(TrainButtonPress));
	}

	private void Start()
	{
		switch (Stats)
		{
		case StatType.Stamina:
			StatsNameLabel.text = "STAMINA";
			StatsDescLabel.text = "Allows Frank to endure more damage, while also decreasing the time Frank takes to recover stamina after jumping.";
			SetLevel(DataManager.Instance.PlayerStaminaLevel);
			WeaponIconSprite.spriteName = "StatsStamina";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.PlayerStaminaLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		case StatType.Speed:
			StatsNameLabel.text = "SPEED";
			StatsDescLabel.text = "Improves movement and melee attacking speed. Also helps decrease the time Frank takes to recover stamina after jumping.";
			SetLevel(DataManager.Instance.PlayerSpeedLevel);
			WeaponIconSprite.spriteName = "StatsSpeed";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.PlayerSpeedLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		case StatType.Strength:
			StatsNameLabel.text = "STRENGTH";
			StatsDescLabel.text = "Needed to be able to handle a variety of weapons. Also helps decrease the time Frank takes to recover stamina after jumping.";
			SetLevel(DataManager.Instance.PlayerStrengthLevel);
			WeaponIconSprite.spriteName = "StatsStrength";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.PlayerStrengthLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		case StatType.Firepower:
			StatsNameLabel.text = "FIREPOWER";
			StatsDescLabel.text = "This skill allows Frank to use a wider range of firearms. Be sure to balance it with STRENGTH since some firearms are heavy.";
			SetLevel(DataManager.Instance.PlayerFirepowerLevel);
			WeaponIconSprite.spriteName = "StatsFirepower";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.PlayerFirepowerLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		case StatType.FatWings:
			StatsNameLabel.text = "FAT WINGS";
			StatsDescLabel.text = "Frank is a bit on the heavy side, but there's no reason why he can't fly a little longer when bashing a vamp in the air.";
			SetLevel(DataManager.Instance.FatWingsLevel);
			WeaponIconSprite.spriteName = "fatwings";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.FatWingsLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		case StatType.CoinMultiplier:
			StatsNameLabel.text = "COIN MULTIPLIER";
			StatsDescLabel.text = "Experience usually brings wealth. Multiply Frank's income up to three times!";
			SetLevel(DataManager.Instance.CoinMultiplierLevel);
			WeaponIconSprite.spriteName = "coinmultiplier";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.CoinMultiplierLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		case StatType.BunnyFeet:
			StatsNameLabel.text = "BUNNY FEET";
			StatsDescLabel.text = "Make Frank jump like a bunny! This perk allows Frank to spend less stamina when jumping.";
			SetLevel(DataManager.Instance.BunnyFeetLevel);
			WeaponIconSprite.spriteName = "bunnyears";
			WeaponIconSprite.MakePixelPerfect();
			if (DataManager.Instance.BunnyFeetLevel == 10)
			{
				TrainButton.SetActive(false);
				XPPrice.SetActive(false);
			}
			break;
		}
	}

	private void SetLevel(int level)
	{
		for (int i = 0; i < level; i++)
		{
			Level[i].SetActive(true);
		}
		if (level < 10)
		{
			for (int j = level; j < 10; j++)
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

	private void TrainButtonPress(GameObject go)
	{
		if (DataManager.Instance.XPPointsAvailable <= 0)
		{
			return;
		}
		switch (Stats)
		{
		case StatType.Stamina:
			if (DataManager.Instance.PlayerStaminaLevel < 10)
			{
				DataManager.Instance.XPPointsAvailable--;
				DataManager.Instance.PlayerStaminaLevel++;
				SetLevel(DataManager.Instance.PlayerStaminaLevel);
				if (DataManager.Instance.PlayerStaminaLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		case StatType.Speed:
			if (DataManager.Instance.PlayerSpeedLevel < 10)
			{
				DataManager.Instance.XPPointsAvailable--;
				DataManager.Instance.PlayerSpeedLevel++;
				SetLevel(DataManager.Instance.PlayerSpeedLevel);
				if (DataManager.Instance.PlayerSpeedLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		case StatType.Strength:
			if (DataManager.Instance.PlayerStrengthLevel < 10)
			{
				DataManager.Instance.XPPointsAvailable--;
				DataManager.Instance.PlayerStrengthLevel++;
				SetLevel(DataManager.Instance.PlayerStrengthLevel);
				if (DataManager.Instance.PlayerStrengthLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		case StatType.Firepower:
			if (DataManager.Instance.PlayerFirepowerLevel < 10)
			{
				DataManager.Instance.XPPointsAvailable--;
				DataManager.Instance.PlayerFirepowerLevel++;
				SetLevel(DataManager.Instance.PlayerFirepowerLevel);
				if (DataManager.Instance.PlayerFirepowerLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		case StatType.FatWings:
			if (DataManager.Instance.FatWingsLevel < 10 && DataManager.Instance.XPPointsAvailable >= 3)
			{
				DataManager.Instance.XPPointsAvailable -= 3;
				DataManager.Instance.FatWingsLevel++;
				SetLevel(DataManager.Instance.FatWingsLevel);
				if (DataManager.Instance.FatWingsLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		case StatType.CoinMultiplier:
			if (DataManager.Instance.CoinMultiplierLevel < 10 && DataManager.Instance.XPPointsAvailable >= 3)
			{
				DataManager.Instance.XPPointsAvailable -= 3;
				DataManager.Instance.CoinMultiplierLevel++;
				SetLevel(DataManager.Instance.CoinMultiplierLevel);
				if (DataManager.Instance.CoinMultiplierLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		case StatType.BunnyFeet:
			if (DataManager.Instance.BunnyFeetLevel < 10 && DataManager.Instance.XPPointsAvailable >= 3)
			{
				DataManager.Instance.XPPointsAvailable -= 3;
				DataManager.Instance.BunnyFeetLevel++;
				SetLevel(DataManager.Instance.BunnyFeetLevel);
				if (DataManager.Instance.BunnyFeetLevel == 10)
				{
					TrainButton.SetActive(false);
					XPPrice.SetActive(false);
				}
			}
			break;
		}
		NotifyStoreWeapons();
	}

	private void NotifyStoreWeapons()
	{
		Transform parent = base.transform.parent;
		if (!(parent != null))
		{
			return;
		}
		StoreWeapon[] componentsInChildren = parent.GetComponentsInChildren<StoreWeapon>(true);
		int i = 0;
		for (int num = componentsInChildren.Length; i < num; i++)
		{
			StoreWeapon storeWeapon = componentsInChildren[i];
			if (storeWeapon != this && storeWeapon.transform.parent == parent)
			{
				storeWeapon.UpdateBuyUpgradeButton();
			}
		}
	}
}
