using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class DesktopMouse
{
	private const int VK_LBUTTON = 0x01;

	private const int VK_RBUTTON = 0x02;

	private static bool sAvailable = true;

	private static int sLastFrame = -1;

	private static bool sLeft;

	private static bool sRight;

	public static bool LeftHeld
	{
		get
		{
			Refresh();
			return sLeft;
		}
	}

	public static bool RightHeld
	{
		get
		{
			Refresh();
			return sRight;
		}
	}

	private static void Refresh()
	{
		if (sLastFrame == Time.frameCount)
		{
			return;
		}
		sLastFrame = Time.frameCount;
		sLeft = false;
		sRight = false;
		if (!sAvailable)
		{
			return;
		}
		try
		{
			if (!IsOwnWindowForeground())
			{
				return;
			}
			sLeft = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
			sRight = (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;
		}
		catch (Exception)
		{
			sAvailable = false;
		}
	}

	private static bool IsOwnWindowForeground()
	{
		IntPtr foregroundWindow = GetForegroundWindow();
		if (foregroundWindow == IntPtr.Zero)
		{
			return false;
		}
		int processId;
		GetWindowThreadProcessId(foregroundWindow, out processId);
		return processId == System.Diagnostics.Process.GetCurrentProcess().Id;
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int processId);
}
