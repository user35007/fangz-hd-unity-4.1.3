using System;
using UnityEngine;

[Serializable]
public class DeathBloodEffect
{
	public bool Splat;

	public float Delay;

	public Transform Bone;

	public string BoneString;

	public Vector3 Offset;

	public int NumSquirts;

	public float DelayBetweenSquirts;

	public float SquirtEmissionRate;

	public float SquirtEmissionTime;

	public float MinXForce;

	public float MaxXForce;

	public float MinYForce;

	public float MaxYForce;

	public int MinParticles;

	public int MaxParticles;
}
