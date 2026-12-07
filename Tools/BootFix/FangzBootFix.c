// FangzBootFix - keeps the player's small startup window from ever being seen.
//
// Unity 4.5 creates a 320x240 window, shows it, and only afterwards resizes it
// to the configured resolution. Until the first Direct3D frame is composited
// that small window is an empty white rectangle, so a white box flashes while
// the game boots. The exe's entry point is patched (see Assets/Editor/BootFix.cs)
// to load this DLL before any engine code runs.
//
// The watcher thread finds the window as soon as it is created (it is created
// hidden), subclasses it, and:
//   * drops SWP_SHOWWINDOW from WM_WINDOWPOSCHANGING while it is still small,
//   * hides it synchronously if it is shown anyway,
//   * paints its background black instead of white,
//   * restores the original window procedure once it reaches the real size.
// A 1 ms poller runs alongside as a fallback.
//
// Set FZ_BOOTFIX_LOG=1 to get %TEMP%\FangzBootFix.log for load-order checks.

#include <windows.h>
#include <mmsystem.h>
#include <stdarg.h>
#include <stdio.h>

#pragma comment(lib, "winmm.lib")

#define SMALL_WIDTH 1000
#define SMALL_HEIGHT 700

static FILE *g_log;
static DWORD g_start;

static void LogOpen(void)
{
    char path[MAX_PATH];
    char value[8];
    DWORD n;

    if (GetEnvironmentVariableA("FZ_BOOTFIX_LOG", value, sizeof(value)) == 0)
        return;
    n = GetTempPathA(MAX_PATH, path);
    if (n == 0 || n >= MAX_PATH)
        return;
    lstrcpyA(path + n, "FangzBootFix.log");
    g_log = fopen(path, "a");
}

static void Log(const char *fmt, ...)
{
    va_list args;
    if (g_log == NULL)
        return;
    fprintf(g_log, "%5lu ms  ", GetTickCount() - g_start);
    va_start(args, fmt);
    vfprintf(g_log, fmt, args);
    va_end(args);
    fputc('\n', g_log);
    fflush(g_log);
}

static int IsSmall(HWND hwnd)
{
    RECT rc;
    GetClientRect(hwnd, &rc);
    return rc.right < SMALL_WIDTH || rc.bottom < SMALL_HEIGHT;
}

struct Search
{
    DWORD pid;
    HWND result;
};

static BOOL CALLBACK FindProc(HWND hwnd, LPARAM param)
{
    struct Search *search = (struct Search *)param;
    DWORD owner = 0;
    char cls[64];

    GetWindowThreadProcessId(hwnd, &owner);
    if (owner != search->pid)
        return TRUE;
    if (GetClassNameA(hwnd, cls, sizeof(cls)) == 0)
        return TRUE;
    if (lstrcmpA(cls, "UnityWndClass") != 0)
        return TRUE;
    if (GetWindow(hwnd, GW_OWNER) != NULL)
        return TRUE;

    search->result = hwnd;
    return FALSE;
}

static HWND FindPlayerWindow(DWORD pid)
{
    struct Search search;
    search.pid = pid;
    search.result = NULL;
    EnumWindows(FindProc, (LPARAM)&search);
    return search.result;
}

static WNDPROC g_originalProc;
static int g_hiding;
static int g_done;

static LRESULT CALLBACK SubclassProc(HWND hwnd, UINT msg, WPARAM wParam,
                                     LPARAM lParam)
{
    switch (msg)
    {
    case WM_WINDOWPOSCHANGING:
    {
        WINDOWPOS *pos = (WINDOWPOS *)lParam;
        if ((pos->flags & SWP_SHOWWINDOW) != 0)
        {
            int width = (pos->flags & SWP_NOSIZE) ? -1 : pos->cx;
            int height = (pos->flags & SWP_NOSIZE) ? -1 : pos->cy;
            if (width < 0 || height < 0)
            {
                RECT rc;
                GetClientRect(hwnd, &rc);
                if (width < 0)
                    width = rc.right;
                if (height < 0)
                    height = rc.bottom;
            }
            if (width < SMALL_WIDTH || height < SMALL_HEIGHT)
            {
                pos->flags &= ~SWP_SHOWWINDOW;
                Log("blocked show at %dx%d", width, height);
            }
        }
        break;
    }

    case WM_SHOWWINDOW:
        if (wParam != 0 && !g_hiding && IsSmall(hwnd))
        {
            g_hiding = 1;
            Log("window shown small, hiding");
            ShowWindow(hwnd, SW_HIDE);
            g_hiding = 0;
            return 0;
        }
        break;

    case WM_ERASEBKGND:
    {
        RECT rc;
        HBRUSH brush;
        GetClientRect(hwnd, &rc);
        brush = (HBRUSH)GetStockObject(BLACK_BRUSH);
        FillRect((HDC)wParam, &rc, brush);
        return 1;
    }

    case WM_WINDOWPOSCHANGED:
    case WM_SIZE:
        if (!g_done && g_originalProc != NULL && !IsSmall(hwnd))
        {
            Log("window at full size, removing subclass");
            g_done = 1;
            SetWindowLongPtrW(hwnd, GWLP_WNDPROC, (LONG_PTR)g_originalProc);
            // The engine's show was suppressed while the window was small;
            // show it now that it has its real size so the frame that is
            // already being rendered appears straight away.
            if (!IsWindowVisible(hwnd))
            {
                g_hiding = 1;
                ShowWindow(hwnd, SW_SHOW);
                g_hiding = 0;
                Log("showing full-size window");
            }
        }
        break;
    }

    return CallWindowProcW(g_originalProc, hwnd, msg, wParam, lParam);
}

static DWORD WINAPI Watch(LPVOID unused)
{
    DWORD pid = GetCurrentProcessId();
    HWND hwnd = NULL;
    DWORD start = GetTickCount();
    unsigned long hidden = 0;

    (void)unused;

    // The window is created a few hundred milliseconds after the engine
    // starts; it stays hidden until the engine has a D3D device.
    for (int i = 0; i < 20000 && hwnd == NULL; ++i)
    {
        hwnd = FindPlayerWindow(pid);
        if (hwnd == NULL)
            Sleep(1);
    }
    if (hwnd == NULL)
    {
        Log("no player window found");
        return 0;
    }

    Log("window found, installing subclass");
    SetClassLongPtrW(hwnd, GCLP_HBRBACKGROUND,
                     (LONG_PTR)GetStockObject(BLACK_BRUSH));
    g_originalProc = (WNDPROC)SetWindowLongPtrW(hwnd, GWLP_WNDPROC,
                                               (LONG_PTR)SubclassProc);
    if (g_originalProc == NULL)
        Log("SetWindowLongPtr(GWLP_WNDPROC) failed");
    if (g_log != NULL)
        Log("hbrBackground set, original proc %p", g_originalProc);

    // Fallback: also hide it from this thread if it becomes visible anyway.
    for (;;)
    {
        if (g_done)
            break;
        if (IsWindowVisible(hwnd) && IsSmall(hwnd) && !IsIconic(hwnd))
        {
            RECT hr;
            ShowWindow(hwnd, SW_HIDE);
            ++hidden;
            GetClientRect(hwnd, &hr);
            Log("fallback hid small window, client %ldx%ld", hr.right,
                hr.bottom);
        }
        if (GetTickCount() - start > 15000)
            break;
        Sleep(1);
    }

    Log("fallback hid %lu time(s)", hidden);

    // Never leave the game invisible if the resize never arrived.
    if (!g_done && hwnd != NULL && !IsWindowVisible(hwnd) && !IsIconic(hwnd))
    {
        ShowWindow(hwnd, SW_SHOW);
        Log("gave up waiting for full size, window shown");
    }
    return 0;
}

BOOL APIENTRY DllMain(HMODULE module, DWORD reason, LPVOID reserved)
{
    HANDLE thread;
    (void)reserved;

    if (reason == DLL_PROCESS_ATTACH)
    {
        DisableThreadLibraryCalls(module);
        g_start = GetTickCount();
        timeBeginPeriod(1);
        LogOpen();
        Log("DLL loaded");
        thread = CreateThread(NULL, 0, Watch, NULL, CREATE_SUSPENDED, NULL);
        if (thread != NULL)
        {
            SetThreadPriority(thread, THREAD_PRIORITY_HIGHEST);
            ResumeThread(thread);
            CloseHandle(thread);
        }
    }
    return TRUE;
}

