using UnityEngine;

public class VisibilityActivator : MonoBehaviour
{
	public Component[] ObjectsToActivate;

	private bool mQuitting;

	private void OnBecameVisible()
	{
		if (mQuitting)
		{
			return;
		}
		Component[] objectsToActivate = ObjectsToActivate;
		foreach (Component component in objectsToActivate)
		{
			MonoBehaviour monoBehaviour = component as MonoBehaviour;
			if (monoBehaviour != null)
			{
				monoBehaviour.enabled = true;
				continue;
			}
			MeshRenderer meshRenderer = component as MeshRenderer;
			if (meshRenderer != null)
			{
				meshRenderer.enabled = true;
			}
		}
	}

	private void OnBecameInvisible()
	{
		if (mQuitting)
		{
			return;
		}
		Component[] objectsToActivate = ObjectsToActivate;
		foreach (Component component in objectsToActivate)
		{
			MonoBehaviour monoBehaviour = component as MonoBehaviour;
			if (monoBehaviour != null)
			{
				monoBehaviour.enabled = false;
				continue;
			}
			MeshRenderer meshRenderer = component as MeshRenderer;
			if (meshRenderer != null)
			{
				meshRenderer.enabled = false;
			}
		}
	}
}
