using UnityEngine;

public class JobManager : MonoBehaviour
{
	private static JobManager mInstance;

	private long mCounter;

	public static JobManager instance
	{
		get
		{
			if (!mInstance)
			{
				mInstance = Object.FindObjectOfType(typeof(JobManager)) as JobManager;
				if (!mInstance)
				{
					GameObject gameObject = new GameObject("JobManager");
					mInstance = gameObject.AddComponent<JobManager>();
				}
			}
			return mInstance;
		}
	}

	public long Counter
	{
		get
		{
			mCounter++;
			return mCounter;
		}
	}

	private void OnApplicationQuit()
	{
		mInstance = null;
	}
}
