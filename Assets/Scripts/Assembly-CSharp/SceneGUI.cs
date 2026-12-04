using UnityEngine;

public class SceneGUI : MonoBehaviour
{
	public SceneGUICamera[] Cameras;

	public void ActivateControls(bool activate)
	{
		for (int i = 0; i < Cameras.Length; i++)
		{
			if (activate)
			{
				Cameras[i].Camera.eventReceiverMask = 1 << LayerMask.NameToLayer(Cameras[i].Layer);
			}
			else
			{
				Cameras[i].Camera.eventReceiverMask = 0;
			}
		}
	}
}
