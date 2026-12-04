using System.Collections;
using UnityEngine;

public class BazookaMissile : Entity
{
	public GameObject Missile;

	public ParticleSystem Smoke;

	public float SmokeAndJetDelay;

	public GameObject Jet;

	private int mLayer;

	private float mZPos;

	private float mDir;

	private Player mPlayer;

	private Transform mPlayerTransform;

	protected override void Awake()
	{
		base.Awake();
		mPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mPlayerTransform = mPlayer.transform;
	}

	public void Blast(int layer, int damage, float zPos, float dir)
	{
		mLayer = layer;
		mZPos = zPos;
		mDir = dir;
		Missile.SetActive(true);
		Smoke.transform.parent = Missile.transform;
		StartJob(BlastCo(damage), true, true, false);
	}

	private IEnumerator BlastCo(int damage)
	{
		Missile.animation.Play("Missile shoot");
		if (SmokeAndJetDelay > 0f)
		{
			yield return new WaitForSeconds(SmokeAndJetDelay);
		}
		Jet.SetActive(true);
		Smoke.Play();
		Transform missileTrans = Missile.transform;
		Vector3 missileInitPos = missileTrans.position;
		missileInitPos.x = mPlayerTransform.position.x + mPlayerTransform.localScale.x * 0.4f;
		missileInitPos.z = mZPos;
		float lastTime = Time.time;
		bool hitSomething = false;
		while (Time.time - lastTime < 1f)
		{
			Vector3 missileRayCastPos = missileTrans.position;
			missileRayCastPos.z = mZPos;
			Vector3 delta = missileRayCastPos - missileInitPos;
			if (delta.x == 0f)
			{
				delta.x = mDir / 100f;
			}
			RaycastHit hitInfo;
			hitSomething = Physics.Raycast(missileInitPos, delta, out hitInfo, Mathf.Abs(delta.x) + 0.42f, mLayer);
			missileInitPos += delta;
			if (hitSomething)
			{
				GameParticleController.Instance.Explosion(hitInfo.point);
				AudioController.Play("Explosion");
				Collider[] cols = Physics.OverlapSphere(hitInfo.point, 2f, mLayer);
				Collider[] array = cols;
				foreach (Collider col in array)
				{
					col.SendMessageUpwards("MissileCollision", new WeaponDamageInfo(hitInfo.point, damage, WeaponName.Bazooka), SendMessageOptions.DontRequireReceiver);
				}
				Smoke.transform.parent = base.transform;
				Missile.SetActive(false);
				break;
			}
			yield return null;
		}
		Smoke.Stop();
		Jet.SetActive(false);
	}
}
