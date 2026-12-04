using System;
using UnityEngine;

public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
{
	public static T Instance
	{
		get
		{
			return UnitySingleton<T>.GetSingleton(true, true);
		}
	}

	public static T DoesInstanceExist()
	{
		return UnitySingleton<T>.GetSingleton(false, false);
	}

	public static void ActivateSingletonInstance()
	{
		UnitySingleton<T>.GetSingleton(true, true);
	}

	public static void SetSingletonAutoCreate(GameObject autoCreatePrefab)
	{
		UnitySingleton<T>._autoCreatePrefab = autoCreatePrefab;
	}

	public static void SetSingletonType(Type type)
	{
		UnitySingleton<T>._myType = type;
	}

	protected virtual void Awake()
	{
		UnitySingleton<T>._Awake((T)this);
	}

	protected virtual void OnDestroy()
	{
		UnitySingleton<T>._Destroy();
	}
}
