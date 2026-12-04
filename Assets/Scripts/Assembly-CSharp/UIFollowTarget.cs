using UnityEngine;

[AddComponentMenu("NGUI/Examples/Follow Target")]
public class UIFollowTarget : MonoBehaviour
{
	public Transform target;

	public bool disableIfInvisible = true;

	private Transform mTrans;

	private Camera mGameCamera;

	private Camera mUICamera;

	private bool mIsVisible;

	private void Awake()
	{
		mTrans = base.transform;
	}

	private void Start()
	{
		if (target != null)
		{
			mGameCamera = NGUITools.FindCameraForLayer(target.gameObject.layer);
			mUICamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			SetVisible(false);
		}
		else
		{
			Debug.LogError("Expected to have 'target' set to a valid transform", this);
			base.enabled = false;
		}
	}

	private void SetVisible(bool val)
	{
		mIsVisible = val;
		int i = 0;
		for (int childCount = mTrans.childCount; i < childCount; i++)
		{
			NGUITools.SetActive(mTrans.GetChild(i).gameObject, val);
		}
	}

	private void Update()
	{
		Vector3 position = mGameCamera.WorldToViewportPoint(target.position);
		if (disableIfInvisible && !mIsVisible)
		{
			SetVisible(true);
		}
		base.transform.position = mUICamera.ViewportToWorldPoint(position);
		position = mTrans.localPosition;
		position.x = Mathf.RoundToInt(position.x);
		position.y = Mathf.RoundToInt(position.y);
		position.z = 0f;
		mTrans.localPosition = position;
	}
}
