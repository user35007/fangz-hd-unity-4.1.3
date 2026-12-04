using UnityEngine;

public class PowerfulActivator : MonoBehaviour
{
	private void Awake()
	{
		if (!AtlasSwitch.IsPowerful)
		{
			base.gameObject.SetActive(false);
		}
	}
}
