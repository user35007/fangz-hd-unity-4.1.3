using SmoothMoves;
using UnityEngine;

public class PlayInitialAnim : MonoBehaviour
{
	public string AnimationName;

	private BoneAnimation ba;

	private void Start()
	{
		ba = GetComponent<BoneAnimation>();
		ba.Play("walk");
		ba.animation["fireblend"].blendMode = AnimationBlendMode.Additive;
		ba.animation.Play("fireblend");
	}
}
