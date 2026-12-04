using System;
using System.Collections;
using UnityEngine;

public class ActorCamera : Entity
{
	public GameObject LightningPlane;

	private ActorCameraState mCameraState;

	private Transform mTransform;

	private Camera mCamera;

	private Vector3 mPosition;

	private float mCameraDeltaY;

	private float mPlayerDeltaZ;

	private float mInitialPlayerY;

	private float mCameraCurrentMaxY;

	private float mCameraCurrentMinY;

	private float mPlayerZPercentage;

	private float mCameraPosY;

	private float mTempXMax;

	private float mTempXMin;

	private bool mIsRestricted;

	public float TargetAdditionalXOffset;

	public float AdditionalXOffset;

	private Vector3 mTargetPos;

	private float mTargetSize;

	private bool mReachedTargetPosition;

	private bool mReachedTargetSize;

	private float mSecondsOfInterpolation = 2f;

	private float mOneDividedBySecondsOfInterpolation;

	public float FollowPlayerSecondsOfInterpolation = 0.5f;

	public float SpecialMoveSecondsOfInterpolation = 0.3f;

	public float OrthographicSizeSecondsOfInterpolationDivider = 1f;

	public float FollowPlayerXOffset = 0.75f;

	public float FollowPlayerYOffset;

	public float ZoomOutFollowPlayerXOffset = 1f;

	public float ZoomNormalOrthoSize = 1.6f;

	public float ZoomOutOrthoSize = 1.9f;

	public float ZoomInOrthoSize = 1.3f;

	public float ZoomOutForFirearmOrthoSize = 1.9f;

	public float CameraMaxY = 8.955309f;

	public float CameraMinY = 8.209185f;

	public float CameraMaxX = 80f;

	public float CameraMinX = -3.02842f;

	public float PlayerMinZ = 7f;

	public float PlayerMaxZ = 5f;

	public float CameraZoomedOutMaxY = 8.737467f;

	public float CameraZoomedOutMinY = 8.425986f;

	public float CameraZoomedInMaxY = 9.169518f;

	public float CameraZoomedInMinY = 7.998956f;

	private float mTimeSincePositiveXMovement;

	private float mLastX = -100000000f;

	public float TimeToStopTillArrow = 3f;

	public float TimeTillArrowDisappears = 1f;

	private bool mWasStopped;

	private float mLastTimeStopped;

	private float mLastTimeCheckedCameraPos;

	private bool mLastTimeEnemiesOnScreen;

	private bool mShakeCamera;

	private long mShakeCameraJobId;

	private Transform mPlayer;

	private Player mPlayerObject;

	protected override void Awake()
	{
		base.Awake();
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
		mTempXMax = CameraMaxX;
		mTempXMin = CameraMinX;
		mPlayer = GameObject.FindGameObjectWithTag("Player").transform;
		mPlayerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
		mCameraDeltaY = CameraMaxY - CameraMinY;
		mPlayerDeltaZ = PlayerMaxZ - PlayerMinZ;
		mInitialPlayerY = mPlayer.position.y;
		mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
		mTransform = base.transform;
		mCamera = base.camera;
		if (AtlasSwitch.Is43)
		{
			ZoomNormalOrthoSize *= 1.1875f;
			if (ZoomNormalOrthoSize > ZoomOutOrthoSize)
			{
				ZoomNormalOrthoSize = ZoomOutOrthoSize;
			}
			ZoomInOrthoSize *= 1.1875f;
			if (ZoomInOrthoSize > ZoomOutOrthoSize)
			{
				ZoomInOrthoSize = ZoomOutOrthoSize;
			}
			ZoomOutForFirearmOrthoSize *= 1.1875f;
			if (ZoomOutForFirearmOrthoSize > ZoomOutOrthoSize)
			{
				ZoomOutForFirearmOrthoSize = ZoomOutOrthoSize;
			}
		}
	}

	public void SetNewCamValues(float CameraMinX, float CameraMaxX, float PlayerMinZ, float PlayerMaxZ, float CameraMinY, float CameraMaxY, float CameraZoomedInMinY, float CameraZoomedInMaxY, float CameraZoomedOutMinY, float CameraZoomedOutMaxY)
	{
		this.CameraMinX = CameraMinX;
		this.CameraMaxX = CameraMaxX;
		this.PlayerMinZ = PlayerMinZ;
		this.PlayerMaxZ = PlayerMaxZ;
		this.CameraMinY = CameraMinY;
		this.CameraMaxY = CameraMaxY;
		this.CameraZoomedInMinY = CameraZoomedInMinY;
		this.CameraZoomedInMaxY = CameraZoomedInMaxY;
		this.CameraZoomedOutMinY = CameraZoomedOutMinY;
		this.CameraZoomedOutMaxY = CameraZoomedOutMaxY;
		mCameraDeltaY = CameraMaxY - CameraMinY;
		mPlayerDeltaZ = PlayerMaxZ - PlayerMinZ;
	}

	private void LateUpdate()
	{
		if (base.IsPaused)
		{
			return;
		}
		if (mPlayerObject.IsMoving() || (mPlayerObject.IsJumping() && DragSpin.IsPressed()) || mPlayerObject.IsMeleeMovingAttacking())
		{
			TargetAdditionalXOffset = Mathf.Abs(1f * (0f - Mathf.Sin(DragSpin.TargetAngle * ((float)Math.PI / 180f))));
			AdditionalXOffset = Mathf.Lerp(AdditionalXOffset, TargetAdditionalXOffset, Time.deltaTime * 4f);
		}
		else
		{
			TargetAdditionalXOffset = 0f;
			AdditionalXOffset = Mathf.Lerp(AdditionalXOffset, TargetAdditionalXOffset, Time.deltaTime * 2f);
		}
		switch (mCameraState)
		{
		case ActorCameraState.FollowingPlayer:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraMinY + mCameraDeltaY * mPlayerZPercentage;
			if (mPlayer.localScale.x != -1f)
			{
				mTargetPos.x = mPlayer.position.x - FollowPlayerXOffset - AdditionalXOffset;
			}
			else
			{
				mTargetPos.x = mPlayer.position.x + FollowPlayerXOffset + AdditionalXOffset;
			}
			mTargetPos.z = mTransform.localPosition.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = ZoomNormalOrthoSize;
			mSecondsOfInterpolation = FollowPlayerSecondsOfInterpolation;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			mReachedTargetSize = (mReachedTargetPosition = false);
			break;
		case ActorCameraState.ZoomOutFollowingPlayer:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraMinY + mCameraDeltaY * mPlayerZPercentage;
			if (mPlayer.localScale.x != -1f)
			{
				mTargetPos.x = mPlayer.position.x - ZoomOutFollowPlayerXOffset - AdditionalXOffset;
			}
			else
			{
				mTargetPos.x = mPlayer.position.x + ZoomOutFollowPlayerXOffset + AdditionalXOffset;
			}
			mTargetPos.z = mTransform.localPosition.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = ZoomOutOrthoSize;
			mSecondsOfInterpolation = FollowPlayerSecondsOfInterpolation;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			mReachedTargetSize = (mReachedTargetPosition = false);
			break;
		case ActorCameraState.ZoomOutForFirearm:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraMinY + mCameraDeltaY * mPlayerZPercentage;
			if (mPlayer.localScale.x != -1f)
			{
				mTargetPos.x = mPlayer.position.x - ZoomOutFollowPlayerXOffset - AdditionalXOffset;
			}
			else
			{
				mTargetPos.x = mPlayer.position.x + ZoomOutFollowPlayerXOffset + AdditionalXOffset;
			}
			mTargetPos.z = mTransform.localPosition.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = ZoomOutForFirearmOrthoSize;
			mSecondsOfInterpolation = FollowPlayerSecondsOfInterpolation;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			mReachedTargetSize = (mReachedTargetPosition = false);
			break;
		case ActorCameraState.ZoomInForSpecialMove:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraMinY + mCameraDeltaY * mPlayerZPercentage;
			mTargetPos.x = mPlayer.position.x;
			mTargetPos.z = mTransform.position.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - 0.6f - mInitialPlayerY) + FollowPlayerYOffset;
			mTargetSize = ZoomInOrthoSize;
			mSecondsOfInterpolation = SpecialMoveSecondsOfInterpolation;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			break;
		case ActorCameraState.ZoomOutForSpecialMove:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraZoomedOutMinY + (CameraZoomedOutMaxY - CameraZoomedOutMinY) * mPlayerZPercentage;
			mTargetPos.x = mPlayer.position.x;
			mTargetPos.z = mTransform.position.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = ZoomOutOrthoSize;
			mSecondsOfInterpolation = SpecialMoveSecondsOfInterpolation;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			break;
		case ActorCameraState.ZoomOutForSmash:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraZoomedOutMinY + (CameraZoomedOutMaxY - CameraZoomedOutMinY) * mPlayerZPercentage;
			mTargetPos.x = mPlayer.position.x;
			mTargetPos.z = mTransform.position.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = 1.9f;
			mSecondsOfInterpolation = SpecialMoveSecondsOfInterpolation;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			break;
		case ActorCameraState.PlayerOnTheLeftSide:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraMinY + mCameraDeltaY * mPlayerZPercentage;
			mTargetPos.x = mPlayer.position.x + 1.75f;
			mTargetPos.z = mTransform.localPosition.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = ZoomNormalOrthoSize;
			mSecondsOfInterpolation = 1f;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			mReachedTargetSize = (mReachedTargetPosition = false);
			break;
		case ActorCameraState.PlayerCenterStoryMode:
			mPlayerZPercentage = (PlayerMaxZ - mPlayer.position.z) / mPlayerDeltaZ;
			mCameraPosY = CameraMinY + mCameraDeltaY * mPlayerZPercentage;
			mTargetPos.x = mPlayer.position.x;
			mTargetPos.z = mTransform.localPosition.z;
			mTargetPos.y = mCameraPosY + (mPlayer.position.y - mInitialPlayerY) * 0.1f - 0.4f + FollowPlayerYOffset;
			mTargetSize = ZoomOutOrthoSize;
			mSecondsOfInterpolation = 1.5f;
			mOneDividedBySecondsOfInterpolation = 1f / mSecondsOfInterpolation;
			mReachedTargetSize = (mReachedTargetPosition = false);
			break;
		}
		if (Time.deltaTime < 1f / mOneDividedBySecondsOfInterpolation && (!mReachedTargetPosition || !mReachedTargetSize))
		{
			mPosition.z = mTransform.localPosition.z;
			float num = Time.deltaTime * mOneDividedBySecondsOfInterpolation;
			mPosition.x = mTransform.localPosition.x + (mTargetPos.x - mTransform.localPosition.x) * num;
			mPosition.y = mTransform.localPosition.y + (mTargetPos.y - mTransform.localPosition.y) * num * 2f * OrthographicSizeSecondsOfInterpolationDivider;
			mCamera.orthographicSize += (mTargetSize - mCamera.orthographicSize) * num * OrthographicSizeSecondsOfInterpolationDivider;
			if (Mathf.Approximately(mPosition.x, mTargetPos.x) && Mathf.Approximately(mPosition.y, mTargetPos.y))
			{
				mReachedTargetPosition = true;
			}
			if (Mathf.Approximately(mCamera.orthographicSize, mTargetSize))
			{
				mReachedTargetSize = true;
			}
		}
		else if (!mReachedTargetPosition || !mReachedTargetSize)
		{
			mPosition.z = mTransform.localPosition.z;
			mPosition.x = mTargetPos.x;
			mPosition.y = mTargetPos.y;
			mCamera.orthographicSize = mTargetSize;
			mReachedTargetPosition = (mReachedTargetSize = true);
		}
		float num2 = ZoomOutOrthoSize - ZoomInOrthoSize;
		float num3 = Mathf.Abs(CameraZoomedInMaxY - CameraZoomedOutMaxY);
		mCameraCurrentMaxY = CameraZoomedOutMaxY + (ZoomOutOrthoSize - mCamera.orthographicSize) / num2 * num3;
		mCameraCurrentMinY = CameraZoomedInMinY + (mCamera.orthographicSize - ZoomInOrthoSize) / num2 * num3;
		if (mPosition.y > mCameraCurrentMaxY)
		{
			mPosition.y = mCameraCurrentMaxY;
		}
		if (mPosition.y < mCameraCurrentMinY)
		{
			mPosition.y = mCameraCurrentMinY;
		}
		if (mPosition.x > CameraMaxX)
		{
			mPosition.x = CameraMaxX;
		}
		else if (mPosition.x < CameraMinX)
		{
			mPosition.x = CameraMinX;
		}
		if (mIsRestricted)
		{
			if (mPosition.x > mTempXMax)
			{
				mPosition.x = mTempXMax;
			}
			else if (mPosition.x < mTempXMin)
			{
				mPosition.x = mTempXMin;
			}
		}
		mTransform.Translate(mPosition.x - mTransform.localPosition.x, mPosition.y - mTransform.localPosition.y, 0f);
		if (!(Time.time >= mLastTimeCheckedCameraPos + 1f))
		{
			return;
		}
		if (mTransform.position.x > mLastX)
		{
			if (mWasStopped && Time.time - mLastTimeStopped > TimeTillArrowDisappears)
			{
				mWasStopped = false;
			}
			mLastX = mTransform.position.x;
			mTimeSincePositiveXMovement = 0f;
		}
		else
		{
			mLastX = mTransform.position.x;
			mTimeSincePositiveXMovement += Time.time - mLastTimeCheckedCameraPos;
			if (mTimeSincePositiveXMovement > TimeToStopTillArrow && !mWasStopped)
			{
				if (mLastTimeEnemiesOnScreen)
				{
					mLastTimeEnemiesOnScreen = false;
					mTimeSincePositiveXMovement = -1f;
				}
				else
				{
					mWasStopped = true;
				}
			}
			mLastTimeStopped = Time.time;
		}
		mLastTimeCheckedCameraPos = Time.time;
	}

	public void SetTempRestriction(float min, float max)
	{
		mTempXMax = max;
		mTempXMin = min;
		mIsRestricted = true;
	}

	public void ResetTempRestriction(bool increaseCamMinX = true)
	{
		if (mTempXMin > CameraMinX && increaseCamMinX)
		{
			CameraMinX = mTempXMin;
		}
		mIsRestricted = false;
	}

	public void ShakeCamera(float shakeTime, float shakeDistance)
	{
		if (!mShakeCamera)
		{
			StopJob(mShakeCameraJobId);
			mShakeCameraJobId = StartJob(ShakeCameraCo(shakeTime, shakeDistance));
		}
	}

	private IEnumerator ShakeCameraCo(float shakeTime, float shakeDistance)
	{
		float startTime = Time.time;
		mShakeCamera = true;
		float initShakeDistance = shakeDistance;
		while (Time.time < startTime + shakeTime && mShakeCamera)
		{
			Vector3 shakeVector = Random.insideUnitSphere * shakeDistance;
			if (Time.time > startTime + shakeTime - 1f)
			{
				shakeDistance -= initShakeDistance * Time.deltaTime;
			}
			shakeVector.z = 0f;
			shakeVector *= 60f * Time.deltaTime;
			if (mPosition.y + shakeVector.y > mCameraCurrentMaxY)
			{
				shakeVector.y = mCameraCurrentMaxY - mPosition.y;
			}
			if (mPosition.y + shakeVector.y < mCameraCurrentMinY)
			{
				shakeVector.y = mPosition.y - mCameraCurrentMinY;
			}
			if (mPosition.x + shakeVector.x > CameraMaxX)
			{
				shakeVector.x = CameraMaxX - mPosition.x;
			}
			else if (mPosition.x + shakeVector.x < CameraMinX)
			{
				shakeVector.x = mPosition.x - CameraMinX;
			}
			mTransform.Translate(shakeVector);
			yield return null;
		}
		mShakeCamera = false;
	}

	public void StopShakeCamera()
	{
		mShakeCamera = false;
	}

	public ActorCameraState GetCameraState()
	{
		return mCameraState;
	}

	public void SetCameraState(ActorCameraState state)
	{
		mReachedTargetSize = (mReachedTargetPosition = false);
		mCameraState = state;
	}

	public void Lightning(float seconds)
	{
		StartJob(LightningCo(seconds));
	}

	private IEnumerator LightningCo(float seconds)
	{
		LightningPlane.active = true;
		yield return new WaitForSeconds(seconds);
		LightningPlane.active = false;
	}

	public void PlayerChanged(GameObject player)
	{
		mPlayer = player.transform;
	}

	public float CurrentMinX()
	{
		return (!(mTempXMin > CameraMinX)) ? CameraMinX : mTempXMin;
	}

	public float CurrentMaxX()
	{
		return (!(mTempXMax < CameraMaxX)) ? CameraMaxX : mTempXMax;
	}
}
