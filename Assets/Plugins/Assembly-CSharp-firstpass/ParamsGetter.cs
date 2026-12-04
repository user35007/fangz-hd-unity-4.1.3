using UnityEngine;

public class ParamsGetter : MonoBehaviour
{
	private static int _maxTextureSize = -1;

	public static int maxTextureSize
	{
		get
		{
			if (_maxTextureSize < 0)
			{
				InitMaxTextureSize();
			}
			return _maxTextureSize;
		}
		set
		{
			_maxTextureSize = value;
		}
	}

	private static void InitMaxTextureSize()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.tagofjoy.plugins.ParamsGetter");
		_maxTextureSize = androidJavaClass.CallStatic<int>("getMaxTextureSize", new object[0]);
	}

	public void Awake()
	{
		if (_maxTextureSize < 0)
		{
			InitMaxTextureSize();
		}
	}
}
