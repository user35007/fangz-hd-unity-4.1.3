using System.Collections;
using UnityEngine;

public class Deactivator : MonoBehaviour
{
	private IEnumerator Start()
	{
		yield return new WaitForSeconds(0.3f);
		base.gameObject.SetActive(false);
	}
}
