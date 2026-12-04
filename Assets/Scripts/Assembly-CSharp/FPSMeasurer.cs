using UnityEngine;

internal class FPSMeasurer : MonoBehaviour
{
	private int mNumOfFrames;

	private float mLastTime;

	private UILabel fpsLabel;

	private void Start()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("FPS Label");
		if (gameObject != null)
		{
			fpsLabel = gameObject.GetComponent<UILabel>();
		}
		mLastTime = Time.time;
	}

	private void Update()
	{
		if (fpsLabel != null)
		{
			mNumOfFrames++;
			if (Time.time - mLastTime > 1f)
			{
				fpsLabel.text = mNumOfFrames.ToString();
				mLastTime = Time.time;
				mNumOfFrames = 0;
			}
		}
	}
}
