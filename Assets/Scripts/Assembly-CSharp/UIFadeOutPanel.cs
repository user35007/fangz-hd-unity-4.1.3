using System.Collections;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Panel Fade Out")]
[RequireComponent(typeof(UIPanel))]
public class UIFadeOutPanel : MonoBehaviour
{
	public bool DestroyGameObject;

	public bool InactivateGameObject;

	public bool DestroyUIPanelAlpha;

	public bool TimeIndependent = true;

	private UIPanel mPanel;

	public float FadeSpeed = 3f;

	private float lastTime;

	private void Awake()
	{
	}

	private void Start()
	{
		mPanel = GetComponent<UIPanel>();
		mPanel.alpha = 1f;
		lastTime = Time.realtimeSinceStartup;
		if (TimeIndependent)
		{
			StartCoroutine(ManualUpdate());
		}
		else
		{
			StartCoroutine(ManualUpdateTimeDependent());
		}
	}

	private IEnumerator ManualUpdate()
	{
		while (true)
		{
			mPanel.alpha -= FadeSpeed * (Time.realtimeSinceStartup - lastTime);
			lastTime = Time.realtimeSinceStartup;
			if (mPanel.alpha <= 0f)
			{
				NGUITools.Destroy(this);
				if (DestroyGameObject)
				{
					NGUITools.Destroy(base.gameObject);
				}
				if (InactivateGameObject)
				{
					base.gameObject.SetActive(false);
				}
			}
			yield return null;
		}
	}

	private IEnumerator ManualUpdateTimeDependent()
	{
		while (true)
		{
			mPanel.alpha -= FadeSpeed * Time.deltaTime;
			if (mPanel.alpha <= 0f)
			{
				NGUITools.Destroy(this);
				if (DestroyGameObject)
				{
					NGUITools.Destroy(base.gameObject);
				}
				if (InactivateGameObject)
				{
					base.gameObject.SetActive(false);
				}
			}
			yield return null;
		}
	}
}
