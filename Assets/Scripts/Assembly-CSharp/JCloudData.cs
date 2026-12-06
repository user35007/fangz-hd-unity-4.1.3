using UnityEngine;

[AddComponentMenu("")]
public class JCloudData : MonoBehaviour
{
	public static bool AcceptJailbrokenDevices = true;

	public static void SetInt(string key, int value)
	{
		PlayerSave.SetInt(key, value);
	}

	public static int GetInt(string key, int defaultValue)
	{
		return PlayerSave.GetInt(key, defaultValue);
	}

	public static int GetInt(string key)
	{
		return GetInt(key, 0);
	}

	public static void SetFloat(string key, float value)
	{
		PlayerSave.SetFloat(key, value);
	}

	public static float GetFloat(string key, float defaultValue)
	{
		return PlayerSave.GetFloat(key, defaultValue);
	}

	public static float GetFloat(string key)
	{
		return GetFloat(key, 0f);
	}

	public static void SetString(string key, string value)
	{
		PlayerSave.SetString(key, value);
	}

	public static string GetString(string key, string defaultValue)
	{
		return PlayerSave.GetString(key, defaultValue);
	}

	public static string GetString(string key)
	{
		return GetString(key, string.Empty);
	}

	public static bool HasKey(string key)
	{
		return PlayerSave.HasKey(key);
	}

	public static void DeleteKey(string key)
	{
		PlayerSave.DeleteKey(key);
	}

	public static void DeleteAll()
	{
		PlayerSave.DeleteAll();
	}

	public static void Save()
	{
		PlayerSave.Save();
	}

	public static bool PollCloudDataAvailability()
	{
		return false;
	}

	public static bool RegisterCloudDataExternalChanges(Component componentOrGameObject)
	{
		return false;
	}

	public static bool UnregisterCloudDataExternalChanges(Component componentOrGameObject)
	{
		return false;
	}
}
