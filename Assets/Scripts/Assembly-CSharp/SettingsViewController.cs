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

	private UISprite mResetBox;

	private UISprite mResetNoPill;

	private UISprite mResetYesPill;

	private Material mDialogMaterial;

	private Collider[] mBlockedColliders;

	private bool[] mBlockedColliderStates;

	private AndroidBackButton[] mBlockedBackButtons;

	private bool[] mBlockedBackStates;

	private bool mShotTaken;

	private static UIFont mDisgustingFont;

	private static bool mDisgustingFontResolved;

	private static UIFont mHandDrawnFont;

	private static bool mHandDrawnFontResolved;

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
		if (mResetDialog != null)
		{
			// The box is cloned from menu widgets; keep the pieces at the
			// sizes this screen expects even if their source animation kicks
			// in after the dialog is built.
			EnforceSpriteSize(mResetBox, 670f, 242f);
			EnforceSpriteSize(mResetNoPill, 240f, 55f);
			EnforceSpriteSize(mResetYesPill, 240f, 55f);
			if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1))
			{
				CloseResetDialog(false);
			}
		}
	}

	private static void EnforceSpriteSize(UISprite sprite, float width, float height)
	{
		if (sprite == null)
		{
			return;
		}
		Vector3 scale = sprite.transform.localScale;
		if (Mathf.Abs(scale.x - width) > 0.01f || Mathf.Abs(scale.y - height) > 0.01f)
		{
			sprite.transform.localScale = new Vector3(width, height, 1f);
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
	// hidden on desktop). Ticking it opens the confirmation box; answering yes
	// erases the profile on the spot and restarts the game, so no screen has to
	// tear down progress it already has in memory.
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
		UIFont font = FindHandDrawnFont();
		UILabel initial = CreateMenuLabel(cloudLabel != null ? cloudLabel.parent : panel, font);
		UILabel label = CreateMenuLabel(cloudLabel != null ? cloudLabel.parent : panel, font);
		if (initial == null || label == null)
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
		// The supplied row art draws the initial a third larger than the rest
		// of the words, so the R gets its own label: 21.6x is the 49 px body
		// height at 1080p, 28.65x makes the R 65 px tall like the reference.
		const float bodyScale = 21.6f;
		const float initialScale = 28.65f;
		initial.pivot = UIWidget.Pivot.Left;
		initial.transform.localScale = new Vector3(initialScale, initialScale, 1f);
		initial.text = "R";
		label.pivot = UIWidget.Pivot.Left;
		label.transform.localScale = new Vector3(bodyScale, bodyScale, 1f);
		// Both captions share the font, so matching the line boxes keeps the
		// baselines together even though the initial is taller.
		float drop = 0.5f - (float)font.bmFont.baseOffset / (float)font.bmFont.charSize;
		initial.transform.localPosition = new Vector3(left, y + 4f + drop * (bodyScale - initialScale), z);
		float initialWidth = font.CalculatePrintedSize("R", initial.supportEncoding, initial.symbolStyle).x * initialScale;
		label.transform.localPosition = new Vector3(left + initialWidth, y + 4f, z);
		label.text = (pending ? "ESET ARMED" : "ESET SAVE");
		mResetLabel = label;
	}

	private void SetResetLabel(bool pending)
	{
		if (mResetLabel != null)
		{
			mResetLabel.text = (pending ? "ESET ARMED" : "ESET SAVE");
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
		// Unticking is only reachable if the box was dismissed some other way,
		// so treat it as a cancel.
		PlayerSave.SetResetPending(false);
		SetResetLabel(false);
		Debug.Log("[Reset] reset cancelled");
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
		// The original screens stack panels by z as well as by depth; text has
		// to sit slightly in front of the sprite it belongs to.
		float textZ = z - 12f;
		GameObject root = new GameObject("Reset confirm");
		root.layer = layer;
		root.transform.parent = panel;
		root.transform.localPosition = Vector3.zero;
		root.transform.localRotation = Quaternion.identity;
		root.transform.localScale = Vector3.one;
		mResetDialog = root;
		mResetBox = CreateDialogSprite(root.transform, "MessageBox", x, y, z, 670f, 242f, 100);
		// The question and its warning sit inside the red panel; the answer
		// pills hang just below the frame, as the panel is too short to hold
		// both a readable message and full-size buttons.
		UILabel title = CreateMenuLabel(root.transform);
		if (title != null)
		{
			title.depth = 120;
			title.text = "RESET SAVE?";
			title.transform.localScale = new Vector3(34f, 34f, 1f);
			title.transform.localPosition = new Vector3(x, y + 58f, textZ);
			ApplyDialogMaterial(title);
		}
		UILabel warning = CreateMenuLabel(root.transform);
		if (warning != null)
		{
			warning.depth = 121;
			warning.text = "ALL PROGRESS WILL BE LOST.";
			warning.lineWidth = 560;
			warning.maxLineCount = 1;
			warning.transform.localScale = new Vector3(22f, 22f, 1f);
			warning.transform.localPosition = new Vector3(x, y - 2f, textZ);
			ApplyDialogMaterial(warning);
		}
		// No sits on the left so the pad's default pick is the safe answer.
		mResetNo = CreateDialogButton(root.transform, "Reset no", "NO", new Vector3(x - 130f, y - 142f, z), layer, ResetNoClick);
		mResetYes = CreateDialogButton(root.transform, "Reset yes", "YES", new Vector3(x + 130f, y - 142f, z), layer, ResetYesClick);
		mResetNoPill = FindSprite(mResetNo, "Button");
		mResetYesPill = FindSprite(mResetYes, "Button");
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
			// The box has just asked, so erase now rather than arming a wipe
			// for the next launch. The running session still holds the old
			// values in memory, so the game is restarted from the clean profile.
			PlayerSave.EraseNow();
			SetResetChecked(false);
			SetResetLabel(false);
			Debug.Log("[Reset] profile erased");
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
		mResetBox = null;
		mResetNoPill = null;
		mResetYesPill = null;
		if (mDialogMaterial != null)
		{
			UnityEngine.Object.Destroy(mDialogMaterial);
			mDialogMaterial = null;
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			TakeShot(confirmed ? "uishot_reset_on.png" : "uishot_reset_off.png");
		}
		if (confirmed)
		{
			RestartGame();
		}
	}

	// The profile is gone but this process still has the old progress loaded,
	// so start a fresh instance and close this one. The new process reads the
	// erased profile and comes up with stock data.
	private void RestartGame()
	{
		try
		{
			System.Diagnostics.Process.Start(
				System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
		}
		catch (Exception e)
		{
			Debug.LogWarning("[Reset] restart failed: " + e.Message);
		}
		Application.Quit();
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
		// Prefer a real sprite that already carries the right atlas. The
		// checkbox background belongs to the menu atlas, while MessageBox
		// lives in the messaging atlas; borrowing the warehouse copy keeps
		// its texture and its native size intact.
		UISprite proto = FindLoadedSprite(spriteName);
		if (proto == null)
		{
			Transform background = FindChild(mResetCheckbox.transform, "Background");
			if (background != null)
			{
				proto = background.GetComponent<UISprite>();
			}
		}
		if (proto == null)
		{
			return null;
		}
		GameObject go = (GameObject)UnityEngine.Object.Instantiate(proto.gameObject);
		go.name = spriteName;
		go.layer = parent.gameObject.layer;
		go.transform.parent = parent;
		go.transform.localPosition = new Vector3(x, y, z);
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = new Vector3(width, height, 1f);
		UISprite sprite = go.GetComponent<UISprite>();
		// The original belongs to the warehouse/title screen panels, and a
		// re-parented widget keeps that panel until it is rebuilt. Detach it
		// and re-register so the copy draws in this screen's own panel.
		Material panelMaterial = sprite.material;
		sprite.material = null;
		sprite.panel = null;
		sprite.material = panelMaterial;
		sprite.spriteName = spriteName;
		sprite.depth = depth;
		sprite.color = Color.white;
		go.SetActive(true);
		go.transform.localScale = new Vector3(width, height, 1f);
		return sprite;
	}

	private static UISprite FindLoadedSprite(string spriteName)
	{
		UISprite[] sprites = Resources.FindObjectsOfTypeAll(typeof(UISprite)) as UISprite[];
		if (sprites == null)
		{
			return null;
		}
		for (int i = 0; i < sprites.Length; i++)
		{
			UISprite candidate = sprites[i];
			if (candidate != null && candidate.spriteName == spriteName && candidate.GetAtlasSprite() != null)
			{
				return candidate;
			}
		}
		return null;
	}

	private static UISprite FindSprite(GameObject root, string spriteName)
	{
		if (root == null)
		{
			return null;
		}
		UISprite[] sprites = root.GetComponentsInChildren<UISprite>(true);
		for (int i = 0; i < sprites.Length; i++)
		{
			if (sprites[i].spriteName == spriteName)
			{
				return sprites[i];
			}
		}
		return null;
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
			label.transform.localScale = new Vector3(26f, 26f, 1f);
			label.transform.localPosition = new Vector3(0f, 25f, -12f);
			ApplyDialogMaterial(label);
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
	private UILabel CreateMenuLabel(Transform parent, UIFont fontOverride = null)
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
		go.layer = parent.gameObject.layer;
		go.transform.parent = parent;
		go.transform.localPosition = Vector3.zero;
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = new Vector3(32f, 32f, 1f);
		UILabel label = go.GetComponent<UILabel>();
		UIFont menuFont = ((fontOverride != null) ? fontOverride : FindDisgustingFont());
		if (menuFont != null)
		{
			label.font = menuFont;
		}
		label.pivot = UIWidget.Pivot.Center;
		label.depth = 30;
		label.lineWidth = 0;
		label.maxLineCount = 1;
		label.effectStyle = UILabel.Effect.None;
		label.color = Color.white;
		go.SetActive(true);
		return label;
	}

	// Labels share the font material with every other caption on this screen.
	// Because the menu panel is built from sprite art, its text draw call is
	// created before the atlas one, so a cloned label would come out behind the
	// message box. A material of its own forces a later draw call, putting the
	// dialog wording in front of the box and its buttons.
	private void ApplyDialogMaterial(UILabel label)
	{
		if (label == null || label.font == null || label.font.material == null)
		{
			return;
		}
		if (mDialogMaterial == null)
		{
			mDialogMaterial = new Material(label.font.material);
		}
		label.material = mDialogMaterial;
	}

	// The hand drawn face supplied for this port covers the row captions but not
	// the question mark or B, so the confirmation box keeps Disgusting Behavior.
	private static UIFont FindHandDrawnFont()
	{
		if (mHandDrawnFontResolved)
		{
			return mHandDrawnFont;
		}
		mHandDrawnFontResolved = true;
		GameObject prefab = Resources.Load("materials/ngui fonts/hd/fangz hand drawn/FangzHD Hand Drawn Font HD") as GameObject;
		if (prefab != null)
		{
			mHandDrawnFont = prefab.GetComponent<UIFont>();
		}
		if (mHandDrawnFont == null)
		{
			mHandDrawnFont = FindDisgustingFont();
		}
		return mHandDrawnFont;
	}

	// The menu captions are drawn in Disgusting Behavior, the ragged face the
	// original artists baked into the options artwork. NGUI 3.0.7 only reads
	// bitmap fonts, so the TTF was rasterised into a UIFont prefab under
	// Resources (see Tools/Fonts). Fall back to the old Damaged Goods face if
	// the atlas is missing.
	private static UIFont FindDisgustingFont()
	{
		if (mDisgustingFontResolved)
		{
			return mDisgustingFont;
		}
		mDisgustingFontResolved = true;
		GameObject prefab = Resources.Load("materials/ngui fonts/hd/disgusting behavior/Disgusting Behavior Font HD") as GameObject;
		if (prefab != null)
		{
			mDisgustingFont = prefab.GetComponent<UIFont>();
		}
		if (mDisgustingFont == null)
		{
			mDisgustingFont = FindMenuFont();
		}
		return mDisgustingFont;
	}

	// The menu captions are drawn in Damaged Goods, not the cleaner DG face
	// used by the store's name labels. Pick that font explicitly so the reset
	// row and the confirmation box look like the rest of this screen.
	private static UIFont FindMenuFont()
	{
		AtlasSwitch atlasSwitch = AtlasSwitch.Instance;
		if (atlasSwitch != null && atlasSwitch.Fonts != null)
		{
			for (int i = 0; i < atlasSwitch.Fonts.Length; i++)
			{
				UIFont font = atlasSwitch.Fonts[i].dummyFont;
				if (font != null && font.name.IndexOf("Damaged Goods", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return font;
				}
			}
		}
		UIFont[] fonts = Resources.FindObjectsOfTypeAll(typeof(UIFont)) as UIFont[];
		if (fonts != null)
		{
			for (int j = 0; j < fonts.Length; j++)
			{
				UIFont candidate = fonts[j];
				if (candidate != null && candidate.name.IndexOf("Damaged Goods", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return candidate;
				}
			}
		}
		return null;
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
