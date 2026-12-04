using System;
using System.Collections.Generic;
using UnityEngine;

public static class RegisteredComponentController
{
	public class InstanceContainer : HashSet_Flash<RegisteredComponent>
	{
	}

	private static Dictionary<Type, InstanceContainer> _instanceContainers = new Dictionary<Type, InstanceContainer>();

	public static T[] GetAllOfType<T>() where T : RegisteredComponent
	{
		InstanceContainer value;
		if (!_instanceContainers.TryGetValue(typeof(T), out value))
		{
			return new T[0];
		}
		T[] array = new T[value.Count];
		int num = 0;
		foreach (RegisteredComponent item in value)
		{
			array[num++] = (T)item;
		}
		return array;
	}

	public static object[] GetAllOfType(Type type)
	{
		InstanceContainer value;
		if (!_instanceContainers.TryGetValue(type, out value))
		{
			return new object[0];
		}
		object[] array = new object[value.Count];
		int num = 0;
		foreach (RegisteredComponent item in value)
		{
			array[num++] = item;
		}
		return array;
	}

	public static int InstanceCountOfType<T>() where T : RegisteredComponent
	{
		InstanceContainer value;
		if (!_instanceContainers.TryGetValue(typeof(T), out value))
		{
			return 0;
		}
		return value.Count;
	}

	private static InstanceContainer _GetInstanceContainer(Type type)
	{
		InstanceContainer value;
		if (_instanceContainers.TryGetValue(type, out value))
		{
			return value;
		}
		value = new InstanceContainer();
		_instanceContainers.Add(type, value);
		return value;
	}

	private static void _RegisterType(RegisteredComponent component, Type type)
	{
		InstanceContainer instanceContainer = _GetInstanceContainer(type);
		if (!instanceContainer.Add(component))
		{
			Debug.LogError("RegisteredComponentController error: Tried to register same instance twice");
		}
	}

	internal static void _Register(RegisteredComponent component)
	{
		Type type = component.GetType();
		do
		{
			_RegisterType(component, type);
			type = type.BaseType;
		}
		while (type != typeof(RegisteredComponent));
	}

	internal static void _UnregisterType(RegisteredComponent component, Type type)
	{
		InstanceContainer instanceContainer = _GetInstanceContainer(type);
		if (!instanceContainer.Remove(component))
		{
			Debug.LogError("RegisteredComponentController error: Tried to unregister unknown instance");
		}
	}

	internal static void _Unregister(RegisteredComponent component)
	{
		Type type = component.GetType();
		do
		{
			_UnregisterType(component, type);
			type = type.BaseType;
		}
		while (type != typeof(RegisteredComponent));
	}
}
