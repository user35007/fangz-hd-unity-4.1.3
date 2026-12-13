using System.Collections.Generic;
using UnityEngine;

// Hides the on-screen touch controls (the direction wheel and the attack and
// jump buttons) so they do not cover the artwork on a desktop. The weapon
// selector stays visible.
//
// The control objects themselves stay active: their tags still resolve, the
// pad and keyboard bridges keep working, and the level-0 tutorial can still
// animate them. Only the drawing (widget tint alpha) and the click catcher
// (colliders) are switched off, and the original colours are remembered so the
// DESKTOP page's TOUCH CONTROLS row can bring them back at any time.
//
// Disabling a UIWidget is not enough here: it drops its material without always
// marking the panel dirty, so a static HUD panel can keep drawing the widget's
// last geometry as a ghost. Tinting to zero alpha goes through MarkAsChanged,
// so the vertices are rebuilt transparent.
public static class HudControls
{
	private static readonly string[] kControlTags = { "DirectionWheel", "JumpButton", "AttackButton" };

	// OFF by default; the DESKTOP page's TOUCH CONTROLS row sets it.
	public static bool ShowOnScreenControls;

	// Plain player-prefs key, the same way DesktopVideo keeps its choices.
	private const string kPrefKey = "fz.touchcontrols";

	private static bool mLoaded;

	private static List<HiddenPart> mParts = new List<HiddenPart>();

	private class HiddenPart
	{
		public GameObject Root;

		public List<UIWidget> Widgets = new List<UIWidget>();

		public List<Color> WidgetColors = new List<Color>();

		public List<Renderer> Renderers = new List<Renderer>();

		public List<bool> RendererStates = new List<bool>();

		public List<Collider> Colliders = new List<Collider>();

		public List<bool> ColliderStates = new List<bool>();
	}

	public static void EnsureLoaded()
	{
		if (!mLoaded)
		{
			mLoaded = true;
			ShowOnScreenControls = PlayerPrefs.GetInt(kPrefKey, 0) != 0;
		}
	}

	// The DESKTOP page's TOUCH CONTROLS row: flip the setting, remember it and
	// put the change on screen at once if a level is already running.
	public static void SetShown(bool shown)
	{
		EnsureLoaded();
		ShowOnScreenControls = shown;
		PlayerPrefs.SetInt(kPrefKey, shown ? 1 : 0);
		PlayerPrefs.Save();
		Apply();
	}

	// Called once per level from Player.Awake, after the HUD objects exist.
	public static void Apply()
	{
		EnsureLoaded();
		for (int i = mParts.Count - 1; i >= 0; i--)
		{
			if (mParts[i].Root == null)
			{
				mParts.RemoveAt(i);
			}
		}
		if (mParts.Count == 0)
		{
			for (int j = 0; j < kControlTags.Length; j++)
			{
				GameObject root = GameObject.FindGameObjectWithTag(kControlTags[j]);
				if (root != null)
				{
					mParts.Add(Capture(root));
				}
			}
		}
		for (int k = 0; k < mParts.Count; k++)
		{
			SetHidden(mParts[k], !ShowOnScreenControls);
		}
	}

	private static HiddenPart Capture(GameObject root)
	{
		HiddenPart part = new HiddenPart();
		part.Root = root;
		UIWidget[] widgets = root.GetComponentsInChildren<UIWidget>(true);
		for (int i = 0; i < widgets.Length; i++)
		{
			part.Widgets.Add(widgets[i]);
			part.WidgetColors.Add(widgets[i].color);
		}
		Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
		for (int j = 0; j < renderers.Length; j++)
		{
			part.Renderers.Add(renderers[j]);
			part.RendererStates.Add(renderers[j].enabled);
		}
		Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
		for (int k = 0; k < colliders.Length; k++)
		{
			part.Colliders.Add(colliders[k]);
			part.ColliderStates.Add(colliders[k].enabled);
		}
		return part;
	}

	private static void SetHidden(HiddenPart part, bool hide)
	{
		for (int i = 0; i < part.Widgets.Count; i++)
		{
			UIWidget widget = part.Widgets[i];
			if (widget != null)
			{
				Color color = part.WidgetColors[i];
				if (hide)
				{
					color.a = 0f;
				}
				widget.color = color;
			}
		}
		for (int j = 0; j < part.Renderers.Count; j++)
		{
			if (part.Renderers[j] != null)
			{
				part.Renderers[j].enabled = hide ? false : part.RendererStates[j];
			}
		}
		for (int k = 0; k < part.Colliders.Count; k++)
		{
			if (part.Colliders[k] != null)
			{
				part.Colliders[k].enabled = hide ? false : part.ColliderStates[k];
			}
		}
	}
}
