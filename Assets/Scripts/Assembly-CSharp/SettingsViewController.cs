using System;
using System.Collections;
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

	private GameObject mResetButton;

	private GameObject mResetLeaf;

	private UILabel mResetLabel;

	private bool mResetArmed;

	private long mResetJobId;

	private bool mShotTaken;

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
		if (mResetButton == null)
		{
			CreateResetButton();
		}
		else
		{
			ResetButtonLabel("RESET");
		}
		mResetArmed = false;
		StopResetJob();
		// Diagnostics helper: -uishot grabs a picture once the options screen
		// has settled, so new controls can be checked without a second device.
		if (!mShotTaken && Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			mShotTaken = true;
			StartJob(CaptureOptionsShot());
		}
	}

	private IEnumerator CaptureOptionsShot()
	{
		// Long enough for a driven run to have opened the options screen.
		yield return new WaitForSeconds(15f);
		TakeShot("uishot_options.png");
	}

	private void TakeShot(string name)
	{
		string path = Application.dataPath + "/" + name;
		Application.CaptureScreenshot(path);
		Debug.Log("[UiShot] " + path);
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

	// Adds a RESET control in the empty bottom-right corner of the options
	// screen. That screen's own wording is baked into sprites, so the back
	// arrow's picture is replaced with the generic menu button and a text
	// label built at runtime. Two presses are needed, and the profile is
	// copied to FangzHD.save.bak before anything is erased.
	private void CreateResetButton()
	{
		if (BackButton == null)
		{
			return;
		}
		// Reuse the whole BACK button ("Back static container"): its sound,
		// press scaling and animation come along, only the looks are swapped.
		Transform backStatic = BackButton.transform.parent.parent.parent;
		GameObject clone = (GameObject)UnityEngine.Object.Instantiate(backStatic.gameObject);
		clone.name = "Reset save static container";
		clone.transform.parent = backStatic.parent;
		clone.transform.localPosition = backStatic.localPosition;
		clone.transform.localRotation = backStatic.localRotation;
		clone.transform.localScale = backStatic.localScale;
		Transform leaf = FindChild(clone.transform, "Back");
		if (leaf == null)
		{
			UnityEngine.Object.Destroy(clone);
			return;
		}
		// Escape/Back must not arm the reset while leaving the screen.
		AndroidBackButton[] backButtons = clone.GetComponentsInChildren<AndroidBackButton>(true);
		for (int i = 0; i < backButtons.Length; i++)
		{
			UnityEngine.Object.Destroy(backButtons[i]);
		}
		// This one hides the glow on Start and would also force the new
		// background back to the arrow's square size.
		UIFadeButton fade = leaf.GetComponent<UIFadeButton>();
		if (fade != null)
		{
			UnityEngine.Object.Destroy(fade);
		}
		Transform background = leaf.Find("Sprite (button)");
		UISprite backgroundSprite = ((background == null) ? null : background.GetComponent<UISprite>());
		if (backgroundSprite == null)
		{
			UnityEngine.Object.Destroy(clone);
			return;
		}
		// The green pill every other menu button uses, at its native size.
		backgroundSprite.spriteName = "Button";
		backgroundSprite.color = Color.white;
		backgroundSprite.depth = 2;
		background.localScale = new Vector3(339f, 77f, 1f);
		Transform glow = leaf.Find("Sprite (buttonHightlight)");
		if (glow != null)
		{
			glow.localScale = new Vector3(360f, 100f, 1f);
		}
		BoxCollider box = leaf.GetComponent<BoxCollider>();
		if (box != null)
		{
			box.size = new Vector3(339f, 77f, 0f);
		}
		UILabel label = CreateResetLabel(leaf);
		if (label == null)
		{
			UnityEngine.Object.Destroy(clone);
			return;
		}
		label.text = "RESET";
		UIEventListener listener = UIEventListener.Get(leaf.gameObject);
		listener.onClick = ResetButtonClick;
		leaf.name = "Reset";
		// The cloned anchor would keep the container in BACK's top-left spot
		// (the child offsets then push the leaf off-screen), so the button is
		// placed by hand in the free bottom-right corner.
		UIAnchor anchor = clone.GetComponent<UIAnchor>();
		if (anchor != null)
		{
			anchor.enabled = false;
			UnityEngine.Object.Destroy(anchor);
		}
		PlaceResetButton(clone, leaf);
		mResetButton = clone;
		mResetLeaf = leaf.gameObject;
		mResetLabel = label;
	}

	// Moves the cloned container so its button lands in screen pixels just
	// inside the bottom-right corner, clear of the settings' own controls.
	private void PlaceResetButton(GameObject clone, Transform leaf)
	{
		UICamera uiCamera = NGUITools.FindInParents<UICamera>(BackButton);
		if (uiCamera == null || uiCamera.cachedCamera == null)
		{
			return;
		}
		Camera camera = uiCamera.cachedCamera;
		Vector3 center = camera.WorldToScreenPoint(leaf.position);
		// The UI root scales world units to pixels, so measure the button's
		// real on-screen half size instead of assuming pixels.
		Vector3 edge = camera.WorldToScreenPoint(leaf.TransformPoint(new Vector3(170f, 38.5f, 0f)));
		float halfWidth = Mathf.Abs(edge.x - center.x);
		float halfHeight = Mathf.Abs(edge.y - center.y);
		Vector3 wanted = new Vector3(Screen.width - halfWidth - 46f, halfHeight + 62f, center.z);
		clone.transform.position += camera.ScreenToWorldPoint(wanted) - leaf.position;
	}

	// Clones a working menu label (this screen draws all of its own wording as
	// sprites) and sizes it like the other button captions.
	private UILabel CreateResetLabel(Transform parent)
	{
		UILabel proto = null;
		UILabel[] labels = Resources.FindObjectsOfTypeAll(typeof(UILabel)) as UILabel[];
		if (labels != null)
		{
			// Prefer the actual screen wording so the font matches the rest.
			for (int pass = 0; pass < 2 && proto == null; pass++)
			{
				for (int i = 0; i < labels.Length; i++)
				{
					UILabel candidate = labels[i];
					if (candidate == null || candidate.font == null || string.IsNullOrEmpty(candidate.text))
					{
						continue;
					}
					bool preferred = (candidate.text == "SETTINGS" || candidate.text == "OPTIONS" || candidate.text == "BACK");
					if (pass == 0 && !preferred)
					{
						continue;
					}
					proto = candidate;
					break;
				}
			}
		}
		if (proto == null)
		{
			return null;
		}
		GameObject go = (GameObject)UnityEngine.Object.Instantiate(proto.gameObject);
		go.name = "Label";
		go.SetActive(false);
		go.transform.parent = parent;
		go.transform.localPosition = Vector3.zero;
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = new Vector3(32f, 32f, 1f);
		UILabel label = go.GetComponent<UILabel>();
		label.pivot = UIWidget.Pivot.Center;
		label.depth = 30;
		label.lineWidth = 0;
		label.maxLineCount = 1;
		label.color = Color.white;
		go.SetActive(true);
		return label;
	}

	private void ResetButtonClick(GameObject go)
	{
		bool shots = (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0);
		if (!mResetArmed)
		{
			mResetArmed = true;
			ResetButtonLabel("CONFIRM?");
			StopResetJob();
			mResetJobId = StartJob(ResetConfirmWindow());
			StartJob(RefocusResetAfterArm());
			if (shots)
			{
				TakeShot("uishot_armed.png");
			}
			return;
		}
		StopResetJob();
		mResetArmed = false;
		PlayerSave.Backup();
		DataManager.Instance.DeleteAll();
		ResetButtonLabel("ERASED");
		mResetJobId = StartJob(ResetDoneWindow());
		if (shots)
		{
			TakeShot("uishot_erased.png");
		}
	}

	private IEnumerator ResetConfirmWindow()
	{
		yield return new WaitForSeconds(4f);
		mResetArmed = false;
		ResetButtonLabel("RESET");
		mResetJobId = 0L;
	}

	// A pad press clears the menu selection, so put it back on RESET for the
	// confirming press; otherwise the cursor would jump to Back and leave.
	private IEnumerator RefocusResetAfterArm()
	{
		yield return new WaitForSeconds(0.3f);
		if (mResetArmed)
		{
			UICamera.RefocusPadTarget(mResetLeaf);
		}
	}

	private IEnumerator ResetDoneWindow()
	{
		yield return new WaitForSeconds(1.5f);
		ResetButtonLabel("RESET");
		mResetJobId = 0L;
		// Rebuild the menu so every screen reads the fresh defaults.
		Application.LoadLevel(Application.loadedLevel);
	}

	private void ResetButtonLabel(string text)
	{
		if (mResetLabel != null)
		{
			mResetLabel.text = text;
		}
	}

	private void StopResetJob()
	{
		if (mResetJobId != 0L)
		{
			StopJob(mResetJobId);
			mResetJobId = 0L;
		}
	}

	private static Transform FindChild(Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		if (root.name == name)
		{
			return root;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform found = FindChild(root.GetChild(i), name);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}
}
