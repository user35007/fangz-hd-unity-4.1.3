using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Actor : Entity
{
	public BoneAnimation ActorBA;

	protected Transform mTransform;

	protected CharacterController mController;

	protected Animation mAnimation;

	protected bool Unloading;

	protected override void Awake()
	{
		base.Awake();
		mTransform = base.transform;
		mAnimation = ActorBA.animation;
		mController = GetComponent<CharacterController>();
	}

	protected void PlayAnimations(string[] anims, PlayMode playMode = PlayMode.StopSameLayer)
	{
		StartJob(PlayAnimationsCo(anims, playMode));
	}

	private IEnumerator PlayAnimationsCo(string[] anims, PlayMode playMode = PlayMode.StopSameLayer)
	{
		for (int i = 0; i < anims.Length; i++)
		{
			yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationAndWait(anims[i], playMode)));
		}
	}

	protected IEnumerator PlayAnimationsAndWait(string[] anims, PlayMode playMode = PlayMode.StopSameLayer)
	{
		yield return StartCoroutine(StartJobAsCoroutine(PlayAnimationsCo(anims, playMode)));
	}

	protected void PlayAnimation(string anim, PlayMode playMode = PlayMode.StopSameLayer)
	{
		if (anim != null && anim != string.Empty && ActorBA != null)
		{
			ActorBA.Play(anim, playMode);
		}
	}

	protected void StopAnimation(string anim)
	{
		if (anim != null && anim != string.Empty)
		{
			ActorBA.Stop(anim);
		}
	}

	protected IEnumerator WaitForAnimPlusOneFrame(string anim)
	{
		if (anim != null && anim != string.Empty)
		{
			yield return new WaitForSeconds(ActorBA[anim].length / ActorBA[anim].speed);
			yield return null;
		}
	}

	protected IEnumerator WaitForAnim(string anim)
	{
		if (anim != null)
		{
			if (anim != string.Empty)
			{
				yield return new WaitForSeconds(ActorBA[anim].length / ActorBA[anim].speed);
			}
		}
		else
		{
			yield return null;
		}
	}

	protected IEnumerator WaitForAnims(string[] anims)
	{
		float timeToWait = GetAnimationsTime(anims);
		yield return new WaitForSeconds(timeToWait);
	}

	protected IEnumerator PlayAnimationAndWait(string anim, PlayMode playMode = PlayMode.StopSameLayer)
	{
		if (anim != null && anim != string.Empty)
		{
			ActorBA.Play(anim, playMode);
			yield return new WaitForSeconds(ActorBA[anim].length / ActorBA[anim].speed);
		}
	}

	protected float GetAnimationTime(string anim)
	{
		if (anim != string.Empty)
		{
			return ActorBA[anim].length / ActorBA[anim].speed;
		}
		return 0f;
	}

	protected float GetAnimationsTime(string[] anims)
	{
		float num = 0f;
		for (int i = 0; i < anims.Length; i++)
		{
			num += GetAnimationTime(anims[i]);
		}
		return num;
	}

	public virtual void UnloadEverything()
	{
		Unloading = true;
		StopAllJobs();
		UnloadAnimations();
		for (int i = 0; i < ActorBA.mBoneTransforms.Length; i++)
		{
			if (ActorBA.mBoneTransforms[i] != null)
			{
				Object.Destroy(ActorBA.mBoneTransforms[i].gameObject);
			}
		}
		if (ActorBA.mLocalTransform != null)
		{
			Object.Destroy(ActorBA.mLocalTransform.gameObject);
			ActorBA.mLocalTransform = null;
		}
		ActorBA.ReferenceBoneAnimation = null;
		Object.Destroy(ActorBA.GetComponent<SkinnedMeshRenderer>().sharedMesh);
		ActorBA.GetComponent<SkinnedMeshRenderer>().sharedMesh = null;
	}

	public void UnloadAnimations()
	{
		Animation animation = ActorBA.animation;
		foreach (AnimationState item in ActorBA.animation)
		{
			Resources.UnloadAsset(item.clip);
		}
	}
}
