using System.Collections;
using UnityEngine;

public class SubwayCar : Entity
{
	public GameObject[] LeftDoors;

	public GameObject[] RightDoors;

	public void OpenDoors()
	{
		StartJob(OpenDoorsCo());
	}

	public void CloseDoors()
	{
		GameObject[] leftDoors = LeftDoors;
		foreach (GameObject gameObject in leftDoors)
		{
			gameObject.animation.Play("LeftDoorReset");
		}
		GameObject[] rightDoors = RightDoors;
		foreach (GameObject gameObject2 in rightDoors)
		{
			gameObject2.animation.Play("RightDoorReset");
		}
	}

	private IEnumerator OpenDoorsCo()
	{
		yield return new WaitForSeconds(Random.Range(0f, 0.2f));
		AudioController.Play("SubwayOpenDoors");
		GameObject[] leftDoors = LeftDoors;
		foreach (GameObject go in leftDoors)
		{
			go.animation.Play("LeftDoorOpen");
		}
		GameObject[] rightDoors = RightDoors;
		foreach (GameObject go2 in rightDoors)
		{
			go2.animation.Play("RightDoorOpen");
		}
	}
}
