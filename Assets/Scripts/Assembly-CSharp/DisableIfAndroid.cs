using UnityEngine;

public class DisableIfAndroid : MonoBehaviour
{
	private void Awake()
	{
		base.gameObject.SetActive(false);
	}
}
