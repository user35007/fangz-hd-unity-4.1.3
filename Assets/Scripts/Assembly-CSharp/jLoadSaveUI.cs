using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class jLoadSaveUI : MonoBehaviour
{
	public GameObject player;

	public GameObject playerCamera;

	public GameObject redCube;

	public GameObject greenCube;

	public GameObject blueCube;

	private string lastPlayedPlatform;

	private string lastPlayedTime;

	private int playCount;

	private void OnEnable()
	{
		lastPlayedPlatform = JCloudData.GetString("Last Played Platform", Application.platform.ToString());
		JCloudData.SetString("Last Played Platform", Application.platform.ToString());
		lastPlayedTime = JCloudData.GetString("Last Played Time", DateTime.Now.ToString());
		JCloudData.SetString("Last Played Time", DateTime.Now.ToString());
		playCount = JCloudData.GetInt("Play Count");
		playCount++;
		JCloudData.SetInt("Play Count", playCount);
		JCloudData.Save();
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			lastPlayedPlatform = JCloudData.GetString("Last Played Platform", Application.platform.ToString());
			JCloudData.SetString("Last Played Platform", Application.platform.ToString());
			lastPlayedTime = JCloudData.GetString("Last Played Time", DateTime.Now.ToString());
			JCloudData.SetString("Last Played Time", DateTime.Now.ToString());
			playCount = JCloudData.GetInt("Play Count");
			playCount++;
			JCloudData.SetInt("Play Count", playCount);
			JCloudData.Save();
		}
	}

	private void OnGUI()
	{
		if (GUILayout.Button("Load Game", GUILayout.Width(320f), GUILayout.Height(40f)))
		{
			StartCoroutine(LoadGame());
		}
		if (GUILayout.Button("Save Game", GUILayout.Width(320f), GUILayout.Height(40f)))
		{
			StartCoroutine(SaveGame());
		}
		GUILayout.Label("Last Played Platform: " + lastPlayedPlatform);
		GUILayout.Label("Last Played Time: " + lastPlayedTime);
		GUILayout.Label("Play Count: " + playCount);
	}

	private IEnumerator LoadGame()
	{
		JCloudDocumentOperation operation = JCloudDocument.FileReadAllBytes("Savegames/My saved game.sav");
		while (!operation.finished)
		{
			yield return null;
		}
		byte[] gameBytes = ((!operation.success) ? null : (operation.result as byte[]));
		if (gameBytes != null)
		{
			MemoryStream dataStream = new MemoryStream(gameBytes);
			BinaryReader reader = new BinaryReader(dataStream);
			DeserializeTransformFromReader(player.transform, reader);
			DeserializeRigidbodyFromReader(player.rigidbody, reader);
			DeserializeTransformFromReader(playerCamera.transform, reader);
			DeserializeTransformFromReader(redCube.transform, reader);
			DeserializeRigidbodyFromReader(redCube.rigidbody, reader);
			DeserializeTransformFromReader(greenCube.transform, reader);
			DeserializeRigidbodyFromReader(greenCube.rigidbody, reader);
			DeserializeTransformFromReader(blueCube.transform, reader);
			DeserializeRigidbodyFromReader(blueCube.rigidbody, reader);
		}
	}

	private IEnumerator SaveGame()
	{
		if (!player || !playerCamera || !redCube || !greenCube || !blueCube)
		{
			yield break;
		}
		MemoryStream dataStream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(dataStream);
		SerializeTransformToWriter(player.transform, writer);
		SerializeRigidbodyToWriter(player.rigidbody, writer);
		SerializeTransformToWriter(playerCamera.transform, writer);
		SerializeTransformToWriter(redCube.transform, writer);
		SerializeRigidbodyToWriter(redCube.rigidbody, writer);
		SerializeTransformToWriter(greenCube.transform, writer);
		SerializeRigidbodyToWriter(greenCube.rigidbody, writer);
		SerializeTransformToWriter(blueCube.transform, writer);
		SerializeRigidbodyToWriter(blueCube.rigidbody, writer);
		JCloudDocumentOperation operation = JCloudDocument.DirectoryExists("Savegames");
		while (!operation.finished)
		{
			yield return null;
		}
		if (!(bool)operation.result)
		{
			operation = JCloudDocument.DirectoryCreate("Savegames");
			while (!operation.finished)
			{
				yield return null;
			}
			if (!operation.success)
			{
				yield break;
			}
		}
		operation = JCloudDocument.FileWriteAllBytes("Savegames/My saved game.sav", dataStream.GetBuffer());
	}

	private void SerializeTransformToWriter(Transform tr, BinaryWriter writer)
	{
		writer.Write(tr.localPosition.x);
		writer.Write(tr.localPosition.y);
		writer.Write(tr.localPosition.z);
		writer.Write(tr.localEulerAngles.x);
		writer.Write(tr.localEulerAngles.y);
		writer.Write(tr.localEulerAngles.z);
		writer.Write(tr.localScale.x);
		writer.Write(tr.localScale.y);
		writer.Write(tr.localScale.z);
	}

	private void DeserializeTransformFromReader(Transform tr, BinaryReader reader)
	{
		tr.localPosition = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		tr.localEulerAngles = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		tr.localScale = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
	}

	private void SerializeRigidbodyToWriter(Rigidbody body, BinaryWriter writer)
	{
		writer.Write(body.velocity.x);
		writer.Write(body.velocity.y);
		writer.Write(body.velocity.z);
		writer.Write(body.angularVelocity.x);
		writer.Write(body.angularVelocity.y);
		writer.Write(body.angularVelocity.z);
	}

	private void DeserializeRigidbodyFromReader(Rigidbody body, BinaryReader reader)
	{
		body.velocity = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		body.angularVelocity = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
	}
}
