using SmoothMoves;
using UnityEngine;

public class RandomKnight : MonoBehaviour
{
	private KnightManager _manager;

	private BoneAnimation _boneAnimation;

	private float _changeTimeLeft;

	private Vector3 _randomDestination;

	private Vector3 _randomDirection;

	private bool _walking;

	private Transform _thisTransform;

	public float minChangeTime;

	public float maxChangeTime;

	public float speed;

	public void Initialize(KnightManager manager)
	{
		_manager = manager;
		_boneAnimation = base.gameObject.GetComponent<BoneAnimation>();
		base.gameObject.transform.localPosition = GetRandomPosition();
		_thisTransform = base.gameObject.transform;
		if (Random.Range(0, 2) == 0)
		{
			_thisTransform.localScale = new Vector3(-1f, 1f, 1f);
		}
	}

	public void FrameUpdate()
	{
		_changeTimeLeft -= Time.deltaTime;
		if (_changeTimeLeft <= 0f)
		{
			switch (Random.Range(0, 3))
			{
			case 0:
				if (!_boneAnimation.IsPlaying("Stand"))
				{
					_walking = false;
					_boneAnimation.CrossFade("Stand");
				}
				break;
			case 1:
				if (_boneAnimation.IsPlaying("Walk"))
				{
					break;
				}
				_walking = true;
				_boneAnimation.CrossFade("Walk");
				_randomDestination = GetRandomPosition();
				_randomDirection = (_randomDestination - _thisTransform.position).normalized;
				if ((Mathf.Sign(_randomDirection.x) < 0f && _thisTransform.localScale.x == 1f) || (Mathf.Sign(_randomDirection.x) > 0f && _thisTransform.localScale.x == -1f))
				{
					if (Random.Range(0, 2) == 0)
					{
						_boneAnimation["Walk"].speed = -1f;
						break;
					}
					_boneAnimation["Walk"].speed = 1f;
					_thisTransform.localScale = new Vector3((_thisTransform.localScale.x != 1f) ? 1f : (-1f), 1f, 1f);
				}
				else
				{
					_boneAnimation["Walk"].speed = 1f;
				}
				break;
			case 2:
				if (!_boneAnimation.IsPlaying("Attack"))
				{
					_boneAnimation.Play("Attack");
				}
				break;
			}
			_changeTimeLeft = Random.Range(minChangeTime, maxChangeTime);
		}
		if (_walking)
		{
			Vector3 position = _thisTransform.position + _randomDirection * speed * Time.deltaTime;
			if (position.x < _manager.bounds.xMin)
			{
				_walking = false;
			}
			if (position.x > _manager.bounds.xMax)
			{
				_walking = false;
			}
			if (position.y < _manager.bounds.yMin)
			{
				_walking = false;
			}
			if (position.y > _manager.bounds.yMax)
			{
				_walking = false;
			}
			if (!_walking)
			{
				_boneAnimation.CrossFade("Stand");
			}
			else
			{
				_thisTransform.position = position;
			}
		}
	}

	public Vector3 GetRandomPosition()
	{
		Vector3 result = default(Vector3);
		result.x = Random.Range(_manager.bounds.xMin, _manager.bounds.xMax);
		result.y = Random.Range(_manager.bounds.yMin, _manager.bounds.yMax);
		result.z = result.y;
		return result;
	}
}
