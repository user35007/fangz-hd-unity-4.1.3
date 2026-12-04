using UnityEngine;

public class TabletResizer : MonoBehaviour
{
	public float Scale;

	private void Start()
	{
		if (AtlasSwitch.IsTablet)
		{
			base.transform.localScale = new Vector3(Scale / (1f - AtlasSwitch.ScreenSize / 11f * 0.02f), Scale / (1f - AtlasSwitch.ScreenSize / 11f * 0.02f), Scale / (1f - AtlasSwitch.ScreenSize / 11f * 0.02f));
		}
	}
}
