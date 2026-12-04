using UnityEngine;

public class PlayButtonAndroidRepositioning : MonoBehaviour
{
	private void Awake()
	{
		GetComponent<UIAnchor>().relativeOffset.y = 0.16f;
		GetComponent<TabletRepositioner>().YOffset = 0.145f;
	}
}
