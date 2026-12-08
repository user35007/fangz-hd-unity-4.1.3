using System;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// Reads the mouse buttons in ways Unity 4.5 misses. Some laptop touchpads report
/// their buttons as synthesized clicks that never show up in Unity's mouse state
/// or in GetAsyncKeyState, but do arrive as normal window messages. This hooks the
/// player window's message proc to see them, and keeps GetAsyncKeyState as a
/// second opinion for real mice.
/// </summary>
public static class DesktopMouse
{
	private const int VK_LBUTTON = 0x01;

	private const int VK_RBUTTON = 0x02;

	private const int VK_MBUTTON = 0x04;

	private const int VK_XBUTTON1 = 0x05;

	private const int VK_XBUTTON2 = 0x06;

	private const int WM_KILLFOCUS = 0x0008;

	private const int WM_LBUTTONDOWN = 0x0201;

	private const int WM_LBUTTONUP = 0x0202;

	private const int WM_RBUTTONDOWN = 0x0204;

	private const int WM_RBUTTONUP = 0x0205;

	private const int GWL_WNDPROC = -4;

	private static bool sAvailable = true;

	private static int sLastFrame = -1;

	private static bool sVkLeft;

	private static bool sVkRight;

	private static bool sMsgLeft;

	private static bool sMsgRight;

	private static bool sLastAnyRaw;

	private static int sLeftClicks;

	private static int sRightClicks;

	private static WndProcDelegate sWndProc;

	private static IntPtr sOldWndProc;

	private static IntPtr sOurProc;

	private static IntPtr sHwnd;

	private static bool sHookFailed;

	public static bool HookActive
	{
		get
		{
			EnsureHook();
			return sOldWndProc != IntPtr.Zero;
		}
	}

	public static bool LeftHeld
	{
		get
		{
			Refresh();
			return sMsgLeft || sVkLeft;
		}
	}

	public static bool RightHeld
	{
		get
		{
			Refresh();
			return sMsgRight || sVkRight;
		}
	}

	/// <summary>Left button downs seen since the last call (window messages).</summary>
	public static int TakeLeftClicks()
	{
		Refresh();
		int clicks = sLeftClicks;
		sLeftClicks = 0;
		return clicks;
	}

	/// <summary>Right button downs seen since the last call (window messages).</summary>
	public static int TakeRightClicks()
	{
		Refresh();
		int clicks = sRightClicks;
		sRightClicks = 0;
		return clicks;
	}

	private static void Refresh()
	{
		EnsureHook();
		if (sLastFrame == Time.frameCount)
		{
			return;
		}
		sLastFrame = Time.frameCount;
		VerifyHook();
		if (!sAvailable)
		{
			return;
		}
		try
		{
			bool rawLeft = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
			bool rawRight = (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;
			bool rawMiddle = (GetAsyncKeyState(VK_MBUTTON) & 0x8000) != 0;
			bool rawX1 = (GetAsyncKeyState(VK_XBUTTON1) & 0x8000) != 0;
			bool rawX2 = (GetAsyncKeyState(VK_XBUTTON2) & 0x8000) != 0;
			bool anyRaw = rawLeft || rawRight || rawMiddle || rawX1 || rawX2;
			if (UICamera.padDiagnostics && anyRaw != sLastAnyRaw)
			{
				sLastAnyRaw = anyRaw;
				Debug.Log("RAWMOUSE L=" + rawLeft + " R=" + rawRight + " M=" + rawMiddle + " X1=" + rawX1 + " X2=" + rawX2 + " hook=" + (sOldWndProc != IntPtr.Zero) + " " + DescribeForeground());
			}
			if (!IsOwnWindowForeground())
			{
				sVkLeft = false;
				sVkRight = false;
				return;
			}
			sVkLeft = rawLeft;
			sVkRight = rawRight;
		}
		catch (Exception)
		{
			sAvailable = false;
		}
	}

	private static void EnsureHook()
	{
		if (sOldWndProc != IntPtr.Zero || sHookFailed || !sAvailable)
		{
			return;
		}
		try
		{
			IntPtr window = GetActiveWindow();
			if (window == IntPtr.Zero)
			{
				window = GetForegroundWindow();
				if (window == IntPtr.Zero || !IsOwnWindow(window))
				{
					return;
				}
			}
			sWndProc = HookedWndProc;
			IntPtr functionPointer = Marshal.GetFunctionPointerForDelegate(sWndProc);
			IntPtr previous = SetWindowLongPtr(window, GWL_WNDPROC, functionPointer);
			if (previous == IntPtr.Zero)
			{
				sWndProc = null;
				sHookFailed = true;
				if (UICamera.padDiagnostics)
				{
					Debug.Log("HOOK failed to subclass the window");
				}
				return;
			}
			sOldWndProc = previous;
			sOurProc = functionPointer;
			sHwnd = window;
			if (UICamera.padDiagnostics)
			{
				Debug.Log("HOOK installed on hwnd=" + window.ToInt64());
			}
		}
		catch (Exception exception)
		{
			sWndProc = null;
			sHookFailed = true;
			if (UICamera.padDiagnostics)
			{
				Debug.Log("HOOK exception " + exception.Message);
			}
		}
	}

	private static void VerifyHook()
	{
		if (sOldWndProc == IntPtr.Zero || Time.frameCount % 120 != 0)
		{
			return;
		}
		IntPtr current = GetWindowLongPtr(sHwnd, GWL_WNDPROC);
		if (current == IntPtr.Zero || current == sOurProc)
		{
			return;
		}
		// Someone (Unity or an overlay) refreshed the proc; chain to the new one.
		IntPtr previous = SetWindowLongPtr(sHwnd, GWL_WNDPROC, sOurProc);
		if (previous != IntPtr.Zero)
		{
			sOldWndProc = previous;
			if (UICamera.padDiagnostics)
			{
				Debug.Log("HOOK reinstalled");
			}
		}
	}

	private static IntPtr HookedWndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
	{
		try
		{
			switch (msg)
			{
			case WM_LBUTTONDOWN:
				sMsgLeft = true;
				sLeftClicks++;
				if (UICamera.padDiagnostics)
				{
					Debug.Log("MSG left down");
				}
				break;
			case WM_LBUTTONUP:
				sMsgLeft = false;
				break;
			case WM_RBUTTONDOWN:
				sMsgRight = true;
				sRightClicks++;
				break;
			case WM_RBUTTONUP:
				sMsgRight = false;
				break;
			case WM_KILLFOCUS:
				sMsgLeft = false;
				sMsgRight = false;
				sVkLeft = false;
				sVkRight = false;
				break;
			}
		}
		catch (Exception)
		{
		}
		return CallWindowProc(sOldWndProc, hWnd, msg, wParam, lParam);
	}

	private static bool IsOwnWindowForeground()
	{
		return IsOwnWindow(GetForegroundWindow());
	}

	private static bool IsOwnWindow(IntPtr window)
	{
		if (window == IntPtr.Zero)
		{
			return false;
		}
		int processId;
		GetWindowThreadProcessId(window, out processId);
		return processId == System.Diagnostics.Process.GetCurrentProcess().Id;
	}

	private static string DescribeForeground()
	{
		IntPtr foregroundWindow = GetForegroundWindow();
		int processId;
		GetWindowThreadProcessId(foregroundWindow, out processId);
		return "hwnd=" + foregroundWindow.ToInt64() + " pid=" + processId + " mine=" + System.Diagnostics.Process.GetCurrentProcess().Id;
	}

	private static IntPtr SetWindowLongPtr(IntPtr hWnd, int index, IntPtr value)
	{
		if (IntPtr.Size == 8)
		{
			return SetWindowLongPtr64(hWnd, index, value);
		}
		return SetWindowLong32(hWnd, index, value);
	}

	private static IntPtr GetWindowLongPtr(IntPtr hWnd, int index)
	{
		if (IntPtr.Size == 8)
		{
			return GetWindowLongPtr64(hWnd, index);
		}
		return GetWindowLong32(hWnd, index);
	}

	private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern IntPtr GetActiveWindow();

	[DllImport("user32.dll")]
	private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int processId);

	[DllImport("user32.dll", EntryPoint = "CallWindowProcW")]
	private static extern IntPtr CallWindowProc(IntPtr previous, IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
	private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int index, IntPtr value);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
	private static extern IntPtr SetWindowLong32(IntPtr hWnd, int index, IntPtr value);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
	private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int index);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
	private static extern IntPtr GetWindowLong32(IntPtr hWnd, int index);
}
