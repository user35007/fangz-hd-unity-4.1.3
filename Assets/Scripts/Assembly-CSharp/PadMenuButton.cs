using UnityEngine;

// Shared "menu / back" button for the desktop build. The keyboard Escape key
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
}
