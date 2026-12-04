using System;
using UnityEngine;

[Serializable]
public class DeathParticleEffect
{
	public float Delay;

	public float AppearancePercentage;

	public Transform Bone;

	public string BoneString;

	public string CPSTag;

	public GameObject CPS;

	public Vector3 Offset;

	public float MinXForce;

	public float MaxXForce;

	public float MinYForce;

	public float MaxYForce;

	public int MinParticles;

	public int MaxParticles;
}
