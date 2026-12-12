using System.Collections.Generic;
using UnityEngine;

// The display rows on the DESKTOP page. The engine applies whatever was on the
// command line before any managed code runs, so the saved choice is pushed again
// once a scene is up; that keeps a windowed size or a frame cap across restarts
// without touching the exe. Values live in PlayerPrefs under plain keys, the
// same way AudioLevels keeps its two dials.
public static class DesktopVideo
{
	private const string FullscreenKey = "fz.video.fullscreen";

	private const string WidthKey = "fz.video.width";

	private const string HeightKey = "fz.video.height";

	private const string VsyncKey = "fz.video.vsync";

	private const string CapKey = "fz.video.cap";

	private static bool mLoaded;

	private static bool mHasFullscreen;

	private static bool mHasMode;

	private static bool mFullscreen;

	private static int mWidth = 1920;

	private static int mHeight = 1080;

	private static bool mVsync;

	private static int mCap = 60;

	private static Vector2[] mModes;

	public static bool Fullscreen
	{
		get
		{
			EnsureLoaded();
			return mFullscreen;
		}
	}

	public static int Width
	{
		get
		{
			EnsureLoaded();
			return mWidth;
		}
	}

	public static int Height
	{
		get
		{
			EnsureLoaded();
			return mHeight;
		}
	}

	public static bool Vsync
	{
		get
		{
			EnsureLoaded();
			return mVsync;
		}
	}

	// 0 means "no cap"; the engine wants -1 for that.
	public static int Cap
	{
		get
		{
			EnsureLoaded();
			return mCap;
		}
	}

	public static void EnsureLoaded()
	{
		if (mLoaded)
		{
			return;
		}
		mLoaded = true;
		mHasMode = PlayerPrefs.HasKey(WidthKey) && PlayerPrefs.HasKey(HeightKey);
		mHasFullscreen = PlayerPrefs.HasKey(FullscreenKey);
		if (mHasMode)
		{
			mWidth = PlayerPrefs.GetInt(WidthKey, mWidth);
			mHeight = PlayerPrefs.GetInt(HeightKey, mHeight);
		}
		mFullscreen = mHasFullscreen ? (PlayerPrefs.GetInt(FullscreenKey, 1) != 0) : Screen.fullScreen;
		mVsync = PlayerPrefs.GetInt(VsyncKey, QualitySettings.vSyncCount > 0 ? 1 : 0) != 0;
		mCap = PlayerPrefs.GetInt(CapKey, 60);
	}

	public static void SetFullscreen(bool on)
	{
		EnsureLoaded();
		mHasFullscreen = true;
		mFullscreen = on;
		PlayerPrefs.SetInt(FullscreenKey, on ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static void SetMode(int width, int height)
	{
		EnsureLoaded();
		mHasMode = true;
		mWidth = width;
		mHeight = height;
		PlayerPrefs.SetInt(WidthKey, width);
		PlayerPrefs.SetInt(HeightKey, height);
		PlayerPrefs.Save();
	}

	public static void SetVsync(bool on)
	{
		EnsureLoaded();
		mVsync = on;
		PlayerPrefs.SetInt(VsyncKey, on ? 1 : 0);
		PlayerPrefs.Save();
		QualitySettings.vSyncCount = on ? 1 : 0;
		Debug.Log("[Desktop] vsync " + (on ? "on" : "off"));
	}

	public static void SetCap(int cap)
	{
		EnsureLoaded();
		mCap = (cap < 0) ? 0 : cap;
		PlayerPrefs.SetInt(CapKey, mCap);
		PlayerPrefs.Save();
		ApplyFrameRate();
		Debug.Log("[Desktop] cap " + ((mCap > 0) ? (mCap + " fps") : "unlimited"));
	}

	// The distinct sizes the monitor offers, smallest first. Very small modes
	// are left off: the options wall and the traced lettering need the room.
	public static Vector2[] Modes()
	{
		EnsureLoaded();
		if (mModes != null)
		{
			return mModes;
		}
		Resolution[] all = Screen.resolutions;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < all.Length; i++)
		{
			int w = all[i].width;
			int h = all[i].height;
			if (w < 1024 || h < 720)
			{
				continue;
			}
			Vector2 mode = new Vector2(w, h);
			if (!list.Contains(mode))
			{
				list.Add(mode);
			}
		}
		Vector2 current = new Vector2(mWidth, mHeight);
		if (!list.Contains(current))
		{
			list.Add(current);
		}
		list.Sort(delegate(Vector2 a, Vector2 b)
		{
			int area = (int)(a.x * a.y) - (int)(b.x * b.y);
			if (area != 0)
			{
				return area;
			}
			return (int)(a.x - b.x);
		});
		mModes = list.ToArray();
		return mModes;
	}

	// Pushes the saved mode, the vsync row and the frame cap at the engine. It
	// is called once per scene, and only touches the screen when the values
	// actually differ, so normal play never re-executes SetResolution.
	public static void ApplyIfNeeded()
	{
		EnsureLoaded();
		// Until the player touches a row, the engine's own mode is the truth.
		// The saved values are only pushed once at least one of them exists, so
		// a fresh install is never forced into a resolution chosen for it.
		if (!mHasFullscreen)
		{
			mFullscreen = Screen.fullScreen;
		}
		if (!mHasMode)
		{
			mWidth = Screen.width;
			mHeight = Screen.height;
		}
		if (mHasFullscreen || mHasMode)
		{
			if (Screen.fullScreen != mFullscreen || Screen.width != mWidth || Screen.height != mHeight)
			{
				Screen.SetResolution(mWidth, mHeight, mFullscreen);
				Debug.Log("[Desktop] " + mWidth + "x" + mHeight + (mFullscreen ? " fullscreen" : " windowed"));
			}
		}
		int wantVsync = mVsync ? 1 : 0;
		if (QualitySettings.vSyncCount != wantVsync)
		{
			QualitySettings.vSyncCount = wantVsync;
		}
		ApplyFrameRate();
	}

	// Three places in the game used to hard-code 60 frames; they call this
	// instead so the page's cap survives a scene load. The default stays 60.
	public static void ApplyFrameRate()
	{
		EnsureLoaded();
		Application.targetFrameRate = (mCap > 0) ? mCap : -1;
	}
}
