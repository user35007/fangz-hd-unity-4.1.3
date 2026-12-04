using UnityEngine;

public class SampleScript : MonoBehaviour
{
	public GUIText sampleGUITest;

	private void Start()
	{
		sampleGUITest.text = "Your device supports maximum texture size of: " + ParamsGetter.maxTextureSize + "x" + ParamsGetter.maxTextureSize + "\nNote, that this script works on Android and iOS devices.\nWhile in Unity Editor it returns default value of 1024.\nOn other platforms it returns -1.";
	}

	private void Update()
	{
	}
}
