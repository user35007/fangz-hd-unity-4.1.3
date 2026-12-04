using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AudioCategory
{
	public string Name;

	public GameObject AudioObjectPrefab;

	public AudioItem[] AudioItems;

	[SerializeField]
	private float _volume = 1f;

	public float Volume
	{
		get
		{
			return _volume;
		}
		set
		{
			_volume = value;
			_ApplyVolumeChange();
		}
	}

	internal void _AnalyseAudioItems(Dictionary<string, AudioItem> audioItemsDict)
	{
		if (AudioItems == null)
		{
			return;
		}
		AudioItem[] audioItems = AudioItems;
		foreach (AudioItem audioItem in audioItems)
		{
			if (audioItem == null)
			{
				continue;
			}
			audioItem._Initialize(this);
			if (audioItemsDict != null)
			{
				try
				{
					audioItemsDict.Add(audioItem.Name, audioItem);
				}
				catch (ArgumentException)
				{
					Debug.LogWarning("Multiple audio items with name '" + audioItem.Name + "'");
				}
			}
		}
	}

	internal int _GetIndexOf(AudioItem audioItem)
	{
		if (AudioItems == null)
		{
			return -1;
		}
		for (int i = 0; i < AudioItems.Length; i++)
		{
			if (audioItem == AudioItems[i])
			{
				return i;
			}
		}
		return -1;
	}

	private void _ApplyVolumeChange()
	{
		AudioObject[] playingAudioObjects = AudioController.GetPlayingAudioObjects();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.category == this)
			{
				audioObject._ApplyVolume();
			}
		}
	}
}
