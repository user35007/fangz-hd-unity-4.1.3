using UnityEngine;

public class FrameRateSet : MonoBehaviour
{
	public Material mat;

	private void Awake()
	{
		Application.targetFrameRate = 60;
	}

	private void Start()
	{
		mat.SetVector("_ClipSharpness", new Vector2(2.3f, 5.3f));
	}
}
