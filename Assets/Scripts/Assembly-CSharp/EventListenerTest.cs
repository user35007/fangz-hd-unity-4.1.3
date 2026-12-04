using System;
using UnityEngine;

public class EventListenerTest : MonoBehaviour
{
	public float DragThreshold = 10f;

	private float CurrentDragDelta;

	private UISprite testSprite;

	private bool Flicking;

	private void Start()
	{
		UIEventListener uIEventListener = UIEventListener.Get(GameObject.FindGameObjectWithTag("AttackButton"));
		uIEventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener.onPress, new UIEventListener.BoolDelegate(AttackButtonPressed));
		testSprite = GameObject.FindGameObjectWithTag("WeaponIconUp").GetComponent<UISprite>();
		testSprite.spriteName = "Axe icon";
		UIEventListener uIEventListener2 = UIEventListener.Get(GameObject.FindGameObjectWithTag("WeaponShiftButton"));
		uIEventListener2.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uIEventListener2.onDrag, new UIEventListener.VectorDelegate(Flick));
		UIEventListener uIEventListener3 = UIEventListener.Get(GameObject.FindGameObjectWithTag("WeaponShiftButton"));
		uIEventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener3.onPress, new UIEventListener.BoolDelegate(FlickEnd));
	}

	private void AttackButtonPressed(GameObject go, bool pressed)
	{
		MonoBehaviour.print("Pressed attack button");
	}

	private void Flick(GameObject go, Vector2 vec)
	{
		CurrentDragDelta += vec.y;
		if (CurrentDragDelta > DragThreshold && !Flicking)
		{
			CurrentDragDelta = 0f;
			Flicking = true;
		}
		else if (CurrentDragDelta < 0f - DragThreshold && !Flicking)
		{
			CurrentDragDelta = 0f;
			Flicking = true;
		}
	}

	private void FlickEnd(GameObject go, bool pressed)
	{
		if (!pressed)
		{
			Flicking = false;
			CurrentDragDelta = 0f;
		}
	}
}
