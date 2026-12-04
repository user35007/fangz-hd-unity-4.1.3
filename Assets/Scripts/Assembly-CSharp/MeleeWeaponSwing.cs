using System;

[Serializable]
public class MeleeWeaponSwing
{
	public WeaponAnimation[] Anim_PreSwing;

	public WeaponAnimation[] Anim_Swing;

	public WeaponAnimation[] Anim_StopStriking;

	public WeaponAnimation[] Anim_Pose;

	public float PoseTime = 0.1f;
}
