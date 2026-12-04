using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

public class Job
{
	public delegate void JobComplete(bool jobKilled, long jobID);

	private bool mRunning;

	private bool mPaused;

	private bool mCanBePaused;

	private bool mCanBeKilled;

	private IEnumerator mCoroutine;

	private bool mJobWasKilled;

	private Stack<Job> mChildJobStack;

	private long mJobID;

	public bool Running
	{
		get
		{
			return mRunning;
		}
	}

	public bool Paused
	{
		get
		{
			return mPaused;
		}
	}

	public bool CanBePaused
	{
		get
		{
			return mCanBePaused;
		}
		set
		{
			mCanBePaused = value;
		}
	}

	public bool CanBeKilled
	{
		get
		{
			return mCanBeKilled;
		}
		set
		{
			mCanBeKilled = value;
		}
	}

	public IEnumerator Coroutine
	{
		get
		{
			return mCoroutine;
		}
	}

	public long JobID
	{
		get
		{
			return mJobID;
		}
	}

	public event JobComplete jobComplete;

	public Job(IEnumerator coroutine)
		: this(coroutine, true)
	{
	}

	public Job(IEnumerator coroutine, bool shouldStart)
	{
		mCoroutine = coroutine;
		mJobID = JobManager.instance.Counter;
		if (shouldStart)
		{
			start();
		}
	}

	public static Job make(IEnumerator coroutine)
	{
		return new Job(coroutine);
	}

	public static Job make(IEnumerator coroutine, bool shouldStart)
	{
		return new Job(coroutine, shouldStart);
	}

	private IEnumerator doWork()
	{
		while (mRunning)
		{
			if (mPaused)
			{
				yield return null;
				continue;
			}
			if (mCoroutine.MoveNext())
			{
				yield return mCoroutine.Current;
				continue;
			}
			if (mChildJobStack != null)
			{
				yield return JobManager.instance.StartCoroutine(runChildJobs());
			}
			mRunning = false;
		}
		if (jobComplete != null)
		{
			jobComplete(mJobWasKilled, mJobID);
		}
	}

	private IEnumerator runChildJobs()
	{
		if (mChildJobStack != null && mChildJobStack.Count > 0)
		{
			do
			{
				Job childJob = mChildJobStack.Pop();
				yield return JobManager.instance.StartCoroutine(childJob.startAsCoroutine());
			}
			while (mChildJobStack.Count > 0);
		}
	}

	public Job createAndAddChildJob(IEnumerator coroutine)
	{
		Job job = new Job(coroutine, false);
		addChildJob(job);
		return job;
	}

	public void addChildJob(Job childJob)
	{
		if (mChildJobStack == null)
		{
			mChildJobStack = new Stack<Job>();
		}
		mChildJobStack.Push(childJob);
	}

	public void removeChildJob(Job childJob)
	{
		if (!mChildJobStack.Contains(childJob))
		{
			return;
		}
		Stack<Job> stack = new Stack<Job>(mChildJobStack.Count - 1);
		Job[] array = mChildJobStack.ToArray();
		Array.Reverse(array);
		foreach (Job job in array)
		{
			if (job != childJob)
			{
				stack.Push(job);
			}
		}
		mChildJobStack = stack;
	}

	public void start()
	{
		mRunning = true;
		JobManager.instance.StartCoroutine(doWork());
	}

	public IEnumerator startAsCoroutine()
	{
		mRunning = true;
		yield return JobManager.instance.StartCoroutine(doWork());
	}

	public void pause()
	{
		if (mCanBePaused)
		{
			mPaused = true;
		}
	}

	public void unpause()
	{
		if (CanBePaused)
		{
			mPaused = false;
		}
	}

	public void kill()
	{
		mJobWasKilled = true;
		mRunning = false;
		mPaused = false;
	}

	public void kill(float delayInSeconds)
	{
		int dueTime = (int)(delayInSeconds * 1000f);
		new Timer((object obj) =>
		{
			lock (this)
			{
				kill();
			}
		}, null, dueTime, -1);
	}
}
