using UnityEngine;

public class TabletRepositioner : MonoBehaviour
{
	public UIAnchor WidgetAnchor;

	public float XOffset;

	public float YOffset;

	private void Start()
	{
		if (AtlasSwitch.IsTablet)
		{
			WidgetAnchor.relativeOffset.x = XOffset;
			WidgetAnchor.relativeOffset.y = YOffset;
		}
	}
}
