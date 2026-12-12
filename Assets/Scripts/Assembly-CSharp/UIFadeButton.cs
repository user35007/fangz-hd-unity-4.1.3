using UnityEngine;

public class UIFadeButton : MonoBehaviour
{
	public GameObject tweenTarget;

	public Color hover = new Color(1f, 1f, 1f, 1f);

	public Color pressed = new Color(1f, 1f, 1f, 1f);

	public float duration = 0.2f;

	private Color mColor;

	private bool mInitDone;

	private UIWidget mWidget;

	public string callWhenFinished;

	public UIStaticPanelControl staticPanelControl;

	public int mTouchId;

	private bool mIsPressed;

	private bool mHovered;

	private bool mFocused;

	private int mToken = 1;

	private void OnEnable()
	{
	}

	private void Dbg(string what)
	{
		if (!UICamera.padDiagnostics)
		{
			return;
		}
		Debug.Log("FADE " + Time.realtimeSinceStartup.ToString("F2") + " " + what + " " + base.name + " en=" + base.enabled + " active=" + ((tweenTarget != null) ? tweenTarget.activeSelf.ToString() : "null") + " alpha=" + ((mWidget != null) ? mWidget.color.a.ToString("F2") : "?") + " baseA=" + mColor.a.ToString("F2") + " init=" + mInitDone);
	}

	private void PixelPerfect()
	{
		foreach (Transform item in base.transform)
		{
			UISprite component = item.GetComponent<UISprite>();
			if (component != null)
			{
				component.MakePixelPerfect();
			}
			item.gameObject.SetActive(false);
			item.gameObject.SetActive(true);
		}
	}

	private void Start()
	{
		Dbg("start-before");
		// A button can be hovered in the same frame it is created, before Start
		// runs. Deactivating the glow then would freeze that hover half-way and
		// leave it lit forever, so only hide a glow that is still transparent.
		if (!mFocused && (mWidget == null || mWidget.color.a <= 0.0001f))
		{
			tweenTarget.SetActive(false);
		}
		PixelPerfect();
		Dbg("start-after");
	}

	public void SetState(bool enable)
	{
		OnHover(false);
		base.enabled = enable;
	}

	private void Init()
	{
		mInitDone = true;
		if (tweenTarget == null)
		{
			tweenTarget = base.gameObject;
		}
		mWidget = tweenTarget.GetComponent<UIWidget>();
		if (mWidget != null)
		{
			mColor = mWidget.color;
			Dbg("init-widget");
			return;
		}
		Renderer renderer = tweenTarget.renderer;
		if (renderer != null)
		{
			mColor = renderer.material.color;
			return;
		}
		Light light = tweenTarget.light;
		if (light != null)
		{
			mColor = light.color;
			return;
		}
		Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has nothing for UIButtonColor to color", this);
		base.enabled = false;
	}

	public void Press(bool pressed)
	{
		OnPress(pressed);
	}

	private void OnPress(bool isPressed)
	{
		Dbg("press-" + isPressed);
		if (isPressed)
		{
			mTouchId = UICamera.currentTouchID;
		}
		if (!isPressed && UICamera.currentTouchID != mTouchId)
		{
			return;
		}
		mIsPressed = isPressed;
		if (!mInitDone)
		{
			Init();
		}
		if (isPressed)
		{
			tweenTarget.SetActive(true);
			if (mWidget.color.a == 0f)
			{
				Color color = mWidget.color;
				color.a = 0.001f;
				mWidget.color = color;
			}
		}
		if (base.enabled)
		{
			TweenColor tweenColor = TweenColor.Begin(tweenTarget, duration, (!isPressed) ? mColor : pressed);
			if (callWhenFinished != string.Empty)
			{
				tweenColor.eventReceiver = base.gameObject;
				tweenColor.callWhenFinished = callWhenFinished;
			}
			if (staticPanelControl != null && mToken > 0)
			{
				staticPanelControl.NumberChangingWidgets += mToken;
				mToken--;
			}
		}
	}

	private void OnHover(bool isOver)
	{
		mHovered = isOver;
		ApplyHover();
	}

	// Page arrows are picked with the direction keys and confirmed with
	// A/Enter, like the menu's Back button. The glow has to stay on while that
	// selection is held even though the pointer is nowhere near the button.
	public void SetFocus(bool focused)
	{
		if (mFocused == focused)
		{
			return;
		}
		mFocused = focused;
		ApplyHover();
	}

	private void ApplyHover()
	{
		bool isOver = mHovered || mFocused;
		Dbg("hover-" + isOver + (mFocused ? " focus" : ""));
		if (!mInitDone)
		{
			Init();
		}
		if (isOver && base.enabled)
		{
			tweenTarget.SetActive(true);
			if (mWidget.color.a == 0f)
			{
				Color color = mWidget.color;
				color.a = 0.001f;
				mWidget.color = color;
			}
		}
		if (base.enabled)
		{
			// Tweens do not run on an inactive object. If the glow was hidden
			// before the pointer left, reset it now so the next hover starts
			// from a transparent sprite instead of a frozen white one.
			if (!isOver && !tweenTarget.activeSelf)
			{
				if (mWidget != null)
				{
					mWidget.color = mColor;
				}
				return;
			}
			TweenColor tweenColor = TweenColor.Begin(tweenTarget, duration, (!isOver) ? mColor : hover);
			if (callWhenFinished != string.Empty)
			{
				tweenColor.eventReceiver = base.gameObject;
				tweenColor.callWhenFinished = callWhenFinished;
			}
			if (staticPanelControl != null && mToken > 0)
			{
				staticPanelControl.NumberChangingWidgets += mToken;
				mToken--;
			}
		}
	}

	private void FinishedTweenColor()
	{
		if (staticPanelControl != null)
		{
			mToken++;
			staticPanelControl.NumberChangingWidgets -= mToken;
		}
	}

	private void Update()
	{
		if (mWidget != null && mWidget.color.a == 0f && tweenTarget.activeSelf)
		{
			Dbg("update-hide");
			tweenTarget.SetActive(false);
		}
	}

	// Put the highlight back to its resting state. Used when a page is closed
	// and the buttons it covered are shown again: they may have been saved
	// while the pointer was over them, and nothing would ever turn them off.
	public void ResetGlow()
	{
		mHovered = false;
		mFocused = false;
		if (!mInitDone)
		{
			Init();
		}
		if (mWidget != null)
		{
			mWidget.color = mColor;
		}
		if (tweenTarget != null)
		{
			tweenTarget.SetActive(false);
		}
	}
}
