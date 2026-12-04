using System;

[Serializable]
public class DeathAnimation
{
	public string[] AnimationNames;

	public DeathBloodEffect[] BloodEffects;

	public DeathParticleEffect[] ParticleEffects;

	public bool DoBloodSplats;

	public bool DoBloodEffects;

	public bool DeathSound;
}
