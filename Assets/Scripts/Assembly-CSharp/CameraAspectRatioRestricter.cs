using UnityEngine;

public class CameraAspectRatioRestricter : MonoBehaviour
{
	private void Start()
	{
		Camera component = GetComponent<Camera>();
		if (component != null)
		{
			float num = Screen.width;
			float num2 = Screen.height;
			if (num / num2 > 1.7777778f)
			{
				float num3 = num2 * 1.7777778f;
				float num4 = num - num3;
				float num5 = num4 / num;
				component.rect = new Rect(num5 / 2f, 0f, 1f - num5, 1f);
			}
		}
	}
}
