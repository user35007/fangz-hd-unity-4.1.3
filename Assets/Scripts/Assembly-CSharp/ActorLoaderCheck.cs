using System.Collections;
using SmoothMoves;
using UnityEngine;

public class ActorLoaderCheck : LoaderCheck
{
	private BoneAnimation[] boneAnims;

	public override void Start()
	{
		base.Start();
		boneAnims = GetComponentsInChildren<BoneAnimation>();
		StartCoroutine(Check());
	}

	private IEnumerator Check()
	{
		bool allInitialized;
		do
		{
			yield return new WaitForSeconds(0.5f);
			allInitialized = true;
			BoneAnimation[] array = boneAnims;
			foreach (BoneAnimation boneAnim in array)
			{
				allInitialized &= boneAnim.HasInitialized;
			}
		}
		while (!allInitialized);
		HasLoaded = true;
	}
}
