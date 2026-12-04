using UnityEngine;

public abstract class RegisteredComponent : MonoBehaviour
{
	private bool isRegistered;

	private bool isUnregistered;

	protected virtual void Awake()
	{
		if (!isRegistered)
		{
			RegisteredComponentController._Register(this);
			isRegistered = true;
			isUnregistered = false;
		}
		else
		{
			Debug.LogWarning("RegisteredComponent: Awake() / OnDestroy() not correctly called. Object: " + base.name);
		}
	}

	protected virtual void OnDestroy()
	{
		if (isRegistered && !isUnregistered)
		{
			RegisteredComponentController._Unregister(this);
			isRegistered = false;
			isUnregistered = true;
		}
		else if (isRegistered || !isUnregistered)
		{
			Debug.LogWarning("RegisteredComponent: Awake() / OnDestroy() not correctly called. Object: " + base.name + " isRegistered:" + isRegistered + " isUnregistered:" + isUnregistered);
		}
	}
}
