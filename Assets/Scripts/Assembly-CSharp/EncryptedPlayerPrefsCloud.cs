using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class EncryptedPlayerPrefsCloud
{
	private static string privateKey = "FRach3rEs9gexETWaaDr";

	public static string[] keys;

	public static string Md5(string strToEncrypt)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(strToEncrypt);
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	public static byte[] GetMd5Hash(byte[] bytes)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		return mD5CryptoServiceProvider.ComputeHash(bytes);
	}

	public static void SaveEncryption(string key, string type, string value)
	{
		int num = (int)Mathf.Floor(Random.value * (float)keys.Length);
		string text = keys[num];
		string value2 = Md5(key + "_" + type + "_" + privateKey + "_" + text + "_" + value);
		JCloudData.SetString(key + "_checksum", value2);
		JCloudData.SetInt(key + "_used_key", num);
	}

	public static bool CheckEncryption(string key, string type, string value)
	{
		int num = JCloudData.GetInt(key + "_used_key");
		string text = keys[num];
		string text2 = Md5(key + "_" + type + "_" + privateKey + "_" + text + "_" + value);
		if (!JCloudData.HasKey(key + "_checksum"))
		{
			return false;
		}
		string text3 = JCloudData.GetString(key + "_checksum");
		return text3 == text2;
	}

	public static void SetInt(string key, int value)
	{
		JCloudData.SetInt(key, value);
		SaveEncryption(key, "int", value.ToString());
	}

	public static void SetFloat(string key, float value)
	{
		JCloudData.SetFloat(key, value);
		SaveEncryption(key, "float", Mathf.Floor(value * 1000f).ToString());
	}

	public static void SetString(string key, string value)
	{
		if (value != null && value != string.Empty)
		{
			JCloudData.SetString(key, value);
			SaveEncryption(key, "string", value);
		}
	}

	public static int GetInt(string key)
	{
		return GetInt(key, 0);
	}

	public static float GetFloat(string key)
	{
		return GetFloat(key, 0f);
	}

	public static string GetString(string key)
	{
		return GetString(key, string.Empty);
	}

	public static int GetInt(string key, int defaultValue)
	{
		int result = JCloudData.GetInt(key);
		if (!CheckEncryption(key, "int", result.ToString()))
		{
			return defaultValue;
		}
		return result;
	}

	public static float GetFloat(string key, float defaultValue)
	{
		float num = JCloudData.GetFloat(key);
		if (!CheckEncryption(key, "float", Mathf.Floor(num * 1000f).ToString()))
		{
			return defaultValue;
		}
		return num;
	}

	public static string GetString(string key, string defaultValue)
	{
		string text = JCloudData.GetString(key);
		if (!CheckEncryption(key, "string", text))
		{
			return defaultValue;
		}
		return text;
	}

	public static bool HasKey(string key)
	{
		return JCloudData.HasKey(key);
	}

	public static void DeleteKey(string key)
	{
		JCloudData.DeleteKey(key);
		JCloudData.DeleteKey(key + "_checksum");
		JCloudData.DeleteKey(key + "_used_key");
	}
}
