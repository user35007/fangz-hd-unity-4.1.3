using System.Collections;
using UnityEngine;

public class TexLoader : MonoBehaviour
{
	public GameObject[] objectsToDestroy;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(5f);
		God.Instance.UnloadEverything();
		Application.LoadLevel("empty 1");
	}
}
