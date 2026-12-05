using UnityEngine;

public class DragSpin : MonoBehaviour
{
	public Transform Target;

	private Transform mTrans;

	private Vector2 mWheelScreenPos;

	public static float TargetAngle;

	public float LerpSpeed = 3f;

	private bool mKeyboardJoystickPress;

	private bool mGlowing;

	private bool mSetScreenPos;

	private Camera mInGameGUICamera;

	public static UICamera.MouseOrTouch mLastTouch;

	public int mLastTouchId;

	private static bool mIsPressed;

	public static bool IsPressed()
	{
		return mIsPressed;
	}

	private void Awake()
	{
		TargetAngle = 0f;
		mInGameGUICamera = GameObject.FindGameObjectWithTag("Ingame GUI Camera").GetComponent<Camera>();
	}

	private void Start()
	{
		mTrans = base.transform;
		SetWheelScreenPos();
	}

	private void SetWheelScreenPos()
	{
		if (Target != null)
		{
			Vector3 vector = mInGameGUICamera.WorldToScreenPoint(Target.position);
			mWheelScreenPos.x = vector.x;
			mWheelScreenPos.y = vector.y;
		}
		else
		{
			Vector3 vector2 = mInGameGUICamera.WorldToScreenPoint(mTrans.position);
			mWheelScreenPos.x = vector2.x;
			mWheelScreenPos.y = vector2.y;
		}
	}

	private float AngleFromVector(Vector3 dir)
	{
		float num = 45f / Mathf.Atan(1f);
		num = 57.29578f * Mathf.Atan2(dir.y, dir.x) - 90f;
		if (num < 0f)
		{
			num = 360f + num;
		}
		return num;
	}

	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			mLastTouchId = UICamera.currentTouchID;
		}
		if (!pressed && UICamera.currentTouchID != mLastTouchId)
		{
			return;
		}
		mIsPressed = pressed;
		mLastTouch = UICamera.currentTouch;
		if (pressed)
		{
			if (!mSetScreenPos)
			{
				mSetScreenPos = true;
				SetWheelScreenPos();
			}
			if (!mKeyboardJoystickPress)
			{
				Vector3 dir = UICamera.lastTouchPosition - mWheelScreenPos;
				TargetAngle = AngleFromVector(dir);
			}
		}
	}

	private void OnDrag()
	{
		if (UICamera.currentTouchID == mLastTouchId)
		{
			mLastTouch = UICamera.currentTouch;
			if (!mSetScreenPos)
			{
				mSetScreenPos = true;
				SetWheelScreenPos();
			}
			Vector3 dir = UICamera.lastTouchPosition - mWheelScreenPos;
			TargetAngle = AngleFromVector(dir);
		}
	}

	private void Update()
	{
		// Desktop keyboard fallback: Left/Right arrows or A/D steer the wheel.
		// DragSpin only *aims* (TargetAngle); Player.Update turns the press into
		// movement via DirectionWheel(true). 270 = drag right, 90 = drag left.
		if (Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android)
		{
			bool left = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
			bool right = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
			if (left && !right)
			{
				mKeyboardJoystickPress = true;
				mIsPressed = true;
				TargetAngle = 90f;
			}
			else if (right && !left)
			{
				mKeyboardJoystickPress = true;
				mIsPressed = true;
				TargetAngle = 270f;
			}
			else if (mKeyboardJoystickPress)
			{
				mKeyboardJoystickPress = false;
				mIsPressed = false;
			}
		}
		float z = Mathf.LerpAngle(Target.eulerAngles.z, TargetAngle, Time.deltaTime * LerpSpeed);
		if (Target != null)
		{
			Target.localRotation = Quaternion.Euler(0f, 0f, z);
		}
		else
		{
			mTrans.localRotation = Quaternion.Euler(0f, 0f, z);
		}
	}
}
