using System;
using System.Collections;
using UnityEngine;

public class LoadTexScene : MonoBehaviour
{
	public string LevelToLoad;

	private IEnumerator Start()
	{
		AsyncOperation aOp = Resources.UnloadUnusedAssets();
		while (!aOp.isDone)
		{
			yield return null;
		}
		GC.Collect();
		yield return new WaitForSeconds(10f);
		Application.LoadLevel(LevelToLoad);
	}

	private void OnGUI()
	{
		if (GUILayout.Button("Unload Unused Assets"))
		{
			Resources.UnloadUnusedAssets();
		}
		if (GUILayout.Button("Mono Garbage Collect"))
		{
			GC.Collect();
		}
		if (GUILayout.Button("List Loaded Textures"))
		{
			ListLoadedTextures();
		}
		if (GUILayout.Button("List Loaded Sounds"))
		{
			ListLoadedAudio();
		}
		if (GUILayout.Button("List Loaded GameObjects"))
		{
			ListLoadedGameObjects();
		}
		if (GUILayout.Button("List ALL Objects"))
		{
			ListAllObjects();
		}
	}

	private void ListLoadedTextures()
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(Texture));
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].name == string.Empty))
			{
				string text2 = text;
				text = text2 + i + ". " + array[i].name + "\n";
				if (i == 500)
				{
					Debug.Log(text);
					text = string.Empty;
				}
			}
		}
		Debug.Log(text);
	}

	private void ListLoadedAudio()
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(AudioClip));
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].name == string.Empty))
			{
				string text2 = text;
				text = text2 + i + ". " + array[i].name + "\n";
			}
		}
		Debug.Log(text);
	}

	private void ListLoadedGameObjects()
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(GameObject));
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].name == string.Empty))
			{
				string text2 = text;
				text = text2 + i + ". " + array[i].name + "\n";
			}
		}
		Debug.Log(text);
	}

	private void ListAllObjects()
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(UnityEngine.Object));
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = text;
			text = text2 + i + ". " + array[i].name + "\n";
		}
	}

	private void Update()
	{
	}
}
