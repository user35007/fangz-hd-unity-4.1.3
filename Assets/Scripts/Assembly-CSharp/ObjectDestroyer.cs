using System.Collections;
using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
	public float TimeToDestroy = 2f;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(TimeToDestroy);
		Object.Destroy(base.gameObject);
	}
}
