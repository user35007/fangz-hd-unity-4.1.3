using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
	private Dictionary<long, Job> mActiveJobHashtable;

	private bool mIsPaused;

	public bool IsPaused
	{
		get
		{
			return mIsPaused;
		}
		set
		{
			mIsPaused = value;
		}
	}

	protected virtual void Awake()
	{
		mActiveJobHashtable = new Dictionary<long, Job>();
	}

	protected virtual void Start()
	{
	}

	public void CompletedJob(bool killed, long jobID)
	{
		mActiveJobHashtable.Remove(jobID);
	}

	public long StartJob(IEnumerator coroutine, bool shouldStart = true, bool canBePaused = true, bool canBeKilled = true)
	{
		Job job = Job.make(coroutine, shouldStart);
		job.jobComplete += CompletedJob;
		mActiveJobHashtable.Add(job.JobID, job);
		job.CanBePaused = canBePaused;
		job.CanBeKilled = canBeKilled;
		return job.JobID;
	}

	public void StopJob(long jobId)
	{
		if (mActiveJobHashtable.ContainsKey(jobId))
		{
			mActiveJobHashtable[jobId].kill();
		}
	}

	public void StopAllJobs()
	{
		if (mActiveJobHashtable == null)
		{
			return;
		}
		foreach (KeyValuePair<long, Job> item in mActiveJobHashtable)
		{
			if (item.Value.CanBeKilled)
			{
				item.Value.kill();
			}
		}
	}

	public void PauseAllJobs()
	{
		foreach (KeyValuePair<long, Job> item in mActiveJobHashtable)
		{
			if (item.Value.CanBePaused)
			{
				item.Value.pause();
			}
		}
	}

	public void UnpauseAllJobs()
	{
		foreach (KeyValuePair<long, Job> item in mActiveJobHashtable)
		{
			item.Value.unpause();
		}
	}

	public IEnumerator StartJobAsCoroutine(IEnumerator coroutine, bool canBePaused = true, bool canBeKilled = true)
	{
		Job job = Job.make(coroutine, false);
		job.jobComplete += CompletedJob;
		mActiveJobHashtable.Add(job.JobID, job);
		job.CanBePaused = canBePaused;
		job.CanBeKilled = canBeKilled;
		return job.startAsCoroutine();
	}

	public IEnumerator StartJobAsCoroutine(IEnumerator coroutine, out long jobID, bool canBePaused = true, bool canBeKilled = true)
	{
		Job job = Job.make(coroutine, false);
		job.jobComplete += CompletedJob;
		mActiveJobHashtable.Add(job.JobID, job);
		job.CanBePaused = canBePaused;
		job.CanBeKilled = canBeKilled;
		jobID = job.JobID;
		return job.startAsCoroutine();
	}

	public virtual void OnPauseGame()
	{
		mIsPaused = true;
		PauseAllJobs();
	}

	public virtual void OnResumeGame()
	{
		mIsPaused = false;
		UnpauseAllJobs();
	}

	public void ListActiveJobs()
	{
		MonoBehaviour.print("Active jobs for " + base.name);
		foreach (KeyValuePair<long, Job> item in mActiveJobHashtable)
		{
			MonoBehaviour.print("JobID " + item.Value.JobID + " with enumerator " + mActiveJobHashtable[item.Value.JobID].Coroutine);
		}
		MonoBehaviour.print("Number of active jobs:" + mActiveJobHashtable.Count);
	}

	public int GetNumberActiveJobs()
	{
		return mActiveJobHashtable.Count;
	}
}
