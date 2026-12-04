using UnityEngine;

public class AudioToolkitDemo : MonoBehaviour
{
	public AudioClip customAudioClip;

	private float musicVolume = 1f;

	private bool musicPaused;

	private bool wasClipAdded;

	private bool wasCategoryAdded;

	private void OnGUI()
	{
		DrawGuiLeftSide();
		DrawGuiRightSide();
		DrawGuiBottom();
	}

	private void DrawGuiLeftSide()
	{
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.normal.textColor = new Color(1f, 1f, 0.5f);
		GUI.Label(new Rect(22f, 10f, 300f, 20f), "ClockStone Audio Toolkit - Demo", gUIStyle);
		int num = 10;
		int num2 = 35;
		int num3 = 200;
		num += 50;
		GUI.Label(new Rect(250f, num, num3, 30f), "Global Volume");
		AudioController.SetGlobalVolume(GUI.HorizontalSlider(new Rect(250f, num + 20, num3, 30f), AudioController.GetGlobalVolume(), 0f, 1f));
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Cross-fade to music track 1"))
		{
			AudioController.PlayMusic("MusicTrack1");
		}
		num += num2;
		GUI.Label(new Rect(250f, num + 10, num3, 30f), "Music Volume");
		float num4 = GUI.HorizontalSlider(new Rect(250f, num + 30, num3, 30f), musicVolume, 0f, 1f);
		if (num4 != musicVolume)
		{
			musicVolume = num4;
			AudioController.SetCategoryVolume("Music", musicVolume);
		}
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Cross-fade to music track 2"))
		{
			AudioController.PlayMusic("MusicTrack2");
		}
		num += num2;
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Stop Music"))
		{
			AudioController.StopMusic(0.3f);
		}
		num += num2;
		bool flag = GUI.Toggle(new Rect(20f, num, num3, 30f), musicPaused, "Pause Music");
		if (flag != musicPaused)
		{
			musicPaused = flag;
			if (musicPaused)
			{
				AudioController.PauseMusic();
			}
			else
			{
				AudioController.UnpauseMusic();
			}
		}
		num += num2;
		num += num2;
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Play Sound with random pitch"))
		{
			AudioController.Play("RandomPitchSound");
		}
		num += num2;
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Play Sound with alternatives"))
		{
			AudioObject audioObject = AudioController.Play("AlternativeSound");
			if (audioObject != null)
			{
				audioObject.completelyPlayedDelegate = OnAudioCompleteleyPlayed;
			}
		}
		num += num2;
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Play Both"))
		{
			AudioObject audioObject2 = AudioController.Play("RandomAndAlternativeSound");
			if (audioObject2 != null)
			{
				audioObject2.completelyPlayedDelegate = OnAudioCompleteleyPlayed;
			}
		}
		num += num2;
		num += num2;
		if (GUI.Button(new Rect(20f, num, num3, 30f), "Play Music Playlist"))
		{
			AudioController.PlayMusicPlaylist();
		}
		num += num2;
		if (AudioController.IsPlaylistPlaying() && GUI.Button(new Rect(20f, num, num3, 30f), "Next Track on Playlist"))
		{
			AudioController.PlayNextMusicOnPlaylist();
		}
		num += 32;
		if (AudioController.IsPlaylistPlaying() && GUI.Button(new Rect(20f, num, num3, 30f), "Previous Track on Playlist"))
		{
			AudioController.PlayPreviousMusicOnPlaylist();
		}
		num += num2;
		SingletonMonoBehaviour<AudioController>.Instance.loopPlaylist = GUI.Toggle(new Rect(20f, num, num3, 30f), SingletonMonoBehaviour<AudioController>.Instance.loopPlaylist, "Loop Playlist");
		num += num2;
		SingletonMonoBehaviour<AudioController>.Instance.shufflePlaylist = GUI.Toggle(new Rect(20f, num, num3, 30f), SingletonMonoBehaviour<AudioController>.Instance.shufflePlaylist, "Shuffle Playlist ");
	}

	private void DrawGuiRightSide()
	{
		int num = 50;
		int num2 = 35;
		int num3 = 300;
		if (!wasCategoryAdded)
		{
			if (customAudioClip != null && GUI.Button(new Rect(Screen.width - (num3 + 20), num, num3, 30f), "Create new category with custom AudioClip"))
			{
				AudioCategory category = AudioController.NewCategory("Custom Category");
				AudioController.AddToCategory(category, customAudioClip, "CustomAudioItem");
				wasClipAdded = true;
				wasCategoryAdded = true;
			}
		}
		else
		{
			if (GUI.Button(new Rect(Screen.width - (num3 + 20), num, num3, 30f), "Play custom AudioClip"))
			{
				AudioController.Play("CustomAudioItem");
			}
			if (wasClipAdded)
			{
				num += num2;
				if (GUI.Button(new Rect(Screen.width - (num3 + 20), num, num3, 30f), "Remove custom AudioClip") && AudioController.RemoveAudioItem("CustomAudioItem"))
				{
					wasClipAdded = false;
				}
			}
		}
		num += num2;
	}

	private void DrawGuiBottom()
	{
		if (GUI.Button(new Rect(Screen.width / 2 - 150, Screen.height - 40, 300f, 30f), "Video tutorial & more info..."))
		{
			Application.OpenURL("http://unity.clockstone.com");
		}
	}

	private void OnAudioCompleteleyPlayed(AudioObject audioObj)
	{
		Debug.Log("Finished playing " + audioObj.audioID + " with clip " + audioObj.audio.clip.name);
	}
}
