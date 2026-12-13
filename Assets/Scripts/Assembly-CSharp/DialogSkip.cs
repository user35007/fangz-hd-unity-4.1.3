using UnityEngine;

// Desktop dialog controls. The game was written for taps: a box advances when
// it is clicked, and the word SKIP in a conversation's corner ends the whole
// conversation. On desktop the attack key (the same remappable key as in
// gameplay, plus the pad's X) now does both: a tap advances exactly like a
// click, and holding it for a moment ends the conversation, which is what SKIP
// does.
//
// Message boxes - the level's objective card - have no SKIP of their own, so
// they only take the tap and are stepped through one page at a time.
//
// A press that was already down when the box appeared is ignored until it is
// released, so attacking as a conversation starts never skips it by accident.
// Pad B still ends a conversation at once through UICamera, and the mouse is
// untouched: clicking the box or the SKIP word keeps working as before.
public static class DialogSkip
{
	private const float kHoldTime = 0.6f;

	private static MonoBehaviour sDialog;

	private static bool sWasHeld;

	private static float sPressedAt = -1f;

	private static bool sSkipped;

	// Called from Player.Update on every frame with no live dialog, so the next
	// box always starts from a fresh press even if a key was released while a
	// box was closed.
	public static void Reset()
	{
		sDialog = null;
		sWasHeld = false;
		sPressedAt = -1f;
		sSkipped = false;
	}

	// Called from Player.Update on every frame of a live dialog or message box.
	public static void Update(MonoBehaviour dialog)
	{
		bool held = KeyBindings.IsHeld(BindAction.Attack);
		if (dialog != sDialog)
		{
			// A new box starts: a key that is already down belongs to the
			// gameplay before it, so wait for a fresh press.
			sDialog = dialog;
			sWasHeld = held;
			sPressedAt = -1f;
			sSkipped = false;
			return;
		}
		if (!held)
		{
			if (sWasHeld && sPressedAt >= 0f && !sSkipped)
			{
				// Released before the hold time: one page, like a click.
				if (UICamera.padDiagnostics)
				{
					Debug.Log("[Dialog] tap advance " + dialog.name);
				}
				Advance(dialog);
			}
			sWasHeld = false;
			sPressedAt = -1f;
			sSkipped = false;
			return;
		}
		if (!sWasHeld)
		{
			sWasHeld = true;
			sPressedAt = Time.realtimeSinceStartup;
			return;
		}
		DialogBox box = dialog as DialogBox;
		if (box != null && sPressedAt >= 0f && !sSkipped && Time.realtimeSinceStartup - sPressedAt >= kHoldTime)
		{
			sSkipped = true;
			if (UICamera.padDiagnostics)
			{
				Debug.Log("[Dialog] hold skip " + dialog.name);
			}
			box.OnSkip(box.gameObject);
		}
	}

	private static void Advance(MonoBehaviour dialog)
	{
		DialogBox box = dialog as DialogBox;
		if (box != null)
		{
			box.OnClick();
			return;
		}
		MessageBox message = dialog as MessageBox;
		if (message != null)
		{
			message.OnClick();
		}
	}
}
