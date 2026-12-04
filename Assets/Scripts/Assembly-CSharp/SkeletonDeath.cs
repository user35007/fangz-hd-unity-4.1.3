using UnityEngine;

public class SkeletonDeath : Actor
{
	public void Die(SkeletonType type, float scale)
	{
		ActorBA.transform.localScale = new Vector3(scale, scale, scale);
		switch (type)
		{
		case SkeletonType.Fire:
			PlayAnimation("body burning");
			break;
		case SkeletonType.FireKid:
			PlayAnimation("small body burning");
			break;
		case SkeletonType.Plasma:
			PlayAnimation("body plasma 2");
			break;
		case SkeletonType.PlasmaKid:
			PlayAnimation("small body plasma 2");
			break;
		}
	}
}
