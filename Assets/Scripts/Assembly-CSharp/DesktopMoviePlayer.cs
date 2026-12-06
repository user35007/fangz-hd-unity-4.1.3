using System.Collections;
using System.IO;
using UnityEngine;

// Desktop replacement for Handheld.PlayFullScreenMovie. Unity 4.5 can play
// Ogg Theora through WWW.movie on Windows/Mac, so the original intro and
// ending videos are available again (converted from the mobile .m4v files).
public class DesktopMoviePlayer : MonoBehaviour
{
	private MovieTexture mMovie;

	private AudioSource mAudio;

	private bool mSkippable;

	private Texture2D mBlack;

	public static IEnumerator Play(string fileName, bool skippable)
	{
		GameObject gameObject = new GameObject("DesktopMovie");
		DesktopMoviePlayer desktopMoviePlayer = gameObject.AddComponent<DesktopMoviePlayer>();
		desktopMoviePlayer.mSkippable = skippable;
		yield return desktopMoviePlayer.StartCoroutine(desktopMoviePlayer.PlayMovie(fileName));
		Object.Destroy(gameObject);
	}

	private IEnumerator PlayMovie(string fileName)
	{
		string path = Path.Combine(Application.streamingAssetsPath, fileName);
		if (!File.Exists(path))
		{
			Debug.LogWarning("[Movie] missing " + path);
			yield break;
		}
		WWW www = new WWW("file:///" + path.Replace("\\", "/"));
		while (!www.isDone)
		{
			yield return null;
		}
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.LogWarning("[Movie] " + fileName + ": " + www.error);
			www.Dispose();
			yield break;
		}
		mMovie = www.movie;
		if (mMovie == null)
		{
			Debug.LogWarning("[Movie] could not decode " + fileName);
			www.Dispose();
			yield break;
		}
		while (!mMovie.isReadyToPlay)
		{
			yield return null;
		}
		mAudio = base.gameObject.AddComponent<AudioSource>();
		mAudio.playOnAwake = false;
		mAudio.loop = false;
		mAudio.volume = 1f;
		mAudio.ignoreListenerVolume = true;
		if (mMovie.audioClip != null)
		{
			mAudio.clip = mMovie.audioClip;
			mAudio.Play();
		}
		mMovie.loop = false;
		mMovie.Play();
		float started = Time.realtimeSinceStartup;
		yield return null;
		while (!mMovie.isPlaying && Time.realtimeSinceStartup - started < 2f)
		{
			yield return null;
		}
		while (mMovie.isPlaying)
		{
			if (mSkippable && SkipPressed())
			{
				break;
			}
			yield return null;
		}
		mMovie.Stop();
		if (mAudio != null)
		{
			mAudio.Stop();
			mAudio.clip = null;
		}
		Object.Destroy(mMovie);
		mMovie = null;
		www.Dispose();
	}

	private static bool SkipPressed()
	{
		return Input.GetKeyDown(KeyCode.Escape)
			|| Input.GetKeyDown(KeyCode.Return)
			|| Input.GetKeyDown(KeyCode.Space)
			|| Input.GetKeyDown(KeyCode.JoystickButton0)
			|| Input.GetMouseButtonDown(0);
	}

	private void OnGUI()
	{
		if (mMovie == null || !mMovie.isReadyToPlay || Event.current.type != EventType.Repaint)
		{
			return;
		}
		if (mBlack == null)
		{
			mBlack = new Texture2D(1, 1);
			mBlack.SetPixel(0, 0, Color.black);
			mBlack.Apply();
		}
		GUI.depth = -1000;
		GUI.color = Color.white;
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), mBlack);
		float num = (float)mMovie.width / (float)mMovie.height;
		float num2 = (float)Screen.width / (float)Screen.height;
		Rect rect;
		if (num2 > num)
		{
			float height = Screen.height;
			float width = height * num;
			rect = new Rect(((float)Screen.width - width) * 0.5f, 0f, width, height);
		}
		else
		{
			float width2 = Screen.width;
			float height2 = width2 / num;
			rect = new Rect(0f, ((float)Screen.height - height2) * 0.5f, width2, height2);
		}
		GUI.DrawTexture(rect, mMovie);
	}
}
