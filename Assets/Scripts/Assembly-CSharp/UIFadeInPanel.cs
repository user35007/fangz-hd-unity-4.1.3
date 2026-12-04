using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UIPanel))]
[AddComponentMenu("NGUI/Interaction/Panel Fade In")]
public class UIFadeInPanel : MonoBehaviour
{
	private UIPanel mPanel;

	private float mFadeSpeed = 3f;

	private float lastTime;

	public float FadeSpeed
	{
		set
		{
			mFadeSpeed = value;
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
		mPanel = GetComponent<UIPanel>();
		mPanel.alpha = 0f;
		lastTime = Time.realtimeSinceStartup;
		StartCoroutine(ManualUpdate());
	}

	private IEnumerator ManualUpdate()
	{
		while (true)
		{
			mPanel.alpha += mFadeSpeed * (Time.realtimeSinceStartup - lastTime);
			lastTime = Time.realtimeSinceStartup;
			if (mPanel.alpha >= 1f)
			{
				NGUITools.Destroy(this);
			}
			yield return null;
		}
	}
}
