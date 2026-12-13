using System;
using System.Collections;
using System.Collections.Generic;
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

	private GameObject mResetDialog;

	private GameObject mResetYes;

	private GameObject mResetNo;

	private UISprite mResetBox;

	private UISprite mResetNoPill;

	private UISprite mResetYesPill;

	private Material mDialogMaterial;

	private Material mDialogMaterialSource;

	private Material mPageMaterial;

	private Material mPageMaterialSource;

	private Collider[] mBlockedColliders;

	private bool[] mBlockedColliderStates;

	private AndroidBackButton[] mBlockedBackButtons;

	private bool[] mBlockedBackStates;

	private bool mShotTaken;

	private UILabel mSettingsDiffLabel;

	private bool mSettingsTextDone;

	private Material mSettingsMaterial;

	private int mPageOpenedFrame = -1;

	private static UIFont mDisgustingFont;

	private static bool mDisgustingFontResolved;

	private static UIFont mHandDrawnFont;

	private static bool mHandDrawnFontResolved;

	private void OnEnable()
	{
		KeyBindings.EnsureLoaded();
		if (mResetCheckbox == null)
		{
			CreateResetCheckbox();
		}
		RebuildSettingsText();
		CreateControlsArrow();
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
			mResetCheckbox.GetComponent<UICheckbox>().isChecked = PlayerSave.ResetPending;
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
		// The bindings and levels pages are driven by their own code. While one
		// of them is up, the pad's A/B must not also be forwarded to NGUI: the
		// submit would activate the page arrow NGUI has selected and close the
		// page the moment A started a rebind.
		UICamera.padMenuSuppressed = (mControlsScreen != null || mAudioScreen != null || mDesktopScreen != null);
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
		UpdatePadLatch();
		if (mResetDialog != null)
		{
			return;
		}
		if (mDesktopScreen != null)
		{
			UpdateDesktopPage();
			return;
		}
		if (mAudioScreen != null)
		{
			UpdateAudioPage();
			if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.JoystickButton6) || PadMenuButton.Pressed())
			{
				CloseAudio();
			}
			return;
		}
		if (mControlsScreen == null)
		{
			UpdateControlsArrow();
			// The forward arrow behaves like every other menu button: the pad
			// and keyboard highlight it first, then A/Enter confirms the page
			// change. Acting on the direction key alone skipped that step and
			// made it far too easy to leave the page by accident.
		}
		else if (mControlsCapture)
		{
			UpdateControlsPage();
		}
		else if (PageCancelPressed())
		{
			CloseControls();
		}
		else
		{
			UpdateControlsPage();
		}
	}

	private void UpdatePadLatch()
	{
		float x = Input.GetAxisRaw("PadDpadHorizontal");
		float stick = Input.GetAxisRaw("PadHorizontal");
		bool rightHeld = x > 0.6f || stick > 0.6f;
		bool leftHeld = x < -0.6f || stick < -0.6f;
		mPadRightDown = rightHeld && !mPadRightHeld;
		mPadLeftDown = leftHeld && !mPadLeftHeld;
		mPadRightHeld = rightHeld;
		mPadLeftHeld = leftHeld;
		float y = Input.GetAxisRaw("PadDpadVertical");
		float stickY = Input.GetAxisRaw("PadVertical");
		bool upHeld = y > 0.6f || stickY > 0.6f;
		bool downHeld = y < -0.6f || stickY < -0.6f;
		mPadUpDown = upHeld && !mPadUpHeld;
		mPadDownDown = downHeld && !mPadDownHeld;
		mPadUpHeld = upHeld;
		mPadDownHeld = downHeld;
	}

	// Escape, the pad's Back/Start buttons and B still leave a page at once.
	// The arrows are different: they are highlighted first and only change the
	// page when A or Enter confirms, so stepping onto one can be undone.
	private bool PageCancelPressed()
	{
		return PadMenuButton.Pressed()
			|| Input.GetKeyDown(KeyCode.JoystickButton1);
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
		UICamera.padMenuSuppressed = false;
		if (mResetDialog != null)
		{
			CloseResetDialog(false);
		}
		if (mControlsScreen != null)
		{
			CloseControls();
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
		// The typed caption replaces the sprite's lettering; keep it on the
		// same footprint as whichever difficulty word the art just selected.
		if (mSettingsDiffLabel != null)
		{
			mSettingsDiffLabel.text = DifficultyCaption(DataManager.Instance.DiffLevel);
			FitLabelWidth(mSettingsDiffLabel, Mathf.Abs(component.transform.localScale.x));
		}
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
			// Play returns null when the music item is not loaded in this
			// scene (the options screen can be reached before it is), so the
			// priority tweak has to wait for a real object.
			if (audioObject != null && audioObject.audio != null)
			{
				audioObject.audio.priority = 0;
			}
			DataManager.Instance.MusicOn = true;
		}
		else
		{
			AudioController.Stop(SoundSwitch.Instance.Music);
			DataManager.Instance.MusicOn = false;
		}
		AudioLevels.Apply();
	}

	private void SoundCheckboxClick(GameObject go)
	{
		// The checkbox is the mute; the level itself comes from the levels page.
		DataManager.Instance.SoundOn = SoundCheckbox.GetComponent<UICheckbox>().isChecked;
		AudioLevels.Apply();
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
		CreateResetLabel(clone);
	}

	// Draws the supplied "RESET SAVE" art where the (hidden) Cloud Sync caption
	// sits. The words are one texture rather than typed text because the
	// reference lettering is hand drawn with irregular sizes and baselines (the
	// R, A and the small body letters all differ), which a font cannot match.
	// The wording is fixed, so the old "ESET ARMED" variant is gone: ticking the
	// box opens the confirmation dialog right away.
	private void CreateResetLabel(GameObject checkbox)
	{
		Transform panel = checkbox.transform.parent.parent;
		Transform cloudLabel = FindChild(panel, "Sprite (CloudSync)");
		Transform parent = cloudLabel != null ? cloudLabel.parent : panel;
		Texture2D art = Resources.Load("materials/ui/reset save row", typeof(Texture2D)) as Texture2D;
		if (art == null)
		{
			return;
		}
		GameObject go = new GameObject("Reset save label");
		go.layer = parent.gameObject.layer;
		go.transform.parent = parent;
		go.transform.localRotation = Quaternion.identity;
		UITexture texture = go.AddComponent<UITexture>();
		// Unlit/Texture ignores alpha, so take the transparent shader from the
		// caption face's material instead of Shader.Find, which does not see
		// this shader in a player build.
		UIFont font = FindHandDrawnFont();
		if (font == null || font.material == null)
		{
			UnityEngine.Object.Destroy(go);
			return;
		}
		texture.shader = font.material.shader;
		texture.mainTexture = art;
		texture.pivot = UIWidget.Pivot.Center;
		texture.depth = 30;
		// The menu is authored at UIRoot's 640 px reference height, which this
		// screen draws at 1080/640 = 1.6875 px per unit. Drawing the art at
		// 1 art pixel per screen pixel keeps its ink at the supplied 452x88,
		// so the local size is simply the texture size divided by that scale.
		const float pixelScale = 1.6875f;
		texture.transform.localScale = new Vector3(538f / pixelScale, 157f / pixelScale, 1f);
		float z = ((cloudLabel == null) ? -193.23053f : cloudLabel.localPosition.z);
		float left = ((cloudLabel == null) ? 47f : cloudLabel.localPosition.x - cloudLabel.localScale.x * 0.5f);
		// The art has 44 px of empty space on its left and its body sits 34.5 px
		// below the canvas middle. Those offsets are removed so the ink starts
		// at the caption column and the words rest on the same baseline as the
		// other rows instead of hanging below the checkbox.
		texture.transform.localPosition = new Vector3(left + 225f / pixelScale, -229.87f, z);
	}

	// The options page is the last screen still lettered with the old sprite
	// artwork. The bindings, desktop and audio pages all draw their wording in
	// the traced screenshot face, so the same captions are typed over this
	// page as well: each original sprite is switched off and a label is centred
	// on its old position, sized to the sprite's footprint so no row moves.
	private void RebuildSettingsText()
	{
		if (mSettingsTextDone || mResetCheckbox == null)
		{
			return;
		}
		Transform panel = mResetCheckbox.transform.parent.parent;
		if (panel == null)
		{
			return;
		}
		mSettingsTextDone = true;
		ReplaceSettingsCaption(panel, "Sprite (Difficulty)", "DIFFICULTY", 285f);
		ReplaceSettingsCaption(panel, "Sprite (Music)", "MUSIC", 154f);
		ReplaceSettingsCaption(panel, "Sprite (Sound)", "SOUND", 151f);
		ReplaceSettingsCaption(panel, "Sprite (PlayIntro)", "PLAY INTRO", 306f);
		ReplaceSettingsCaption(panel, "Sprite (AutoWeapon)", "AUTO WEAPON", 352f);
		ReplaceSettingsCaption(panel, "Sprite (PlayTutorial)", "TUTORIAL", 253f);
		ReplaceSettingsCaption(panel, "Sprite (CloudSync)", "RESET SAVE", 286f);
		mSettingsDiffLabel = ReplaceSettingsCaption(panel, "Sprite (DiffLevel)", DifficultyCaption(DataManager.Instance.DiffLevel), 174f);
		UILabel settingsTitle = ReplaceSettingsCaption(panel, "Settings title", "SETTINGS", 0f);
		if (settingsTitle != null)
		{
			// Same face and size as the CONTROLS, DESKTOP and AUDIO headings.
			settingsTitle.transform.localScale = new Vector3(20.5f, 20.5f, 1f);
		}
		// The reset row arrived as a drawn word texture; the typed caption above
		// supersedes it, so the old art is switched off with the rest.
		Transform resetArt = FindChild(panel, "Reset save label");
		if (resetArt != null)
		{
			resetArt.gameObject.SetActive(false);
		}
	}

	private UILabel ReplaceSettingsCaption(Transform panel, string artName, string text, float width)
	{
		Transform art = FindChild(panel, artName);
		if (art == null)
		{
			return null;
		}
		Transform parent = art.parent;
		Vector3 position = art.localPosition;
		// The sprite stays in the scene (DifficultyChanged still talks to it),
		// but its lettering must not show through the typed caption.
		art.gameObject.SetActive(false);
		UILabel label = CreateMenuLabel(parent, FindScreenshotFont());
		if (label == null)
		{
			return null;
		}
		label.depth = 30;
		label.pivot = UIWidget.Pivot.Center;
		label.text = text;
		label.color = Color.white;
		label.transform.localPosition = position;
		if (width > 0f)
		{
			FitLabelWidth(label, width);
		}
		ApplySettingsMaterial(label);
		if (UICamera.padDiagnostics)
		{
			Debug.Log("RELABEL " + artName + " -> " + text + " width=" + width);
		}
		return label;
	}

	// The captions keep a material of their own: one draw call for all of them,
	// sorted by their depth over the wall art, and out of reach of the reset
	// box's cleanup, which destroys the dialog and page overrides on close.
	private void ApplySettingsMaterial(UILabel label)
	{
		if (label == null || label.font == null || label.font.material == null)
		{
			return;
		}
		if (mSettingsMaterial == null)
		{
			mSettingsMaterial = new Material(label.font.material);
		}
		label.material = mSettingsMaterial;
	}

	// The traced face is wider than the old sprite letters at the same height.
	// Matching the width keeps the two columns and the difficulty arrows where
	// they were instead of letting the words collide with them.
	private static void FitLabelWidth(UILabel label, float width)
	{
		if (label == null)
		{
			return;
		}
		Vector2 printed = label.relativeSize;
		if (printed.x <= 0.001f)
		{
			return;
		}
		float scale = Mathf.Clamp(width / printed.x, 6f, 40f);
		label.transform.localScale = new Vector3(scale, scale, 1f);
	}

	private static string DifficultyCaption(DifficultyLevel level)
	{
		switch (level)
		{
		case DifficultyLevel.Normal:
			return "NORMAL";
		case DifficultyLevel.Hard:
			return "HARD";
		case DifficultyLevel.Insane:
			return "INSANE";
		default:
			return "EASY";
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
			LogDialogFont(title, "title");
			LogDialogFont(warning, "warning");
		}
		// No sits on the left so the pad's default pick is the safe answer.
		mResetNo = CreateDialogButton(root.transform, "Reset no", "NO", new Vector3(x - 130f, y - 142f, z), layer, ResetNoClick);
		mResetYes = CreateDialogButton(root.transform, "Reset yes", "YES", new Vector3(x + 130f, y - 142f, z), layer, ResetYesClick);
		if (UICamera.padDiagnostics)
		{
			UILabel[] all = root.GetComponentsInChildren<UILabel>(true);
			for (int i = 0; i < all.Length; i++)
			{
				UILabel l = all[i];
				if (l != null)
				{
					Debug.Log("FONT under " + l.transform.parent.name + "/" + l.name + " active=" + l.gameObject.activeSelf + " depth=" + l.depth + " text='" + l.text + "' font=" + ((l.font == null) ? "null" : l.font.name));
				}
			}
		}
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
			KeyBindings.ResetAll();
			SetResetChecked(false);
			Debug.Log("[Reset] profile erased");
		}
		else
		{
			PlayerSave.SetResetPending(false);
			SetResetChecked(false);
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
			mDialogMaterialSource = null;
		}
		if (mPageMaterial != null)
		{
			UnityEngine.Object.Destroy(mPageMaterial);
			mPageMaterial = null;
			mPageMaterialSource = null;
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
		UILabel label = CreateMenuLabel(go.transform, FindDamagedGoodsFont());
		if (label != null)
		{
			label.pivot = UIWidget.Pivot.Center;
			label.depth = 120;
			label.text = caption;
			label.transform.localScale = new Vector3(26f, 26f, 1f);
			// Centre on the pill. The old face left capital letters sitting
			// high inside the line box; Damaged Goods needs a smaller lift, so
			// the wording stays optically centred on the green artwork.
			label.transform.localPosition = new Vector3(0f, 13.5f, -12f);
			ApplyDialogMaterial(label);
			LogDialogFont(label, name);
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
		// One override per font: the dialog keeps Disgusting Behavior while the
		// bindings and levels pages use the traced face, and both may be alive
		// in the same visit to this screen. A single shared material would send
		// one page's labels through the other page's atlas.
		Material source = label.font.material;
		if (mDialogMaterial != null && mDialogMaterialSource == source)
		{
			label.material = mDialogMaterial;
			return;
		}
		if (mPageMaterial != null && mPageMaterialSource == source)
		{
			label.material = mPageMaterial;
			return;
		}
		if (mDialogMaterial == null)
		{
			mDialogMaterial = new Material(source);
			mDialogMaterialSource = source;
			label.material = mDialogMaterial;
			return;
		}
		if (mPageMaterial == null)
		{
			mPageMaterial = new Material(source);
			mPageMaterialSource = source;
			label.material = mPageMaterial;
			return;
		}
		// A third face: fall back to the dialog override rather than leaving the
		// label on the shared atlas material and out of order.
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

	// The newest hand drawn face, traced from the game's own lettering (see
	// Tools/Fonts/FangzHD Screenshot). The atlas also carries the old face's
	// digits and punctuation, which the traced letters do not have yet.
	private static UIFont mScreenshotFont;

	private static bool mScreenshotFontResolved;

	private static UIFont FindScreenshotFont()
	{
		if (mScreenshotFontResolved)
		{
			return mScreenshotFont;
		}
		mScreenshotFontResolved = true;
		GameObject prefab = Resources.Load("materials/ngui fonts/hd/fangz screenshot/FangzHD Screenshot Font HD") as GameObject;
		if (prefab != null)
		{
			mScreenshotFont = prefab.GetComponent<UIFont>();
		}
		if (mScreenshotFont == null)
		{
			mScreenshotFont = FindDisgustingFont();
		}
		return mScreenshotFont;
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

	// The confirmation box's buttons wear the game's own menu face. The TTF
	// bake under "damaged goods" is that face; it is distinct from the cleaner
	// hand drawn labels and from the traced page captions.
	private static UIFont FindDamagedGoodsFont()
	{
		UIFont font = FindMenuFont();
		if (font == null)
		{
			font = FindDisgustingFont();
		}
		if (font == null)
		{
			font = FindScreenshotFont();
		}
		return font;
	}

	private static void LogDialogFont(UILabel label, string what)
	{
		if (!UICamera.padDiagnostics || label == null)
		{
			return;
		}
		string fontName = (label.font == null) ? "null" : label.font.name;
		string matName = (label.material == null) ? "null" : label.material.name;
		Debug.Log("FONT " + what + " text=" + label.text + " font=" + fontName + " mat=" + matName + " size=" + label.transform.localScale.x);
	}

	// The port adds keyboard, mouse and Xbox 360 pad bindings that the touch
	// build never had, and until now nothing in the game said what they were.
	// Options has a second page behind it: pressing right on the arrow keys,
	// D, the pad's D-pad or the left stick slides over to a plain list of the
	// bindings. Left, Escape and the pad's Back/Start return to options.
	private GameObject mControlsScreen;

	private GameObject mControlsArrow;

	// The arrows drawn by the individual pages, plus the one the direction
	// keys are currently sitting on. Highlighting an arrow only selects it;
	// A or Enter then changes the page.
	private GameObject mControlsBackArrow;

	private GameObject mControlsNextArrow;

	private GameObject mDesktopBackArrow;

	private GameObject mDesktopNextArrow;

	private GameObject mFocusedArrow;

	private GameObject mAudioBackArrow;

	private bool mPadRightHeld;

	private bool mPadLeftHeld;

	private bool mPadRightDown;

	private bool mPadLeftDown;

	private bool mPadUpHeld;

	private bool mPadDownHeld;

	private bool mPadUpDown;

	private bool mPadDownDown;

	private static Texture2D mSolidTexture;

	// One row per binding. Fixed rows have a -1 in RowBind; the rest store the
	// BindAction number so a rebind can refresh the cells.
	private static readonly string[] RowCommands =
	{
		"MOVE", "ATTACK", "JUMP", "WEAPON NEXT", "WEAPON PREV", "PAUSE", "MENUS", "TEXT BOXES"
	};

	private static readonly string[] RowFixedKeys =
	{
		"WASD OR ARROWS", null, null, null, null, "ESC", "ESC, CLICK, ARROWS", "ESC OR CLICK"
	};

	private static readonly string[] RowFixedPad =
	{
		"LEFT STICK OR D-PAD", null, null, null, null, "START OR BACK", "A, D-PAD, START", "A OR X"
	};

	private static readonly int[] RowBind =
	{
		-1, (int)BindAction.Attack, (int)BindAction.Jump, (int)BindAction.WeaponNext, (int)BindAction.WeaponPrev, -1, -1, -1
	};

	private UILabel[] mRowCommand;

	private UILabel[] mRowKeys;

	private UILabel[] mRowPad;

	private UILabel mControlsStatus;

	private float mRowY;

	private float mRowStep;

	private float mRowX0;

	private float mRowX1;

	private int mSelectedRow = 1;

	private bool mControlsCapture;

	private BindAction mCapturing = BindAction.Attack;

	private static KeyCode[] mAllKeys;

	// The options page carries the same pair of edge arrows as the map and the
	// warehouse, and the pad's left/right are handed straight to them. This
	// page's arrows are ordinary menu buttons (highlight, then A or Enter), so
	// UICamera only needs to know which objects they are.
	public GameObject ForwardArrow
	{
		get
		{
			return mControlsArrow;
		}
	}

	// True only while the options page itself is up. A sub-page or the reset
	// confirmation replaces its buttons, so the arrows must not be offered then.
	public bool IsMainPage
	{
		get
		{
			return mResetDialog == null && mControlsScreen == null && mDesktopScreen == null && mAudioScreen == null;
		}
	}

	public static SettingsViewController ActiveMainPage()
	{
		SettingsViewController[] array = (SettingsViewController[])UnityEngine.Object.FindObjectsOfType(typeof(SettingsViewController));
		for (int i = 0; i < array.Length; i++)
		{
			SettingsViewController settings = array[i];
			if (settings != null && settings.enabled && NGUITools.GetActive(settings.gameObject)
				&& settings.IsMainPage
				&& settings.BackButton != null && settings.BackButton.activeInHierarchy
				&& settings.ForwardArrow != null && settings.ForwardArrow.activeInHierarchy)
			{
				return settings;
			}
		}
		return null;
	}

	// The two difficulty triangles sit above the checkbox columns but far to
	// their right, so the plain geometry walk never found them: from a top-row
	// checkbox up it picked the header arrow, and down from the arrow landed
	// on MUSIC. These few edges make the row part of the up/down route. Any
	// step not listed here keeps the normal walk.
	public GameObject VerticalNeighbour(GameObject current, int direction)
	{
		if (!IsMainPage || current == null)
		{
			return null;
		}
		if (direction < 0)
		{
			if (current == BackButton)
			{
				return LessDifficulty;
			}
			if (current == LessDifficulty)
			{
				return MusicCheckbox;
			}
			if (current == MoreDifficulty)
			{
				return IntroCheckbox;
			}
		}
		else if (direction > 0)
		{
			if (current == MusicCheckbox)
			{
				return LessDifficulty;
			}
			if (current == IntroCheckbox)
			{
				return MoreDifficulty;
			}
			// Above the row are the two header arrows; keep each triangle's
			// up step on its own side instead of letting the geometry search
			// send the left one to the right-hand arrow.
			if (current == LessDifficulty)
			{
				return BackButton;
			}
			if (current == MoreDifficulty)
			{
				return ForwardArrow;
			}
		}
		return null;
	}

	// While one of the difficulty triangles is focused, left/right step across
	// the pair; at the pair's outer edges the step falls through to the header
	// arrows. Every other control keeps the one-press jump to Back/Forward.
	public GameObject HorizontalNeighbour(GameObject current, int direction)
	{
		if (!IsMainPage || current == null)
		{
			return null;
		}
		if (current == LessDifficulty && direction > 0)
		{
			return MoreDifficulty;
		}
		if (current == MoreDifficulty && direction < 0)
		{
			return LessDifficulty;
		}
		return null;
	}

	// The difficulty arrows change a value rather than the screen, so the pad
	// keeps the highlight on them after A. Without this, PadClick cleared the
	// selection and the next A landed on the page's default button.
	public bool KeepsPadFocus(GameObject go)
	{
		return go != null && (go == LessDifficulty || go == MoreDifficulty);
	}

	private void OpenControls()
	{
		if (mControlsScreen != null || mResetCheckbox == null)
		{
			return;
		}
		Transform panel = mResetCheckbox.transform.parent;
		Transform screenRoot = FindSettingsRoot(mResetCheckbox.transform);
		int layer = mResetCheckbox.layer;
		GameObject root = new GameObject("Controls screen");
		root.layer = layer;
		root.transform.parent = panel;
		root.transform.localPosition = Vector3.zero;
		root.transform.localRotation = Quaternion.identity;
		root.transform.localScale = Vector3.one;
		mControlsScreen = root;
		// The Enter or A that confirmed the options arrow is still down on the
		// frame this page appears. Swallow that frame so it cannot start a
		// rebind before the visitor has even seen the list.
		mPageOpenedFrame = Time.frameCount;
		UICamera.ClearMenuSelection();
		// The options' own wall art stays put: the page only fades the
		// lettering and the controls out, so the list sits on the same
		// background as the screen it came from.
		float z = -60f;
		float textZ = z - 6f;
		Vector3 centre = PanelPoint(panel, 0.5f, 0.5f);
		UILabel title = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (title != null)
		{
			title.depth = 120;
			title.pivot = UIWidget.Pivot.Center;
			title.text = "CONTROLS";
			title.transform.localScale = new Vector3(20.5f, 20.5f, 1f);
			title.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.9315f).y, textZ);
			title.color = Color.white;
			ApplyDialogMaterial(title);
		}
		float actionX = PanelPoint(panel, 0.1f, 0.5f).x;
		float keyboardX = PanelPoint(panel, 0.305f, 0.5f).x;
		float padX = PanelPoint(panel, 0.66f, 0.5f).x;
		mRowY = PanelPoint(panel, 0.5f, 0.665f).y;
		mRowStep = mRowY - PanelPoint(panel, 0.5f, 0.602f).y;
		mRowX0 = PanelPoint(panel, 0.075f, 0.5f).x;
		mRowX1 = PanelPoint(panel, 0.93f, 0.5f).x;
		float headerY = PanelPoint(panel, 0.5f, 0.755f).y;
		CreateControlsLabel(root.transform, "COMMAND", actionX, headerY, textZ, 11f, new Color(1f, 0.72f, 0.15f, 1f));
		CreateControlsLabel(root.transform, "KEYBOARD + MOUSE", keyboardX, headerY, textZ, 11f, new Color(1f, 0.72f, 0.15f, 1f));
		CreateControlsLabel(root.transform, "XBOX PAD", padX, headerY, textZ, 11f, new Color(1f, 0.72f, 0.15f, 1f));
		mRowCommand = new UILabel[RowCommands.Length];
		mRowKeys = new UILabel[RowCommands.Length];
		mRowPad = new UILabel[RowCommands.Length];
		for (int i = 0; i < RowCommands.Length; i++)
		{
			float rowY = mRowY - mRowStep * (float)i;
			mRowCommand[i] = CreateControlsLabel(root.transform, RowCommands[i], actionX, rowY, textZ, 11f, Color.white);
			string keyText = (RowFixedKeys[i] != null) ? RowFixedKeys[i] : KeyBindings.KeysLabel((BindAction)RowBind[i]);
			string padText = (RowFixedPad[i] != null) ? RowFixedPad[i] : KeyBindings.PadLabel((BindAction)RowBind[i]);
			mRowKeys[i] = CreateControlsLabel(root.transform, keyText, keyboardX, rowY, textZ, 11f, Color.white);
			mRowPad[i] = CreateControlsLabel(root.transform, padText, padX, rowY, textZ, 11f, Color.white);
			if (RowBind[i] >= 0)
			{
				CreateRowHit(root.transform, rowY, i);
			}
		}
		mControlsStatus = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (mControlsStatus != null)
		{
			mControlsStatus.depth = 120;
			mControlsStatus.pivot = UIWidget.Pivot.Center;
			mControlsStatus.text = DefaultControlsHint();
			mControlsStatus.transform.localScale = new Vector3(10f, 10f, 1f);
			mControlsStatus.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.168f).y, textZ);
			ApplyDialogMaterial(mControlsStatus);
		}
		UILabel hint = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (hint != null)
		{
			hint.depth = 120;
			hint.pivot = UIWidget.Pivot.Center;
			hint.text = "LEFT/RIGHT HIGHLIGHT AN ARROW - ENTER OR A TO GO - ESC BACK";
			hint.transform.localScale = new Vector3(10f, 10f, 1f);
			hint.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.1f).y, textZ);
			hint.color = new Color(0.72f, 0.75f, 0.8f, 1f);
			ApplyDialogMaterial(hint);
		}
		// Both arrows belong to the options page; this page brings its own.
		if (BackButton != null)
		{
			BackButton.SetActive(false);
		}
		if (mControlsArrow != null)
		{
			mControlsArrow.SetActive(false);
		}
		mControlsBackArrow = CreatePageArrow(root.transform, panel, false, "Back arrow", delegate(GameObject clicked)
		{
			CloseControls();
		});
		mControlsNextArrow = CreatePageArrow(root.transform, panel, true, "Desktop arrow", delegate(GameObject clicked)
		{
			OpenDesktop();
		});
		HideSettingsArt(screenRoot, root);
		BlockOptionsInput(root);
		mSelectedRow = FirstBindableRow();
		mControlsCapture = false;
		HighlightSelection();
		Debug.Log("[Controls] screen shown");
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			StartJob(CaptureControlsShot());
		}
	}

	private int FirstBindableRow()
	{
		for (int i = 0; i < RowBind.Length; i++)
		{
			if (RowBind[i] >= 0)
			{
				return i;
			}
		}
		return 0;
	}

	private void SelectRow(int step)
	{
		int row = mSelectedRow;
		for (int guard = 0; guard < RowBind.Length; guard++)
		{
			row = (row + step + RowBind.Length) % RowBind.Length;
			if (RowBind[row] >= 0)
			{
				break;
			}
		}
		if (row != mSelectedRow)
		{
			mSelectedRow = row;
			HighlightSelection();
			SetControlsStatus(DefaultControlsHint());
		}
	}

	private void HighlightSelection()
	{
		if (mRowCommand == null)
		{
			return;
		}
		Color amber = new Color(1f, 0.72f, 0.15f, 1f);
		for (int i = 0; i < mRowCommand.Length; i++)
		{
			Color color = ((i == mSelectedRow) ? amber : Color.white);
			if (mRowCommand[i] != null)
			{
				mRowCommand[i].color = color;
			}
			if (mRowKeys[i] != null)
			{
				mRowKeys[i].color = color;
			}
			if (mRowPad[i] != null)
			{
				mRowPad[i].color = color;
			}
		}
	}

	private void SetControlsStatus(string text)
	{
		if (mControlsStatus != null)
		{
			mControlsStatus.text = text;
		}
	}

	private void BeginRebind(int row)
	{
		if (mControlsCapture || row < 0 || row >= RowBind.Length || RowBind[row] < 0)
		{
			return;
		}
		mSelectedRow = row;
		mControlsCapture = true;
		mCapturing = (BindAction)RowBind[row];
		HighlightSelection();
		SetControlsStatus("PRESS A KEY OR PAD BUTTON - ESC OR BACK CANCELS");
		if (mRowKeys[row] != null)
		{
			mRowKeys[row].text = "PRESS A KEY...";
		}
		if (mRowPad[row] != null)
		{
			mRowPad[row].text = "...";
		}
	}

	private void CancelRebind()
	{
		mControlsCapture = false;
		RefreshRow(mSelectedRow);
		if (mControlsStatus != null)
		{
			mControlsStatus.text = DefaultControlsHint();
		}
	}

	private void ApplyRebind(KeyCode code)
	{
		KeyBindings.Rebind(mCapturing, code);
		mControlsCapture = false;
		RefreshRow(mSelectedRow);
		if (mControlsStatus != null)
		{
			mControlsStatus.text = KeyBindings.Name(code) + " SET - ENTER OR A TO REBIND";
		}
		HighlightSelection();
	}

	private void RefreshRow(int row)
	{
		if (row < 0 || row >= RowBind.Length || RowBind[row] < 0)
		{
			return;
		}
		BindAction action = (BindAction)RowBind[row];
		if (mRowKeys[row] != null)
		{
			mRowKeys[row].text = KeyBindings.KeysLabel(action);
		}
		if (mRowPad[row] != null)
		{
			mRowPad[row].text = KeyBindings.PadLabel(action);
		}
	}

	private void CreateRowHit(Transform parent, float rowY, int row)
	{
		GameObject go = new GameObject("Row " + RowCommands[row]);
		go.layer = parent.gameObject.layer;
		go.transform.parent = parent;
		go.transform.localPosition = new Vector3((mRowX0 + mRowX1) * 0.5f, rowY, -60f);
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = new Vector3(mRowX1 - mRowX0, mRowStep * 0.82f, 1f);
		BoxCollider box = go.AddComponent<BoxCollider>();
		box.size = new Vector3(1f, 1f, 0.01f);
		UIEventListener.Get(go).onClick = delegate(GameObject clicked)
		{
			SelectRowAt(row);
		};
	}

	// A click or a pad sweep only moves the highlight; Enter or A starts
	// listening for the new button, so the same two controls work on every row.
	private void SelectRowAt(int row)
	{
		if (mControlsCapture || row < 0 || row >= RowBind.Length || RowBind[row] < 0)
		{
			return;
		}
		mSelectedRow = row;
		HighlightSelection();
		SetControlsStatus(DefaultControlsHint());
	}

	private static string DefaultControlsHint()
	{
		return "UP/DOWN TO PICK A ROW - ENTER OR PAD A TO REBIND";
	}

	// A right-pointing copy of the back arrow, placed by mirroring the back
	// button's position across the screen. It is the pointer to this page.
	private void CreateControlsArrow()
	{
		if (mControlsArrow != null || mResetCheckbox == null || BackButton == null)
		{
			return;
		}
		Transform panel = mResetCheckbox.transform.parent;
		GameObject go = CreateHighlightedArrow(panel, BackButton.layer, true, "Controls arrow", Vector3.zero, delegate(GameObject clicked)
		{
			Debug.Log("[Controls] arrow clicked");
			OpenControls();
		});
		if (go == null)
		{
			return;
		}
		mControlsArrow = go;
		UpdateControlsArrow();
		Debug.Log("[Controls] arrow created");
	}

	private void UpdateControlsArrow()
	{
		if (mControlsArrow == null || BackButton == null)
		{
			return;
		}
		Transform source = FindChild(BackButton.transform, "Sprite (button)");
		if (source == null)
		{
			return;
		}
		Transform panel = mControlsArrow.transform.parent;
		Vector3 local = panel.InverseTransformPoint(source.position);
		// The panel's own origin is not the middle of the screen, so the mirror
		// is taken in screen space: find where the back arrow sits between the
		// panel's left and right edge, then put this one the same distance in
		// from the other edge.
		Vector3 left = PanelPoint(panel, 0f, 0.5f);
		Vector3 right = PanelPoint(panel, 1f, 0.5f);
		float span = right.x - left.x;
		if (Mathf.Abs(span) < 0.0001f)
		{
			return;
		}
		float across = (local.x - left.x) / span;
		Vector3 target = PanelPoint(panel, 1f - across, 0.5f);
		mControlsArrow.transform.localPosition = new Vector3(target.x, local.y, local.z);
		if (!mArrowLogged)
		{
			mArrowLogged = true;
			Debug.Log("[Controls] arrow at " + mControlsArrow.transform.localPosition + " across=" + across);
		}
	}

	private bool mArrowLogged;

	// The pages carry the same pair of green arrows as the options screen:
	// left steps back, right steps on. They are copies of the back arrow,
	// including its glow and hover behaviours, so the shape, colour and
	// highlight all match without new art.
	private GameObject CreatePageArrow(Transform pageRoot, Transform panel, bool pointRight, string name, UIEventListener.VoidDelegate onClick)
	{
		if (BackButton == null || pageRoot == null || panel == null)
		{
			return null;
		}
		Transform source = FindChild(BackButton.transform, "Sprite (button)");
		if (source == null)
		{
			return null;
		}
		Vector3 local = panel.InverseTransformPoint(source.position);
		float x = local.x;
		if (pointRight)
		{
			// Mirror across the panel in screen space, the same way the options
			// page's forward arrow is placed.
			Vector3 left = PanelPoint(panel, 0f, 0.5f);
			Vector3 right = PanelPoint(panel, 1f, 0.5f);
			float span = right.x - left.x;
			if (Mathf.Abs(span) > 0.0001f)
			{
				float across = (local.x - left.x) / span;
				x = PanelPoint(panel, 1f - across, 0.5f).x;
			}
		}
		return CreateHighlightedArrow(pageRoot, pageRoot.gameObject.layer, pointRight, name, new Vector3(x, local.y, local.z), onClick);
	}

	// Direction keys move the highlight onto a page arrow, but the page only
	// changes once A or Enter confirms it. This mirrors the menu's Back button,
	// which is likewise highlighted before it does anything.
	private bool FocusPageArrow(GameObject arrow)
	{
		if (arrow == null || mFocusedArrow == arrow)
		{
			return false;
		}
		ClearPageArrowFocus();
		mFocusedArrow = arrow;
		UIFadeButton fade = arrow.GetComponent<UIFadeButton>();
		if (fade != null)
		{
			fade.SetFocus(true);
		}
		if (UICamera.padDiagnostics)
		{
			Debug.Log("ARROW FOCUS " + arrow.name);
		}
		return true;
	}

	private void ClearPageArrowFocus()
	{
		if (mFocusedArrow != null)
		{
			UIFadeButton fade = mFocusedArrow.GetComponent<UIFadeButton>();
			if (fade != null)
			{
				fade.SetFocus(false);
			}
			if (UICamera.padDiagnostics)
			{
				Debug.Log("ARROW CLEAR " + mFocusedArrow.name);
			}
		}
		mFocusedArrow = null;
	}

	private bool ConfirmPageArrow()
	{
		GameObject arrow = mFocusedArrow;
		if (arrow == null)
		{
			return false;
		}
		if (UICamera.padDiagnostics)
		{
			Debug.Log("ARROW CONFIRM " + arrow.name);
		}
		ClearPageArrowFocus();
		UIEventListener listener = UIEventListener.Get(arrow);
		if (listener != null && listener.onClick != null)
		{
			listener.onClick(arrow);
		}
		return true;
	}

	// Instantiate copies a live NGUI tween along with the sprite, including the
	// colour it is currently fading towards. Strip those so a copied button
	// starts from its own resting state instead of the source's highlight.
	private static void RemoveCopiedTweens(GameObject go)
	{
		TweenColor[] colors = go.GetComponents<TweenColor>();
		for (int i = 0; i < colors.Length; i++)
		{
			if (colors[i] != null)
			{
				colors[i].enabled = false;
				UnityEngine.Object.Destroy(colors[i]);
			}
		}
	}

	// The original Back button is more than its arrow sprite: it also carries
	// a glow sprite that fades in on hover, plus a small scale-up. Copying only
	// the sprite made the new arrows dead to the mouse and invisible to pad
	// focus, so rebuild the whole button around the copied art.
	private GameObject CreateHighlightedArrow(Transform parent, int layer, bool pointRight, string name, Vector3 localPosition, UIEventListener.VoidDelegate onClick)
	{
		if (BackButton == null || parent == null)
		{
			return null;
		}
		Transform source = FindChild(BackButton.transform, "Sprite (button)");
		if (source == null)
		{
			return null;
		}
		GameObject go = new GameObject(name);
		go.layer = layer;
		go.transform.parent = parent;
		go.transform.localRotation = Quaternion.identity;
		go.transform.localPosition = localPosition;
		go.transform.localScale = Vector3.one;

		GameObject arrow = (GameObject)UnityEngine.Object.Instantiate(source.gameObject);
		arrow.name = "Sprite (button)";
		arrow.layer = layer;
		arrow.transform.parent = go.transform;
		arrow.transform.localPosition = Vector3.zero;
		arrow.transform.localRotation = Quaternion.identity;
		RemoveCopiedTweens(arrow);
		// Assigning .parent keeps the child's world scale, so the sprite
		// cancels its parent's scale. Mirror the art here instead of scaling
		// the button object: that also keeps the box collider right-handed.
		Vector3 arrowScale = arrow.transform.localScale;
		if (pointRight)
		{
			arrowScale.x = -arrowScale.x;
			arrow.transform.localScale = arrowScale;
		}
		UISprite arrowSprite = arrow.GetComponent<UISprite>();
		if (arrowSprite != null)
		{
			arrowSprite.depth = 118;
		}
		arrow.SetActive(true);

		GameObject glow = null;
		Transform glowSource = FindChild(BackButton.transform, "Sprite (buttonHightlight)");
		if (glowSource != null)
		{
			glow = (GameObject)UnityEngine.Object.Instantiate(glowSource.gameObject);
			glow.name = glowSource.name;
			glow.layer = layer;
			glow.transform.parent = go.transform;
			// Mirror the glow with the arrow it belongs to, including the
			// couple of pixels it is offset by.
			Vector3 glowPosition = glowSource.localPosition;
			Vector3 glowScale = glowSource.localScale;
			if (pointRight)
			{
				glowPosition.x = -glowPosition.x;
				glowScale.x = -glowScale.x;
			}
			glow.transform.localPosition = glowPosition;
			glow.transform.localRotation = Quaternion.identity;
			glow.transform.localScale = glowScale;
			// The source glow is a live button highlight: NGUI adds a runtime
			// TweenColor to it the first time the Back arrow lights up, and
			// Instantiate copies that running tween. The copy would fade itself
			// to white the moment it is activated, which is why every copied
			// arrow used to sit lit all the time.
			RemoveCopiedTweens(glow);
			UISprite glowSprite = glow.GetComponent<UISprite>();
			if (glowSprite != null)
			{
				glowSprite.depth = 117;
				glowSprite.color = new Color(1f, 1f, 1f, 0f);
			}
			glow.SetActive(false);
		}

		BoxCollider sourceBox = BackButton.GetComponent<BoxCollider>();
		BoxCollider box = go.AddComponent<BoxCollider>();
		box.isTrigger = true;
		if (sourceBox != null)
		{
			box.size = sourceBox.size;
			box.center = sourceBox.center;
		}
		else
		{
			box.size = new Vector3(78f, 78f, 0.01f);
		}

		if (glow != null)
		{
			UIFadeButton fade = go.AddComponent<UIFadeButton>();
			fade.tweenTarget = glow;
			fade.hover = Color.white;
			fade.pressed = Color.white;
			fade.duration = 0.25f;
		}

		UIEventListener.Get(go).onClick = onClick;
		return go;
	}

	private void UpdateControlsPage()
	{
		if (Time.frameCount <= mPageOpenedFrame)
		{
			return;
		}
		if (mControlsCapture)
		{
			UpdateControlsCapture();
			return;
		}
		if (mPadUpDown || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
		{
			ClearPageArrowFocus();
			SelectRow(-1);
		}
		else if (mPadDownDown || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
		{
			ClearPageArrowFocus();
			SelectRow(1);
		}
		if (Input.GetMouseButtonDown(0))
		{
			// The row colliders sit in a panel drawn by one of the UI cameras
			// and clicking them did not reach this page, so map the pointer
			// straight onto the drawn rows instead.
			int clicked = ClickedRow(Input.mousePosition);
			if (clicked >= 0)
			{
				ClearPageArrowFocus();
				SelectRowAt(clicked);
			}
		}
		if (mPadLeftDown || Input.GetKeyDown(KeyCode.LeftArrow))
		{
			if (FocusPageArrow(mControlsBackArrow))
			{
				SetControlsStatus("ENTER OR PAD A TO GO BACK");
			}
		}
		else if (mPadRightDown || Input.GetKeyDown(KeyCode.RightArrow))
		{
			if (FocusPageArrow(mControlsNextArrow))
			{
				SetControlsStatus("ENTER OR PAD A TO GO TO DESKTOP");
			}
		}
		if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.JoystickButton0))
		{
			if (!ConfirmPageArrow())
			{
				BeginRebind(mSelectedRow);
			}
		}
	}

	private int ClickedRow(Vector3 mouse)
	{
		if (mRowCommand == null)
		{
			return -1;
		}
		float[] screenY = new float[mRowCommand.Length];
		bool[] valid = new bool[mRowCommand.Length];
		Camera view = null;
		for (int i = 0; i < mRowCommand.Length; i++)
		{
			if (RowBind[i] < 0 || mRowCommand[i] == null)
			{
				continue;
			}
			UICamera camera = UICamera.FindCameraForLayer(mRowCommand[i].gameObject.layer);
			if (camera == null || camera.cachedCamera == null)
			{
				continue;
			}
			view = camera.cachedCamera;
			screenY[i] = view.WorldToScreenPoint(mRowCommand[i].transform.position).y;
			valid[i] = true;
		}
		if (view == null)
		{
			return -1;
		}
		// Row spacing comes from the drawn rows themselves, so a scaled panel
		// still maps to the right band.
		float gap = 0f;
		for (int j = 1; j < valid.Length - 1; j++)
		{
			if (valid[j] && valid[j + 1])
			{
				float step = Mathf.Abs(screenY[j] - screenY[j + 1]);
				if (gap <= 0f || step < gap)
				{
					gap = step;
				}
			}
		}
		if (gap <= 0f)
		{
			gap = 70f;
		}
		float half = gap * 0.45f;
		for (int k = 0; k < valid.Length; k++)
		{
			if (valid[k] && Mathf.Abs(mouse.y - screenY[k]) <= half)
			{
				return k;
			}
		}
		return -1;
	}

	private void UpdateControlsCapture()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton6) || Input.GetKeyDown(KeyCode.JoystickButton7))
		{
			CancelRebind();
			return;
		}
		if (mAllKeys == null)
		{
			mAllKeys = (KeyCode[])Enum.GetValues(typeof(KeyCode));
		}
		for (int i = 0; i < mAllKeys.Length; i++)
		{
			KeyCode code = mAllKeys[i];
			if (code == KeyCode.None || code == KeyCode.Escape)
			{
				continue;
			}
			// The mouse keeps its own attack/jump duties; it is not captured.
			if (code >= KeyCode.Mouse0 && code <= KeyCode.Mouse6)
			{
				continue;
			}
			if (Input.GetKeyDown(code))
			{
				ApplyRebind(code);
				return;
			}
		}
	}

	private UIWidget[] mFadedWidgets;

	private Color[] mFadedColors;

	private GameObject[] mHiddenObjects;

	private Transform FindSettingsRoot(Transform from)
	{
		Transform root = from;
		while (root != null)
		{
			if (root.name == "Settings GUI")
			{
				return root;
			}
			root = root.parent;
		}
		return null;
	}

	// The options page is drawn by several NGUI panels at depths the runtime
	// sorts by material, so the page's own quad cannot reliably cover the
	// lettering. Fade the lettering and controls out instead, leaving the wall
	// art alone so this page shares the options background.
	private void HideSettingsArt(Transform screenRoot, GameObject page)
	{
		if (screenRoot == null || page == null)
		{
			return;
		}
		UIWidget[] widgets = screenRoot.GetComponentsInChildren<UIWidget>(true);
		mFadedWidgets = widgets;
		mFadedColors = new Color[widgets.Length];
		bool[] kept = new bool[widgets.Length];
		for (int i = 0; i < widgets.Length; i++)
		{
			UIWidget widget = widgets[i];
			if (widget == null)
			{
				continue;
			}
			mFadedColors[i] = widget.color;
			if (IsPageOrWall(widget, page))
			{
				kept[i] = true;
				continue;
			}
			Color color = widget.color;
			color.a = 0f;
			widget.color = color;
		}
		// Zero alpha alone is not enough: checkbox marks and animated pieces
		// put their own colour back when they tick, which is how a stray X
		// showed through this page. Switch the hidden widgets off as well, but
		// never a parent of something that has to stay on screen.
		List<GameObject> hidden = new List<GameObject>(widgets.Length);
		for (int j = 0; j < widgets.Length; j++)
		{
			if (widgets[j] == null || kept[j])
			{
				continue;
			}
			bool holdsKept = false;
			for (int k = 0; k < widgets.Length; k++)
			{
				if (kept[k] && widgets[k] != null && widgets[k].transform.IsChildOf(widgets[j].transform))
				{
					holdsKept = true;
					break;
				}
			}
			GameObject go = widgets[j].gameObject;
			if (!holdsKept && go.activeSelf)
			{
				hidden.Add(go);
				go.SetActive(false);
			}
		}
		mHiddenObjects = hidden.ToArray();
	}

	private static bool IsPageOrWall(UIWidget widget, GameObject page)
	{
		if (widget.transform.IsChildOf(page.transform))
		{
			return true;
		}
		UISprite sprite = widget as UISprite;
		return sprite != null && (sprite.spriteName == "Background with glass" || sprite.spriteName == "Background" || sprite.spriteName == "Outer structure");
	}

	private void RestoreSettingsArt()
	{
		if (mHiddenObjects != null)
		{
			for (int i = 0; i < mHiddenObjects.Length; i++)
			{
				if (mHiddenObjects[i] != null)
				{
					mHiddenObjects[i].SetActive(true);
				}
			}
			mHiddenObjects = null;
		}
		if (mFadedWidgets == null || mFadedColors == null)
		{
			ResetArrowGlow();
			return;
		}
		for (int j = 0; j < mFadedWidgets.Length; j++)
		{
			if (mFadedWidgets[j] != null)
			{
				mFadedWidgets[j].color = mFadedColors[j];
			}
		}
		mFadedWidgets = null;
		mFadedColors = null;
		ResetArrowGlow();
	}

	// The options' forward arrow can be captured while the pointer is over it
	// (it is the button that opens the page), and the saved colour is then the
	// lit highlight. Once the page closes there is no pointer event left to
	// fade that copy of the glow, so put it back to its resting state here
	// unless the pad is actually sitting on it.
	private void ResetArrowGlow()
	{
		if (mControlsArrow == null || UICamera.selectedObject == mControlsArrow)
		{
			return;
		}
		UIFadeButton fade = mControlsArrow.GetComponent<UIFadeButton>();
		if (fade != null)
		{
			fade.ResetGlow();
		}
	}

	private IEnumerator CaptureControlsShot()
	{
		yield return new WaitForSeconds(1f);
		TakeShot("uishot_controls.png");
	}

	private UILabel CreateControlsLabel(Transform parent, string text, float x, float y, float z, float size, Color color)
	{
		UILabel label = CreateMenuLabel(parent, FindScreenshotFont());
		if (label == null)
		{
			return null;
		}
		label.depth = 110;
		label.text = text;
		label.pivot = UIWidget.Pivot.Left;
		label.color = color;
		label.transform.localScale = new Vector3(size, size, 1f);
		label.transform.localPosition = new Vector3(x, y, z);
		ApplyDialogMaterial(label);
		return label;
	}

	private void CloseControls()
	{
		if (mControlsScreen == null)
		{
			return;
		}
		RestoreBlockedInput();
		RestoreSettingsArt();
		ClearPageArrowFocus();
		mControlsCapture = false;
		if (mControlsStatus != null)
		{
			mControlsStatus.text = DefaultControlsHint();
		}
		if (BackButton != null)
		{
			BackButton.SetActive(true);
		}
		if (mControlsArrow != null)
		{
			mControlsArrow.SetActive(true);
			UpdateControlsArrow();
		}
		UnityEngine.Object.Destroy(mControlsScreen);
		mControlsScreen = null;
		mControlsBackArrow = null;
		mControlsNextArrow = null;
		UICamera.ClearMenuSelection();
		Debug.Log("[Controls] screen hidden");
	}

	// The audio page is one step in from the bindings: SETTINGS, then
	// CONTROLS, then AUDIO. It keeps the same wall so the three screens read as
	// one stack, and the two rows are the music and effects levels.
	private GameObject mAudioScreen;

	private UILabel[] mAudioValue;

	private UILabel[] mAudioName;

	private GameObject[] mAudioFill;

	private GameObject[] mAudioKnob;

	private float mAudioTrackX0;

	private float mAudioTrackX1;

	private float mAudioTrackWidth;

	private float mAudioTrackHeight;

	private float mAudioRowMusic;

	private float mAudioRowSfx;

	private int mAudioSelected;

	private const float AudioTrackStart = 0.335f;

	private const float AudioTrackEnd = 0.72f;

	private const float AudioMusicRow = 0.6f;

	private const float AudioSfxRow = 0.455f;

	// Up/down walks the two sliders and then the back arrow, so the pad can
	// reach the arrow without leaving the page's own navigation.
	private const int AudioSlots = 3;

	private const int AudioArrow = 2;

	private void OpenAudio()
	{
		if (mAudioScreen != null || mResetCheckbox == null)
		{
			return;
		}
		// The two pages never share the screen: the bindings page is torn down
		// first so its fade and its collider block are undone cleanly.
		if (mControlsScreen != null)
		{
			CloseControls();
		}
		AudioLevels.EnsureLoaded();
		Transform panel = mResetCheckbox.transform.parent;
		Transform screenRoot = FindSettingsRoot(mResetCheckbox.transform);
		int layer = mResetCheckbox.layer;
		GameObject root = new GameObject("Audio screen");
		root.layer = layer;
		root.transform.parent = panel;
		root.transform.localPosition = Vector3.zero;
		root.transform.localRotation = Quaternion.identity;
		root.transform.localScale = Vector3.one;
		mAudioScreen = root;
		mPageOpenedFrame = Time.frameCount;
		UICamera.ClearMenuSelection();
		float z = -60f;
		float textZ = z - 6f;
		Vector3 centre = PanelPoint(panel, 0.5f, 0.5f);
		UILabel title = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (title != null)
		{
			title.depth = 120;
			title.pivot = UIWidget.Pivot.Center;
			title.text = "AUDIO";
			title.transform.localScale = new Vector3(20.5f, 20.5f, 1f);
			title.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.9315f).y, textZ);
			title.color = Color.white;
			ApplyDialogMaterial(title);
		}
		float nameX = PanelPoint(panel, 0.1f, 0.5f).x;
		float valueX = PanelPoint(panel, 0.775f, 0.5f).x;
		mAudioTrackX0 = PanelPoint(panel, AudioTrackStart, 0.5f).x;
		mAudioTrackX1 = PanelPoint(panel, AudioTrackEnd, 0.5f).x;
		mAudioTrackWidth = Mathf.Abs(mAudioTrackX1 - mAudioTrackX0);
		// One pixel-ish unit in this panel, used to size the bars against the
		// lettering rather than against a fixed guess.
		float unit = Mathf.Abs(PanelPoint(panel, 0.5f, 0.508f).y - PanelPoint(panel, 0.5f, 0.5f).y);
		mAudioTrackHeight = unit * 2f;
		mAudioRowMusic = PanelPoint(panel, 0.5f, AudioMusicRow).y;
		mAudioRowSfx = PanelPoint(panel, 0.5f, AudioSfxRow).y;
		mAudioName = new UILabel[2];
		mAudioValue = new UILabel[2];
		mAudioFill = new GameObject[2];
		mAudioKnob = new GameObject[2];
		float[] rows = new float[2] { mAudioRowMusic, mAudioRowSfx };
		string[] names = new string[2] { "MUSIC", "SOUND FX" };
		for (int i = 0; i < 2; i++)
		{
			float rowY = rows[i];
			mAudioName[i] = CreateControlsLabel(root.transform, names[i], nameX, rowY, textZ, 14f, Color.white);
			// The unfilled groove, the amber fill and the knob are three flat
			// quads: no atlas art exists for a slider in this build.
			CreateSolidQuad(root.transform, new Vector3((mAudioTrackX0 + mAudioTrackX1) * 0.5f, rowY, z), mAudioTrackWidth, mAudioTrackHeight, new Color(0f, 0f, 0f, 0.45f), 100);
			CreateSolidQuad(root.transform, new Vector3((mAudioTrackX0 + mAudioTrackX1) * 0.5f, rowY, z), mAudioTrackWidth, mAudioTrackHeight * 0.45f, new Color(1f, 1f, 1f, 0.18f), 101);
			mAudioFill[i] = CreateSolidQuad(root.transform, new Vector3(mAudioTrackX0, rowY, z), mAudioTrackWidth, mAudioTrackHeight, new Color(1f, 0.72f, 0.15f, 0.95f), 102);
			mAudioKnob[i] = CreateSolidQuad(root.transform, new Vector3(mAudioTrackX0, rowY, z - 1f), unit * 1.3f, mAudioTrackHeight * 2.4f, Color.white, 104);
			mAudioValue[i] = CreateControlsLabel(root.transform, "100%", valueX, rowY, textZ, 14f, Color.white);
			RefreshAudioRow(i);
		}
		mAudioSelected = 0;
		CreateControlsLabel(root.transform, "VOLUME", nameX, PanelPoint(panel, 0.5f, 0.7f).y, textZ, 12f, new Color(1f, 0.72f, 0.15f, 1f));
		UILabel hint = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (hint != null)
		{
			hint.depth = 120;
			hint.pivot = UIWidget.Pivot.Center;
			hint.text = "UP/DOWN PICK A ROW OR THE ARROW - LEFT/RIGHT ADJUSTS";
			hint.transform.localScale = new Vector3(10f, 10f, 1f);
			hint.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.225f).y, textZ);
			hint.color = new Color(0.8f, 0.82f, 0.86f, 1f);
			ApplyDialogMaterial(hint);
		}
		UILabel back = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (back != null)
		{
			back.depth = 120;
			back.pivot = UIWidget.Pivot.Center;
			back.text = "ENTER OR PAD A ON THE ARROW FOR DESKTOP - ESC ALSO GOES";
			back.transform.localScale = new Vector3(10f, 10f, 1f);
			back.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.16f).y, textZ);
			back.color = new Color(0.62f, 0.65f, 0.7f, 1f);
			ApplyDialogMaterial(back);
		}
		if (BackButton != null)
		{
			BackButton.SetActive(false);
		}
		if (mControlsArrow != null)
		{
			mControlsArrow.SetActive(false);
		}
		mAudioBackArrow = CreatePageArrow(root.transform, panel, false, "Back arrow", delegate(GameObject clicked)
		{
			CloseAudio();
		});
		HideSettingsArt(screenRoot, root);
		BlockOptionsInput(root);
		HighlightAudio();
		Debug.Log("[Audio] screen shown");
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			StartJob(CaptureAudioShot());
		}
	}

	private IEnumerator CaptureAudioShot()
	{
		yield return new WaitForSeconds(1f);
		TakeShot("uishot_audio.png");
	}

	private void CloseAudio()
	{
		if (mAudioScreen == null)
		{
			return;
		}
		TearDownAudio();
		// Back from the levels returns to the desktop page, the one that was
		// stepped through to get here, rather than skipping a page.
		OpenDesktop();
	}

	private void TearDownAudio()
	{
		if (mAudioScreen == null)
		{
			return;
		}
		RestoreBlockedInput();
		RestoreSettingsArt();
		ClearPageArrowFocus();
		UnityEngine.Object.Destroy(mAudioScreen);
		mAudioScreen = null;
		mAudioName = null;
		mAudioValue = null;
		mAudioFill = null;
		mAudioKnob = null;
		mAudioBackArrow = null;
		UICamera.ClearMenuSelection();
		Debug.Log("[Audio] screen hidden");
	}

	private void UpdateAudioPage()
	{
		if (mAudioScreen == null || mAudioFill == null)
		{
			return;
		}
		if (Time.frameCount <= mPageOpenedFrame)
		{
			return;
		}
		if (mPadUpDown || Input.GetKeyDown(KeyCode.UpArrow))
		{
			SelectAudio(-1);
		}
		else if (mPadDownDown || Input.GetKeyDown(KeyCode.DownArrow))
		{
			SelectAudio(1);
		}
		bool arrow = (mAudioSelected == AudioArrow);
		if (!arrow && (mPadLeftDown || Input.GetKeyDown(KeyCode.LeftArrow)))
		{
			SetAudioLevel(mAudioSelected, AudioLevel(mAudioSelected) - 0.05f);
		}
		else if (!arrow && (mPadRightDown || Input.GetKeyDown(KeyCode.RightArrow)))
		{
			SetAudioLevel(mAudioSelected, AudioLevel(mAudioSelected) + 0.05f);
		}
		if (arrow && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.JoystickButton0)))
		{
			// Same confirm rule as the other pages: the arrow is highlighted
			// first, then A or Enter leaves the page.
			ConfirmPageArrow();
			return;
		}
		// The mouse works the bars directly: pressing anywhere on a row jumps
		// the level to that spot and holding down drags it, so the sliders
		// behave like sliders without needing NGUI's drag plumbing.
		if (Input.GetMouseButton(0))
		{
			float vx = Input.mousePosition.x / (float)Screen.width;
			float vy = Input.mousePosition.y / (float)Screen.height;
			if (Mathf.Abs(vy - AudioMusicRow) < 0.05f)
			{
				mAudioSelected = 0;
				HighlightAudio();
				SetAudioLevel(0, (vx - AudioTrackStart) / (AudioTrackEnd - AudioTrackStart));
			}
			else if (Mathf.Abs(vy - AudioSfxRow) < 0.05f)
			{
				mAudioSelected = 1;
				HighlightAudio();
				SetAudioLevel(1, (vx - AudioTrackStart) / (AudioTrackEnd - AudioTrackStart));
			}
		}
	}

	private static float AudioLevel(int row)
	{
		return (row == 0) ? AudioLevels.Music : AudioLevels.Sfx;
	}

	private void SetAudioLevel(int row, float value)
	{
		value = Mathf.Clamp01(value);
		if (row == 0)
		{
			AudioLevels.Music = value;
		}
		else
		{
			AudioLevels.Sfx = value;
		}
		AudioLevels.Apply();
		RefreshAudioRow(row);
	}

	// Fill and knob are flat quads, so the level is shown by width and by the
	// knob's place along the groove.
	private void RefreshAudioRow(int row)
	{
		if (mAudioFill == null || mAudioFill[row] == null)
		{
			return;
		}
		float value = AudioLevel(row);
		float span = mAudioTrackX1 - mAudioTrackX0;
		float end = mAudioTrackX0 + span * value;
		GameObject fill = mAudioFill[row];
		fill.SetActive(value > 0.002f);
		fill.transform.localScale = new Vector3(Mathf.Abs(span) * value, mAudioTrackHeight, 1f);
		fill.transform.localPosition = new Vector3((mAudioTrackX0 + end) * 0.5f, (row == 0) ? mAudioRowMusic : mAudioRowSfx, fill.transform.localPosition.z);
		if (mAudioKnob[row] != null)
		{
			mAudioKnob[row].transform.localPosition = new Vector3(end, (row == 0) ? mAudioRowMusic : mAudioRowSfx, mAudioKnob[row].transform.localPosition.z);
		}
		if (mAudioValue[row] != null)
		{
			mAudioValue[row].text = Mathf.RoundToInt(value * 100f) + "%";
		}
	}

	private void SelectAudio(int step)
	{
		int selected = (mAudioSelected + step + AudioSlots) % AudioSlots;
		if (selected != mAudioSelected)
		{
			mAudioSelected = selected;
			HighlightAudio();
		}
	}

	private void HighlightAudio()
	{
		if (mAudioName == null)
		{
			return;
		}
		bool arrow = (mAudioSelected == AudioArrow);
		// Light the arrow itself when it is the selected slot, and drop that
		// glow again as soon as a slider row is picked.
		if (arrow)
		{
			FocusPageArrow(mAudioBackArrow);
		}
		else
		{
			ClearPageArrowFocus();
		}
		Color amber = new Color(1f, 0.72f, 0.15f, 1f);
		for (int i = 0; i < mAudioName.Length; i++)
		{
			Color color = (!arrow && i == mAudioSelected) ? amber : Color.white;
			if (mAudioName[i] != null)
			{
				mAudioName[i].color = color;
			}
			if (mAudioValue[i] != null)
			{
				mAudioValue[i].color = color;
			}
		}
		if (UICamera.padDiagnostics)
		{
			Debug.Log("AUDIO SELECT " + mAudioSelected);
		}
	}


	// The desktop page sits between the bindings and the levels: the same wall,
	// the same title treatment, one row per display setting. Up/down picks a
	// row; Enter, the pad's A or a click on the row changes it, which leaves the
	// arrows free to step between pages just like on the bindings page.
	private GameObject mDesktopScreen;

	private UILabel[] mDesktopName;

	private UILabel[] mDesktopValue;

	private int mDesktopSelected;

	private static readonly string[] DesktopRows =
	{
		"FULLSCREEN", "RESOLUTION", "VSYNC", "FRAME CAP", "TOUCH CONTROLS"
	};

	private static readonly int[] DesktopCaps = { 30, 60, 120, 0 };

	// Where each row sits, as a fraction of the page's height. The same table
	// draws the rows and decides which row a click landed on.
	private static readonly float[] DesktopRowY = { 0.72f, 0.615f, 0.51f, 0.405f, 0.30f };

	private void OpenDesktop()
	{
		if (mDesktopScreen != null || mResetCheckbox == null)
		{
			return;
		}
		// Only one page lives at a time; the previous one is torn down first so
		// its fade and its collider block are undone cleanly.
		if (mControlsScreen != null)
		{
			CloseControls();
		}
		if (mAudioScreen != null)
		{
			TearDownAudio();
		}
		DesktopVideo.EnsureLoaded();
		HudControls.EnsureLoaded();
		Transform panel = mResetCheckbox.transform.parent;
		Transform screenRoot = FindSettingsRoot(mResetCheckbox.transform);
		int layer = mResetCheckbox.layer;
		GameObject root = new GameObject("Desktop screen");
		root.layer = layer;
		root.transform.parent = panel;
		root.transform.localPosition = Vector3.zero;
		root.transform.localRotation = Quaternion.identity;
		root.transform.localScale = Vector3.one;
		mDesktopScreen = root;
		mPageOpenedFrame = Time.frameCount;
		UICamera.ClearMenuSelection();
		float z = -60f;
		float textZ = z - 6f;
		Vector3 centre = PanelPoint(panel, 0.5f, 0.5f);
		UILabel title = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (title != null)
		{
			title.depth = 120;
			title.pivot = UIWidget.Pivot.Center;
			title.text = "DESKTOP";
			title.transform.localScale = new Vector3(20.5f, 20.5f, 1f);
			title.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.9315f).y, textZ);
			title.color = Color.white;
			ApplyDialogMaterial(title);
		}
		float nameX = PanelPoint(panel, 0.1f, 0.5f).x;
		float valueX = PanelPoint(panel, 0.46f, 0.5f).x;
		mDesktopName = new UILabel[DesktopRows.Length];
		mDesktopValue = new UILabel[DesktopRows.Length];
		for (int i = 0; i < DesktopRows.Length; i++)
		{
			float y = PanelPoint(panel, 0.5f, DesktopRowY[i]).y;
			mDesktopName[i] = CreateControlsLabel(root.transform, DesktopRows[i], nameX, y, textZ, 14f, Color.white);
			mDesktopValue[i] = CreateControlsLabel(root.transform, "ON", valueX, y, textZ, 14f, Color.white);
		}
		UILabel hint = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (hint != null)
		{
			hint.depth = 120;
			hint.pivot = UIWidget.Pivot.Center;
			hint.text = "UP/DOWN PICK A ROW - ENTER OR PAD A TO CHANGE";
			hint.transform.localScale = new Vector3(10f, 10f, 1f);
			hint.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.225f).y, textZ);
			hint.color = new Color(0.8f, 0.82f, 0.86f, 1f);
			ApplyDialogMaterial(hint);
		}
		UILabel back = CreateMenuLabel(root.transform, FindScreenshotFont());
		if (back != null)
		{
			back.depth = 120;
			back.pivot = UIWidget.Pivot.Center;
			back.text = "LEFT/RIGHT HIGHLIGHT AN ARROW - ENTER OR A TO GO - ESC BACK";
			back.transform.localScale = new Vector3(10f, 10f, 1f);
			back.transform.localPosition = new Vector3(centre.x, PanelPoint(panel, 0.5f, 0.16f).y, textZ);
			back.color = new Color(0.62f, 0.65f, 0.7f, 1f);
			ApplyDialogMaterial(back);
		}
		if (BackButton != null)
		{
			BackButton.SetActive(false);
		}
		if (mControlsArrow != null)
		{
			mControlsArrow.SetActive(false);
		}
		mDesktopBackArrow = CreatePageArrow(root.transform, panel, false, "Back arrow", delegate(GameObject clicked)
		{
			CloseDesktop(true);
		});
		mDesktopNextArrow = CreatePageArrow(root.transform, panel, true, "Audio arrow", delegate(GameObject clicked)
		{
			CloseDesktop(false);
		});
		HideSettingsArt(screenRoot, root);
		BlockOptionsInput(root);
		if (mDesktopSelected < 0 || mDesktopSelected >= DesktopRows.Length)
		{
			mDesktopSelected = 0;
		}
		HighlightDesktop();
		RefreshDesktopRows();
		Debug.Log("[Desktop] screen shown");
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-uishot") >= 0)
		{
			StartJob(CaptureDesktopShot());
		}
	}

	private IEnumerator CaptureDesktopShot()
	{
		yield return new WaitForSeconds(1f);
		TakeShot("uishot_desktop.png");
	}

	private void TearDownDesktop()
	{
		if (mDesktopScreen == null)
		{
			return;
		}
		RestoreBlockedInput();
		RestoreSettingsArt();
		ClearPageArrowFocus();
		UnityEngine.Object.Destroy(mDesktopScreen);
		mDesktopScreen = null;
		mDesktopName = null;
		mDesktopValue = null;
		mDesktopBackArrow = null;
		mDesktopNextArrow = null;
		UICamera.ClearMenuSelection();
		Debug.Log("[Desktop] screen hidden");
	}

	private void CloseDesktop(bool toControls)
	{
		if (mDesktopScreen == null)
		{
			return;
		}
		TearDownDesktop();
		if (mControlsArrow != null)
		{
			mControlsArrow.SetActive(true);
		}
		if (BackButton != null)
		{
			BackButton.SetActive(true);
		}
		if (toControls)
		{
			OpenControls();
		}
		else
		{
			OpenAudio();
		}
	}

	private void UpdateDesktopPage()
	{
		if (mDesktopScreen == null || mDesktopName == null)
		{
			return;
		}
		if (Time.frameCount <= mPageOpenedFrame)
		{
			return;
		}
		if (mPadUpDown || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
		{
			ClearPageArrowFocus();
			SelectDesktop(-1);
		}
		else if (mPadDownDown || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
		{
			ClearPageArrowFocus();
			SelectDesktop(1);
		}
		bool change = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.JoystickButton0);
		if (Input.GetMouseButtonDown(0))
		{
			int clicked = ClickedDesktopRow(Input.mousePosition);
			if (clicked >= 0)
			{
				ClearPageArrowFocus();
				mDesktopSelected = clicked;
				HighlightDesktop();
				change = true;
			}
		}
		if (change)
		{
			if (ConfirmPageArrow())
			{
				return;
			}
			CycleDesktop(mDesktopSelected);
			return;
		}
		// The two arrows pick the pages either side of this one. Like the
		// options screen's forward arrow, they are only selected by the
		// direction keys; A or Enter then confirms the change.
		if (mPadLeftDown || Input.GetKeyDown(KeyCode.LeftArrow))
		{
			FocusPageArrow(mDesktopBackArrow);
		}
		else if (mPadRightDown || Input.GetKeyDown(KeyCode.RightArrow))
		{
			FocusPageArrow(mDesktopNextArrow);
		}
		if (PageCancelPressed())
		{
			CloseDesktop(true);
		}
	}

	private void SelectDesktop(int step)
	{
		int row = (mDesktopSelected + step + DesktopRows.Length) % DesktopRows.Length;
		if (row != mDesktopSelected)
		{
			mDesktopSelected = row;
			HighlightDesktop();
		}
	}

	private void HighlightDesktop()
	{
		if (mDesktopName == null)
		{
			return;
		}
		Color amber = new Color(1f, 0.72f, 0.15f, 1f);
		for (int i = 0; i < mDesktopName.Length; i++)
		{
			Color color = (i == mDesktopSelected) ? amber : Color.white;
			if (mDesktopName[i] != null)
			{
				mDesktopName[i].color = color;
			}
			if (mDesktopValue[i] != null)
			{
				mDesktopValue[i].color = color;
			}
		}
	}

	private int ClickedDesktopRow(Vector3 mouse)
	{
		if (mDesktopName == null)
		{
			return -1;
		}
		// The page's labels live in a panel whose world coordinates sit far from
		// the camera's, so their world positions do not turn into pixels here.
		// The rows are drawn at known fractions of the page height, so the
		// pointer is compared against those fractions instead.
		float vy = mouse.y / (float)Screen.height;
		for (int i = 0; i < DesktopRowY.Length; i++)
		{
			if (Mathf.Abs(vy - DesktopRowY[i]) < 0.045f)
			{
				return i;
			}
		}
		return -1;
	}

	private void CycleDesktop(int row)
	{
		switch (row)
		{
		case 0:
			DesktopVideo.SetFullscreen(!DesktopVideo.Fullscreen);
			DesktopVideo.ApplyIfNeeded();
			StartJob(RebuildDesktopView());
			break;
		case 1:
			Vector2 next = NextDesktopMode();
			DesktopVideo.SetMode((int)next.x, (int)next.y);
			DesktopVideo.ApplyIfNeeded();
			StartJob(RebuildDesktopView());
			break;
		case 2:
			DesktopVideo.SetVsync(!DesktopVideo.Vsync);
			break;
		case 3:
			DesktopVideo.SetCap(NextDesktopCap());
			break;
		default:
			HudControls.SetShown(!HudControls.ShowOnScreenControls);
			break;
		}
		RefreshDesktopRows();
	}

	private Vector2 NextDesktopMode()
	{
		Vector2[] modes = DesktopVideo.Modes();
		// If the saved size is not one the monitor offers (the window was moved
		// to another display, say), the first entry is the next one.
		int current = -1;
		for (int i = 0; i < modes.Length; i++)
		{
			if ((int)modes[i].x == DesktopVideo.Width && (int)modes[i].y == DesktopVideo.Height)
			{
				current = i;
				break;
			}
		}
		return modes[(current + 1) % modes.Length];
	}

	private int NextDesktopCap()
	{
		int cap = DesktopVideo.Cap;
		for (int i = 0; i < DesktopCaps.Length; i++)
		{
			if (DesktopCaps[i] == cap)
			{
				return DesktopCaps[(i + 1) % DesktopCaps.Length];
			}
		}
		return DesktopCaps[0];
	}

	private void RefreshDesktopRows()
	{
		if (mDesktopValue == null)
		{
			return;
		}
		mDesktopValue[0].text = DesktopVideo.Fullscreen ? "ON" : "OFF";
		mDesktopValue[1].text = DesktopVideo.Width + " X " + DesktopVideo.Height;
		mDesktopValue[2].text = DesktopVideo.Vsync ? "ON" : "OFF";
		mDesktopValue[3].text = (DesktopVideo.Cap > 0) ? (DesktopVideo.Cap + " FPS") : "UNLIMITED";
		mDesktopValue[4].text = HudControls.ShowOnScreenControls ? "ON" : "OFF";
	}

	// Changing the mode or the fullscreen flag resizes the UI root the page was
	// laid out against, so the page is rebuilt once the new size is in place.
	private IEnumerator RebuildDesktopView()
	{
		yield return null;
		int guard = 0;
		while (guard < 120 && (Screen.width != DesktopVideo.Width || Screen.height != DesktopVideo.Height || Screen.fullScreen != DesktopVideo.Fullscreen))
		{
			guard++;
			yield return null;
		}
		// One more frame so the UI root has picked up the new height.
		yield return null;
		if (mDesktopScreen == null)
		{
			yield break;
		}
		Debug.Log("[Desktop] view " + Screen.width + "x" + Screen.height + (Screen.fullScreen ? " fullscreen" : " windowed"));
		int keep = mDesktopSelected;
		TearDownDesktop();
		OpenDesktop();
		if (mDesktopScreen != null)
		{
			mDesktopSelected = keep;
			HighlightDesktop();
		}
	}


	// A flat tinted quad: NGUI has no plain colour widget, and a 1x1 texture
	// needs no atlas art.
	private GameObject CreateSolidQuad(Transform parent, Vector3 position, float width, float height, Color color, int depth)
	{
		if (mSolidTexture == null)
		{
			mSolidTexture = new Texture2D(1, 1);
			mSolidTexture.SetPixel(0, 0, Color.white);
			mSolidTexture.Apply();
			mSolidTexture.hideFlags = HideFlags.HideAndDontSave;
		}
		GameObject go = new GameObject("Quad");
		go.layer = parent.gameObject.layer;
		go.transform.parent = parent;
		go.transform.localPosition = position;
		go.transform.localRotation = Quaternion.identity;
		go.transform.localScale = new Vector3(width, height, 1f);
		UITexture texture = go.AddComponent<UITexture>();
		UIFont font = FindHandDrawnFont();
		if (font != null && font.material != null)
		{
			// Unlit/Texture ignores alpha, so borrow the font's transparent
			// shader the same way the reset-save art does.
			texture.shader = font.material.shader;
		}
		texture.mainTexture = mSolidTexture;
		texture.color = color;
		texture.depth = depth;
		texture.pivot = UIWidget.Pivot.Center;
		return go;
	}

	// Screen position turned into coordinates this panel's widgets use, so the
	// page can sit in the same space as the checkboxes whatever the panel's
	// own placement is.
	private static Vector3 PanelPoint(Transform panel, float x, float y)
	{
		Camera camera = NGUITools.FindCameraForLayer(panel.gameObject.layer);
		if (camera == null)
		{
			return Vector3.zero;
		}
		Vector3 world = camera.ViewportToWorldPoint(new Vector3(x, y, camera.nearClipPlane + 10f));
		return panel.InverseTransformPoint(world);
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
