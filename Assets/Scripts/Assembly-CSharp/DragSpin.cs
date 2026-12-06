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
		// Desktop fallback: keyboard and Xbox 360 controller steer the wheel in
		// 8 directions. DragSpin only *aims* (TargetAngle); Player.Update turns
		// the press into movement via DirectionWheel(true).
		// 270 = right, 90 = left, 0 = up, 180 = down.
		if (Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android && !UICamera.gamepadMenuMode)
		{
			float kx = 0f;
			float ky = 0f;
			if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
			{
				kx -= 1f;
			}
			if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
			{
				kx += 1f;
			}
			if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
			{
				ky += 1f;
			}
			if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
			{
				ky -= 1f;
			}
			float padX = Input.GetAxisRaw("PadHorizontal");
			float padY = Input.GetAxisRaw("PadVertical");
			float dpadX = Input.GetAxisRaw("PadDpadHorizontal");
			float dpadY = Input.GetAxisRaw("PadDpadVertical");
			if (Mathf.Abs(dpadX) > Mathf.Abs(padX))
			{
				padX = dpadX;
			}
			if (Mathf.Abs(dpadY) > Mathf.Abs(padY))
			{
				padY = dpadY;
			}
			bool keyboard = kx != 0f || ky != 0f;
			bool pad = Mathf.Abs(padX) > 0.3f || Mathf.Abs(padY) > 0.3f;
			if (pad)
			{
				mKeyboardJoystickPress = true;
				mIsPressed = true;
				float padAngle = 57.29578f * Mathf.Atan2(padY, padX) - 90f;
				if (padAngle < 0f)
				{
					padAngle += 360f;
				}
				TargetAngle = padAngle;
				if (UICamera.padDiagnostics && Time.frameCount % 30 == 0)
				{
					Debug.Log("PAD AXIS x=" + padX.ToString("F2") + " y=" + padY.ToString("F2") + " angle=" + padAngle.ToString("F0"));
				}
			}
			else if (keyboard)
			{
				mKeyboardJoystickPress = true;
				mIsPressed = true;
				float keyAngle = 57.29578f * Mathf.Atan2(ky, kx) - 90f;
				if (keyAngle < 0f)
				{
					keyAngle += 360f;
				}
				TargetAngle = keyAngle;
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
