using UnityEngine;

[AddComponentMenu("ClockStone/Audio/AudioObject")]
[RequireComponent(typeof(AudioSource))]
public class AudioObject : RegisteredComponent
{
	public delegate void AudioEventDelegate(AudioObject audioObject);

	private AudioEventDelegate _completelyPlayedDelegate;

	internal float _volumeExcludingCategory = 1f;

	private float _volumeFromFade = 1f;

	private bool _paused;

	private bool _applicationPaused;

	private float _fadeOutTotalTime = -1f;

	private double _fadeOutStartTime = -1.0;

	private float _fadeInTotalTime = -1f;

	private double _fadeInStartTime = -1.0;

	private float _playInitialTime = -1f;

	private bool _destroyIfNotPlaying;

	private AudioController _audioController;

	internal float _stopClipAtTime;

	internal float _startClipAtTime;

	internal bool _isCurrentPlaylistTrack;

	public string audioID { get; internal set; }

	public AudioCategory category { get; internal set; }

	public AudioSubItem subItem { get; internal set; }

	public AudioEventDelegate completelyPlayedDelegate
	{
		get
		{
			return _completelyPlayedDelegate;
		}
		set
		{
			_completelyPlayedDelegate = value;
		}
	}

	public float volume
	{
		get
		{
			return _volumeWithCategory;
		}
		set
		{
			float volumeFromCategory = _volumeFromCategory;
			if (volumeFromCategory > 0f)
			{
				_volumeExcludingCategory = value / volumeFromCategory;
			}
			else
			{
				_volumeExcludingCategory = value;
			}
			_ApplyVolume();
		}
	}

	public float volumeTotal
	{
		get
		{
			float num = _volumeWithCategory * _volumeFromFade;
			if ((bool)_audioController)
			{
				num *= AudioController.GetGlobalVolume();
			}
			return num;
		}
	}

	public float startedPlayingAtTime
	{
		get
		{
			return _playInitialTime;
		}
	}

	public float clipLength
	{
		get
		{
			if (_stopClipAtTime > 0f)
			{
				return _stopClipAtTime - _startClipAtTime;
			}
			if (base.audio.clip != null)
			{
				return base.audio.clip.length - _startClipAtTime;
			}
			return 0f;
		}
	}

	public float audioTime
	{
		get
		{
			return base.audio.time - _startClipAtTime;
		}
		set
		{
			base.audio.time = value + _startClipAtTime;
		}
	}

	public bool isFadingOut
	{
		get
		{
			return _fadeOutTotalTime > 0f;
		}
	}

	public bool isFadingIn
	{
		get
		{
			return _fadeInTotalTime > 0f;
		}
	}

	internal float _volumeFromCategory
	{
		get
		{
			if (category != null)
			{
				return category.Volume;
			}
			return 1f;
		}
	}

	internal float _volumeWithCategory
	{
		get
		{
			return _volumeFromCategory * _volumeExcludingCategory;
		}
	}

	public void FadeIn(float fadeInTime)
	{
		_fadeInTotalTime = fadeInTime;
		_fadeInStartTime = AudioController.systemTime;
		_UpdateFadeVolume();
	}

	public void Play(float delay)
	{
		_PlayInitial(delay);
	}

	public void Play()
	{
		if (_destroyIfNotPlaying)
		{
			base.audio.Play();
			_paused = false;
		}
		else
		{
			_PlayInitial(0f);
		}
	}

	public void Stop()
	{
		base.audio.loop = false;
		Stop(subItem.FadeOut);
	}

	public void Stop(float fadeOutTime)
	{
		base.audio.loop = false;
		if (fadeOutTime > 0f)
		{
			_fadeOutTotalTime = fadeOutTime;
			_fadeOutStartTime = AudioController.systemTime;
		}
		else
		{
			_Stop();
		}
	}

	public void Pause()
	{
		base.audio.Pause();
		_paused = true;
	}

	public bool IsPaused()
	{
		return _paused;
	}

	public bool IsPlaying()
	{
		return base.audio.isPlaying;
	}

	protected override void Awake()
	{
		base.Awake();
		_audioController = SingletonMonoBehaviour<AudioController>.Instance;
		base.audio.playOnAwake = false;
		base.audio.clip = null;
		category = null;
		_completelyPlayedDelegate = null;
		_fadeOutTotalTime = -1f;
		_fadeOutStartTime = -1.0;
		_fadeInTotalTime = -1f;
		_fadeInStartTime = -1.0;
		_playInitialTime = -1f;
		_volumeFromFade = 1f;
		_destroyIfNotPlaying = false;
		_volumeExcludingCategory = 1f;
		_paused = false;
		_applicationPaused = false;
		_isCurrentPlaylistTrack = false;
		_stopClipAtTime = 0f;
		_startClipAtTime = 0f;
	}

	private void _PlayInitial(float delay)
	{
		if (!base.audio.clip)
		{
			Debug.LogError("audio.clip == null in " + base.gameObject.name);
			return;
		}
		ulong num = (ulong)(44100f / (float)base.audio.clip.frequency * delay * (float)base.audio.clip.frequency);
		base.audio.PlayDelayed(delay);
		_playInitialTime = Time.time;
		_destroyIfNotPlaying = true;
		_paused = false;
	}

	private void _Stop()
	{
		_fadeOutTotalTime = -1f;
		_fadeOutStartTime = -1.0;
		base.audio.Stop();
	}

	private void Update()
	{
		if (!_destroyIfNotPlaying)
		{
			return;
		}
		if (!_paused && !_applicationPaused)
		{
			if (!base.audio.isPlaying)
			{
				bool flag;
				if (completelyPlayedDelegate != null)
				{
					completelyPlayedDelegate(this);
					flag = !base.audio.isPlaying;
				}
				else
				{
					flag = true;
				}
				if (_isCurrentPlaylistTrack && (bool)_audioController)
				{
					_audioController._NotifyPlaylistTrackCompleteleyPlayed(this);
				}
				if (flag && !base.audio.loop)
				{
					DestroyAudioObject();
					return;
				}
			}
			else if (!base.audio.loop)
			{
				if (_isCurrentPlaylistTrack && (bool)_audioController && _audioController.crossfadePlaylist && audioTime > clipLength - _audioController.musicCrossFadeTime)
				{
					_audioController._NotifyPlaylistTrackCompleteleyPlayed(this);
				}
				else if (!isFadingOut && audioTime >= clipLength - subItem.FadeOut)
				{
					Stop(subItem.FadeOut);
					return;
				}
			}
		}
		_UpdateFadeVolume();
	}

	private void _UpdateFadeVolume()
	{
		float num = 1f;
		if (isFadingOut)
		{
			num *= 1f - _GetFadeValue((float)(AudioController.systemTime - _fadeOutStartTime), _fadeOutTotalTime);
			if (num == 0f)
			{
				_Stop();
				return;
			}
		}
		if (isFadingIn)
		{
			num *= _GetFadeValue((float)(AudioController.systemTime - _fadeInStartTime), _fadeInTotalTime);
		}
		if (num != _volumeFromFade)
		{
			_volumeFromFade = num;
			_ApplyVolume();
		}
	}

	private float _GetFadeValue(float t, float dt)
	{
		return Mathf.Clamp(t / dt, 0f, 1f);
	}

	private void OnApplicationPause(bool b)
	{
		_applicationPaused = b;
	}

	public void DestroyAudioObject()
	{
		if (base.audio.isPlaying)
		{
			_Stop();
		}
		ObjectPoolController.Destroy(base.gameObject);
		_destroyIfNotPlaying = false;
	}

	public static float TransformVolume(float volume)
	{
		return Mathf.Pow(volume, 1.6f);
	}

	public static float TransformPitch(float pitchSemiTones)
	{
		return Mathf.Pow(2f, pitchSemiTones / 12f);
	}

	public static float InverseTransformPitch(float pitch)
	{
		return Mathf.Log(pitch) / Mathf.Log(2f) * 12f;
	}

	internal void _ApplyVolume()
	{
		float num = TransformVolume(volumeTotal);
		base.audio.volume = num;
	}
}
