using System;

[Serializable]
public class WeaponAnimation
{
	public string Anim;

	public float AnimTime;

	public bool Collide;

	public float CollisionRange;

	public float CollisionDelay;

	public MeleeHitType HitType;

	public float SlideForce;

	public string SwingSound;

	public string GruntSound;

	public string[] ConcurrentAnimations;
}
