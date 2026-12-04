using System;

[Serializable]
public class AudioItem
{
	public string Name;

	public bool Loop;

	public bool DestroyOnLoad = true;

	public float Volume = 1f;

	public AudioPickSubItemMode SubItemPickMode = AudioPickSubItemMode.RandomNotSameTwice;

	public float MinTimeBetweenPlayCalls = 0.1f;

	public int MaxInstanceCount;

	public float Delay;

	public AudioSubItem[] subItems;

	internal int _lastChosen = -1;

	internal double _lastPlayedTime = -1.0;

	public AudioCategory category { get; private set; }

	private void Awake()
	{
		_lastChosen = -1;
	}

	internal void _Initialize(AudioCategory categ)
	{
		category = categ;
		_NormalizeSubItems();
	}

	private void _NormalizeSubItems()
	{
		float num = 0f;
		int num2 = 0;
		AudioSubItem[] array = subItems;
		foreach (AudioSubItem audioSubItem in array)
		{
			audioSubItem.item = this;
			if (_IsValidSubItem(audioSubItem))
			{
				num += audioSubItem.Probability;
			}
			audioSubItem._subItemID = num2;
			num2++;
		}
		if (num <= 0f)
		{
			return;
		}
		float num3 = 0f;
		AudioSubItem[] array2 = subItems;
		foreach (AudioSubItem audioSubItem2 in array2)
		{
			if (_IsValidSubItem(audioSubItem2))
			{
				num3 = (audioSubItem2._SummedProbability = num3 + audioSubItem2.Probability / num);
			}
		}
	}

	private static bool _IsValidSubItem(AudioSubItem item)
	{
		switch (item.SubItemType)
		{
		case AudioSubItemType.Clip:
			return item.Clip != null;
		case AudioSubItemType.Item:
			return item.ItemModeAudioID != null && item.ItemModeAudioID.Length > 0;
		default:
			return false;
		}
	}
}
