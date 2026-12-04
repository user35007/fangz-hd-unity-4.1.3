using UnityEngine;

public class BloodSplat : MonoBehaviour
{
	public ParticleSystem[] Splat;

	private int mRandom;

	private void Start()
	{
		mRandom = Random.Range(0, Splat.Length);
		Splat[mRandom].Play();
	}
}
