using System.Collections;
using UnityEngine;

public class SoundSwitch : MonoBehaviour
{
	private static SoundSwitch mInstance;

	public SoundSet[] BackgroundMusic;

	public SoundSet[] Sounds;

	public string Music;

	public bool PlayMusicAtStart = true;

	public bool ForceHR;

	public bool ForceLR;

	public static SoundSwitch Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = Object.FindObjectOfType(typeof(SoundSwitch)) as SoundSwitch;
				if (mInstance == null)
				{
					MonoBehaviour.print("No Sound Switch found.");
				}
			}
			return mInstance;
		}
	}

	private void OnEnable()
	{
		// OnEnable can run before DataManager has finished waking up, and
		// AudioController.Play returns null when the audio item or listener is
		// not ready yet. Touching either used to throw a NullReferenceException
		// on startup; skip the work instead.
		DataManager dataManager = DataManager.Instance;
		if (dataManager == null)
		{
			return;
		}
		if (dataManager.MusicOn && PlayMusicAtStart)
		{
			AudioObject audioObject = AudioController.Play(Music);
			if (audioObject != null && audioObject.audio != null)
			{
				audioObject.audio.priority = 0;
			}
		}
		else
		{
			AudioController.Stop(Music);
		}
		if (dataManager.SoundOn)
		{
			AudioCategory category = AudioController.GetCategory("GUI");
			if (category != null)
			{
				category.Volume = 1f;
			}
			category = AudioController.GetCategory("Weapons");
			if (category != null)
			{
				category.Volume = 1f;
			}
			category = AudioController.GetCategory("Player");
			if (category != null)
			{
				category.Volume = 1f;
			}
			category = AudioController.GetCategory("Enemies");
			if (category != null)
			{
				category.Volume = 1f;
			}
		}
		else
		{
			AudioCategory category2 = AudioController.GetCategory("GUI");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			category2 = AudioController.GetCategory("Weapons");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			category2 = AudioController.GetCategory("Player");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
			category2 = AudioController.GetCategory("Enemies");
			if (category2 != null)
			{
				category2.Volume = 0f;
			}
		}
	}

	private void Awake()
	{
		SwitchSounds();
	}

	private void AddSound(SoundSet soundSet, bool HighResolution)
	{
		AudioItem audioItem = new AudioItem();
		audioItem.Name = soundSet.AudioName;
		audioItem.Loop = soundSet.Loop;
		audioItem.MinTimeBetweenPlayCalls = soundSet.MinTimeBetweenPlay;
		audioItem.Volume = soundSet.Volume;
		audioItem.SubItemPickMode = soundSet.Mode;
		audioItem.subItems = new AudioSubItem[soundSet.AudioFilenames.Length];
		for (int i = 0; i < soundSet.AudioFilenames.Length; i++)
		{
			audioItem.subItems[i] = new AudioSubItem();
			if (HighResolution)
			{
				audioItem.subItems[i].Clip = (AudioClip)Resources.Load(soundSet.AudioFilenames[i].HRAudioFilename, typeof(AudioClip));
			}
			else
			{
				audioItem.subItems[i].Clip = (AudioClip)Resources.Load(soundSet.AudioFilenames[i].LRAudioFilename, typeof(AudioClip));
			}
			audioItem.subItems[i].Volume = 1f;
		}
		AudioController.AddToCategory(AudioController.GetCategory(soundSet.AudioCat), audioItem);
	}

	private bool DetectSoundResolution()
	{
		if (ForceLR)
		{
			return false;
		}
		return true;
	}

	private void SwitchSounds()
	{
		bool highResolution = DetectSoundResolution();
		for (int i = 0; i < BackgroundMusic.Length; i++)
		{
			AddSound(BackgroundMusic[i], highResolution);
		}
		for (int j = 0; j < Sounds.Length; j++)
		{
			AddSound(Sounds[j], highResolution);
		}
	}

	public static IEnumerator FadeSoundCo(float timeToFade)
	{
		float lastTime = Time.realtimeSinceStartup;
		while (AudioController.GetGlobalVolume() > 0f)
		{
			AudioController.SetGlobalVolume(AudioController.GetGlobalVolume() - 1f / timeToFade * Time.deltaTime);
			yield return null;
		}
	}

	public void UnloadEverything()
	{
		AudioObject[] playingAudioObjects = AudioController.GetPlayingAudioObjects();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			audioObject.audio.clip = null;
			Object.Destroy(audioObject);
		}
		AudioObject currentMusic = AudioController.GetCurrentMusic();
		if (currentMusic != null)
		{
			currentMusic.audio.clip = null;
			Object.Destroy(currentMusic);
		}
		for (int j = 0; j < BackgroundMusic.Length; j++)
		{
			AudioCategory category = AudioController.GetCategory(BackgroundMusic[j].AudioCat);
			AudioItem[] audioItems = category.AudioItems;
			foreach (AudioItem audioItem in audioItems)
			{
				AudioSubItem[] subItems = audioItem.subItems;
				foreach (AudioSubItem audioSubItem in subItems)
				{
					Resources.UnloadAsset(audioSubItem.Clip);
					audioSubItem.Clip = null;
				}
			}
			AudioController.RemoveAudioItem(BackgroundMusic[j].AudioName);
		}
		for (int m = 0; m < Sounds.Length; m++)
		{
			AudioCategory category2 = AudioController.GetCategory(Sounds[m].AudioCat);
			AudioItem[] audioItems2 = category2.AudioItems;
			foreach (AudioItem audioItem2 in audioItems2)
			{
				AudioSubItem[] subItems2 = audioItem2.subItems;
				foreach (AudioSubItem audioSubItem2 in subItems2)
				{
					Resources.UnloadAsset(audioSubItem2.Clip);
					audioSubItem2.Clip = null;
				}
			}
			AudioController.RemoveAudioItem(Sounds[m].AudioName);
		}
		PoolableObject[] allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(SingletonMonoBehaviour<AudioController>.Instance.AudioObjectPrefab, true);
		PoolableObject[] array2 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject obj in array2)
		{
			Object.Destroy(obj);
		}
	}
}
