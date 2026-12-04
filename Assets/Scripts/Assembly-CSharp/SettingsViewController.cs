using System;
using UnityEngine;

public class SettingsViewController : Entity
{
	public GameObject BackButton;

	public GameObject MusicCheckbox;

	public GameObject SoundCheckbox;

	public GameObject IntroCheckbox;

	public GameObject TutorialCheckbox;

	public GameObject CloudCheckbox;

	public GameObject WeaponCheckbox;

	public GameObject LessDifficulty;

	public GameObject MoreDifficulty;

	public GameObject DifficultySprite;

	private bool mHasInitialized;

	private void OnEnable()
	{
		if (!mHasInitialized)
		{
			mHasInitialized = true;
			UIEventListener uIEventListener = UIEventListener.Get(BackButton);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(BackButtonClick));
			UIEventListener uIEventListener2 = UIEventListener.Get(MusicCheckbox);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(MusicCheckboxClick));
			UIEventListener uIEventListener3 = UIEventListener.Get(SoundCheckbox);
			uIEventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener3.onClick, new UIEventListener.VoidDelegate(SoundCheckboxClick));
			UIEventListener uIEventListener4 = UIEventListener.Get(IntroCheckbox);
			uIEventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener4.onClick, new UIEventListener.VoidDelegate(IntroCheckboxClick));
			UIEventListener uIEventListener5 = UIEventListener.Get(TutorialCheckbox);
			uIEventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener5.onClick, new UIEventListener.VoidDelegate(TutorialCheckboxClick));
			UIEventListener uIEventListener6 = UIEventListener.Get(CloudCheckbox);
			uIEventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener6.onClick, new UIEventListener.VoidDelegate(CloudCheckboxClick));
			UIEventListener uIEventListener7 = UIEventListener.Get(WeaponCheckbox);
			uIEventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener7.onClick, new UIEventListener.VoidDelegate(WeaponCheckboxClick));
			UIEventListener uIEventListener8 = UIEventListener.Get(LessDifficulty);
			uIEventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener8.onClick, new UIEventListener.VoidDelegate(LessDifficultyClick));
			UIEventListener uIEventListener9 = UIEventListener.Get(MoreDifficulty);
			uIEventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener9.onClick, new UIEventListener.VoidDelegate(MoreDifficultyClick));
			DataManager.Instance.SetDiffLevelListeners(DifficultyChanged);
			DifficultyChanged();
		}
		MusicCheckbox.GetComponent<UICheckbox>().isChecked = DataManager.Instance.MusicOn;
		SoundCheckbox.GetComponent<UICheckbox>().isChecked = DataManager.Instance.SoundOn;
		IntroCheckbox.GetComponent<UICheckbox>().isChecked = DataManager.Instance.PlayIntro;
		TutorialCheckbox.GetComponent<UICheckbox>().isChecked = !DataManager.Instance.PlayedTutorial;
		CloudCheckbox.GetComponent<UICheckbox>().isChecked = DataManager.Instance.CloudSync;
		WeaponCheckbox.GetComponent<UICheckbox>().isChecked = DataManager.Instance.AutoWeapon;
	}

	private void IntroCheckboxClick(GameObject go)
	{
		DataManager.Instance.PlayIntro = IntroCheckbox.GetComponent<UICheckbox>().isChecked;
	}

	private void TutorialCheckboxClick(GameObject go)
	{
		DataManager.Instance.PlayedTutorial = !TutorialCheckbox.GetComponent<UICheckbox>().isChecked;
	}

	private void CloudCheckboxClick(GameObject go)
	{
		DataManager.Instance.CloudSync = CloudCheckbox.GetComponent<UICheckbox>().isChecked;
	}

	private void WeaponCheckboxClick(GameObject go)
	{
		DataManager.Instance.AutoWeapon = WeaponCheckbox.GetComponent<UICheckbox>().isChecked;
	}

	private void LessDifficultyClick(GameObject go)
	{
		DataManager.Instance.DiffLevel--;
	}

	private void MoreDifficultyClick(GameObject go)
	{
		DataManager.Instance.DiffLevel++;
	}

	private void DifficultyChanged()
	{
		UISprite component = DifficultySprite.GetComponent<UISprite>();
		switch (DataManager.Instance.DiffLevel)
		{
		case DifficultyLevel.Easy:
			component.spriteName = "dlEasy";
			break;
		case DifficultyLevel.Normal:
			component.spriteName = "dlNormal";
			break;
		case DifficultyLevel.Hard:
			component.spriteName = "dlHard";
			break;
		case DifficultyLevel.Insane:
			component.spriteName = "dlInsane";
			break;
		}
		component.MakePixelPerfect();
	}

	private void BackButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Settings GUI", "Main menu");
	}

	private void MusicCheckboxClick(GameObject go)
	{
		if (MusicCheckbox.GetComponent<UICheckbox>().isChecked)
		{
			AudioObject audioObject = AudioController.Play(SoundSwitch.Instance.Music);
			audioObject.audio.priority = 0;
			DataManager.Instance.MusicOn = true;
		}
		else
		{
			AudioController.Stop(SoundSwitch.Instance.Music);
			DataManager.Instance.MusicOn = false;
		}
	}

	private void SoundCheckboxClick(GameObject go)
	{
		if (SoundCheckbox.GetComponent<UICheckbox>().isChecked)
		{
			AudioCategory category = AudioController.GetCategory("GUI");
			if (category != null)
			{
				category.Volume = 1f;
			}
			category = AudioController.GetCategory("Weapons");
			if (category != null)
			{
				category.Volume = 1f;
			}
			category = AudioController.GetCategory("Player");
			if (category != null)
			{
				category.Volume = 1f;
			}
			category = AudioController.GetCategory("Enemies");
			if (category != null)
			{
				category.Volume = 1f;
			}
			DataManager.Instance.SoundOn = true;
		}
		else
		{
			AudioCategory category2 = AudioController.GetCategory("GUI");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			category2 = AudioController.GetCategory("Weapons");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			category2 = AudioController.GetCategory("Player");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			category2 = AudioController.GetCategory("Enemies");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			DataManager.Instance.SoundOn = false;
		}
	}
}
