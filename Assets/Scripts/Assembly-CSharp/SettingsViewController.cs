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

	private GameObject mResetCheckbox;

	private UILabel mResetLabel;

	private GameObject mResetDialog;

	private GameObject mResetYes;

	private GameObject mResetNo;

	private Collider[] mBlockedColliders;

	private bool[] mBlockedColliderStates;

	private AndroidBackButton[] mBlockedBackButtons;

	private bool[] mBlockedBackStates;

	private bool mShotTaken;

	private void OnEnable()
	{
		if (mResetCheckbox == null)
		{
			CreateResetCheckbox();
		}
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
		if (mResetCheckbox != null)
		{
			bool pending = PlayerSave.ResetPending;
			mResetCheckbox.GetComponent<UICheckbox>().isChecked = pending;
			SetResetLabel(pending);
		}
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

	// Escape and the pad's B button answer the confirmation box with "no".
	private void Update()
	{
		if (mResetDialog != null && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1)))
		{
			CloseResetDialog(false);
		}
	}

	private void OnDisable()
	{
		if (mResetDialog != null)
		{
			CloseResetDialog(false);
		}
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

	// Adds a RESET SAVE checkbox in the free bottom-right slot (Cloud Sync is
	// hidden on desktop). Ticking it arms a wipe for the next launch, so the
	// reset runs while the game starts and every screen loads stock data
	// instead of having the live session tear down its own profile.
	private void CreateResetCheckbox()
	{
		if (TutorialCheckbox == null || CloudCheckbox == null)
		{
			return;
		}
		// The tutorial row is the same checkbox the other rows use.
		GameObject clone = (GameObject)UnityEngine.Object.Instantiate(TutorialCheckbox);
		clone.name = "Checkbox reset";
		Transform trans = clone.transform;
		trans.parent = CloudCheckbox.transform.parent;
		trans.localPosition = CloudCheckbox.transform.localPosition;
		trans.localRotation = TutorialCheckbox.transform.localRotation;
		trans.localScale = TutorialCheckbox.transform.localScale;
		clone.SetActive(true);
		bool pending = PlayerSave.ResetPending;
		UICheckbox checkbox = clone.GetComponent<UICheckbox>();
		if (checkbox != null)
		{
			// Start() re-applies startsChecked, so it has to match the state.
			checkbox.startsChecked = pending;
			checkbox.isChecked = pending;
		}
		UIEventListener.Get(clone).onClick = ResetCheckboxClick;
		mResetCheckbox = clone;
		CreateResetLabel(clone, pending);
	}

	// Puts a runtime label where the (hidden) Cloud Sync caption sits, so the
	// row matches the other checkbox rows on this screen. The label is
	// left-aligned at the same place their baked words start, otherwise the
	// wider text would run back over the checkbox.
	private void CreateResetLabel(GameObject checkbox, bool pending)
	{
		Transform panel = checkbox.transform.parent.parent;
		Transform cloudLabel = FindChild(panel, "Sprite (CloudSync)");
		UILabel label = CreateMenuLabel(cloudLabel != null ? cloudLabel.parent : panel);
		if (label == null)
		{
			return;
		}
		float y = ((cloudLabel == null) ? -236.52f : cloudLabel.localPosition.y);
		float z = ((cloudLabel == null) ? -193.23053f : cloudLabel.localPosition.z);
		float left = 47f;
		if (cloudLabel != null)
		{
			// Sprite labels store their pixel size in the transform scale.
			left = cloudLabel.localPosition.x - cloudLabel.localScale.x * 0.5f;
		}
		label.pivot = UIWidget.Pivot.Left;
		label.transform.localPosition = new Vector3(left, y, z);
		label.text = (pending ? "RESET ON LAUNCH" : "RESET SAVE");
		mResetLabel = label;
	}

	private void SetResetLabel(bool pending)
	{
		if (mResetLabel != null)
		{
			mResetLabel.text = (pending ? "RESET ON LAUNCH" : "RESET SAVE");
		}
	}

	private void ResetCheckboxClick(GameObject go)
	{
		if (mResetCheckbox == null)
		{
			return;
		}
		bool pending = mResetCheckbox.GetComponent<UICheckbox>().isChecked;
		if (pending)
		{
			// Arming a wipe is destructive, so ask first. The checkbox stays
			// ticked while the box is open and is cleared if the answer is no.
			OpenResetDialog();
			return;
		}
		// Unticking an armed reset is unambiguous, so it takes effect at once.
		PlayerSave.SetResetPending(false);
		SetResetLabel(false);
		Debug.Log("[Reset] pending reset cancelled");
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			TakeShot("uishot_reset_off.png");
		}
	}

	// Builds the "are you sure?" box from pieces this screen already draws: the
	// MessageBox backdrop from the main menu atlas and the same pill button the
	// title screen uses. It lives in the options panel's own space, so it sits
	// on the wall like the checkboxes instead of floating in another camera.
	private void OpenResetDialog()
	{
		if (mResetDialog != null || mResetCheckbox == null)
		{
			return;
		}
		Transform panel = mResetCheckbox.transform.parent;
		int layer = mResetCheckbox.layer;
		float x = 170f;
		float y = -95f;
		float z = mResetCheckbox.transform.localPosition.z;
		GameObject root = new GameObject("Reset confirm");
		root.layer = layer;
		root.transform.parent = panel;
		root.transform.localPosition = Vector3.zero;
		root.transform.localRotation = Quaternion.identity;
		root.transform.localScale = Vector3.one;
		mResetDialog = root;
		CreateDialogSprite(root.transform, "MessageBox", x, y, z, 670f, 242f, 100);
		UILabel title = CreateMenuLabel(root.transform);
		if (title != null)
		{
			title.pivot = UIWidget.Pivot.Center;
			title.depth = 120;
			title.text = "RESET SAVE?";
			title.transform.localPosition = new Vector3(x, y + 55f, z);
		}
		UILabel warning = CreateMenuLabel(root.transform);
		if (warning != null)
		{
			warning.pivot = UIWidget.Pivot.Center;
			warning.depth = 121;
			warning.text = "ALL PROGRESS WILL BE LOST.";
			warning.transform.localScale = new Vector3(22f, 22f, 1f);
			warning.transform.localPosition = new Vector3(x, y + 10f, z);
		}
		UILabel note = CreateMenuLabel(root.transform);
		if (note != null)
		{
			note.pivot = UIWidget.Pivot.Center;
			note.depth = 121;
			note.text = "THIS CANNOT BE UNDONE.";
			note.transform.localScale = new Vector3(22f, 22f, 1f);
			note.transform.localPosition = new Vector3(x, y - 20f, z);
		}
		// No sits on the left so the pad's default pick is the safe answer.
		mResetNo = CreateDialogButton(root.transform, "Reset no", "NO", new Vector3(x - 150f, y - 76f, z), layer, ResetNoClick);
		mResetYes = CreateDialogButton(root.transform, "Reset yes", "YES", new Vector3(x + 150f, y - 76f, z), layer, ResetYesClick);
		BlockOptionsInput(root);
		Debug.Log("[Reset] confirmation shown");
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			TakeShot("uishot_reset_dialog.png");
		}
	}

	private void ResetNoClick(GameObject go)
	{
		CloseResetDialog(false);
	}

	private void ResetYesClick(GameObject go)
	{
		CloseResetDialog(true);
	}

	private void CloseResetDialog(bool confirmed)
	{
		if (mResetDialog == null)
		{
			return;
		}
		RestoreBlockedInput();
		if (confirmed)
		{
			PlayerSave.SetResetPending(true);
			SetResetChecked(true);
			SetResetLabel(true);
			Debug.Log("[Reset] profile will be erased at next launch");
		}
		else
		{
			PlayerSave.SetResetPending(false);
			SetResetChecked(false);
			SetResetLabel(false);
			Debug.Log("[Reset] reset cancelled");
		}
		UnityEngine.Object.Destroy(mResetDialog);
		mResetDialog = null;
		mResetYes = null;
		mResetNo = null;
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			TakeShot(confirmed ? "uishot_reset_on.png" : "uishot_reset_off.png");
		}
	}

	private void SetResetChecked(bool state)
	{
		if (mResetCheckbox == null)
		{
			return;
		}
		UICheckbox checkbox = mResetCheckbox.GetComponent<UICheckbox>();
		if (checkbox != null)
		{
			checkbox.startsChecked = state;
			checkbox.isChecked = state;
		}
	}

	// Clicks and pad focus must not reach the options behind the box. Colliders
	// are disabled (the pad target sweep only picks up enabled ones) and the
	// pad's Back-button helpers are paused too, then everything is put back.
	private void BlockOptionsInput(GameObject dialog)
	{
		Transform panel = mResetCheckbox.transform.parent;
		mBlockedColliders = panel.GetComponentsInChildren<Collider>(true);
		mBlockedColliderStates = new bool[mBlockedColliders.Length];
		for (int i = 0; i < mBlockedColliders.Length; i++)
		{
			Collider collider = mBlockedColliders[i];
			mBlockedColliderStates[i] = collider.enabled;
			if (!collider.transform.IsChildOf(dialog.transform))
			{
				collider.enabled = false;
			}
		}
		mBlockedBackButtons = panel.GetComponentsInChildren<AndroidBackButton>(true);
		mBlockedBackStates = new bool[mBlockedBackButtons.Length];
		for (int j = 0; j < mBlockedBackButtons.Length; j++)
		{
			AndroidBackButton button = mBlockedBackButtons[j];
			mBlockedBackStates[j] = button.enabled;
			if (!button.transform.IsChildOf(dialog.transform))
			{
				button.enabled = false;
			}
		}
	}

	private void RestoreBlockedInput()
	{
		if (mBlockedColliders != null && mBlockedColliderStates != null)
		{
			for (int i = 0; i < mBlockedColliders.Length; i++)
			{
				if (mBlockedColliders[i] != null)
				{
					mBlockedColliders[i].enabled = mBlockedColliderStates[i];
				}
			}
		}
		mBlockedColliders = null;
		mBlockedColliderStates = null;
		if (mBlockedBackButtons != null && mBlockedBackStates != null)
		{
			for (int j = 0; j < mBlockedBackButtons.Length; j++)
			{
				if (mBlockedBackButtons[j] != null)
				{
					mBlockedBackButtons[j].enabled = mBlockedBackStates[j];
				}
			}
		}
		mBlockedBackButtons = null;
		mBlockedBackStates = null;
	}

	private UISprite CreateDialogSprite(Transform parent, string spriteName, float x, float y, float z, float width, float height, int depth)
	{
		UISprite proto = null;
		Transform background = FindChild(mResetCheckbox.transform, "Background");
		if (background != null)
		{
			proto = background.GetComponent<UISprite>();
		}
		if (proto == null)
		{
			return null;
		}
		GameObject go = (GameObject)UnityEngine.Object.Instantiate(proto.gameObject);
		go.name = spriteName;
		go.transform.parent = parent;
		go.transform.localPosition = new Vector3(x, y, z);
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = new Vector3(width, height, 1f);
		UISprite sprite = go.GetComponent<UISprite>();
		sprite.spriteName = spriteName;
		sprite.depth = depth;
		sprite.color = Color.white;
		go.SetActive(true);
		return sprite;
	}

	private GameObject CreateDialogButton(Transform parent, string name, string caption, Vector3 position, int layer, UIEventListener.VoidDelegate handler)
	{
		GameObject go = new GameObject(name);
		go.layer = layer;
		go.transform.parent = parent;
		go.transform.localPosition = position;
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = Vector3.one;
		BoxCollider box = go.AddComponent<BoxCollider>();
		box.size = new Vector3(240f, 62f, 1f);
		UISprite pill = CreateDialogSprite(go.transform, "Button", 0f, 0f, 0f, 240f, 55f, 110);
		UILabel label = CreateMenuLabel(go.transform);
		if (label != null)
		{
			label.pivot = UIWidget.Pivot.Center;
			label.depth = 120;
			label.text = caption;
			label.transform.localPosition = Vector3.zero;
		}
		if (pill != null)
		{
			UIButtonColor hover = go.AddComponent<UIButtonColor>();
			hover.tweenTarget = pill.gameObject;
			hover.hover = new Color(0.65f, 0.95f, 0.4f, 1f);
		}
		UIEventListener.Get(go).onClick = handler;
		return go;
	}

	// Clones a working menu label (this screen draws all of its own wording as
	// sprites) and sizes it like the other captions.
	private UILabel CreateMenuLabel(Transform parent)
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
