using UnityEngine;

public class EnemyVisibilityMessages : MonoBehaviour
{
	private Enemy mEnemy;

	private bool mQuitting;

	private void OnApplicationQuit()
	{
		mQuitting = true;
	}

	private void Awake()
	{
		mEnemy = base.transform.parent.GetComponent<Enemy>();
	}

	private void OnBecameVisible()
	{
		if (!mQuitting && God.Instance != null && !God.Instance.LoadingLevel)
		{
			mEnemy.Visible();
		}
	}

	private void OnBecameInvisible()
	{
		if (!mQuitting && God.Instance != null && !God.Instance.LoadingLevel)
		{
			mEnemy.Invisible();
		}
	}
}
