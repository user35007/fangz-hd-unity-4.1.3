using UnityEngine;

public class CollisionDetection : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter(Collision col)
	{
		MonoBehaviour.print("Here");
	}

	public void OnTriggerEnter(Collider col)
	{
		SendMessageUpwards("TriggerEnter");
	}

	public void OnTriggerExit(Collider col)
	{
		SendMessageUpwards("TriggerExit");
	}
}
