using UnityEngine;

// Music and effects levels, kept beside the two on/off checkboxes rather than
// replacing them: the checkboxes are the mute, these are the dials inside it.
// Values live in PlayerPrefs under plain keys so a slider position survives a
// restart, and Apply() is the one place that pushes them at the audio engine.
public static class AudioLevels
{
	private const string MusicKey = "fz.audio.music";

	private const string SfxKey = "fz.audio.sfx";

	private static bool mLoaded;

	private static float mMusic = 1f;

	private static float mSfx = 1f;

	public static float Music
	{
		get
		{
			EnsureLoaded();
			return mMusic;
		}
		set
		{
			EnsureLoaded();
			mMusic = Mathf.Clamp01(value);
			PlayerPrefs.SetFloat(MusicKey, mMusic);
		}
	}

	public static float Sfx
	{
		get
		{
			EnsureLoaded();
			return mSfx;
		}
		set
		{
			EnsureLoaded();
			mSfx = Mathf.Clamp01(value);
			PlayerPrefs.SetFloat(SfxKey, mSfx);
		}
	}

	public static void EnsureLoaded()
	{
		if (mLoaded)
		{
			return;
		}
		mLoaded = true;
		mMusic = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 1f));
		mSfx = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));
	}

	// The categories the game uses for its effects. "Enemies" only exists in
	// some scenes, so a missing category is skipped rather than an error.
	public static void Apply()
	{
		EnsureLoaded();
		DataManager data = DataManager.Instance;
		bool musicOn = data == null || data.MusicOn;
		bool soundOn = data == null || data.SoundOn;
		SetCategory("Level music", musicOn ? mMusic : 0f);
		SetCategory("GUI", soundOn ? mSfx : 0f);
		SetCategory("Weapons", soundOn ? mSfx : 0f);
		SetCategory("Player", soundOn ? mSfx : 0f);
		SetCategory("Enemies", soundOn ? mSfx : 0f);
	}

	private static void SetCategory(string name, float volume)
	{
		AudioCategory category = AudioController.GetCategory(name);
		if (category != null)
		{
			category.Volume = volume;
		}
	}
}
