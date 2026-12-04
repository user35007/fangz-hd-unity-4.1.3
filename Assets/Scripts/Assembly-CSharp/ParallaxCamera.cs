using UnityEngine;

public class ParallaxCamera : MonoBehaviour
{
	public float SpeedX = 1.3f;

	public float SpeedY = 1.3f;

	public string CameraToFollowTag;

	public Camera CameraToFollow;

	public float XOffset = 10000f;

	private Transform camToFollowTransform;

	private Transform camTransform;

	private Vector3 newPos;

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
		CameraToFollow = GameObject.FindGameObjectWithTag(CameraToFollowTag).camera;
		camToFollowTransform = CameraToFollow.transform;
		camTransform = base.transform;
	}

	private void Update()
	{
		newPos = camToFollowTransform.position;
		newPos.x = XOffset + (newPos.x - XOffset) * SpeedX;
		if (SpeedY > 0f)
		{
			newPos.y *= SpeedY;
			newPos.z *= SpeedY;
		}
		else
		{
			newPos.y = camTransform.position.y;
			newPos.z = camTransform.position.z;
		}
		camTransform.position = newPos;
		if (SpeedY > 0f)
		{
			base.camera.orthographicSize = CameraToFollow.orthographicSize;
		}
	}
}
