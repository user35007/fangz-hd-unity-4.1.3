using System;

[Serializable]
public class SoundSet
{
	public string AudioCat;

	public string AudioName;

	public bool Loop;

	public float MinTimeBetweenPlay;

	public float Volume = 1f;

	public AudioPickSubItemMode Mode = AudioPickSubItemMode.Random;

	public AudioFilename[] AudioFilenames;
}
