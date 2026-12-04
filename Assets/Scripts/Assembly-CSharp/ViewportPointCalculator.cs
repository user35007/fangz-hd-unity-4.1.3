using UnityEngine;

public class ViewportPointCalculator : MonoBehaviour
{
	public GameObject TopLeft;

	public GameObject BottomRight;

	public float CenterX;

	public float CenterY;

	public float RangeX;

	public float RangeY;

	private Camera mCamera;

	private UIRoot mRoot;

	private void Start()
	{
		mCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		float num = (float)mRoot.manualHeight / mCamera.pixelHeight;
		Vector3 localPosition = new Vector3((0f - RangeX) * (mCamera.pixelWidth / 2f) * num, RangeY * (mCamera.pixelHeight / 2f) * num, 0f);
		Vector3 localPosition2 = new Vector3(RangeX * (mCamera.pixelWidth / 2f) * num, (0f - RangeY) * (mCamera.pixelHeight / 2f) * num, 0f);
		TopLeft.transform.localPosition = localPosition;
		BottomRight.transform.localPosition = localPosition2;
	}
}
