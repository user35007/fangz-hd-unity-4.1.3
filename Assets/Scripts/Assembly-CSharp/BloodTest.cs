using System.Collections;
using UnityEngine;

public class BloodTest : MonoBehaviour
{
	private IEnumerator Start()
	{
		Transform player = GameObject.FindGameObjectWithTag("Player").transform;
		while (true)
		{
			GameParticleController.Instance.Squirt(true, 1f, 2f, 2f, 4f, 1, 1, 100f, 20f, new Vector3(0f, 1.5f, 0f), player);
			yield return new WaitForSeconds(22f);
		}
	}
}
