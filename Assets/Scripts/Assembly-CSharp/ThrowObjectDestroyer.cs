using System.Collections;
using UnityEngine;

public class ThrowObjectDestroyer : Actor
{
	private long mDestroyJobId;

	protected override void Awake()
	{
		base.Awake();
	}

	public void Initialize(float destroyTime)
	{
		ActorBA.SetWholeMeshColor(Color.white);
		StopJob(mDestroyJobId);
		mDestroyJobId = StartJob(DestroyCo(destroyTime));
	}

	private IEnumerator DestroyCo(float time)
	{
		yield return new WaitForSeconds(time);
		float alpha = 1f;
		Color c = Color.white;
		while (alpha > 0f)
		{
			alpha = (c.a = alpha - Time.deltaTime);
			ActorBA.SetWholeMeshColor(c);
			yield return null;
		}
		ActorBA.Stop();
		ActorBA.Rewind("impact");
		ActorBA.Rewind("throw");
		ActorBA.Play("reset");
		ObjectPoolController.Destroy(base.gameObject);
	}
}
