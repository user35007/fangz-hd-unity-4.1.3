using System.Collections;
using UnityEngine;

public class SubmenuTransition : MonoBehaviour
{
	public bool DeactivateOnStart;

	public bool CheckForQuit;

	public bool AndroidBackButtonActivated = true;

	public float InitialDelay;

	public float DelayBetweenEachButton;

	public string AnimationName = "Button Fly Away";

	public GameObject[] ButtonsToFlyAway;

	public GameObject[] ButtonsToFlyIn;

	public bool Active = true;

	private void Start()
	{
		if (DeactivateOnStart)
		{
			AndroidBackButtonActivated = false;
		}
	}

	private void OnEnable()
	{
	}

	private void OnClick()
	{
		if (Active)
		{
			SetSubObjectsState(ButtonsToFlyAway, false);
			StartCoroutine(FlyAwayCo());
		}
	}

	private IEnumerator FlyAwayCo()
	{
		GameObject[] buttonsToFlyAway = ButtonsToFlyAway;
		foreach (GameObject g in buttonsToFlyAway)
		{
			g.animation.enabled = true;
			g.animation.Stop();
			g.animation[AnimationName].speed = 1f;
			g.animation.Rewind(AnimationName);
			g.animation.Play(AnimationName);
			yield return new WaitForSeconds(DelayBetweenEachButton);
		}
		yield return new WaitForSeconds(0.1f);
		SetSubObjectsState(ButtonsToFlyIn, false);
		GameObject[] buttonsToFlyIn = ButtonsToFlyIn;
		foreach (GameObject g2 in buttonsToFlyIn)
		{
			g2.animation.enabled = true;
			g2.animation.Stop();
			g2.animation[AnimationName].speed = -1f;
			g2.animation[AnimationName].time = g2.animation[AnimationName].length;
			g2.animation.Play(AnimationName);
			yield return new WaitForSeconds(DelayBetweenEachButton);
		}
		SetSubObjectsState(ButtonsToFlyIn, true);
	}

	public void SetSubObjectsState(GameObject[] gameObjects, bool state)
	{
		foreach (GameObject gameObject in gameObjects)
		{
			Collider collider = (Collider)gameObject.GetComponentInChildren(typeof(Collider));
			if (collider != null)
			{
				collider.enabled = state;
			}
			SubmenuTransition componentInChildren = gameObject.GetComponentInChildren<SubmenuTransition>();
			if (componentInChildren != null)
			{
				componentInChildren.AndroidBackButtonActivated = state;
			}
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && AndroidBackButtonActivated)
		{
			if (DeactivateOnStart)
			{
				OnClick();
			}
			else if (CheckForQuit)
			{
				MonoBehaviour.print(base.name + ":Quit");
				Application.Quit();
			}
		}
	}
}
