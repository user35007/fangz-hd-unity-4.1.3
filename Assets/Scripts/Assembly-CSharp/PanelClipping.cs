using UnityEngine;

public class PanelClipping : MonoBehaviour
{
	public float CenterX;

	public float CenterY;

	public float RangeX;

	public float RangeY;

	private Camera mCamera;

	private UIPanel mPanel;

	private UIRoot mRoot;

	private void Start()
	{
		mCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		mPanel = GetComponent<UIPanel>();
		float num = (float)mRoot.manualHeight / mCamera.pixelHeight;
		mPanel.clipRange = new Vector4(CenterX, CenterY, RangeX * mCamera.pixelWidth * num, RangeY * mCamera.pixelHeight * num);
	}
}
