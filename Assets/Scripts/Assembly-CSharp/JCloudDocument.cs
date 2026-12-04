using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[AddComponentMenu("")]
public class JCloudDocument : MonoBehaviour
{
	public static bool AcceptJailbrokenDevices = true;

	public static JCloudDocumentOperation FileExists(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileExistsOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation FileDelete(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileDeleteOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation FileWriteAllBytes(string path, byte[] bytes)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileWriteAllBytesOperation(path, bytes, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation FileReadAllBytes(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileReadAllBytesOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation FileModificationDate(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileModificationDateOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation FileCopy(string sourcePath, string destinationPath, bool overwrite)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileCopyOperation(sourcePath, destinationPath, overwrite, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation FileMove(string sourcePath, string destinationPath, bool overwrite)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(FileMoveOperation(sourcePath, destinationPath, overwrite, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryCreate(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryCreateOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryExists(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryExistsOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryDelete(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryDeleteOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryGetFiles(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryGetFilesOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryGetDirectories(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryGetDirectoriesOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryModificationDate(string path)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryModificationDateOperation(path, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryCopy(string sourcePath, string destinationPath, bool overwrite)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryCopyOperation(sourcePath, destinationPath, overwrite, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	public static JCloudDocumentOperation DirectoryMove(string sourcePath, string destinationPath, bool overwrite)
	{
		JCloudDocumentOperation jCloudDocumentOperation = new JCloudDocumentOperation();
		JCloudManager.GetSharedManager().StartCoroutine(DirectoryMoveOperation(sourcePath, destinationPath, overwrite, jCloudDocumentOperation));
		return jCloudDocumentOperation;
	}

	protected static IEnumerator FileExistsOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			operation.result = File.Exists(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.finished = true;
	}

	protected static IEnumerator FileDeleteOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			File.Delete(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator FileWriteAllBytesOperation(string path, byte[] bytes, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			File.WriteAllBytes(JCloudManager.JCloudDocumentFallbackPath + path, bytes);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator FileReadAllBytesOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			operation.result = File.ReadAllBytes(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.finished = true;
	}

	protected static IEnumerator FileModificationDateOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			if (!File.Exists(JCloudManager.JCloudDocumentFallbackPath + path))
			{
				operation.finished = true;
				yield break;
			}
			operation.result = File.GetLastWriteTime(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.finished = true;
	}

	protected static IEnumerator FileCopyOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		if (sourcePath == null || sourcePath == string.Empty || destinationPath == null || destinationPath == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			if (File.Exists(JCloudManager.JCloudDocumentFallbackPath + destinationPath))
			{
				if (!overwrite)
				{
					operation.finished = true;
					yield break;
				}
				File.Delete(JCloudManager.JCloudDocumentFallbackPath + destinationPath);
			}
			File.Copy(JCloudManager.JCloudDocumentFallbackPath + sourcePath, JCloudManager.JCloudDocumentFallbackPath + destinationPath);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator FileMoveOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		if (sourcePath == null || sourcePath == string.Empty || destinationPath == null || destinationPath == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			if (File.Exists(JCloudManager.JCloudDocumentFallbackPath + destinationPath))
			{
				if (!overwrite)
				{
					operation.finished = true;
					yield break;
				}
				File.Delete(JCloudManager.JCloudDocumentFallbackPath + destinationPath);
			}
			File.Move(JCloudManager.JCloudDocumentFallbackPath + sourcePath, JCloudManager.JCloudDocumentFallbackPath + destinationPath);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator DirectoryCreateOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			Directory.CreateDirectory(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator DirectoryExistsOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			operation.result = Directory.Exists(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.finished = true;
	}

	protected static IEnumerator DirectoryDeleteOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			Directory.Delete(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator DirectoryGetFilesOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			operation.result = Directory.GetFiles(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		List<string> trimmedFiles = new List<string>();
		string[] array = operation.result as string[];
		foreach (string filename in array)
		{
			trimmedFiles.Add(filename.Remove(0, (JCloudManager.JCloudDocumentFallbackPath + path).Length));
		}
		operation.success = true;
		operation.result = trimmedFiles.ToArray();
		operation.finished = true;
	}

	protected static IEnumerator DirectoryGetDirectoriesOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			operation.result = Directory.GetDirectories(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		List<string> trimmedDirectories = new List<string>();
		string[] array = operation.result as string[];
		foreach (string directory in array)
		{
			trimmedDirectories.Add(directory.Remove(0, (JCloudManager.JCloudDocumentFallbackPath + path).Length));
		}
		operation.success = true;
		operation.result = trimmedDirectories.ToArray();
		operation.finished = true;
	}

	protected static IEnumerator DirectoryModificationDateOperation(string path, JCloudDocumentOperation operation)
	{
		if (path == null || path == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			if (!Directory.Exists(JCloudManager.JCloudDocumentFallbackPath + path))
			{
				operation.finished = true;
				yield break;
			}
			operation.result = Directory.GetLastWriteTime(JCloudManager.JCloudDocumentFallbackPath + path);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.finished = true;
	}

	protected static IEnumerator DirectoryCopyOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		if (sourcePath == null || sourcePath == string.Empty || destinationPath == null || destinationPath == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			if (Directory.Exists(JCloudManager.JCloudDocumentFallbackPath + destinationPath))
			{
				if (!overwrite)
				{
					operation.finished = true;
					yield break;
				}
				Directory.Delete(JCloudManager.JCloudDocumentFallbackPath + destinationPath);
			}
			JCloudManager.CopyDirectory(JCloudManager.JCloudDocumentFallbackPath + sourcePath, JCloudManager.JCloudDocumentFallbackPath + destinationPath);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	protected static IEnumerator DirectoryMoveOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		if (sourcePath == null || sourcePath == string.Empty || destinationPath == null || destinationPath == string.Empty)
		{
			operation.finished = true;
			yield break;
		}
		try
		{
			if (Directory.Exists(JCloudManager.JCloudDocumentFallbackPath + destinationPath))
			{
				if (!overwrite)
				{
					operation.finished = true;
					yield break;
				}
				Directory.Delete(JCloudManager.JCloudDocumentFallbackPath + destinationPath);
			}
			Directory.Move(JCloudManager.JCloudDocumentFallbackPath + sourcePath, JCloudManager.JCloudDocumentFallbackPath + destinationPath);
		}
		catch
		{
			operation.finished = true;
			yield break;
		}
		operation.success = true;
		operation.result = true;
		operation.finished = true;
	}

	public static bool PollCloudDocumentAvailability()
	{
		return false;
	}
}
