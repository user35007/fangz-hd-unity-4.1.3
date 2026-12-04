using System;
using UnityEngine;

public class Explosion : MonoBehaviour
{
	public ParticleSystem[] ExplosionParticleSystem;

	private int mRandom;

	private Transform mOrigin;

	private float mDir;

	private Transform mTransform;

	private Vector3 mOffset;

	private Transform mPlayerTransform;

	private void Start()
	{
		mTransform = base.transform;
		mPlayerTransform = GameObject.FindGameObjectWithTag("Player").transform;
	}

	public void Blast(Transform origin, Vector3 offset, float dir)
	{
		mOrigin = origin;
		mDir = dir;
		mOffset = offset;
		mRandom = Random.Range(0, ExplosionParticleSystem.Length);
		if (dir == -1f)
		{
			ExplosionParticleSystem[mRandom].startRotation = (float)Math.PI;
		}
		else
		{
			ExplosionParticleSystem[mRandom].startRotation = -(float)Math.PI / 60f;
		}
		ExplosionParticleSystem[mRandom].Play();
	}

	private void LateUpdate()
	{
		if (mPlayerTransform.localScale.x == mDir)
		{
			mTransform.position = mOrigin.position + mOffset;
		}
		if (!ExplosionParticleSystem[mRandom].isPlaying)
		{
			ObjectPoolController.Destroy(base.gameObject);
		}
	}
}
