using System;
using System.Collections;
using UnityEngine;

public class SubwayWithDoors : Entity
{
	public tk2dSprite[] RoundtripSubway;

	public SubwayCar[] Cars;

	private Action mTrainStopped;

	private long mStopTrainJobId;

	private long mStoppingJobId;

	public void StopTrain(Action trainStopped)
	{
		mTrainStopped = trainStopped;
		mStopTrainJobId = StartJob(StopTrainCo());
	}

	private void OpenDoors()
	{
		SubwayCar[] cars = Cars;
		foreach (SubwayCar subwayCar in cars)
		{
			subwayCar.OpenDoors();
		}
	}

	private void CloseDoors()
	{
		SubwayCar[] cars = Cars;
		foreach (SubwayCar subwayCar in cars)
		{
			subwayCar.CloseDoors();
		}
	}

	private bool isRoundtripSubwayVisible()
	{
		bool flag = false;
		tk2dSprite[] roundtripSubway = RoundtripSubway;
		foreach (tk2dSprite tk2dSprite2 in roundtripSubway)
		{
			flag |= tk2dSprite2.renderer.isVisible;
		}
		return flag;
	}

	private IEnumerator StopTrainCo()
	{
		while (isRoundtripSubwayVisible())
		{
			yield return null;
		}
		RoundtripSubway[0].transform.parent.gameObject.SetActive(false);
		yield return new WaitForSeconds(4f);
		Stop();
	}

	private void Stop()
	{
		base.animation.Play("SubwayStopping");
		AudioController.Play("SubwayStopping");
		mStoppingJobId = StartJob(Stopping());
	}

	private IEnumerator Stopping()
	{
		yield return new WaitForSeconds(13.5f);
		OpenDoors();
		yield return new WaitForSeconds(2f);
		mTrainStopped();
	}

	public void Cleanup()
	{
		StopJob(mStoppingJobId);
		StopJob(mStopTrainJobId);
		AudioController.Stop("SubwayStopping");
		CloseDoors();
		base.animation.Play("SubwayReset");
		Transform parent = base.transform.parent;
		parent.position = new Vector3(-100f, parent.position.y, parent.position.z);
		RoundtripSubway[0].transform.parent.gameObject.SetActive(true);
	}
}
