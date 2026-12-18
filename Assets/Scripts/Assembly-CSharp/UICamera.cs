using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Camera")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UICamera : MonoBehaviour
{
	public enum ClickNotification
	{
		None = 0,
		Always = 1,
		BasedOnDelta = 2
	}

	public class MouseOrTouch
	{
		public Vector2 pos;

		public Vector2 delta;

		public Vector2 totalDelta;

		public Camera pressedCam;

		public GameObject current;

		public GameObject pressed;

		public float clickTime;

		public ClickNotification clickNotification = ClickNotification.Always;

		public bool touchBegan = true;

		public bool pressStarted;

		public bool dragStarted;
	}

	private class Highlighted
	{
		public GameObject go;

		public int counter;
	}

	public delegate void OnCustomInput();

	public bool debug;

	public bool useMouse = true;

	public bool useTouch = true;

	public bool allowMultiTouch = true;

	public bool useKeyboard = true;

	public bool useController = true;

	public bool stickyPress = true;

	public LayerMask eventReceiverMask = -1;

	public bool clipRaycasts = true;

	public float tooltipDelay = 1f;

	public bool stickyTooltip = true;

	public float mouseDragThreshold = 4f;

	public float mouseClickThreshold = 10f;

	public float touchDragThreshold = 40f;

	public float touchClickThreshold = 40f;

	public float rangeDistance = -1f;

	public string scrollAxisName = "Mouse ScrollWheel";

	public string verticalAxisName = "Vertical";

	public string horizontalAxisName = "Horizontal";

	public KeyCode submitKey0 = KeyCode.Return;

	public KeyCode submitKey1 = KeyCode.JoystickButton0;

	public KeyCode cancelKey0 = KeyCode.Escape;

	public KeyCode cancelKey1 = KeyCode.JoystickButton1;

	public static OnCustomInput onCustomInput;

	public static bool showTooltips = true;

	public static Vector2 lastTouchPosition = Vector2.zero;

	public static RaycastHit lastHit;

	public static UICamera current = null;

	public static Camera currentCamera = null;

	public static int currentTouchID = -1;

	public static MouseOrTouch currentTouch = null;

	public static bool inputHasFocus = false;

	public static GameObject genericEventHandler;

	public static GameObject fallThrough;

	private static List<UICamera> mList = new List<UICamera>();

	private static List<Highlighted> mHighlighted = new List<Highlighted>();

	private static GameObject mSel = null;

	private static MouseOrTouch[] mMouse = new MouseOrTouch[3]
	{
		new MouseOrTouch(),
		new MouseOrTouch(),
		new MouseOrTouch()
	};

	private static GameObject mHover;

	private static MouseOrTouch mController = new MouseOrTouch();

	// A page opened from this screen has its own input. Forget the button that
	// launched it so the Enter that comes back up cannot press it again and
	// bounce the page open, and so the key-up of the confirm cannot click a
	// button behind the page.
	public static void ClearMenuSelection()
	{
		selectedObject = null;
		if (mController != null)
		{
			mController.pressed = null;
			mController.pressStarted = false;
			mController.clickNotification = ClickNotification.None;
		}
	}

	private static float mNextEvent = 0f;

	// Desktop gamepad menu navigation. Player sets this to false while normal
	// gameplay is active so the pad drives Frank instead of the UI.
	public static bool gamepadMenuMode = true;

	public static bool padDiagnostics = Array.IndexOf(Environment.GetCommandLineArgs(), "-paddiag") >= 0;

	// The bindings and levels pages draw their own cursor and read the pad
	// directly. While one is open this stops A and B from also submitting to
	// whatever NGUI target is selected behind the page.
	public static bool padMenuSuppressed;

	private static int mGamepadFrame = -1;

	private static float mGamepadNextNav = 0f;

	// The direction currently repeating. A fresh press gets a longer pause
	// before it starts walking; once it is held the steps come faster.
	private static int mPadRepeatDir;

	// Set when the arrow keys drove the menu this frame, so ProcessOthers does
	// not also hand the same press to NGUI's UIButtonKeys links.
	private static int mKeyboardNavFrame = -1;

	private static Dictionary<int, MouseOrTouch> mTouches = new Dictionary<int, MouseOrTouch>();

	private GameObject mTooltip;

	private Camera mCam;

	private LayerMask mLayerMask;

	private float mTooltipTime;

	private bool mIsEditor;

	public static GameObject hoveredObject;

	private bool handlesEvents
	{
		get
		{
			return eventHandler == this;
		}
	}

	public Camera cachedCamera
	{
		get
		{
			if (mCam == null)
			{
				mCam = base.camera;
			}
			return mCam;
		}
	}

	public static GameObject selectedObject
	{
		get
		{
			return mSel;
		}
		set
		{
			if (!(mSel != value))
			{
				return;
			}
			if (mSel != null)
			{
				UICamera uICamera = FindCameraForLayer(mSel.layer);
				if (uICamera != null)
				{
					current = uICamera;
					currentCamera = uICamera.mCam;
					Notify(mSel, "OnSelect", false);
					if (uICamera.useController || uICamera.useKeyboard)
					{
						Highlight(mSel, false);
					}
					current = null;
				}
			}
			mSel = value;
			if (!(mSel != null))
			{
				return;
			}
			UICamera uICamera2 = FindCameraForLayer(mSel.layer);
			if (uICamera2 != null)
			{
				current = uICamera2;
				currentCamera = uICamera2.mCam;
				if (uICamera2.useController || uICamera2.useKeyboard)
				{
					Highlight(mSel, true);
				}
				Notify(mSel, "OnSelect", true);
				current = null;
			}
		}
	}

	public static int touchCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < mMouse.Length; i++)
			{
				if (mMouse[i].pressed != null)
				{
					num++;
				}
			}
			if (mController.pressed != null)
			{
				num++;
			}
			for (int j = 0; j < mTouches.Count; j++)
			{
				if (mTouches[j].pressed != null)
				{
					num++;
				}
			}
			return num;
		}
	}

	public static Camera mainCamera
	{
		get
		{
			UICamera uICamera = eventHandler;
			return (!(uICamera != null)) ? null : uICamera.cachedCamera;
		}
	}

	public static UICamera eventHandler
	{
		get
		{
			for (int i = 0; i < mList.Count; i++)
			{
				UICamera uICamera = mList[i];
				if (!(uICamera == null) && uICamera.enabled && NGUITools.GetActive(uICamera.gameObject))
				{
					return uICamera;
				}
			}
			return null;
		}
	}

	private void OnApplicationQuit()
	{
		mHighlighted.Clear();
	}

	private static int CompareFunc(UICamera a, UICamera b)
	{
		if (a.cachedCamera.depth < b.cachedCamera.depth)
		{
			return 1;
		}
		if (a.cachedCamera.depth > b.cachedCamera.depth)
		{
			return -1;
		}
		return 0;
	}

	public static bool Raycast(Vector3 inPos, ref RaycastHit hit)
	{
		for (int i = 0; i < mList.Count; i++)
		{
			UICamera uICamera = mList[i];
			if (!uICamera.enabled || !NGUITools.GetActive(uICamera.gameObject))
			{
				continue;
			}
			currentCamera = uICamera.cachedCamera;
			Vector3 vector = currentCamera.ScreenToViewportPoint(inPos);
			if (vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f)
			{
				continue;
			}
			Ray ray = currentCamera.ScreenPointToRay(inPos);
			int layerMask = currentCamera.cullingMask & (int)uICamera.eventReceiverMask;
			float distance = ((!(uICamera.rangeDistance > 0f)) ? (currentCamera.farClipPlane - currentCamera.nearClipPlane) : uICamera.rangeDistance);
			if (uICamera.clipRaycasts)
			{
				RaycastHit[] array = Physics.RaycastAll(ray, distance, layerMask);
				if (array.Length > 1)
				{
					Array.Sort(array, (RaycastHit r1, RaycastHit r2) => r1.distance.CompareTo(r2.distance));
					int num = 0;
					for (int num2 = array.Length; num < num2; num++)
					{
						if (IsVisible(ref array[num]))
						{
							hit = array[num];
							return true;
						}
					}
				}
				else if (array.Length == 1 && IsVisible(ref array[0]))
				{
					hit = array[0];
					return true;
				}
			}
			else if (Physics.Raycast(ray, out hit, distance, layerMask))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsVisible(ref RaycastHit hit)
	{
		UIPanel uIPanel = NGUITools.FindInParents<UIPanel>(hit.collider.gameObject);
		if (uIPanel == null || uIPanel.IsVisible(hit.point))
		{
			return true;
		}
		return false;
	}

	public static UICamera FindCameraForLayer(int layer)
	{
		int num = 1 << layer;
		for (int i = 0; i < mList.Count; i++)
		{
			UICamera uICamera = mList[i];
			Camera camera = uICamera.cachedCamera;
			if (camera != null && (camera.cullingMask & num) != 0)
			{
				return uICamera;
			}
		}
		return null;
	}

	private static int GetDirection(KeyCode up, KeyCode down)
	{
		if (Input.GetKeyDown(up))
		{
			return 1;
		}
		if (Input.GetKeyDown(down))
		{
			return -1;
		}
		return 0;
	}

	private static int GetDirection(KeyCode up0, KeyCode up1, KeyCode down0, KeyCode down1)
	{
		if (Input.GetKeyDown(up0) || Input.GetKeyDown(up1))
		{
			return 1;
		}
		if (Input.GetKeyDown(down0) || Input.GetKeyDown(down1))
		{
			return -1;
		}
		return 0;
	}

	private static int GetDirection(string axis)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (mNextEvent < realtimeSinceStartup)
		{
			float axis2 = Input.GetAxis(axis);
			if (axis2 > 0.75f)
			{
				mNextEvent = realtimeSinceStartup + 0.25f;
				return 1;
			}
			if (axis2 < -0.75f)
			{
				mNextEvent = realtimeSinceStartup + 0.25f;
				return -1;
			}
		}
		return 0;
	}

	public static bool IsHighlighted(GameObject go)
	{
		int num = mHighlighted.Count;
		while (num > 0)
		{
			Highlighted highlighted = mHighlighted[--num];
			if (highlighted.go == go)
			{
				return true;
			}
		}
		return false;
	}

	private static void Highlight(GameObject go, bool highlighted)
	{
		if (!(go != null))
		{
			return;
		}
		if (padDiagnostics)
		{
			Debug.Log("HL " + go.name + " " + highlighted + " layer=" + go.layer);
		}
		int num = mHighlighted.Count;
		while (num > 0)
		{
			Highlighted highlighted2 = mHighlighted[--num];
			if (highlighted2 == null || highlighted2.go == null)
			{
				mHighlighted.RemoveAt(num);
			}
			else if (highlighted2.go == go)
			{
				if (highlighted)
				{
					highlighted2.counter++;
					if (padDiagnostics)
					{
						Debug.Log("HL counter " + go.name + "=" + highlighted2.counter);
					}
				}
				else if (--highlighted2.counter < 1)
				{
					mHighlighted.Remove(highlighted2);
					if (padDiagnostics)
					{
						Debug.Log("HL off " + go.name);
					}
					Notify(go, "OnHover", false);
				}
				else if (padDiagnostics)
				{
					Debug.Log("HL counter " + go.name + "=" + highlighted2.counter + " (no off)");
				}
				return;
			}
		}
		if (highlighted)
		{
			Highlighted highlighted3 = new Highlighted();
			highlighted3.go = go;
			highlighted3.counter = 1;
			mHighlighted.Add(highlighted3);
			Notify(go, "OnHover", true);
		}
	}

	public static void Notify(GameObject go, string funcName, object obj)
	{
		if (go != null)
		{
			go.SendMessage(funcName, obj, SendMessageOptions.DontRequireReceiver);
			if (genericEventHandler != null && genericEventHandler != go)
			{
				genericEventHandler.SendMessage(funcName, obj, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	public static MouseOrTouch GetTouch(int id)
	{
		MouseOrTouch value;
		if (!mTouches.TryGetValue(id, out value))
		{
			value = new MouseOrTouch();
			value.touchBegan = true;
			mTouches.Add(id, value);
		}
		return value;
	}

	public static void RemoveTouch(int id)
	{
		mTouches.Remove(id);
	}

	private void Awake()
	{
		cachedCamera.eventMask = 0;
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			useMouse = false;
			useTouch = true;
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				useKeyboard = false;
				useController = false;
			}
		}
		else if (Application.platform == RuntimePlatform.PS3 || Application.platform == RuntimePlatform.XBOX360)
		{
			useMouse = false;
			useTouch = false;
			useKeyboard = false;
			useController = true;
		}
		else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
		{
			mIsEditor = true;
		}
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
		{
			// Desktop gamepad support is handled explicitly (see ProcessGamepad).
			// Stop NGUI from also treating the pad's A/B as submit/cancel.
			gamepadMenuMode = true;
			submitKey1 = KeyCode.None;
			cancelKey1 = KeyCode.None;
		}
		mMouse[0].pos.x = Input.mousePosition.x;
		mMouse[0].pos.y = Input.mousePosition.y;
		lastTouchPosition = mMouse[0].pos;
		mList.Add(this);
		mList.Sort(CompareFunc);
		if ((int)eventReceiverMask == -1)
		{
			eventReceiverMask = cachedCamera.cullingMask;
		}
	}

	private void OnDestroy()
	{
		mList.Remove(this);
	}

	private void FixedUpdate()
	{
		if (useMouse && Application.isPlaying && handlesEvents)
		{
			hoveredObject = ((!Raycast(Input.mousePosition, ref lastHit)) ? fallThrough : lastHit.collider.gameObject);
			if (hoveredObject == null)
			{
				hoveredObject = genericEventHandler;
			}
			for (int i = 0; i < 3; i++)
			{
				mMouse[i].current = hoveredObject;
			}
		}
	}

	private void Update()
	{
		if (!Application.isPlaying || !handlesEvents)
		{
			return;
		}
		current = this;
		if (useMouse || (useTouch && mIsEditor))
		{
			ProcessMouse();
		}
		if (useTouch)
		{
			ProcessTouches();
		}
		if (onCustomInput != null)
		{
			onCustomInput();
		}
		ProcessGamepad();
		if (useMouse && mSel != null && ((cancelKey0 != KeyCode.None && Input.GetKeyDown(cancelKey0)) || (cancelKey1 != KeyCode.None && Input.GetKeyDown(cancelKey1))))
		{
			selectedObject = null;
		}
		if (mSel != null)
		{
			string text = Input.inputString;
			if (useKeyboard && Input.GetKeyDown(KeyCode.Delete))
			{
				text += "\b";
			}
			if (text.Length > 0)
			{
				if (!stickyTooltip && mTooltip != null)
				{
					ShowTooltip(false);
				}
				Notify(mSel, "OnInput", text);
			}
		}
		else
		{
			inputHasFocus = false;
		}
		if (mSel != null)
		{
			ProcessOthers();
		}
		if (useMouse && mHover != null)
		{
			float axis = Input.GetAxis(scrollAxisName);
			if (axis != 0f)
			{
				Notify(mHover, "OnScroll", axis);
			}
			if (showTooltips && mTooltipTime != 0f && (mTooltipTime < Time.realtimeSinceStartup || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
			{
				mTooltip = mHover;
				ShowTooltip(true);
			}
		}
		current = null;
	}

	private static Vector3 ScreenPosition(GameObject go)
	{
		UICamera uICamera = FindCameraForLayer(go.layer);
		if (uICamera == null || uICamera.cachedCamera == null)
		{
			return new Vector3(0f, 0f, -1f);
		}
		return uICamera.cachedCamera.WorldToScreenPoint(go.transform.position);
	}

	private static readonly Dictionary<Type, bool> mClickHandlerTypes = new Dictionary<Type, bool>();

	private static bool HasClickHandler(GameObject go)
	{
		MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			MonoBehaviour monoBehaviour = components[i];
			if (monoBehaviour == null)
			{
				continue;
			}
			Type type = monoBehaviour.GetType();
			bool value;
			if (!mClickHandlerTypes.TryGetValue(type, out value))
			{
				value = type.GetMethod("OnClick", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null) != null;
				mClickHandlerTypes[type] = value;
			}
			if (value)
			{
				return true;
			}
		}
		return false;
	}

	private static List<GameObject> mPadTargets = new List<GameObject>();

	private static List<Vector2> mPadPositions = new List<Vector2>();

	private static float mPadBuiltAt = -100f;

	// A menu transition keeps the old buttons alive for a moment while they fly
	// away, so a target list built right after a screen change can describe the
	// screen that is leaving. Re-scan once the animation has settled.
	private static float mPadVerifyAt = -100f;

	// While the warehouse store is scrolled by the pad the camera is moving, so
	// the cached screen positions are stale. Rebuild after the scroll settles and
	// keep the focus on whatever is now nearest the old focus point instead of
	// snapping back to the default item.
	private static bool mStoreScrollPending;

	private static Vector2 mStoreScrollAnchor;

	private static GameObject mStoreScrollTarget;

	private static float mStoreScrollAt = -100f;

	private static string mPadCommandPath;

	private static float mPadCommandAt = -100f;

	// -paddiag -padcmd screenshot counter. Application.CaptureScreenshot reads
	// the back buffer itself, so it still works when the desktop compositor
	// cannot copy a D3D11 window (PrintWindow returns black).
	private static int mPadShot;

	// Original scale of a store card that is focused without a usable button,
	// so the focus can be seen and cleanly undone.
	private static Dictionary<GameObject, Vector3> mStoreCardScales = new Dictionary<GameObject, Vector3>();

	// Where the cursor sat on each menu, so coming back to a screen (out of a
	// submenu, back from the store) puts it on the button that was used instead
	// of jumping to the default item. Keyed by the sorted set of buttons the
	// screen has: the same menu rebuilt after a transition produces the same
	// key, while another page produces a different one.
	private static Dictionary<string, GameObject> mPadMemory = new Dictionary<string, GameObject>();

	// This project has several UI cameras, so projecting a transform into screen
	// space can pick the wrong one. Instead sweep the screen with the same raycast
	// the mouse uses and record what is actually under each point. Targets are
	// colliders with an OnClick receiver, so custom buttons (Play, Settings) work
	// even when they have no UIButton or UIEventListener component.
	private static void BuildPadTargets()
	{
		mPadBuiltAt = Time.realtimeSinceStartup;
		mPadTargets.Clear();
		mPadPositions.Clear();
		float num = Screen.width;
		float num2 = Screen.height;
		if (num <= 0f || num2 <= 0f)
		{
			return;
		}
		Dictionary<GameObject, Vector4> dictionary = new Dictionary<GameObject, Vector4>();
		RaycastHit hit = default(RaycastHit);
		float num3 = 48f;
		for (float num4 = num3 * 0.5f; num4 < num2; num4 += num3)
		{
			for (float num5 = num3 * 0.5f; num5 < num; num5 += num3)
			{
				if (!Raycast(new Vector3(num5, num4, 0f), ref hit) || hit.collider == null)
				{
					continue;
				}
				GameObject gameObject = hit.collider.gameObject;
				if (!HasClickHandler(gameObject))
				{
					continue;
				}
				Vector4 value;
				if (dictionary.TryGetValue(gameObject, out value))
				{
					value.x = Mathf.Min(value.x, num5);
					value.y = Mathf.Min(value.y, num4);
					value.z = Mathf.Max(value.z, num5);
					value.w = Mathf.Max(value.w, num4);
					dictionary[gameObject] = value;
				}
				else
				{
					dictionary[gameObject] = new Vector4(num5, num4, num5, num4);
				}
			}
		}
		foreach (KeyValuePair<GameObject, Vector4> item in dictionary)
		{
			float num6 = item.Value.z - item.Value.x;
			float num7 = item.Value.w - item.Value.y;
			if (num6 > num * 0.7f && num7 > num2 * 0.7f)
			{
				continue;
			}
			mPadTargets.Add(item.Key);
			mPadPositions.Add(new Vector2((item.Value.x + item.Value.z) * 0.5f, (item.Value.y + item.Value.w) * 0.5f));
		}
		AddLockedStoreCardTargets();
		if (padDiagnostics)
		{
			Debug.Log("PAD TARGETS " + mPadTargets.Count);
			for (int i = 0; i < mPadTargets.Count && i < 16; i++)
			{
				Debug.Log("PAD TARGET " + mPadTargets[i].name + " at " + mPadPositions[i]);
			}
		}
	}

	// During menu fades the sweep finds nothing; rebuilding it every frame is
	// expensive (a few thousand raycasts), so only retry a few times a second.
	private static void RefreshPadTargets()
	{
		if (Time.realtimeSinceStartup - mPadBuiltAt < 0.2f)
		{
			return;
		}
		BuildPadTargets();
	}

	// The level map has two page arrows and a set of level nodes. Its controller
	// knows exactly which GameObjects those are, which is more reliable than
	// guessing by name (the same scene also contains several other Back buttons).
	private static MapViewController ActiveMap()
	{
		MapViewController[] array = (MapViewController[])UnityEngine.Object.FindObjectsOfType(typeof(MapViewController));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i].enabled && NGUITools.GetActive(array[i].gameObject))
			{
				return array[i];
			}
		}
		return null;
	}

	// The warehouse never deactivates its root (the game keeps it loaded), so
	// treat it as on screen only while its controls are collider-enabled.
	private static NewWarehouseViewController ActiveWarehouse()
	{
		NewWarehouseViewController[] array = (NewWarehouseViewController[])UnityEngine.Object.FindObjectsOfType(typeof(NewWarehouseViewController));
		for (int i = 0; i < array.Length; i++)
		{
			NewWarehouseViewController newWarehouseViewController = array[i];
			if (newWarehouseViewController == null || newWarehouseViewController.GoButton == null)
			{
				continue;
			}
			Collider component = newWarehouseViewController.GoButton.GetComponent<Collider>();
			if (component != null && component.enabled)
			{
				return newWarehouseViewController;
			}
		}
		return null;
	}

	// A screen is identified by the set of buttons it offers. Coming back to a
	// screen (out of a page, back from a submenu) rebuilds the same set, so the
	// cursor can be put back where it was left. The button instances themselves
	// stay alive while a menu is only hidden and shown again.
	private static string PadScreenKey()
	{
		if (mPadTargets.Count == 0)
		{
			return string.Empty;
		}
		string[] names = new string[mPadTargets.Count];
		for (int i = 0; i < mPadTargets.Count; i++)
		{
			names[i] = ((mPadTargets[i] == null) ? "?" : mPadTargets[i].name);
		}
		Array.Sort(names, StringComparer.Ordinal);
		return string.Join("|", names);
	}

	private static void SelectDefaultButton()
	{
		if (mPadTargets.Count == 0)
		{
			RefreshPadTargets();
		}
		if (mPadTargets.Count == 0)
		{
			return;
		}
		// Prefer the button that was focused the last time this screen was up.
		// The map and the warehouse have their own, better defaults (the level
		// about to be launched, the equipped weapon) and the store is scrolled
		// independently, so a remembered card there could sit off screen.
		GameObject remembered;
		if (ActiveMap() == null && ActiveWarehouse() == null
			&& mPadMemory.TryGetValue(PadScreenKey(), out remembered)
			&& remembered != null && remembered.activeInHierarchy
			&& mPadTargets.IndexOf(remembered) >= 0)
		{
			if (padDiagnostics)
			{
				Debug.Log("PAD REMEMBER " + remembered.name);
			}
			SetPadSelection(remembered);
			return;
		}
		// On the level map start on the level that would actually be launched,
		// not on a page arrow.
		MapViewController map = ActiveMap();
		if (map != null && map.LevelSelectors != null && map.LevelSelectors.Length > 0)
		{
			int num = ((DataManager.Instance != null) ? DataManager.Instance.LastLevelPlayed : 0);
			num = Mathf.Clamp(num, 0, map.LevelSelectors.Length - 1);
			int num2 = mPadTargets.IndexOf(map.LevelSelectors[num]);
			for (int i = 0; i < map.LevelSelectors.Length && num2 < 0; i++)
			{
				num2 = mPadTargets.IndexOf(map.LevelSelectors[i]);
			}
			if (num2 >= 0)
			{
				if (padDiagnostics)
				{
					Debug.Log("PAD SELECT " + mPadTargets[num2].name + " at " + mPadPositions[num2]);
				}
				SetPadSelection(mPadTargets[num2]);
				return;
			}
		}
		// In the warehouse start on an equipped weapon slot rather than on a
		// header arrow, so left/right arm immediately reach both arrows.
		NewWarehouseViewController warehouse = ActiveWarehouse();
		if (warehouse != null && warehouse.EquippedWeaponSlots != null && warehouse.EquippedWeaponSlots.Length > 0)
		{
			int slot = ((DataManager.Instance != null) ? DataManager.Instance.CurrentlySelectedEquippedWeaponIndex : 0);
			slot = Mathf.Clamp(slot, 0, warehouse.EquippedWeaponSlots.Length - 1);
			int slotTarget = mPadTargets.IndexOf(warehouse.EquippedWeaponSlots[slot].gameObject);
			for (int i = 0; i < warehouse.EquippedWeaponSlots.Length && slotTarget < 0; i++)
			{
				slotTarget = mPadTargets.IndexOf(warehouse.EquippedWeaponSlots[i].gameObject);
			}
			if (slotTarget >= 0)
			{
				if (padDiagnostics)
				{
					Debug.Log("PAD SELECT " + mPadTargets[slotTarget].name + " at " + mPadPositions[slotTarget]);
				}
				SetPadSelection(mPadTargets[slotTarget]);
				return;
			}
		}
		int num3 = -1;
		for (int j = 0; j < mPadTargets.Count; j++)
		{
			string text = mPadTargets[j].name.ToLower();
			if (text == "play" || text.Contains("resume") || text.Contains("continue"))
			{
				num3 = j;
				break;
			}
		}
		if (num3 < 0)
		{
			bool flag = false;
			for (int k = 0; k < mPadPositions.Count; k++)
			{
				if (mPadPositions[k].x < (float)Screen.width * 0.5f)
				{
					flag = true;
					break;
				}
			}
			float num4 = float.MinValue;
			float num5 = float.MaxValue;
			for (int l = 0; l < mPadTargets.Count; l++)
			{
				Vector2 vector = mPadPositions[l];
				if (flag && vector.x >= (float)Screen.width * 0.5f)
				{
					continue;
				}
				if (vector.y > num4 || (Mathf.Approximately(vector.y, num4) && vector.x < num5))
				{
					num4 = vector.y;
					num5 = vector.x;
					num3 = l;
				}
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
		}
		if (padDiagnostics)
		{
			Debug.Log("PAD SELECT " + mPadTargets[num3].name + " at " + mPadPositions[num3]);
		}
		SetPadSelection(mPadTargets[num3]);
	}

	private static void SetPadSelection(GameObject go)
	{
		if (mSel == go)
		{
			return;
		}
		if (mSel != null)
		{
			Notify(mSel, "OnHover", false);
			HighlightPadTarget(mSel, false);
		}
		selectedObject = go;
		if (go != null)
		{
			Notify(go, "OnHover", true);
			HighlightPadTarget(go, true);
			// A map pin has no hover script of its own, so move the map's
			// selected-level glow and name with the pad as well.
			MapViewController map = ActiveMap();
			if (map != null)
			{
				map.PadHighlight(go);
			}
			if (mPadTargets.IndexOf(go) >= 0)
			{
				string key = PadScreenKey();
				if (key.Length > 0)
				{
					mPadMemory[key] = go;
				}
			}
		}
	}

	// Level nodes on the map have no hover script of their own, so give the
	// selected node a small pop so the player can see where the D-pad is.
	private static void HighlightPadTarget(GameObject go, bool isSelected)
	{
		if (go == null)
		{
			return;
		}
		// Store cards without a usable button are focused as the card itself, so
		// pop the whole card to show where the D-pad is.
		Component component = PadStoreCard(go);
		if (component != null && component.gameObject == go)
		{
			Vector3 localScale;
			if (mStoreCardScales.TryGetValue(go, out localScale))
			{
				if (!isSelected)
				{
					component.transform.localScale = localScale;
					mStoreCardScales.Remove(go);
				}
			}
			else if (isSelected)
			{
				localScale = component.transform.localScale;
				mStoreCardScales[go] = localScale;
				component.transform.localScale = new Vector3(localScale.x * 1.06f, localScale.y * 1.06f, localScale.z);
			}
			return;
		}
		if (!go.name.EndsWith("selector collider"))
		{
			return;
		}
		UIPanel component2 = go.GetComponentInChildren<UIPanel>();
		if (component2 == null || component2.gameObject == go)
		{
			return;
		}
		TweenScale.Begin(component2.gameObject, 0.12f, isSelected ? (Vector3.one * 1.15f) : Vector3.one);
	}

	private static void PadClick(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		// A card with no usable button was focused only so the list could be
		// scrolled; pressing A there should not reset the focus.
		Component component = PadStoreCard(go);
		if (component != null && StoreCardButton(component) == null)
		{
			if (padDiagnostics)
			{
				Debug.Log("PAD STORE LOCKED " + component.name);
			}
			return;
		}
		if (padDiagnostics)
		{
			Debug.Log("PAD CLICK " + go.name);
		}
		Notify(go, "OnPress", true);
		Notify(go, "OnClick", null);
		Notify(go, "OnPress", false);
		// Choosing a campaign level should leave the pad on the green Forward
		// arrow, with the level still lit, so one more A continues to the
		// warehouse. Left from that arrow returns to the chosen level.
		MapViewController clickedMap = ActiveMap();
		if (clickedMap != null && clickedMap.IsPlayableLevel(go)
			&& clickedMap.ForwardButton != null
			&& mPadTargets.IndexOf(clickedMap.ForwardButton) >= 0)
		{
			if (padDiagnostics)
			{
				Debug.Log("PAD FORWARD " + go.name);
			}
			SetPadSelection(clickedMap.ForwardButton);
			mPadVerifyAt = -100f;
			return;
		}
		// A difficulty arrow changes a value rather than the screen, so keep
		// the highlight on it: A can then step through the levels in one
		// visit. The target list is untouched by the click, but rebuild if
		// anything moved.
		SettingsViewController settings = SettingsViewController.ActiveMainPage();
		if (settings != null && settings.KeepsPadFocus(go))
		{
			if (mSel != go || mPadTargets.IndexOf(go) < 0)
			{
				BuildPadTargets();
				SetPadSelection(go);
			}
			mPadVerifyAt = -100f;
			return;
		}
		// The screen usually changes after a click; forget the selection so the
		// next input rebuilds the target list for the new menu.
		selectedObject = null;
		mPadTargets.Clear();
		mPadPositions.Clear();
		mPadBuiltAt = -100f;
		// The screen usually changes after a click; wait for the menu
		// animation to finish, then rebuild and put the highlight on the new
		// screen's default button.
		mPadVerifyAt = Time.realtimeSinceStartup + 1.4f;
	}

	private static void MoveSelection(int direction)
	{
		if (mSel == null || mPadTargets.IndexOf(mSel) < 0 || !mSel.activeInHierarchy)
		{
			RefreshPadTargets();
			SelectDefaultButton();
			return;
		}
		// Left and right always reach the header arrows of the warehouse and the
		// options page. Up and down keep walking the content. The options page
		// needs this because its checkboxes sit between the two arrows, so a
		// plain geometry walk made the visitor press right once per checkbox
		// before the forward arrow finally lit up. The level map is handled
		// separately: its columns of pins have to be walked before the arrows.
		GameObject gameObject = null;
		MapViewController map = ActiveMap();
		if (map != null)
		{
			if (direction == 2 || direction == -2)
			{
				gameObject = MapHorizontalNeighbour(map, direction);
			}
		}
		else
		{
			NewWarehouseViewController warehouse = ActiveWarehouse();
			if (warehouse != null)
			{
				if (direction == 2)
				{
					gameObject = warehouse.GoButton;
				}
				else if (direction == -2)
				{
					gameObject = warehouse.BackButton;
				}
			}
			else
			{
				SettingsViewController settings = SettingsViewController.ActiveMainPage();
				if (settings != null)
				{
					if (direction == 2)
					{
						// From a difficulty triangle, right steps across the
						// pair; from anywhere else it reaches the arrow.
						gameObject = settings.HorizontalNeighbour(mSel, direction);
						if (gameObject == null)
						{
							gameObject = settings.ForwardArrow;
						}
					}
					else if (direction == -2)
					{
						gameObject = settings.HorizontalNeighbour(mSel, direction);
						if (gameObject == null)
						{
							gameObject = settings.BackButton;
						}
					}
					else
					{
						// Up/down normally follow the checkbox columns; these
						// edges put the difficulty triangles on that route.
						gameObject = settings.VerticalNeighbour(mSel, direction);
					}
				}
			}
		}
		if (gameObject != null)
		{
			int arrowIndex = mPadTargets.IndexOf(gameObject);
			if (arrowIndex >= 0)
			{
				if (mSel != gameObject)
				{
					if (padDiagnostics)
					{
						Debug.Log("PAD NAV " + mSel.name + " -> " + gameObject.name);
					}
					SetPadSelection(gameObject);
				}
				return;
			}
		}
		int num = mPadTargets.IndexOf(mSel);
		Vector2 vector = mPadPositions[num];
		// Up/down inside the warehouse store walks the cards in content order.
		// The generic geometry search would otherwise jump to the fixed header
		// (equipped weapon slots) as soon as the list was scrolled down, which
		// made it impossible to scroll back up.
		if ((direction == 1 || direction == -1) && PadStoreCard(mSel) != null)
		{
			NewWarehouseViewController store = ActiveWarehouse();
			if (store != null && MoveStoreSelection(store, direction, num))
			{
				return;
			}
		}
		int num2 = -1;
		float num3 = float.MaxValue;
		for (int i = 0; i < mPadTargets.Count; i++)
		{
			if (i == num)
			{
				continue;
			}
			Vector2 vector2 = mPadPositions[i];
			float num4 = vector2.x - vector.x;
			float num5 = vector2.y - vector.y;
			float num6;
			float num7;
			switch (direction)
			{
			case 1:
				num6 = num5;
				num7 = num4;
				break;
			case -1:
				num6 = 0f - num5;
				num7 = num4;
				break;
			case 2:
				num6 = num4;
				num7 = num5;
				break;
			default:
				num6 = 0f - num4;
				num7 = num5;
				break;
			}
			if (num6 <= 8f)
			{
				continue;
			}
			float num8 = num6 + Mathf.Abs(num7) * 1.5f;
			if (num8 < num3)
			{
				num3 = num8;
				num2 = i;
			}
		}
		if (num2 < 0)
		{
			// Nothing lies any further in this direction: wrap around to the
			// far side of the screen instead of stopping dead at the edge.
			num2 = FindWrapTarget(vector, direction);
		}
		if (num2 >= 0)
		{
			if (padDiagnostics)
			{
				Debug.Log("PAD NAV " + mSel.name + " -> " + mPadTargets[num2].name);
			}
			SetPadSelection(mPadTargets[num2]);
			return;
		}
	}

	// The level pins get first refusal over the page arrows. They sit between
	// the two header arrows on screen, so sending every left/right press to an
	// arrow (the previous rule) meant a pad could never reach another campaign
	// level: the cursor jumped straight over the pins it was supposed to walk.
	// The pad steps through the selectors in array order and only falls
	// through to an arrow at either end.
	private static GameObject MapHorizontalNeighbour(MapViewController map, int direction)
	{
		GameObject[] selectors = map.LevelSelectors;
		GameObject arrow = ((direction == 2) ? map.ForwardButton : map.BackButton);
		if (selectors == null || selectors.Length == 0)
		{
			return arrow;
		}
		int index = -1;
		for (int i = 0; i < selectors.Length; i++)
		{
			if (selectors[i] == mSel)
			{
				index = i;
				break;
			}
		}
		if (index < 0)
		{
			// Stepping inward from an arrow returns to the level that is
			// currently selected, so a choice made with A can be revisited.
			// Stepping outward stays on the arrow.
			if (mSel == map.BackButton || mSel == map.ForwardButton)
			{
				int inward = ((mSel == map.BackButton) ? 2 : -2);
				if (direction == inward)
				{
					int chosen = Mathf.Clamp(DataManager.Instance.LastLevelPlayed, 0, selectors.Length - 1);
					GameObject pin = selectors[chosen];
					if (pin != null && mPadTargets.IndexOf(pin) >= 0)
					{
						return pin;
					}
				}
				return arrow;
			}
			// Anything else on the map screen (the title, a label) starts from
			// the level that would actually be launched, then steps beside it.
			index = ((DataManager.Instance != null) ? DataManager.Instance.LastLevelPlayed : 0);
			index = Mathf.Clamp(index, 0, selectors.Length - 1);
		}
		// A selector only counts when the sweep found it; locked or hidden pins
		// are skipped so the press does not dead-end on a missing target.
		int step = ((direction == 2) ? 1 : -1);
		for (int j = index + step; j >= 0 && j < selectors.Length; j += step)
		{
			if (selectors[j] != null && mPadTargets.IndexOf(selectors[j]) >= 0)
			{
				return selectors[j];
			}
		}
		return arrow;
	}

	// Picks the target on the opposite edge of the screen when a direction runs
	// out of buttons. The forward search only ever looks at what is ahead, so a
	// press on the last row used to do nothing; the farthest button behind is
	// the one a wrap should land on.
	private static int FindWrapTarget(Vector2 from, int direction)
	{
		int best = -1;
		float bestScore = float.MaxValue;
		for (int i = 0; i < mPadTargets.Count; i++)
		{
			if (mPadTargets[i] == mSel)
			{
				continue;
			}
			Vector2 vector = mPadPositions[i] - from;
			float along;
			float lateral;
			switch (direction)
			{
			case 1:
				along = vector.y;
				lateral = vector.x;
				break;
			case -1:
				along = 0f - vector.y;
				lateral = vector.x;
				break;
			case 2:
				along = vector.x;
				lateral = vector.y;
				break;
			default:
				along = 0f - vector.x;
				lateral = vector.y;
				break;
			}
			if (along >= -8f)
			{
				// Still on this side: the normal search already rejected it.
				continue;
			}
			// Strongly prefer the same row/column, then the far edge of it.
			float score = along + Mathf.Abs(lateral) * 10f;
			if (score < bestScore)
			{
				bestScore = score;
				best = i;
			}
		}
		return best;
	}

	// Returns the StoreStats / StoreWeapon / StoreAmmo card a target belongs to,
	// so store navigation can tell the scrollable cards apart from the header.
	private static Component PadStoreCard(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		Transform transform = go.transform;
		while (transform != null)
		{
			Component component = transform.GetComponent<StoreStats>();
			if (component == null)
			{
				component = transform.GetComponent<StoreWeapon>();
			}
			if (component == null)
			{
				component = transform.GetComponent<StoreAmmo>();
			}
			if (component != null)
			{
				return component;
			}
			transform = transform.parent;
		}
		return null;
	}

	private static int NearestPadTarget(Vector2 point)
	{
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < mPadPositions.Count; i++)
		{
			float sqrMagnitude = (mPadPositions[i] - point).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = i;
			}
		}
		return result;
	}

	// Primary button of a store card: TRAIN for stats, BUY for ammo, and BUY
	// (or EQUIP when there is nothing left to buy) for weapons.
	private static GameObject StoreCardButton(Component card)
	{
		StoreStats storeStats = card as StoreStats;
		if (storeStats != null)
		{
			if (storeStats.TrainButton != null && storeStats.TrainButton.activeInHierarchy)
			{
				return storeStats.TrainButton;
			}
			return null;
		}
		StoreWeapon storeWeapon = card as StoreWeapon;
		if (storeWeapon != null)
		{
			if (storeWeapon.BuyUpgradeButton != null && storeWeapon.BuyUpgradeButton.activeInHierarchy)
			{
				return storeWeapon.BuyUpgradeButton;
			}
			if (storeWeapon.EquipUnequipButton != null && storeWeapon.EquipUnequipButton.activeInHierarchy)
			{
				return storeWeapon.EquipUnequipButton;
			}
			return null;
		}
		StoreAmmo storeAmmo = card as StoreAmmo;
		if (storeAmmo != null && storeAmmo.BuyButton != null && storeAmmo.BuyButton.activeInHierarchy)
		{
			return storeAmmo.BuyButton;
		}
		return null;
	}

	// Which button of a card the focus should land on when the list moves onto
	// it. A weapon card can show two stacked buttons: EQUIP/UNEQUIP above
	// BUY/UPGRADE. Entering from above should land on the upper one and entering
	// from below on the lower one, so walking the list spatially visits both.
	private static GameObject StoreCardEntryButton(Component card, int direction)
	{
		StoreWeapon storeWeapon = card as StoreWeapon;
		if (storeWeapon == null)
		{
			return StoreCardButton(card);
		}
		bool buy = storeWeapon.BuyUpgradeButton != null && storeWeapon.BuyUpgradeButton.activeInHierarchy;
		bool equip = storeWeapon.EquipUnequipButton != null && storeWeapon.EquipUnequipButton.activeInHierarchy;
		if (buy && equip)
		{
			return (direction != -1) ? storeWeapon.BuyUpgradeButton : storeWeapon.EquipUnequipButton;
		}
		if (buy)
		{
			return storeWeapon.BuyUpgradeButton;
		}
		if (equip)
		{
			return storeWeapon.EquipUnequipButton;
		}
		return null;
	}

	private static void CollectStoreCards(NewWarehouseViewController warehouse, List<Component> cards)
	{
		StoreStats[] array = warehouse.GetComponentsInChildren<StoreStats>();
		for (int i = 0; i < array.Length; i++)
		{
			cards.Add(array[i]);
		}
		StoreWeapon[] array2 = warehouse.GetComponentsInChildren<StoreWeapon>();
		for (int j = 0; j < array2.Length; j++)
		{
			cards.Add(array2[j]);
		}
		StoreAmmo[] array3 = warehouse.GetComponentsInChildren<StoreAmmo>();
		for (int k = 0; k < array3.Length; k++)
		{
			cards.Add(array3[k]);
		}
		cards.Sort(delegate(Component a, Component b)
		{
			return b.transform.position.y.CompareTo(a.transform.position.y);
		});
	}

	// Background sprite of a store card, used as its screen-space anchor when
	// the card has no active button to target.
	private static UISprite StoreCardBackground(Component card)
	{
		StoreStats storeStats = card as StoreStats;
		if (storeStats != null)
		{
			return storeStats.Background;
		}
		StoreWeapon storeWeapon = card as StoreWeapon;
		if (storeWeapon != null)
		{
			return storeWeapon.Background;
		}
		StoreAmmo storeAmmo = card as StoreAmmo;
		if (storeAmmo != null)
		{
			return storeAmmo.Background;
		}
		return null;
	}

	// Cards with no active button (a weapon the player cannot use yet, a maxed
	// stat) still exist in the list the player can see. The raycast sweep cannot
	// find them because the only colliders on a card belong to its buttons, so
	// add the card itself as a target. Without this, up/down stopped at the last
	// purchasable card and the store could never be scrolled to the bottom.
	private static void AddLockedStoreCardTargets()
	{
		NewWarehouseViewController warehouse = ActiveWarehouse();
		if (warehouse == null)
		{
			return;
		}
		Camera camera = null;
		UIDraggableCamera draggableCamera = warehouse.StoreItemsDraggableCamera;
		if (draggableCamera == null && warehouse.StoreCamera != null)
		{
			draggableCamera = warehouse.StoreCamera.GetComponent<UIDraggableCamera>();
		}
		if (draggableCamera != null)
		{
			camera = draggableCamera.GetComponent<Camera>();
		}
		if (camera == null)
		{
			return;
		}
		List<Component> list = new List<Component>();
		CollectStoreCards(warehouse, list);
		for (int i = 0; i < list.Count; i++)
		{
			Component component = list[i];
			if (StoreCardButton(component) != null)
			{
				// The sweep already found this card's button.
				continue;
			}
			GameObject gameObject = component.gameObject;
			if (mPadTargets.IndexOf(gameObject) >= 0)
			{
				continue;
			}
			UISprite uISprite = StoreCardBackground(component);
			Vector3 position = ((uISprite == null) ? component.transform.position : uISprite.transform.position);
			Vector3 vector = camera.WorldToViewportPoint(position);
			if (vector.z < 0f || vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f)
			{
				continue;
			}
			mPadTargets.Add(gameObject);
			mPadPositions.Add(new Vector2(vector.x * (float)Screen.width, vector.y * (float)Screen.height));
		}
	}

	// True when the whole card fits inside the store camera's viewport. The
	// action button sits at the bottom of a card, so a button can be on screen
	// while most of the card is still clipped (the top of the list did this).
	private static bool StoreCardFullyVisible(Component card, UIDraggableCamera draggable)
	{
		if (draggable == null)
		{
			return false;
		}
		Camera camera = draggable.GetComponent<Camera>();
		if (camera == null)
		{
			return false;
		}
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(card.transform);
		Vector3 vector = camera.WorldToViewportPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z));
		Vector3 vector2 = camera.WorldToViewportPoint(new Vector3(bounds.center.x, bounds.max.y, bounds.center.z));
		return vector.z >= 0f && vector2.z >= 0f && vector.y >= 0f && vector2.y <= 1f;
	}

	// Walks the store cards in content order instead of by screen position.
	// Returns true when the press was consumed by the store.
	private static bool MoveStoreSelection(NewWarehouseViewController warehouse, int direction, int selectedIndex)
	{
		if (mStoreScrollPending)
		{
			// Let the previous scroll settle before moving another card.
			return true;
		}
		Component component = PadStoreCard(mSel);
		if (component == null)
		{
			return false;
		}
		// A weapon card carries two stacked buttons: BUY/UPGRADE at the bottom
		// and EQUIP/UNEQUIP above it. Walk them spatially before leaving the
		// card, otherwise only the lower button is ever reachable.
		StoreWeapon weaponCard = component as StoreWeapon;
		if (weaponCard != null)
		{
			GameObject sibling = null;
			if (direction == 1 && mSel == weaponCard.BuyUpgradeButton)
			{
				sibling = weaponCard.EquipUnequipButton;
			}
			else if (direction == -1 && mSel == weaponCard.EquipUnequipButton)
			{
				sibling = weaponCard.BuyUpgradeButton;
			}
			if (sibling != null && sibling.activeInHierarchy)
			{
				if (mPadTargets.IndexOf(sibling) < 0)
				{
					BuildPadTargets();
				}
				if (mPadTargets.IndexOf(sibling) >= 0)
				{
					if (padDiagnostics)
					{
						Debug.Log("PAD STORE BTN " + mSel.name + " -> " + sibling.name + " card=" + weaponCard.name);
					}
					SetPadSelection(sibling);
					return true;
				}
			}
		}
		List<Component> list = new List<Component>();
		CollectStoreCards(warehouse, list);
		int num = list.IndexOf(component);
		if (num < 0)
		{
			return false;
		}
		// direction 1 is up (towards the top of the list), -1 is down.
		int num2 = num + ((direction != 1) ? 1 : -1);
		if (num2 < 0)
		{
			// Top of the list: let the normal navigation reach the header.
			return false;
		}
		if (num2 >= list.Count)
		{
			// Bottom of the list: consume the press so it does not bounce.
			return true;
		}
		GameObject gameObject = StoreCardEntryButton(list[num2], direction);
		if (gameObject == null)
		{
			// No usable button on this card: still move the focus onto the card
			// itself so the list keeps scrolling (locked weapon, maxed stat).
			gameObject = list[num2].gameObject;
		}
		UIDraggableCamera uIDraggableCamera = warehouse.StoreItemsDraggableCamera;
		if (uIDraggableCamera == null && warehouse.StoreCamera != null)
		{
			uIDraggableCamera = warehouse.StoreCamera.GetComponent<UIDraggableCamera>();
		}
		// Focusing without scrolling is only allowed when the whole card is
		// inside the store viewport. The button is at the bottom of a card, so
		// on the way up it could be highlighted while most of the card was still
		// clipped above the viewport (which left the top card showing only its
		// button).
		if (mPadTargets.IndexOf(gameObject) >= 0
			&& (uIDraggableCamera == null || StoreCardFullyVisible(list[num2], uIDraggableCamera)))
		{
			if (padDiagnostics)
			{
				Debug.Log("PAD STORE CARD " + gameObject.name);
			}
			SetPadSelection(gameObject);
			return true;
		}
		if (uIDraggableCamera == null)
		{
			return false;
		}
		// Move the store camera by exactly the world distance between the two
		// cards, so the next card lands where the current one was. Scroll() adds
		// momentum and used to overshoot to the end of the list, which is what
		// made scrolling down work but scrolling back up impossible.
		float deltaY = list[num2].transform.position.y - component.transform.position.y;
		uIDraggableCamera.Press(true);
		uIDraggableCamera.transform.position += new Vector3(0f, deltaY, 0f);
		uIDraggableCamera.currentMomentum = Vector2.zero;
		uIDraggableCamera.Press(false);
		mStoreScrollPending = true;
		mStoreScrollAnchor = mPadPositions[selectedIndex];
		mStoreScrollTarget = gameObject;
		mStoreScrollAt = Time.realtimeSinceStartup + 0.15f;
		if (padDiagnostics)
		{
			Debug.Log("PAD STORE STEP " + direction + " " + list[num2].name + " dy=" + deltaY.ToString("F3") + " camY=" + uIDraggableCamera.transform.position.y.ToString("F3") + " n=" + list.Count);
		}
		return true;
	}

	private static MonoBehaviour sActiveDialog;

	private static int sActiveDialogFrame = -1;

	// Dialog boxes and message boxes are advanced by tapping their collider, not
	// by a UIButton, so the gamepad has to target them explicitly. Kept in a
	// shared cache because both Player.Update and ProcessGamepad ask for it.
	public static MonoBehaviour ActiveDialog()
	{
		if (sActiveDialogFrame >= 0 && Time.frameCount - sActiveDialogFrame < 5)
		{
			return sActiveDialog;
		}
		sActiveDialogFrame = Time.frameCount;
		sActiveDialog = null;
		DialogBox[] array = (DialogBox[])UnityEngine.Object.FindObjectsOfType(typeof(DialogBox));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsOpen && array[i].enabled)
			{
				sActiveDialog = array[i];
				return sActiveDialog;
			}
		}
		MessageBox[] array2 = (MessageBox[])UnityEngine.Object.FindObjectsOfType(typeof(MessageBox));
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j].IsOpen)
			{
				sActiveDialog = array2[j];
				break;
			}
		}
		return sActiveDialog;
	}

	private static void ProcessGamepad()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
		{
			return;
		}
		if (mGamepadFrame == Time.frameCount)
		{
			return;
		}
		mGamepadFrame = Time.frameCount;
		if (padDiagnostics && Time.frameCount % 180 == 0)
		{
			Debug.Log("PAD TICK mode=" + gamepadMenuMode + " sel=" + ((selectedObject == null) ? "none" : selectedObject.name));
		}
		if (padMenuSuppressed)
		{
			mPadRepeatDir = 0;
			mGamepadNextNav = 0f;
			return;
		}
		bool flag2 = Input.GetKey(KeyCode.JoystickButton0) || (padDiagnostics && (Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter)));
		bool flag3 = Input.GetKeyDown(KeyCode.JoystickButton0) || (padDiagnostics && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)));
		bool flag4 = Input.GetKeyDown(KeyCode.JoystickButton1) || (padDiagnostics && Input.GetKeyDown(KeyCode.Escape));
		MonoBehaviour monoBehaviour = ActiveDialog();
		if (monoBehaviour != null)
		{
			if (flag3)
			{
				if (padDiagnostics)
				{
					Debug.Log("PAD DIALOG CLICK " + monoBehaviour.name);
				}
				Notify(monoBehaviour.gameObject, "OnClick", null);
			}
			else if (flag4)
			{
				DialogBox dialogBox = monoBehaviour as DialogBox;
				if (dialogBox != null)
				{
					if (padDiagnostics)
					{
						Debug.Log("PAD DIALOG SKIP " + dialogBox.name);
					}
					dialogBox.OnSkip(dialogBox.gameObject);
				}
			}
			return;
		}
		if (!gamepadMenuMode)
		{
			mPadRepeatDir = 0;
			mGamepadNextNav = 0f;
			return;
		}
		float axis = Input.GetAxisRaw("PadHorizontal");
		float axis2 = Input.GetAxisRaw("PadVertical");
		float axis3 = Input.GetAxisRaw("PadDpadHorizontal");
		float axis4 = Input.GetAxisRaw("PadDpadVertical");
		if (Mathf.Abs(axis3) > Mathf.Abs(axis))
		{
			axis = axis3;
		}
		if (Mathf.Abs(axis4) > Mathf.Abs(axis2))
		{
			axis2 = axis4;
		}
		// The arrow keys and WASD drive the same geometry navigation as the
		// pad. Without this the keyboard only worked while a target was already
		// selected, so after backing out of a menu (which clears the selection)
		// up/down did nothing at all.
		bool editingText = UIInput.current != null || (mSel != null && mSel.GetComponent<UIInput>() != null);
		if (!editingText && Mathf.Abs(axis) < 0.5f && Mathf.Abs(axis2) < 0.5f)
		{
			float keyX = ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) ? 1f : 0f) - ((Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) ? 1f : 0f);
			float keyY = ((Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) ? 1f : 0f) - ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) ? 1f : 0f);
			if (keyX != 0f || keyY != 0f)
			{
				axis = keyX;
				axis2 = keyY;
				mKeyboardNavFrame = Time.frameCount;
			}
		}
		bool flag = Mathf.Abs(axis) > 0.5f || Mathf.Abs(axis2) > 0.5f;
		if (mStoreScrollPending && Time.realtimeSinceStartup >= mStoreScrollAt)
		{
			mStoreScrollPending = false;
			GameObject storeTarget = mStoreScrollTarget;
			mStoreScrollTarget = null;
			BuildPadTargets();
			bool storeFound = storeTarget != null && mPadTargets.IndexOf(storeTarget) >= 0;
			if (storeFound)
			{
				SetPadSelection(storeTarget);
			}
			else if (mSel == null || mPadTargets.IndexOf(mSel) < 0 || !mSel.activeInHierarchy)
			{
				int nearest = NearestPadTarget(mStoreScrollAnchor);
				if (nearest >= 0)
				{
					SetPadSelection(mPadTargets[nearest]);
				}
			}
			if (padDiagnostics)
			{
				NewWarehouseViewController settleStore = ActiveWarehouse();
				UIDraggableCamera settleCamera = (settleStore == null) ? null : settleStore.StoreItemsDraggableCamera;
				Component settleCard = (mSel == null) ? null : PadStoreCard(mSel);
				string settleCardName = (settleCard == null) ? "?" : settleCard.name;
				string settleViewport = "?";
				if (settleCard != null && settleCamera != null)
				{
					Camera settleView = settleCamera.GetComponent<Camera>();
					if (settleView != null)
					{
						Bounds settleBounds = NGUIMath.CalculateAbsoluteWidgetBounds(settleCard.transform);
						Vector3 settleLow = settleView.WorldToViewportPoint(new Vector3(settleBounds.center.x, settleBounds.min.y, settleBounds.center.z));
						Vector3 settleHigh = settleView.WorldToViewportPoint(new Vector3(settleBounds.center.x, settleBounds.max.y, settleBounds.center.z));
						settleViewport = settleLow.y.ToString("F2") + ".." + settleHigh.y.ToString("F2");
					}
				}
				Debug.Log("PAD STORE SETTLE found=" + storeFound + " camY=" + ((settleCamera == null) ? "?" : settleCamera.transform.position.y.ToString("F3")) + " card=" + settleCardName + " vp=" + settleViewport + " sel=" + ((mSel == null) ? "none" : mSel.name));
			}
		}
		if (padDiagnostics)
		{
			string padCommand = ReadPadCommand();
			if (padCommand != null)
			{
				RunPadCommand(padCommand);
				return;
			}
		}
		if (mPadVerifyAt >= 0f && Time.realtimeSinceStartup >= mPadVerifyAt)
		{
			// The screen has settled; make sure the selection still matches the
			// buttons that are really on it (the first scan may have caught the
			// fly-away animation of the menu we just left).
			mPadVerifyAt = -100f;
			BuildPadTargets();
			if (mSel == null || mPadTargets.IndexOf(mSel) < 0 || !mSel.activeInHierarchy)
			{
				SelectDefaultButton();
				mGamepadNextNav = Time.realtimeSinceStartup + 0.25f;
				return;
			}
		}
		if (mSel == null || mPadTargets.IndexOf(mSel) < 0 || !mSel.activeInHierarchy)
		{
			// A text field keeps the keyboard even though it is not a menu
			// target; selecting a button here would steal the caret.
			if (editingText)
			{
				return;
			}
			// While a menu transition is still playing, do not guess at the
			// new screen: the buttons that are flying away are still the only
			// ones the sweep can find. The verify pass above picks the real
			// default once the animation is over.
			if (mPadVerifyAt >= 0f)
			{
				return;
			}
			if (flag || flag2)
			{
				BuildPadTargets();
				SelectDefaultButton();
				// The press that puts the highlight back on the menu also
				// moves one step. Pausing and immediately pressing Down used
				// to be eaten here, so the pills looked unreachable until the
				// key was released and pressed a second time.
				if (flag && mSel != null && mPadTargets.IndexOf(mSel) >= 0)
				{
					int firstDir = ((axis2 > 0.6f) ? 1 : ((axis2 < -0.6f) ? (-1) : ((axis > 0.6f) ? 2 : ((axis < -0.6f) ? (-2) : 0))));
					if (firstDir != 0)
					{
						MoveSelection(firstDir);
					}
				}
				mGamepadNextNav = Time.realtimeSinceStartup + 0.25f;
				mPadVerifyAt = Time.realtimeSinceStartup + 1.4f;
				if (mSel != null && !flag && flag3)
				{
					PadClick(mSel);
				}
			}
			else if (Time.realtimeSinceStartup - mPadBuiltAt > 0.2f)
			{
				// Menus clear their selection when they are closed, so a menu
				// that comes back (Back from a page, Back from a submenu) would
				// otherwise have no highlight and no keyboard target at all.
				// Put the cursor back on the menu's default item as soon as it
				// is on screen again.
				BuildPadTargets();
				SelectDefaultButton();
				mPadVerifyAt = Time.realtimeSinceStartup + 1.4f;
			}
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		// A discrete key press always counts. The repeat cooldown is only there
		// for a held stick or held key; otherwise two quick taps of Down land
		// within 0.25 s of each other and the second one disappears.
		int keyDir = 0;
		if (!editingText)
		{
			if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
			{
				keyDir = 1;
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
			{
				keyDir = -1;
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
			{
				keyDir = 2;
			}
			else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
			{
				keyDir = -2;
			}
		}
		if (keyDir != 0)
		{
			MoveSelection(keyDir);
			// Keep the direction so that holding the key continues from here:
			// a short pause after the first step, then quick repeats.
			mPadRepeatDir = keyDir;
			mGamepadNextNav = realtimeSinceStartup + 0.35f;
		}
		else if (realtimeSinceStartup >= mGamepadNextNav)
		{
			int num = 0;
			if (axis2 > 0.6f)
			{
				num = 1;
			}
			else if (axis2 < -0.6f)
			{
				num = -1;
			}
			else if (axis > 0.6f)
			{
				num = 2;
			}
			else if (axis < -0.6f)
			{
				num = -2;
			}
			if (num != 0)
			{
				bool fresh = num != mPadRepeatDir;
				mPadRepeatDir = num;
				MoveSelection(num);
				mGamepadNextNav = realtimeSinceStartup + (fresh ? 0.35f : 0.12f);
			}
			else
			{
				mPadRepeatDir = 0;
			}
		}
		else if (Mathf.Abs(axis) < 0.3f && Mathf.Abs(axis2) < 0.3f)
		{
			mPadRepeatDir = 0;
			mGamepadNextNav = 0f;
		}
		if (flag3)
		{
			PadClick(mSel);
		}
	}

	// Diagnostic only (-paddiag -padcmd <file>): a tiny file-based command
	// channel so automated tests can drive the real navigation code even when
	// the game window cannot be focused. The file contains one word:
	// up, down, left, right or a. It is deleted once read.
	private static string ReadPadCommand()
	{
		if (Time.realtimeSinceStartup - mPadCommandAt < 0.1f)
		{
			return null;
		}
		mPadCommandAt = Time.realtimeSinceStartup;
		if (mPadCommandPath == null)
		{
			string[] args = Environment.GetCommandLineArgs();
			mPadCommandPath = string.Empty;
			for (int i = 0; i < args.Length - 1; i++)
			{
				if (args[i] == "-padcmd")
				{
					mPadCommandPath = args[i + 1];
					break;
				}
			}
		}
		if (mPadCommandPath.Length == 0)
		{
			return null;
		}
		try
		{
			if (!System.IO.File.Exists(mPadCommandPath))
			{
				return null;
			}
			string text = System.IO.File.ReadAllText(mPadCommandPath).Trim().ToLowerInvariant();
			System.IO.File.Delete(mPadCommandPath);
			return (text.Length == 0) ? null : text;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void RunPadCommand(string command)
	{
		// Diagnostic only (-paddiag -padcmd <file>): take a screenshot from
		// inside the player. The desktop capture used by most probes returns
		// black when the game fell back to D3D11, but Application's own capture
		// reads the back buffer on every backend.
		if (command == "shot")
		{
			mPadShot++;
			Application.CaptureScreenshot(Application.dataPath + "/padshot_" + mPadShot + ".png");
			Debug.Log("[PadShot] " + mPadShot);
			return;
		}
		// Diagnostic only: fire a test pulse so the rumble path can be checked
		// without waiting for an enemy to bite. "hurt" runs the real hit code.
		if (command == "rumble")
		{
			PadRumble.Hit(10);
			return;
		}
		if (command == "hurt")
		{
			Player player = (Player)UnityEngine.Object.FindObjectOfType(typeof(Player));
			if (player != null)
			{
				player.Hit2Event(10);
			}
			return;
		}
		if (command == "a" || command == "click")
		{
			if (mSel == null || mPadTargets.IndexOf(mSel) < 0 || !mSel.activeInHierarchy)
			{
				BuildPadTargets();
				SelectDefaultButton();
			}
			if (mSel != null)
			{
				PadClick(mSel);
			}
			return;
		}
		int num = 0;
		if (command == "up")
		{
			num = 1;
		}
		else if (command == "down")
		{
			num = -1;
		}
		else if (command == "right")
		{
			num = 2;
		}
		else if (command == "left")
		{
			num = -2;
		}
		if (num != 0)
		{
			if (mSel == null || mPadTargets.IndexOf(mSel) < 0 || !mSel.activeInHierarchy)
			{
				BuildPadTargets();
				SelectDefaultButton();
			}
			mGamepadNextNav = 0f;
			MoveSelection(num);
		}
	}

	public void ProcessMouse()
	{
		bool flag = useMouse && Time.timeScale < 0.9f;
		if (!flag)
		{
			for (int i = 0; i < 3; i++)
			{
				if (Input.GetMouseButton(i) || Input.GetMouseButtonUp(i))
				{
					flag = true;
					break;
				}
			}
		}
		mMouse[0].pos = Input.mousePosition;
		mMouse[0].delta = mMouse[0].pos - lastTouchPosition;
		bool flag2 = mMouse[0].pos != lastTouchPosition;
		lastTouchPosition = mMouse[0].pos;
		if (flag)
		{
			hoveredObject = ((!Raycast(Input.mousePosition, ref lastHit)) ? fallThrough : lastHit.collider.gameObject);
			if (hoveredObject == null)
			{
				hoveredObject = genericEventHandler;
			}
			mMouse[0].current = hoveredObject;
		}
		for (int j = 1; j < 3; j++)
		{
			mMouse[j].pos = mMouse[0].pos;
			mMouse[j].delta = mMouse[0].delta;
			mMouse[j].current = mMouse[0].current;
		}
		bool flag3 = false;
		for (int k = 0; k < 3; k++)
		{
			if (Input.GetMouseButton(k))
			{
				flag3 = true;
				break;
			}
		}
		if (flag3)
		{
			mTooltipTime = 0f;
		}
		else if (useMouse && flag2 && (!stickyTooltip || mHover != mMouse[0].current))
		{
			if (mTooltipTime != 0f)
			{
				mTooltipTime = Time.realtimeSinceStartup + tooltipDelay;
			}
			else if (mTooltip != null)
			{
				ShowTooltip(false);
			}
		}
		if (useMouse && !flag3 && mHover != null && mHover != mMouse[0].current)
		{
			if (mTooltip != null)
			{
				ShowTooltip(false);
			}
			Highlight(mHover, false);
			mHover = null;
		}
		if (useMouse)
		{
			for (int l = 0; l < 3; l++)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(l);
				bool mouseButtonUp = Input.GetMouseButtonUp(l);
				currentTouch = mMouse[l];
				currentTouchID = -1 - l;
				if (mouseButtonDown)
				{
					currentTouch.pressedCam = currentCamera;
				}
				else if (currentTouch.pressed != null)
				{
					currentCamera = currentTouch.pressedCam;
				}
				ProcessTouch(mouseButtonDown, mouseButtonUp);
			}
			currentTouch = null;
		}
		if (useMouse && !flag3 && mHover != mMouse[0].current)
		{
			mTooltipTime = Time.realtimeSinceStartup + tooltipDelay;
			mHover = mMouse[0].current;
			Highlight(mHover, true);
		}
	}

	public void ProcessTouches()
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			currentTouchID = ((!allowMultiTouch) ? 1 : touch.fingerId);
			currentTouch = GetTouch(currentTouchID);
			bool flag = touch.phase == TouchPhase.Began || currentTouch.touchBegan;
			bool flag2 = touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended;
			currentTouch.touchBegan = false;
			if (flag)
			{
				currentTouch.delta = Vector2.zero;
			}
			else
			{
				currentTouch.delta = touch.position - currentTouch.pos;
			}
			currentTouch.pos = touch.position;
			hoveredObject = ((!Raycast(currentTouch.pos, ref lastHit)) ? fallThrough : lastHit.collider.gameObject);
			if (hoveredObject == null)
			{
				hoveredObject = genericEventHandler;
			}
			currentTouch.current = hoveredObject;
			lastTouchPosition = currentTouch.pos;
			if (flag)
			{
				currentTouch.pressedCam = currentCamera;
			}
			else if (currentTouch.pressed != null)
			{
				currentCamera = currentTouch.pressedCam;
			}
			if (touch.tapCount > 1)
			{
				currentTouch.clickTime = Time.realtimeSinceStartup;
			}
			ProcessTouch(flag, flag2);
			if (flag2)
			{
				RemoveTouch(currentTouchID);
			}
			currentTouch = null;
			if (!allowMultiTouch)
			{
				break;
			}
		}
	}

	public void ProcessOthers()
	{
		if (padMenuSuppressed)
		{
			// A settings page owns Enter/A and the arrow keys while it is up.
			// NGUI must not also submit to the button that opened the page:
			// its key-up click would land after the page closed and reopen it.
			currentTouch = null;
			return;
		}
		currentTouchID = -100;
		currentTouch = mController;
		inputHasFocus = mSel != null && mSel.GetComponent<UIInput>() != null;
		bool flag = (submitKey0 != KeyCode.None && Input.GetKeyDown(submitKey0)) || (submitKey1 != KeyCode.None && Input.GetKeyDown(submitKey1));
		bool flag2 = (submitKey0 != KeyCode.None && Input.GetKeyUp(submitKey0)) || (submitKey1 != KeyCode.None && Input.GetKeyUp(submitKey1));
		if (flag || flag2)
		{
			currentTouch.current = mSel;
			ProcessTouch(flag, flag2);
			currentTouch.current = null;
		}
		int num = 0;
		int num2 = 0;
		if (useKeyboard && mKeyboardNavFrame != Time.frameCount)
		{
			if (inputHasFocus)
			{
				num += GetDirection(KeyCode.UpArrow, KeyCode.DownArrow);
				num2 += GetDirection(KeyCode.RightArrow, KeyCode.LeftArrow);
			}
			else
			{
				num += GetDirection(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow);
				num2 += GetDirection(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow);
			}
		}
		if (useController)
		{
			if (!string.IsNullOrEmpty(verticalAxisName))
			{
				num += GetDirection(verticalAxisName);
			}
			if (!string.IsNullOrEmpty(horizontalAxisName))
			{
				num2 += GetDirection(horizontalAxisName);
			}
		}
		if (num != 0)
		{
			Notify(mSel, "OnKey", (num <= 0) ? KeyCode.DownArrow : KeyCode.UpArrow);
		}
		if (num2 != 0)
		{
			Notify(mSel, "OnKey", (num2 <= 0) ? KeyCode.LeftArrow : KeyCode.RightArrow);
		}
		if (useKeyboard && Input.GetKeyDown(KeyCode.Tab))
		{
			Notify(mSel, "OnKey", KeyCode.Tab);
		}
		if (cancelKey0 != KeyCode.None && Input.GetKeyDown(cancelKey0))
		{
			Notify(mSel, "OnKey", KeyCode.Escape);
		}
		if (cancelKey1 != KeyCode.None && Input.GetKeyDown(cancelKey1))
		{
			Notify(mSel, "OnKey", KeyCode.Escape);
		}
		currentTouch = null;
	}

	public void ProcessTouch(bool pressed, bool unpressed)
	{
		bool flag = currentTouch == mMouse[0];
		float num = ((!flag) ? touchDragThreshold : mouseDragThreshold);
		float num2 = ((!flag) ? Mathf.Max(touchClickThreshold, (float)Screen.height * 0.1f) : mouseClickThreshold);
		if (pressed)
		{
			if (mTooltip != null)
			{
				ShowTooltip(false);
			}
			currentTouch.pressStarted = true;
			Notify(currentTouch.pressed, "OnPress", false);
			currentTouch.pressed = currentTouch.current;
			currentTouch.clickNotification = ClickNotification.Always;
			currentTouch.totalDelta = Vector2.zero;
			currentTouch.dragStarted = false;
			Notify(currentTouch.pressed, "OnPress", true);
			if (currentTouch.pressed != mSel)
			{
				if (mTooltip != null)
				{
					ShowTooltip(false);
				}
				selectedObject = null;
			}
		}
		else
		{
			if (!stickyPress && !unpressed && currentTouch.pressStarted && currentTouch.pressed != hoveredObject)
			{
				Notify(currentTouch.pressed, "OnPress", false);
				currentTouch.pressed = hoveredObject;
				Notify(currentTouch.pressed, "OnPress", true);
			}
			if (currentTouch.pressed != null)
			{
				float magnitude = currentTouch.delta.magnitude;
				if (magnitude != 0f)
				{
					currentTouch.totalDelta += currentTouch.delta;
					magnitude = currentTouch.totalDelta.magnitude;
					if (!currentTouch.dragStarted && num < magnitude)
					{
						currentTouch.dragStarted = true;
						currentTouch.delta = currentTouch.totalDelta;
					}
					if (currentTouch.dragStarted)
					{
						if (mTooltip != null)
						{
							ShowTooltip(false);
						}
						bool flag2 = currentTouch.clickNotification == ClickNotification.None;
						Notify(currentTouch.pressed, "OnDrag", currentTouch.delta);
						if (flag2)
						{
							currentTouch.clickNotification = ClickNotification.None;
						}
						else if (currentTouch.clickNotification == ClickNotification.BasedOnDelta && num2 < magnitude)
						{
							currentTouch.clickNotification = ClickNotification.None;
						}
					}
				}
			}
		}
		if (!unpressed)
		{
			return;
		}
		currentTouch.pressStarted = false;
		if (mTooltip != null)
		{
			ShowTooltip(false);
		}
		if (currentTouch.pressed != null)
		{
			Notify(currentTouch.pressed, "OnPress", false);
			if (useMouse && currentTouch.pressed == mHover)
			{
				Notify(currentTouch.pressed, "OnHover", true);
			}
			if (currentTouch.pressed == currentTouch.current || (currentTouch.clickNotification != ClickNotification.None && currentTouch.totalDelta.magnitude < num))
			{
				if (currentTouch.pressed != mSel)
				{
					mSel = currentTouch.pressed;
					Notify(currentTouch.pressed, "OnSelect", true);
				}
				else
				{
					mSel = currentTouch.pressed;
				}
				if (currentTouch.clickNotification != ClickNotification.None)
				{
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					Notify(currentTouch.pressed, "OnClick", null);
					if (currentTouch.clickTime + 0.35f > realtimeSinceStartup)
					{
						Notify(currentTouch.pressed, "OnDoubleClick", null);
					}
					currentTouch.clickTime = realtimeSinceStartup;
					// A click usually swaps or animates the menu; re-check the
					// pad targets once the transition has finished.
					mPadVerifyAt = realtimeSinceStartup + 1.4f;
				}
			}
			else
			{
				Notify(currentTouch.current, "OnDrop", currentTouch.pressed);
			}
		}
		currentTouch.dragStarted = false;
		currentTouch.pressed = null;
	}

	public void ShowTooltip(bool val)
	{
		mTooltipTime = 0f;
		Notify(mTooltip, "OnTooltip", val);
		if (!val)
		{
			mTooltip = null;
		}
	}
}

