using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class PSDeactivator : MonoBehaviour
{
	public bool DestroyInsteadOfDeactivate;

	private void OnEnable()
	{
		PoolPreLoader poolPreLoader = null;
		GameObject gameObject = null;
		if (base.gameObject.transform.parent != null)
		{
			gameObject = base.gameObject.transform.parent.gameObject;
		}
		if (gameObject != null)
		{
			poolPreLoader = gameObject.GetComponent<PoolPreLoader>();
		}
		if (poolPreLoader == null)
		{
			StopCoroutine("CheckIfAlive");
			StartCoroutine("CheckIfAlive");
		}
	}

	private IEnumerator CheckIfAlive()
	{
		do
		{
			yield return new WaitForSeconds(1f);
		}
		while (base.particleSystem.IsAlive(true));
		if (DestroyInsteadOfDeactivate)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}
}
