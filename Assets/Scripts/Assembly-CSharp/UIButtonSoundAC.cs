using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Sound AC")]
public class UIButtonSoundAC : MonoBehaviour
{
	public enum Trigger
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4
	}

	public string AudioClip;

	public string AudioClipName;

	public Trigger trigger;

	public float volume = 1f;

	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && trigger == Trigger.OnMouseOver) || (!isOver && trigger == Trigger.OnMouseOut)))
		{
			AudioController.Play(AudioClip, volume);
		}
	}

	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && trigger == Trigger.OnPress) || (!isPressed && trigger == Trigger.OnRelease)))
		{
			AudioController.Play(AudioClip, volume);
		}
	}

	private void OnClick()
	{
		if (base.enabled && trigger == Trigger.OnClick)
		{
			AudioController.Play(AudioClip, volume);
		}
	}
}
