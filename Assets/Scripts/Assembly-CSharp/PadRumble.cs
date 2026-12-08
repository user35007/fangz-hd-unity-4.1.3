using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Xbox 360 rumble for the desktop build. Unity 4.5 has no pad vibration API,
// so this calls XInput directly (xinput1_3.dll on Windows 7, xinput1_4.dll on
// newer systems). XInput keeps the motor speeds until they are changed, so a
// hit pulses both motors and Player.Update fades them back to zero a fraction
// of a second later. A missing XInput DLL simply means no rumble.
public static class PadRumble
{
	[StructLayout(LayoutKind.Sequential)]
	private struct XInputVibration
	{
		public ushort LeftMotorSpeed;
		public ushort RightMotorSpeed;
	}

	private delegate int XInputSetStateDelegate(int userIndex, ref XInputVibration vibration);

	[DllImport("kernel32", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr LoadLibrary(string fileName);

	[DllImport("kernel32", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr module, string procName);

	private static XInputSetStateDelegate mSetState;

	private static bool mLoaded;

	private static bool mActive;

	private static float mStartTime;

	private static float mDuration;

	private static float mStrength;

	private const int kUserCount = 4;

	private static void Load()
	{
		if (mLoaded)
		{
			return;
		}
		mLoaded = true;
		string[] names = new string[3]
		{
			"xinput1_3.dll",
			"xinput1_4.dll",
			"xinput9_1_0.dll"
		};
		for (int i = 0; i < names.Length; i++)
		{
			IntPtr module = LoadLibrary(names[i]);
			if (module == IntPtr.Zero)
			{
				continue;
			}
			IntPtr proc = GetProcAddress(module, "XInputSetState");
			if (proc == IntPtr.Zero)
			{
				continue;
			}
			mSetState = (XInputSetStateDelegate)Marshal.GetDelegateForFunctionPointer(proc, typeof(XInputSetStateDelegate));
			if (UICamera.padDiagnostics)
			{
				Debug.Log("[Rumble] XInput loaded from " + names[i]);
			}
			return;
		}
		if (UICamera.padDiagnostics)
		{
			Debug.Log("[Rumble] XInput not available");
		}
	}

	// Called when Frank is actually hit. Harder hits buzz slightly longer and
	// stronger, but even the weakest bite is clearly felt.
	public static void Hit(float energy)
	{
		Load();
		if (mSetState == null)
		{
			return;
		}
		mStrength = Mathf.Clamp01(0.45f + energy / 90f);
		mDuration = 0.12f + 0.12f * mStrength;
		mStartTime = Time.realtimeSinceStartup;
		mActive = true;
		Apply(mStrength);
		if (UICamera.padDiagnostics)
		{
			Debug.Log("[Rumble] hit energy=" + energy + " strength=" + mStrength.ToString("F2"));
		}
	}

	// Fades the current pulse out. Driven from Player.Update, which runs every
	// frame on desktop; real time means a paused game cannot leave it buzzing.
	public static void Update()
	{
		if (!mActive)
		{
			return;
		}
		float elapsed = Time.realtimeSinceStartup - mStartTime;
		if (elapsed >= mDuration)
		{
			Stop();
			return;
		}
		Apply(mStrength * (1f - elapsed / mDuration));
	}

	public static void Stop()
	{
		if (!mActive)
		{
			return;
		}
		mActive = false;
		if (mSetState != null)
		{
			Apply(0f);
		}
	}

	private static void Apply(float strength)
	{
		XInputVibration vibration;
		vibration.LeftMotorSpeed = (ushort)Mathf.RoundToInt(Mathf.Clamp01(strength) * 65535f);
		vibration.RightMotorSpeed = (ushort)Mathf.RoundToInt(Mathf.Clamp01(strength * 0.8f) * 65535f);
		for (int i = 0; i < kUserCount; i++)
		{
			mSetState(i, ref vibration);
		}
	}
}
