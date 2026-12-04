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

	private int mToken = 1;

	private void OnEnable()
	{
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
		tweenTarget.SetActive(false);
		PixelPerfect();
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
			tweenTarget.SetActive(false);
		}
	}
}
