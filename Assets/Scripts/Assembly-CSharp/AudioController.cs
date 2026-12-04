using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("ClockStone/Audio/AudioController")]
public class AudioController : SingletonMonoBehaviour<AudioController>
{
	public const string AUDIO_TOOLKIT_VERSION = "4.0";

	public GameObject AudioObjectPrefab;

	public bool Persistent;

	public bool UsePooledAudioObjects = true;

	public bool PlayWithZeroVolume;

	public float musicCrossFadeTime;

	public AudioCategory[] AudioCategories;

	public string[] musicPlaylist;

	public bool loopPlaylist;

	public bool shufflePlaylist;

	public bool crossfadePlaylist;

	public float delayBetweenPlaylistTracks = 1f;

	protected static PoolableReference<AudioObject> _currentMusicReference = new PoolableReference<AudioObject>();

	protected AudioListener _currentAudioListener;

	private bool _musicEnabled = true;

	private bool _categoriesValidated;

	[SerializeField]
	private bool _audioDisabled;

	private Dictionary<string, AudioItem> _audioItems;

	private static List<int> _playlistPlayed;

	private static bool _isPlaylistPlaying = false;

	[SerializeField]
	private float _volume = 1f;

	private static double _systemTime;

	public AudioController_CurrentInspectorSelection _currentInspectorSelection = new AudioController_CurrentInspectorSelection();

	public bool DisableAudio
	{
		get
		{
			return _audioDisabled;
		}
		set
		{
			if (value != _audioDisabled)
			{
				if (value)
				{
				}
				_audioDisabled = value;
			}
		}
	}

	public float Volume
	{
		get
		{
			return _volume;
		}
		set
		{
			if (value != _volume)
			{
				_volume = value;
				_ApplyVolumeChange();
			}
		}
	}

	public bool musicEnabled
	{
		get
		{
			return _musicEnabled;
		}
		set
		{
			if (_musicEnabled == value)
			{
				return;
			}
			_musicEnabled = value;
			if (!_currentMusic)
			{
				return;
			}
			if (value)
			{
				if (_currentMusic.IsPaused())
				{
					_currentMusic.Play();
				}
			}
			else
			{
				_currentMusic.Pause();
			}
		}
	}

	public static double systemTime
	{
		get
		{
			return _systemTime;
		}
	}

	private static AudioObject _currentMusic
	{
		get
		{
			return _currentMusicReference.Get();
		}
		set
		{
			_currentMusicReference.Set(value, true);
		}
	}

	public AudioController()
	{
		SingletonMonoBehaviour<AudioController>.SetSingletonType(typeof(AudioController));
	}

	public static AudioObject PlayMusic(string audioID, float volume, float delay, float startTime)
	{
		_isPlaylistPlaying = false;
		return SingletonMonoBehaviour<AudioController>.Instance._PlayMusic(audioID, volume, delay, startTime);
	}

	public static AudioObject PlayMusic(string audioID)
	{
		return PlayMusic(audioID, 1f, 0f, 0f);
	}

	public static AudioObject PlayMusic(string audioID, float volume)
	{
		return PlayMusic(audioID, volume, 0f, 0f);
	}

	public static AudioObject PlayMusic(string audioID, float volume, float delay)
	{
		return PlayMusic(audioID, volume, delay, 0f);
	}

	public static AudioObject PlayMusic(string audioID, Vector3 worldPosition, Transform parentObj, float volume, float delay, float startTime)
	{
		_isPlaylistPlaying = false;
		return SingletonMonoBehaviour<AudioController>.Instance._PlayMusic(audioID, worldPosition, parentObj, volume, delay, startTime);
	}

	public static bool StopMusic()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._StopMusic(0f);
	}

	public static bool StopMusic(float fadeOut)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._StopMusic(fadeOut);
	}

	public static bool PauseMusic()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._PauseMusic();
	}

	public static bool IsMusicPaused()
	{
		if (_currentMusic != null)
		{
			return _currentMusic.IsPaused();
		}
		return false;
	}

	public static bool UnpauseMusic()
	{
		if (_currentMusic != null && _currentMusic.IsPaused())
		{
			_currentMusic.Play();
			return true;
		}
		return false;
	}

	public static int EnqueueMusic(string audioID)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._EnqueueMusic(audioID);
	}

	public static string[] GetMusicPlaylist()
	{
		string[] array = new string[(SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist != null) ? SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist.Length : 0];
		if (array.Length > 0)
		{
			Array.Copy(SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist, array, array.Length);
		}
		return array;
	}

	public static void SetMusicPlaylist(string[] playlist)
	{
		string[] array = new string[(playlist != null) ? playlist.Length : 0];
		if (array.Length > 0)
		{
			Array.Copy(playlist, array, array.Length);
		}
		SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist = array;
	}

	public static AudioObject PlayMusicPlaylist()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._PlayMusicPlaylist();
	}

	public static AudioObject PlayNextMusicOnPlaylist()
	{
		if (IsPlaylistPlaying())
		{
			return SingletonMonoBehaviour<AudioController>.Instance._PlayNextMusicOnPlaylist(0f);
		}
		return null;
	}

	public static AudioObject PlayPreviousMusicOnPlaylist()
	{
		if (IsPlaylistPlaying())
		{
			return SingletonMonoBehaviour<AudioController>.Instance._PlayPreviousMusicOnPlaylist(0f);
		}
		return null;
	}

	public static bool IsPlaylistPlaying()
	{
		return _isPlaylistPlaying;
	}

	public static void ClearPlaylist()
	{
		SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist = null;
	}

	public static AudioObject Play(string audioID, float volume, float delay, float startTime)
	{
		AudioListener currentAudioListener = GetCurrentAudioListener();
		if (currentAudioListener == null)
		{
			Debug.LogWarning("No AudioListener found in the scene");
			return null;
		}
		return Play(audioID, currentAudioListener.transform.position + currentAudioListener.transform.forward, null, volume, delay, startTime);
	}

	public static AudioObject Play(string audioID)
	{
		return Play(audioID, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, float volume)
	{
		return Play(audioID, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, float volume, float delay)
	{
		return Play(audioID, volume, delay, 0f);
	}

	public static AudioObject Play(string audioID, Transform parentObj, float volume, float delay, float startTime)
	{
		return Play(audioID, parentObj.position, parentObj, volume, delay, startTime);
	}

	public static AudioObject Play(string audioID, Transform parentObj)
	{
		return Play(audioID, parentObj, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Transform parentObj, float volume)
	{
		return Play(audioID, parentObj, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Transform parentObj, float volume, float delay)
	{
		return Play(audioID, parentObj, volume, delay, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 position, float volume, float delay, float startTime)
	{
		return Play(audioID, position, null, volume, delay, startTime);
	}

	public static AudioObject Play(string audioID, Vector3 position)
	{
		return Play(audioID, position, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 position, float volume)
	{
		return Play(audioID, position, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 position, float volume, float delay)
	{
		return Play(audioID, position, volume, delay, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj, float volume, float delay, float startTime)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._Play(audioID, volume, worldPosition, parentObj, delay, startTime, false);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj)
	{
		return Play(audioID, worldPosition, parentObj, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj, float volume)
	{
		return Play(audioID, worldPosition, parentObj, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj, float volume, float delay)
	{
		return Play(audioID, worldPosition, parentObj, volume, delay, 0f);
	}

	public static bool Stop(string audioID, float fadeOutTime)
	{
		AudioItem audioItem = SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID);
		if (audioItem == null)
		{
			Debug.LogWarning("Audio item with name '" + audioID + "' does not exist");
			return false;
		}
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects(audioID);
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			audioObject.Stop(fadeOutTime);
		}
		return playingAudioObjects.Length > 0;
	}

	public static bool Stop(string audioID)
	{
		return Stop(audioID, 0f);
	}

	public static void StopAll(float fadeOutTime)
	{
		SingletonMonoBehaviour<AudioController>.Instance._StopMusic(fadeOutTime);
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			audioObject.Stop(fadeOutTime);
		}
	}

	public static void StopAll()
	{
		StopAll(0f);
	}

	public static void PauseAll()
	{
		SingletonMonoBehaviour<AudioController>.Instance._PauseMusic();
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			audioObject.Pause();
		}
	}

	public static void UnpauseAll()
	{
		UnpauseMusic();
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.IsPaused())
			{
				audioObject.Play();
			}
		}
	}

	public static void PauseCategory(string categoryName)
	{
		if (_currentMusic != null && _currentMusic.category.Name == categoryName)
		{
			PauseMusic();
		}
		AudioObject[] playingAudioObjectsInCategory = GetPlayingAudioObjectsInCategory(categoryName);
		AudioObject[] array = playingAudioObjectsInCategory;
		foreach (AudioObject audioObject in array)
		{
			audioObject.Pause();
		}
	}

	public static void UnpauseCategory(string categoryName)
	{
		if (_currentMusic != null && _currentMusic.category.Name == categoryName)
		{
			UnpauseMusic();
		}
		AudioObject[] playingAudioObjectsInCategory = GetPlayingAudioObjectsInCategory(categoryName);
		AudioObject[] array = playingAudioObjectsInCategory;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.IsPaused())
			{
				audioObject.Play();
			}
		}
	}

	public static bool IsPlaying(string audioID)
	{
		return GetPlayingAudioObjects(audioID).Length > 0;
	}

	public static AudioObject[] GetPlayingAudioObjects(string audioID)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		List<AudioObject> list = new List<AudioObject>();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.audioID == audioID && audioObject.IsPlaying())
			{
				list.Add(audioObject);
			}
		}
		return list.ToArray();
	}

	public static AudioObject[] GetPlayingAudioObjectsInCategory(string categoryName)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		List<AudioObject> list = new List<AudioObject>();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.category != null && audioObject.category.Name == categoryName && audioObject.IsPlaying())
			{
				list.Add(audioObject);
			}
		}
		return list.ToArray();
	}

	public static AudioObject[] GetPlayingAudioObjects()
	{
		return RegisteredComponentController.GetAllOfType<AudioObject>();
	}

	public static int GetPlayingAudioObjectsCount(string audioID)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		int num = 0;
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.audioID == audioID && audioObject.IsPlaying())
			{
				num++;
			}
		}
		return num;
	}

	public static void EnableMusic(bool b)
	{
		SingletonMonoBehaviour<AudioController>.Instance.musicEnabled = b;
	}

	public static bool IsMusicEnabled()
	{
		return SingletonMonoBehaviour<AudioController>.Instance.musicEnabled;
	}

	public static AudioListener GetCurrentAudioListener()
	{
		AudioController instance = SingletonMonoBehaviour<AudioController>.Instance;
		if (instance._currentAudioListener != null && instance._currentAudioListener.gameObject == null)
		{
			instance._currentAudioListener = null;
		}
		if (instance._currentAudioListener == null)
		{
			instance._currentAudioListener = (AudioListener)UnityEngine.Object.FindObjectOfType(typeof(AudioListener));
		}
		return instance._currentAudioListener;
	}

	public static AudioObject GetCurrentMusic()
	{
		return _currentMusic;
	}

	public static AudioCategory GetCategory(string name)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._GetCategory(name);
	}

	public static void SetCategoryVolume(string name, float volume)
	{
		AudioCategory category = GetCategory(name);
		if (category != null)
		{
			category.Volume = volume;
		}
		else
		{
			Debug.LogWarning("No audio category with name " + name);
		}
	}

	public static float GetCategoryVolume(string name)
	{
		AudioCategory category = GetCategory(name);
		if (category != null)
		{
			return category.Volume;
		}
		Debug.LogWarning("No audio category with name " + name);
		return 0f;
	}

	public static void SetGlobalVolume(float volume)
	{
		SingletonMonoBehaviour<AudioController>.Instance.Volume = volume;
	}

	public static float GetGlobalVolume()
	{
		return SingletonMonoBehaviour<AudioController>.Instance.Volume;
	}

	public static AudioCategory NewCategory(string categoryName)
	{
		int num = ((SingletonMonoBehaviour<AudioController>.Instance.AudioCategories != null) ? SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length : 0);
		AudioCategory[] audioCategories = SingletonMonoBehaviour<AudioController>.Instance.AudioCategories;
		SingletonMonoBehaviour<AudioController>.Instance.AudioCategories = new AudioCategory[num + 1];
		if (num > 0)
		{
			audioCategories.CopyTo(SingletonMonoBehaviour<AudioController>.Instance.AudioCategories, 0);
		}
		AudioCategory audioCategory = new AudioCategory();
		audioCategory.Name = categoryName;
		SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[num] = audioCategory;
		SingletonMonoBehaviour<AudioController>.Instance._InvalidateCategories();
		return audioCategory;
	}

	public static void RemoveCategory(string categoryName)
	{
		int num = -1;
		int num2 = ((SingletonMonoBehaviour<AudioController>.Instance.AudioCategories != null) ? SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length : 0);
		for (int i = 0; i < num2; i++)
		{
			if (SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[i].Name == categoryName)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			Debug.LogError("AudioCategory does not exist: " + categoryName);
			return;
		}
		AudioCategory[] array = new AudioCategory[SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length - 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[i];
		}
		for (int i = num + 1; i < SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length; i++)
		{
			array[i - 1] = SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[i];
		}
		SingletonMonoBehaviour<AudioController>.Instance.AudioCategories = array;
		SingletonMonoBehaviour<AudioController>.Instance._InvalidateCategories();
	}

	public static void AddToCategory(AudioCategory category, AudioItem audioItem)
	{
		int num = ((category.AudioItems != null) ? category.AudioItems.Length : 0);
		AudioItem[] audioItems = category.AudioItems;
		category.AudioItems = new AudioItem[num + 1];
		if (num > 0)
		{
			audioItems.CopyTo(category.AudioItems, 0);
		}
		category.AudioItems[num] = audioItem;
		SingletonMonoBehaviour<AudioController>.Instance._InvalidateCategories();
	}

	public static AudioItem AddToCategory(AudioCategory category, AudioClip audioClip, string audioID)
	{
		AudioItem audioItem = new AudioItem();
		audioItem.Name = audioID;
		audioItem.subItems = new AudioSubItem[1];
		AudioSubItem audioSubItem = new AudioSubItem();
		audioSubItem.Clip = audioClip;
		audioItem.subItems[0] = audioSubItem;
		AddToCategory(category, audioItem);
		return audioItem;
	}

	public static bool RemoveAudioItem(string audioID)
	{
		AudioItem audioItem = SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID);
		if (audioItem != null)
		{
			int num = audioItem.category._GetIndexOf(audioItem);
			if (num < 0)
			{
				return false;
			}
			AudioItem[] audioItems = audioItem.category.AudioItems;
			AudioItem[] array = new AudioItem[audioItems.Length - 1];
			for (int i = 0; i < num; i++)
			{
				array[i] = audioItems[i];
			}
			for (int i = num + 1; i < audioItems.Length; i++)
			{
				array[i - 1] = audioItems[i];
			}
			audioItem.category.AudioItems = array;
			if (SingletonMonoBehaviour<AudioController>.Instance._categoriesValidated)
			{
				SingletonMonoBehaviour<AudioController>.Instance._audioItems.Remove(audioID);
			}
			return true;
		}
		return false;
	}

	public static bool IsValidAudioID(string audioID)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID) != null;
	}

	private void _ApplyVolumeChange()
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			audioObject._ApplyVolume();
		}
	}

	internal AudioItem _GetAudioItem(string audioID)
	{
		_ValidateCategories();
		AudioItem value;
		if (_audioItems.TryGetValue(audioID, out value))
		{
			return value;
		}
		return null;
	}

	protected AudioObject _PlayMusic(string audioID, float volume, float delay, float startTime)
	{
		AudioListener currentAudioListener = GetCurrentAudioListener();
		if (currentAudioListener == null)
		{
			Debug.LogWarning("No AudioListener found in the scene");
			return null;
		}
		return _PlayMusic(audioID, currentAudioListener.transform.position + currentAudioListener.transform.forward, null, volume, delay, startTime);
	}

	protected bool _StopMusic(float fadeOutTime)
	{
		if (_currentMusic != null)
		{
			_currentMusic.Stop(fadeOutTime);
			_currentMusic = null;
			return true;
		}
		return false;
	}

	protected bool _PauseMusic()
	{
		if (_currentMusic != null)
		{
			_currentMusic.Pause();
			return true;
		}
		return false;
	}

	protected AudioObject _PlayMusic(string audioID, Vector3 position, Transform parentObj, float volume, float delay, float startTime)
	{
		if (!IsMusicEnabled())
		{
			return null;
		}
		bool flag;
		if (_currentMusic != null)
		{
			flag = true;
			_currentMusic.Stop(musicCrossFadeTime);
		}
		else
		{
			flag = false;
		}
		_currentMusic = _Play(audioID, volume, position, parentObj, delay, startTime, false);
		if ((bool)_currentMusic && flag && musicCrossFadeTime > 0f)
		{
			_currentMusic.FadeIn(musicCrossFadeTime);
		}
		return _currentMusic;
	}

	protected int _EnqueueMusic(string audioID)
	{
		int num = ((musicPlaylist == null) ? 1 : (musicPlaylist.Length + 1));
		string[] array = new string[num];
		if (musicPlaylist != null)
		{
			musicPlaylist.CopyTo(array, 0);
		}
		array[num - 1] = audioID;
		musicPlaylist = array;
		return num;
	}

	protected AudioObject _PlayMusicPlaylist()
	{
		_ResetLastPlayedList();
		return _PlayNextMusicOnPlaylist(0f);
	}

	private AudioObject _PlayMusicTrackWithID(int nextTrack, float delay, bool addToPlayedList)
	{
		if (nextTrack < 0)
		{
			return null;
		}
		_playlistPlayed.Add(nextTrack);
		_isPlaylistPlaying = true;
		AudioObject audioObject = _PlayMusic(musicPlaylist[nextTrack], 1f, delay, 0f);
		if (audioObject != null)
		{
			audioObject._isCurrentPlaylistTrack = true;
			audioObject.audio.loop = false;
		}
		return audioObject;
	}

	internal AudioObject _PlayNextMusicOnPlaylist(float delay)
	{
		int nextTrack = _GetNextMusicTrack();
		return _PlayMusicTrackWithID(nextTrack, delay, true);
	}

	internal AudioObject _PlayPreviousMusicOnPlaylist(float delay)
	{
		int nextTrack = _GetPreviousMusicTrack();
		return _PlayMusicTrackWithID(nextTrack, delay, false);
	}

	private void _ResetLastPlayedList()
	{
		_playlistPlayed.Clear();
	}

	protected int _GetNextMusicTrack()
	{
		if (musicPlaylist == null || musicPlaylist.Length == 0)
		{
			return -1;
		}
		if (musicPlaylist.Length == 1)
		{
			return 0;
		}
		if (shufflePlaylist)
		{
			return _GetNextMusicTrackShuffled();
		}
		return _GetNextMusicTrackInOrder();
	}

	protected int _GetPreviousMusicTrack()
	{
		if (musicPlaylist == null || musicPlaylist.Length == 0)
		{
			return -1;
		}
		if (musicPlaylist.Length == 1)
		{
			return 0;
		}
		if (shufflePlaylist)
		{
			return _GetPreviousMusicTrackShuffled();
		}
		return _GetPreviousMusicTrackInOrder();
	}

	private int _GetPreviousMusicTrackShuffled()
	{
		if (_playlistPlayed.Count >= 2)
		{
			int result = _playlistPlayed[_playlistPlayed.Count - 2];
			_RemoveLastPlayedOnList();
			_RemoveLastPlayedOnList();
			return result;
		}
		return -1;
	}

	private void _RemoveLastPlayedOnList()
	{
		_playlistPlayed.RemoveAt(_playlistPlayed.Count - 1);
	}

	private int _GetNextMusicTrackShuffled()
	{
		HashSet_Flash<int> hashSet_Flash = new HashSet_Flash<int>();
		int num = _playlistPlayed.Count;
		if (loopPlaylist)
		{
			int num2 = Mathf.Clamp(musicPlaylist.Length / 4, 2, 10);
			if (num > musicPlaylist.Length - num2)
			{
				num = musicPlaylist.Length - num2;
				if (num < 1)
				{
					num = 1;
				}
			}
		}
		else if (num >= musicPlaylist.Length)
		{
			return -1;
		}
		for (int i = 0; i < num; i++)
		{
			hashSet_Flash.Add(_playlistPlayed[_playlistPlayed.Count - 1 - i]);
		}
		List<int> list = new List<int>();
		for (int j = 0; j < musicPlaylist.Length; j++)
		{
			if (!hashSet_Flash.Contains(j))
			{
				list.Add(j);
			}
		}
		return list[Random.Range(0, list.Count)];
	}

	private int _GetNextMusicTrackInOrder()
	{
		if (_playlistPlayed.Count == 0)
		{
			return 0;
		}
		int num = _playlistPlayed[_playlistPlayed.Count - 1] + 1;
		if (num >= musicPlaylist.Length)
		{
			if (!loopPlaylist)
			{
				return -1;
			}
			num = 0;
		}
		return num;
	}

	private int _GetPreviousMusicTrackInOrder()
	{
		if (_playlistPlayed.Count < 2)
		{
			if (loopPlaylist)
			{
				return musicPlaylist.Length - 1;
			}
			return -1;
		}
		int num = _playlistPlayed[_playlistPlayed.Count - 1] - 1;
		_RemoveLastPlayedOnList();
		_RemoveLastPlayedOnList();
		if (num < 0)
		{
			if (!loopPlaylist)
			{
				return -1;
			}
			num = musicPlaylist.Length - 1;
		}
		return num;
	}

	protected AudioObject _Play(string audioID, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject)
	{
		if (_audioDisabled)
		{
			return null;
		}
		AudioItem audioItem = _GetAudioItem(audioID);
		if (audioItem == null)
		{
			Debug.LogWarning("Audio item with name '" + audioID + "' does not exist");
			return null;
		}
		if (audioItem._lastPlayedTime > 0.0 && systemTime < audioItem._lastPlayedTime + (double)audioItem.MinTimeBetweenPlayCalls)
		{
			return null;
		}
		if (audioItem.MaxInstanceCount > 0)
		{
			AudioObject[] playingAudioObjects = GetPlayingAudioObjects(audioID);
			if (playingAudioObjects.Length >= audioItem.MaxInstanceCount)
			{
				AudioObject audioObject = null;
				for (int i = 0; i < playingAudioObjects.Length; i++)
				{
					if (!playingAudioObjects[i].isFadingOut && (audioObject == null || playingAudioObjects[i].startedPlayingAtTime < audioObject.startedPlayingAtTime))
					{
						audioObject = playingAudioObjects[i];
					}
				}
				if (audioObject != null)
				{
					audioObject.Stop(0.2f);
				}
			}
		}
		return PlayAudioItem(audioItem, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject);
	}

	public AudioObject PlayAudioItem(AudioItem sndItem, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject)
	{
		AudioObject audioObject = null;
		sndItem._lastPlayedTime = systemTime;
		AudioSubItem[] array = _ChooseSubItems(sndItem);
		if (array == null)
		{
			return null;
		}
		AudioSubItem[] array2 = array;
		foreach (AudioSubItem audioSubItem in array2)
		{
			if (audioSubItem != null)
			{
				AudioObject audioObject2 = PlayAudioSubItem(audioSubItem, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject);
				if ((bool)audioObject2)
				{
					audioObject = audioObject2;
					audioObject.audioID = sndItem.Name;
				}
			}
		}
		return audioObject;
	}

	protected AudioCategory _GetCategory(string name)
	{
		AudioCategory[] audioCategories = AudioCategories;
		foreach (AudioCategory audioCategory in audioCategories)
		{
			if (audioCategory.Name == name)
			{
				return audioCategory;
			}
		}
		return null;
	}

	private void Update()
	{
		_UpdateSystemTime();
	}

	private static void _UpdateSystemTime()
	{
		_systemTime = SystemTime.timeSinceLaunch;
	}

	protected override void Awake()
	{
		base.Awake();
	}

	private void AwakeSingleton()
	{
		_UpdateSystemTime();
		if (Persistent)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		if (AudioObjectPrefab == null)
		{
			Debug.LogError("No AudioObject prefab specified in AudioController.");
		}
		else
		{
			_ValidateAudioObjectPrefab(AudioObjectPrefab);
			ObjectPoolController.Preload(AudioObjectPrefab);
			ObjectPoolController.SetAsAvailable(AudioObjectPrefab);
		}
		_ValidateCategories();
		if (_playlistPlayed == null)
		{
			_playlistPlayed = new List<int>();
			_isPlaylistPlaying = false;
		}
	}

	protected void _ValidateCategories()
	{
		if (!_categoriesValidated)
		{
			InitializeAudioItems();
			_categoriesValidated = true;
		}
	}

	protected void _InvalidateCategories()
	{
		_categoriesValidated = false;
	}

	public void InitializeAudioItems()
	{
		_audioItems = new Dictionary<string, AudioItem>();
		AudioCategory[] audioCategories = AudioCategories;
		foreach (AudioCategory audioCategory in audioCategories)
		{
			audioCategory._AnalyseAudioItems(_audioItems);
			if ((bool)audioCategory.AudioObjectPrefab)
			{
				_ValidateAudioObjectPrefab(audioCategory.AudioObjectPrefab);
			}
		}
	}

	protected static AudioSubItem[] _ChooseSubItems(AudioItem audioItem)
	{
		return _ChooseSubItems(audioItem, audioItem.SubItemPickMode);
	}

	protected static AudioSubItem[] _ChooseSubItems(AudioItem audioItem, AudioPickSubItemMode pickMode)
	{
		if (audioItem.subItems == null)
		{
			return null;
		}
		int num = audioItem.subItems.Length;
		if (num == 0)
		{
			return null;
		}
		int num2 = 0;
		if (num > 1)
		{
			switch (pickMode)
			{
			case AudioPickSubItemMode.Disabled:
				return null;
			case AudioPickSubItemMode.Sequence:
				num2 = (audioItem._lastChosen + 1) % num;
				break;
			case AudioPickSubItemMode.SequenceWithRandomStart:
				num2 = ((audioItem._lastChosen != -1) ? ((audioItem._lastChosen + 1) % num) : Random.Range(0, num));
				break;
			case AudioPickSubItemMode.Random:
				num2 = _ChooseRandomSubitem(audioItem, true);
				break;
			case AudioPickSubItemMode.RandomNotSameTwice:
				num2 = _ChooseRandomSubitem(audioItem, false);
				break;
			case AudioPickSubItemMode.AllSimultaneously:
			{
				AudioSubItem[] array = new AudioSubItem[num];
				Array.Copy(audioItem.subItems, array, num);
				return array;
			}
			case AudioPickSubItemMode.TwoSimultaneously:
				return new AudioSubItem[2]
				{
					_ChooseSubItems(audioItem, AudioPickSubItemMode.RandomNotSameTwice)[0],
					_ChooseSubItems(audioItem, AudioPickSubItemMode.RandomNotSameTwice)[0]
				};
			}
		}
		audioItem._lastChosen = num2;
		return new AudioSubItem[1] { audioItem.subItems[num2] };
	}

	private static int _ChooseRandomSubitem(AudioItem audioItem, bool allowSameElementTwiceInRow)
	{
		int num = audioItem.subItems.Length;
		int result = 0;
		float num2 = 0f;
		float max;
		if (!allowSameElementTwiceInRow)
		{
			if (audioItem._lastChosen >= 0)
			{
				num2 = audioItem.subItems[audioItem._lastChosen]._SummedProbability;
				if (audioItem._lastChosen >= 1)
				{
					num2 -= audioItem.subItems[audioItem._lastChosen - 1]._SummedProbability;
				}
			}
			else
			{
				num2 = 0f;
			}
			max = 1f - num2;
		}
		else
		{
			max = 1f;
		}
		float num3 = Random.Range(0f, max);
		int i;
		for (i = 0; i < num - 1; i++)
		{
			float num4 = audioItem.subItems[i]._SummedProbability;
			if (!allowSameElementTwiceInRow)
			{
				if (i == audioItem._lastChosen)
				{
					continue;
				}
				if (i > audioItem._lastChosen)
				{
					num4 -= num2;
				}
			}
			if (num4 > num3)
			{
				result = i;
				break;
			}
		}
		if (i == num - 1)
		{
			result = num - 1;
		}
		return result;
	}

	public AudioObject PlayAudioSubItem(AudioSubItem subItem, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject)
	{
		AudioItem item = subItem.item;
		AudioSubItemType subItemType = subItem.SubItemType;
		if (subItemType != AudioSubItemType.Clip && subItemType == AudioSubItemType.Item)
		{
			if (subItem.ItemModeAudioID.Length == 0)
			{
				Debug.LogWarning("No item specified in audio sub-item with ITEM mode (audio item: '" + item.Name + "')");
				return null;
			}
			return _Play(subItem.ItemModeAudioID, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject);
		}
		if (subItem.Clip == null)
		{
			return null;
		}
		AudioCategory category = item.category;
		float num = subItem.Volume * item.Volume * volume;
		if (subItem.RandomVolume != 0f)
		{
			num += Random.Range(0f - subItem.RandomVolume, subItem.RandomVolume);
			num = Mathf.Clamp01(num);
		}
		float num2 = num * category.Volume;
		if (!PlayWithZeroVolume && (num2 <= 0f || Volume <= 0f))
		{
			return null;
		}
		GameObject gameObject = ((!(category.AudioObjectPrefab != null)) ? AudioObjectPrefab : category.AudioObjectPrefab);
		if (playWithoutAudioObject)
		{
			gameObject.audio.PlayOneShot(subItem.Clip, AudioObject.TransformVolume(num2));
			return null;
		}
		GameObject gameObject2;
		if (item.DestroyOnLoad)
		{
			gameObject2 = ((!UsePooledAudioObjects) ? ObjectPoolController.InstantiateWithoutPool(gameObject, worldPosition, Quaternion.identity) : ObjectPoolController.Instantiate(gameObject, worldPosition, Quaternion.identity));
		}
		else
		{
			gameObject2 = ObjectPoolController.InstantiateWithoutPool(gameObject, worldPosition, Quaternion.identity);
			UnityEngine.Object.DontDestroyOnLoad(gameObject2);
		}
		if (gameObject2 != null)
		{
			if ((bool)parentObj)
			{
				gameObject2.transform.parent = parentObj;
			}
			AudioObject component = gameObject2.gameObject.GetComponent<AudioObject>();
			component._stopClipAtTime = subItem.ClipStopTime;
			component._startClipAtTime = subItem.ClipStartTime;
			component.audio.clip = subItem.Clip;
			component.audio.pitch = AudioObject.TransformPitch(subItem.PitchShift);
			component.audio.pan = subItem.Pan2D;
			if (subItem.RandomStartPosition)
			{
				startTime = Random.Range(0f, component.clipLength);
			}
			component.audio.time = startTime + subItem.ClipStartTime;
			component.audio.loop = item.Loop;
			component._volumeExcludingCategory = num;
			component.category = category;
			component.subItem = subItem;
			component._ApplyVolume();
			if (subItem.RandomPitch != 0f)
			{
				component.audio.pitch *= AudioObject.TransformPitch(Random.Range(0f - subItem.RandomPitch, subItem.RandomPitch));
			}
			if (subItem.RandomDelay > 0f)
			{
				delay += Random.Range(0f, subItem.RandomDelay);
			}
			gameObject2.name = "AudioObject:" + component.audio.clip.name;
			component.Play(delay + subItem.Delay + item.Delay);
			if (subItem.FadeIn > 0f)
			{
				component.FadeIn(subItem.FadeIn);
			}
			return component;
		}
		return null;
	}

	internal void _NotifyPlaylistTrackCompleteleyPlayed(AudioObject audioObject)
	{
		audioObject._isCurrentPlaylistTrack = false;
		if (IsPlaylistPlaying() && _currentMusic == audioObject && _PlayNextMusicOnPlaylist(delayBetweenPlaylistTracks) == null)
		{
			_isPlaylistPlaying = false;
		}
	}

	private void _ValidateAudioObjectPrefab(GameObject audioPrefab)
	{
		if (UsePooledAudioObjects && audioPrefab.GetComponent<PoolableObject>() == null)
		{
			Debug.LogWarning("AudioObject prefab does not have the PoolableObject component. Pooling will not work.");
		}
		if (audioPrefab.GetComponent<AudioObject>() == null)
		{
			Debug.LogError("AudioObject prefab must have the AudioObject script component!");
		}
	}
}
