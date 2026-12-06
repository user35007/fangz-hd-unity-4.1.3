using UnityEngine;

// Shared "menu / back" buttons for the desktop build. The keyboard Escape key
// and the pad's Back/Start buttons trigger the same action. Controller drivers
// report these as different JoystickButton indices, so accept all of the usual
// candidates instead of hard-coding one. L3 is deliberately not included: it is
// easy to click by accident while moving and should not pause the game.
public static class PadMenuButton
{
	public static bool Pressed()
	{
		return Input.GetKeyDown(KeyCode.Escape)
			|| Input.GetKeyDown(KeyCode.JoystickButton6)
			|| Input.GetKeyDown(KeyCode.JoystickButton7);
	}

	// Pause menu only. B is the conventional "back" button on a pad, but
	// everywhere else in this game it is attack or dialog-skip, so it is not a
	// general menu/back button. Resuming from the pause menu is the one place
	// where it does the same thing as Escape/Back/Start.
	public static bool PressedToResume()
	{
		return Pressed() || Input.GetKeyDown(KeyCode.JoystickButton1);
	}
}
