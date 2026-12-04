using UnityEngine;

public class AndroidBackButton : MonoBehaviour
{
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Collider component = GetComponent<Collider>();
			if (component != null && component.enabled)
			{
				SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
