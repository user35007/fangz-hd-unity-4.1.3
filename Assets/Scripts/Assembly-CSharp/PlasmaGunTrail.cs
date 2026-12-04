using System.Collections;
using UnityEngine;

public class PlasmaGunTrail : MonoBehaviour
{
	public GameObject HitPropEffect;

	public LineRenderer line;

	public float LineWidth = 2.5f;

	private float mCurrentLineWidth;

	public Vector3 OffsetVector = new Vector3(10f, 0f, 0f);

	public float Duration;

	public int Layer;

	public ParticleEmitter BallEmitter;

	private Transform buffLineTransform;

	private Material buffMaterial;

	private Player mPlayer;

	private Transform mPlayerTransform;

	private bool mIsPlayingHitEffect;

	private GameObject mHitPropEffect;

	private float lastTimeHit;

	private float mMinSize;

	private float mMaxSize;

	private bool mIsStopping;

	private void Awake()
	{
		mMinSize = BallEmitter.minSize;
		mMaxSize = BallEmitter.maxSize;
		OffsetVector.x = 10f;
		buffLineTransform = line.transform;
		buffMaterial = line.sharedMaterial;
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mPlayerTransform = mPlayer.transform;
	}

	public void Shoot()
	{
		mIsPlayingHitEffect = false;
		mIsStopping = false;
		BallEmitter.minSize = mMinSize;
		BallEmitter.maxSize = mMaxSize;
		line.SetWidth(LineWidth, LineWidth);
		StartCoroutine(WaitAndShrink());
	}

	private void LateUpdate()
	{
		if (mIsStopping)
		{
			return;
		}
		line.SetPosition(0, buffLineTransform.position);
		RaycastHit hitInfo;
		if (!Physics.Raycast(new Vector3(mPlayerTransform.position.x + mPlayerTransform.localScale.x * 0.4f, buffLineTransform.position.y, mPlayerTransform.position.z), OffsetVector * (0f - mPlayerTransform.localScale.x), out hitInfo, 5f, Layer))
		{
			line.SetPosition(1, buffLineTransform.position + OffsetVector * (0f - mPlayerTransform.localScale.x));
			if (mIsPlayingHitEffect)
			{
				mIsPlayingHitEffect = false;
				if (mHitPropEffect != null)
				{
					mHitPropEffect.GetComponent<ParticleSystem>().Stop(true);
					ObjectPoolController.Destroy(mHitPropEffect);
				}
			}
		}
		else
		{
			if (Time.time - lastTimeHit > 0.1f)
			{
				lastTimeHit = Time.time;
				hitInfo.collider.gameObject.SendMessageUpwards("PlasmaHit", new WeaponDamageInfo(Vector3.zero, mPlayer.WeaponDamage, WeaponName.Plasmagun), SendMessageOptions.DontRequireReceiver);
			}
			Vector3 position = new Vector3(hitInfo.point.x, buffLineTransform.position.y, buffLineTransform.position.z);
			line.SetPosition(1, position);
			if (!mIsPlayingHitEffect)
			{
				mIsPlayingHitEffect = true;
				mHitPropEffect = ObjectPoolController.Instantiate(HitPropEffect, position, Quaternion.identity);
			}
			else if (mHitPropEffect != null)
			{
				mHitPropEffect.transform.position = position;
			}
		}
		buffMaterial.mainTextureOffset = new Vector2(Random.value, buffMaterial.mainTextureOffset.y);
	}

	private IEnumerator WaitAndShrink()
	{
		float width = LineWidth;
		float lastTime = Time.time;
		while (Time.time - lastTime < Duration)
		{
			yield return null;
		}
		float minSize = BallEmitter.minSize;
		float maxSize = BallEmitter.maxSize;
		mIsStopping = true;
		while (OffsetVector.x > 0.05f)
		{
			OffsetVector.x -= 50f * Time.deltaTime;
			if (OffsetVector.x < 0.05f)
			{
				OffsetVector.x = 0.05f;
			}
			width -= 12.5f * Time.deltaTime;
			BallEmitter.minSize -= minSize * 5f * Time.deltaTime;
			BallEmitter.maxSize -= maxSize * 5f * Time.deltaTime;
			if (width < 0f)
			{
				width = 0f;
			}
			mCurrentLineWidth = width;
			line.SetWidth(width, width);
			if (OffsetVector.x < 0f)
			{
				OffsetVector.x = 0f;
			}
			yield return null;
		}
	}

	public void StopHitPropEffect()
	{
		if (mHitPropEffect != null)
		{
			mHitPropEffect.GetComponent<ParticleSystem>().Stop(true);
			mHitPropEffect.GetComponentInChildren<ParticleEmitter>().ClearParticles();
		}
	}

	private void OnDestroy()
	{
		if (mHitPropEffect != null)
		{
			ObjectPoolController.Destroy(mHitPropEffect);
		}
	}
}
