using System;
using System.Collections;
using System.Text;
using UnityEngine;

[AddComponentMenu("")]
public class jTestBed : MonoBehaviour
{
	private string documentResultString = string.Empty;

	private string dataResultString = string.Empty;

	private void OnGUI()
	{
		float num = Screen.width;
		float num2 = Screen.height / 19;
		if (GUI.Button(new Rect(0f, 0f, num * 0.5f, num2), "Write All Bytes To Test File"))
		{
			StartCoroutine(FileWriteAllBytes());
		}
		if (GUI.Button(new Rect(0f, num2, num * 0.5f, num2), "Read All Bytes From Test File"))
		{
			StartCoroutine(FileReadAllBytes());
		}
		if (GUI.Button(new Rect(0f, num2 * 2f, num * 0.5f, num2), "Delete Test File"))
		{
			StartCoroutine(FileDelete());
		}
		if (GUI.Button(new Rect(0f, num2 * 3f, num * 0.5f, num2), "Get Test File Modification Date"))
		{
			StartCoroutine(FileModificationDate());
		}
		if (GUI.Button(new Rect(0f, num2 * 4f, num * 0.5f, num2), "Check Test File Exists"))
		{
			StartCoroutine(FileExists());
		}
		if (GUI.Button(new Rect(0f, num2 * 6f, num * 0.5f, num2), "Poll Cloud Document Availability"))
		{
			bool flag = JCloudDocument.PollCloudDocumentAvailability();
			documentResultString = "cloud document " + ((!flag) ? "unavailable" : "available");
		}
		if (GUI.Button(new Rect(num * 0.5f, 0f, num * 0.5f, num2), "Create Test Directory"))
		{
			StartCoroutine(DirectoryCreate());
		}
		if (GUI.Button(new Rect(num * 0.5f, num2, num * 0.5f, num2), "Check Test Directory Exists"))
		{
			StartCoroutine(DirectoryExists());
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 2f, num * 0.5f, num2), "Delete Test Directory"))
		{
			StartCoroutine(DirectoryDelete());
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 3f, num * 0.5f, num2), "Get Test Directory Modification Date"))
		{
			StartCoroutine(DirectoryModificationDate());
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 4f, num * 0.5f, num2), "List Top Directory Files"))
		{
			StartCoroutine(DirectoryGetFiles());
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 5f, num * 0.5f, num2), "List Top Directory Folders"))
		{
			StartCoroutine(DirectoryGetDirectories());
		}
		if (GUI.Button(new Rect(0f, num2 * 5f, num * 0.5f, num2), "Copy Test File"))
		{
			StartCoroutine(FileCopy());
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 6f, num * 0.5f, num2), "Copy Test Directory"))
		{
			StartCoroutine(DirectoryCopy());
		}
		if (GUI.Button(new Rect(0f, num2 * 7f, num, num2), "Clear Resultats"))
		{
			documentResultString = string.Empty;
		}
		GUI.Label(new Rect(0f, num2 * 8f, num, num2 * 1.5f), "Document Result : " + documentResultString);
		if (GUI.Button(new Rect(0f, num2 * 11.5f, num * 0.5f, num2), "Data Set \"TestKey\" Int"))
		{
			JCloudData.SetInt("TestKey", 15);
			dataResultString = "data set int return is void";
		}
		if (GUI.Button(new Rect(0f, num2 * 12.5f, num * 0.5f, num2), "Data Get \"TestKey\" Int"))
		{
			int num3 = JCloudData.GetInt("TestKey");
			dataResultString = "data get int return is : " + num3;
		}
		if (GUI.Button(new Rect(0f, num2 * 13.5f, num * 0.5f, num2), "Data Set \"TestKey\" Float"))
		{
			JCloudData.SetFloat("TestKey", 13.37f);
			dataResultString = "data set float return is void";
		}
		if (GUI.Button(new Rect(0f, num2 * 14.5f, num * 0.5f, num2), "Data Get \"TestKey\" Float"))
		{
			float num4 = JCloudData.GetFloat("TestKey");
			dataResultString = "data get float return is : " + num4;
		}
		if (GUI.Button(new Rect(0f, num2 * 15.5f, num * 0.5f, num2), "Register Cloud Data Changes"))
		{
			dataResultString = "now watching cloud data changes";
			JCloudData.RegisterCloudDataExternalChanges(this);
		}
		if (GUI.Button(new Rect(0f, num2 * 16.5f, num * 0.5f, num2), "Poll Cloud Data Availability"))
		{
			bool flag2 = JCloudData.PollCloudDataAvailability();
			dataResultString = "cloud data " + ((!flag2) ? "unavailable" : "available");
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 11.5f, num * 0.5f, num2), "Data Set \"TestKey\" String"))
		{
			JCloudData.SetString("TestKey", "this is a test string");
			dataResultString = "data set string return is void";
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 12.5f, num * 0.5f, num2), "Data Get \"TestKey\" String"))
		{
			string text = JCloudData.GetString("TestKey");
			dataResultString = "data get string return is : " + text;
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 13.5f, num * 0.5f, num2), "Data Has \"TestKey\" Key"))
		{
			bool flag3 = JCloudData.HasKey("TestKey");
			dataResultString = "data has TestKey key return is : " + ((!flag3) ? "no" : "yes");
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 14.5f, num * 0.5f, num2), "Data Delete \"TestKey\" Key"))
		{
			JCloudData.DeleteKey("TestKey");
			dataResultString = "data delete TestKey key return is void";
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 15.5f, num * 0.5f, num2), "Data Delete All Keys"))
		{
			JCloudData.DeleteAll();
			dataResultString = "data delete all keys return is void";
		}
		if (GUI.Button(new Rect(num * 0.5f, num2 * 16.5f, num * 0.5f, num2), "Data Save"))
		{
			JCloudData.Save();
			dataResultString = "data save return is ok";
		}
		if (GUI.Button(new Rect(0f, num2 * 17.5f, num, num2), "Clear Resultats"))
		{
			dataResultString = string.Empty;
		}
		GUI.Label(new Rect(0f, num2 * 18.5f, num, num2 * 1.5f), "Dict/Data Result : " + dataResultString);
	}

	private void JCloudDataDidChangeExternally(JCloudDataExternalChange change)
	{
		dataResultString = "cloud data changed ; reason : ";
		switch (change.Reason)
		{
		case JCloudDataChangeReason.JCloudDataAccountChange:
			dataResultString += "account change";
			break;
		case JCloudDataChangeReason.JCloudDataInitialSyncChange:
			dataResultString += "initial sync";
			break;
		case JCloudDataChangeReason.JCloudDataQuotaViolationChange:
			dataResultString += "quota violation";
			break;
		case JCloudDataChangeReason.JCloudDataServerChange:
			dataResultString += "server change";
			break;
		default:
			dataResultString += "nope";
			break;
		}
		JCloudKeyValueChange[] changedKeyValues = change.ChangedKeyValues;
		foreach (JCloudKeyValueChange jCloudKeyValueChange in changedKeyValues)
		{
			string text = dataResultString;
			dataResultString = string.Concat(text, " ; ", jCloudKeyValueChange.Key, " (old : ", (jCloudKeyValueChange.OldValue != null) ? jCloudKeyValueChange.OldValue : "(null)", " ; new : ", (jCloudKeyValueChange.NewValue != null) ? jCloudKeyValueChange.NewValue : "(null)", ")");
		}
	}

	private IEnumerator FileWriteAllBytes()
	{
		UTF8Encoding encoder = new UTF8Encoding();
		JCloudDocumentOperation asyncOperation = JCloudDocument.FileWriteAllBytes("testfile.txt", encoder.GetBytes("this is a test content"));
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document did write bytes with : " + ((!(bool)asyncOperation.result) ? "failure" : "success");
	}

	private IEnumerator FileReadAllBytes()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.FileReadAllBytes("testfile.txt");
		while (!asyncOperation.finished)
		{
			documentResultString = "cloud document read bytes progress : " + asyncOperation.progress;
			yield return null;
		}
		UTF8Encoding encoder = new UTF8Encoding();
		if (asyncOperation.success)
		{
			documentResultString = "cloud document did read bytes ; read this : " + ((asyncOperation.result != null) ? encoder.GetString(asyncOperation.result as byte[]) : "(null)");
		}
		else
		{
			documentResultString = "cloud document read bytes : failure";
		}
	}

	private IEnumerator FileDelete()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.FileDelete("testfile.txt");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		if ((bool)asyncOperation.result)
		{
			documentResultString = "cloud document did delete";
		}
		else
		{
			documentResultString = "cloud document did not delete (may not exist?)";
		}
	}

	private IEnumerator FileModificationDate()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.FileModificationDate("testfile.txt");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document test file modification date : " + ((!asyncOperation.success) ? "failure" : ((DateTime)asyncOperation.result).ToString("MM-dd-yyyy HH:mm:ss"));
	}

	private IEnumerator FileExists()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.FileExists("testfile.txt");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document test file exists : " + ((!(bool)asyncOperation.result) ? "does not exist" : "exists");
	}

	private IEnumerator FileCopy()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.FileCopy("testfile.txt", "testfile copy.txt", true);
		while (!asyncOperation.finished)
		{
			documentResultString = "cloud document test file copy progress : " + asyncOperation.progress;
			yield return null;
		}
		documentResultString = "cloud document test file copy : " + ((!(bool)asyncOperation.result) ? "failure" : "success");
	}

	private IEnumerator DirectoryCreate()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryCreate("Test");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document did create test directory with " + ((!(bool)asyncOperation.result) ? "failure" : "success");
	}

	private IEnumerator DirectoryExists()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryExists("Test");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document test directory exists : " + ((!(bool)asyncOperation.result) ? "does not exist" : "exists");
	}

	private IEnumerator DirectoryDelete()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryDelete("Test");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document test directory deleted : " + ((!(bool)asyncOperation.result) ? "failure" : "success");
	}

	private IEnumerator DirectoryModificationDate()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryModificationDate("Test");
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		documentResultString = "cloud document test directory modification date : " + ((!asyncOperation.success) ? "failure" : ((DateTime)asyncOperation.result).ToString("MM-dd-yyyy HH:mm:ss"));
	}

	private IEnumerator DirectoryGetFiles()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryGetFiles(string.Empty);
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		if (asyncOperation.success)
		{
			documentResultString = "cloud directory files list : " + (asyncOperation.result as string[]).Length;
			for (int i = 0; i < (asyncOperation.result as string[]).Length; i++)
			{
				jTestBed obj = this;
				obj.documentResultString = obj.documentResultString + " ; " + (asyncOperation.result as string[])[i];
			}
		}
		else
		{
			documentResultString = "cloud directory files list : failure";
		}
	}

	private IEnumerator DirectoryGetDirectories()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryGetDirectories(string.Empty);
		while (!asyncOperation.finished)
		{
			yield return null;
		}
		if (asyncOperation.success)
		{
			documentResultString = "cloud directory directories list : " + (asyncOperation.result as string[]).Length;
			for (int i = 0; i < (asyncOperation.result as string[]).Length; i++)
			{
				jTestBed obj = this;
				obj.documentResultString = obj.documentResultString + " ; " + (asyncOperation.result as string[])[i];
			}
		}
		else
		{
			documentResultString = "cloud directory directories list : failure";
		}
	}

	private IEnumerator DirectoryCopy()
	{
		JCloudDocumentOperation asyncOperation = JCloudDocument.DirectoryCopy("Test", "Test Copy", true);
		while (!asyncOperation.finished)
		{
			documentResultString = "cloud document test directory copy progress : " + asyncOperation.progress;
			yield return null;
		}
		documentResultString = "cloud document test directory copy : " + ((!(bool)asyncOperation.result) ? "failure" : "success");
	}
}
