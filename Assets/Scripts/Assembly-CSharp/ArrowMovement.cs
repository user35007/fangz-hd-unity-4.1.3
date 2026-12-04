using UnityEngine;

public class ArrowMovement : MonoBehaviour
{
	private string mArrowMovement = "ArrowMovement";

	private void Start()
	{
		AnimationEvent animationEvent = new AnimationEvent();
		animationEvent.functionName = "Sound";
		animationEvent.time = 0f;
		base.animation["ArrowMovement"].clip.AddEvent(animationEvent);
	}

	private void Sound()
	{
		AudioController.Play(mArrowMovement);
	}
}
