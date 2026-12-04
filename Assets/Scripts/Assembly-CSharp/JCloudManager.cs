using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

[AddComponentMenu("")]
public class JCloudManager : MonoBehaviour
{
	private struct DocumentLock
	{
		public int index;

		public int count;

		public DocumentLock(int index, int count)
		{
			this.index = index;
			this.count = count;
		}
	}

	public static string JCloudDocumentFallbackPath = Application.persistentDataPath + "/";

	public static Dictionary<int, JCloudDocumentState> documentState = new Dictionary<int, JCloudDocumentState>();

	public static Dictionary<int, long> documentResult = new Dictionary<int, long>();

	public static Dictionary<int, float> documentProgress = new Dictionary<int, float>();

	public static Dictionary<int, int> documentAccess = new Dictionary<int, int>();

	private static Dictionary<int, DocumentLock> documentLock = new Dictionary<int, DocumentLock>();

	protected static JCloudManager sharedManager = null;

	protected static object checkLock = new object();

	public static bool PlatformIsCloudCompatible()
	{
		return false;
	}

	public static void CheckManagerStatus()
	{
		if (!(sharedManager == null))
		{
			return;
		}
		lock (checkLock)
		{
			if (sharedManager == null)
			{
				GameObject gameObject = new GameObject("JCloudManager", typeof(JCloudManager));
				sharedManager = gameObject.GetComponent<JCloudManager>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}
	}

	public static JCloudManager GetSharedManager()
	{
		if (sharedManager == null)
		{
			CheckManagerStatus();
		}
		return sharedManager;
	}

	public static void WatchDocument(int uid)
	{
		lock (documentState)
		{
			if (!documentAccess.ContainsKey(uid))
			{
				documentAccess.Add(uid, 1);
			}
			else
			{
				Dictionary<int, int> dictionary2;
				Dictionary<int, int> dictionary = (dictionary2 = documentAccess);
				int key2;
				int key = (key2 = uid);
				key2 = dictionary2[key2];
				dictionary[key] = key2 + 1;
			}
			if (!documentState.ContainsKey(uid))
			{
				documentState.Add(uid, JCloudDocumentState.JCloudDocumentStateOpening);
			}
		}
	}

	public static JCloudDocumentState GetDocumentState(int uid)
	{
		lock (documentState)
		{
			if (documentState.ContainsKey(uid))
			{
				return documentState[uid];
			}
			return JCloudDocumentState.JCloudDocumentStateClosed;
		}
	}

	public static void UnwatchDocument(int uid)
	{
		lock (documentState)
		{
			if (documentAccess.ContainsKey(uid))
			{
				Dictionary<int, int> dictionary2;
				Dictionary<int, int> dictionary = (dictionary2 = documentAccess);
				int key2;
				int key = (key2 = uid);
				key2 = dictionary2[key2];
				dictionary[key] = key2 - 1;
				if (documentResult.ContainsKey(uid))
				{
					documentResult.Remove(uid);
				}
				if (documentProgress.ContainsKey(uid))
				{
					documentProgress.Remove(uid);
				}
				if (documentAccess[uid] == 0)
				{
					if (documentState.ContainsKey(uid))
					{
						documentState.Remove(uid);
					}
					documentAccess.Remove(uid);
				}
			}
			else
			{
				if (documentState.ContainsKey(uid))
				{
					documentState.Remove(uid);
				}
				if (documentResult.ContainsKey(uid))
				{
					documentResult.Remove(uid);
				}
				if (documentProgress.ContainsKey(uid))
				{
					documentProgress.Remove(uid);
				}
			}
		}
	}

	public static bool GetDocumentResult(int uid, out long result)
	{
		lock (documentState)
		{
			if (documentResult.ContainsKey(uid))
			{
				result = documentResult[uid];
				return true;
			}
		}
		result = 0L;
		return false;
	}

	public static bool GetDocumentProgress(int uid, out float progress)
	{
		lock (documentState)
		{
			if (documentProgress.ContainsKey(uid))
			{
				progress = documentProgress[uid];
				return true;
			}
		}
		progress = 0f;
		return false;
	}

	public static int GetDocumentLock(int uid)
	{
		lock (documentLock)
		{
			if (documentLock.ContainsKey(uid))
			{
				DocumentLock value = documentLock[uid];
				int result = value.count++;
				documentLock[uid] = value;
				return result;
			}
			documentLock.Add(uid, new DocumentLock(0, 1));
			return 0;
		}
	}

	public static bool CheckDocumentLock(int uid, int lockId)
	{
		lock (documentLock)
		{
			if (documentLock.ContainsKey(uid))
			{
				return lockId == documentLock[uid].index;
			}
			return false;
		}
	}

	public static void ReleaseDocumentLock(int uid)
	{
		lock (documentLock)
		{
			if (documentLock.ContainsKey(uid))
			{
				DocumentLock value = documentLock[uid];
				value.index++;
				if (value.index == value.count)
				{
					documentLock.Remove(uid);
				}
				else
				{
					documentLock[uid] = value;
				}
			}
		}
	}

	public static string[] PathListFromBytes(byte[] bytes, bool directories)
	{
		if (bytes == null)
		{
			return null;
		}
		uint num = BitConverter.ToUInt32(bytes, 0);
		List<string> list = new List<string>();
		uint num2 = 4u;
		for (uint num3 = 0u; num3 < num; num3++)
		{
			bool flag = BitConverter.ToBoolean(bytes, (int)num2);
			num2++;
			uint num4 = BitConverter.ToUInt32(bytes, (int)num2);
			num2 += 4;
			if (flag == directories)
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				list.Add(uTF8Encoding.GetString(bytes, (int)num2, (int)num4));
			}
			num2 += num4;
		}
		return list.ToArray();
	}

	public static void CopyDirectory(string src, string dst)
	{
		if (dst[dst.Length - 1] != Path.DirectorySeparatorChar)
		{
			dst += Path.DirectorySeparatorChar;
		}
		if (!Directory.Exists(dst))
		{
			Directory.CreateDirectory(dst);
		}
		string[] fileSystemEntries = Directory.GetFileSystemEntries(src);
		string[] array = fileSystemEntries;
		foreach (string text in array)
		{
			if (Directory.Exists(text))
			{
				CopyDirectory(text, dst + Path.GetFileName(text));
			}
			else
			{
				File.Copy(text, dst + Path.GetFileName(text), true);
			}
		}
	}
}
