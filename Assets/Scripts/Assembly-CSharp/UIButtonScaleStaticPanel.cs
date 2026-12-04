using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Scale Static Panel")]
public class UIButtonScaleStaticPanel : MonoBehaviour
{
	public Transform tweenTarget;

	public Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	public Vector3 pressed = new Vector3(1.05f, 1.05f, 1.05f);

	public float duration = 0.2f;

	private Vector3 mScale;

	private bool mStarted;

	private bool mHighlighted;

	public string callWhenFinished;

	public UIStaticPanelControl staticPanelControl;

	private int mToken = 1;

	private void Start()
	{
		Init();
		mStarted = true;
	}

	private void OnEnable()
	{
		if (mStarted && mHighlighted)
		{
			OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	private void OnDisable()
	{
		if (tweenTarget != null)
		{
			TweenScale component = tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.scale = mScale;
				component.enabled = false;
			}
		}
	}

	private void Init()
	{
		staticPanelControl = NGUITools.FindInParents<UIStaticPanelControl>(base.gameObject);
		if (tweenTarget == null)
		{
			tweenTarget = base.transform;
		}
		mScale = tweenTarget.localScale;
	}

	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenScale tweenScale = TweenScale.Begin(tweenTarget.gameObject, duration, isPressed ? Vector3.Scale(mScale, pressed) : ((!UICamera.IsHighlighted(base.gameObject)) ? mScale : Vector3.Scale(mScale, hover)));
			tweenScale.method = UITweener.Method.EaseInOut;
			if (callWhenFinished != string.Empty)
			{
				tweenScale.eventReceiver = base.gameObject;
				tweenScale.callWhenFinished = callWhenFinished;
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
		if (base.enabled)
		{
			TweenScale tweenScale = TweenScale.Begin(tweenTarget.gameObject, duration, (!isOver) ? mScale : Vector3.Scale(mScale, hover));
			tweenScale.method = UITweener.Method.EaseInOut;
			mHighlighted = isOver;
			if (callWhenFinished != string.Empty)
			{
				tweenScale.eventReceiver = base.gameObject;
				tweenScale.callWhenFinished = callWhenFinished;
			}
			if (staticPanelControl != null && mToken > 0)
			{
				staticPanelControl.NumberChangingWidgets += mToken;
				mToken--;
			}
		}
	}

	private void FinishedTweenScale()
	{
		if (staticPanelControl != null)
		{
			mToken++;
			staticPanelControl.NumberChangingWidgets -= mToken;
		}
	}
}
