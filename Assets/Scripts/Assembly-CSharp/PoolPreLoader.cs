using System;
using System.Collections;
using UnityEngine;

public class PoolPreLoader : MonoBehaviour
{
	public GameObject[] ObjectsToPreLoad;

	private IEnumerator Start()
	{
		God instance = God.Instance;
		instance.LevelLoadingCallbacks = (Action)Delegate.Combine(instance.LevelLoadingCallbacks, new Action(UnloadEverything));
		for (int i = 0; i < ObjectsToPreLoad.Length; i++)
		{
			ObjectPoolController.Preload(ObjectsToPreLoad[i]);
			yield return null;
		}
		PoolableObject[][] allPooledObjects = new PoolableObject[ObjectsToPreLoad.Length][];
		for (int j = 0; j < ObjectsToPreLoad.Length; j++)
		{
			allPooledObjects[j] = ObjectPoolController.GetAllPoolableObjectsOfMyKind(ObjectsToPreLoad[j], true);
			yield return null;
		}
		bool loadedAll = true;
		do
		{
			loadedAll = true;
			for (int k = 0; k < ObjectsToPreLoad.Length; k++)
			{
				for (int l = 0; l < allPooledObjects[k].Length; l++)
				{
					loadedAll &= allPooledObjects[k][l].GetComponent<LoaderCheck>().HasLoaded;
				}
				yield return null;
			}
			yield return null;
		}
		while (!loadedAll);
		for (int m = 0; m < ObjectsToPreLoad.Length; m++)
		{
			ObjectPoolController.SetAsAvailable(ObjectsToPreLoad[m]);
		}
		yield return null;
		for (int n = 0; n < ObjectsToPreLoad.Length; n++)
		{
			ObjectsToPreLoad[n].SetActive(false);
		}
	}

	private void UnloadEverything()
	{
		PoolableObject[][] array = new PoolableObject[ObjectsToPreLoad.Length][];
		for (int i = 0; i < ObjectsToPreLoad.Length; i++)
		{
			array[i] = ObjectPoolController.GetAllPoolableObjectsOfMyKind(ObjectsToPreLoad[i], true);
		}
		for (int j = 0; j < ObjectsToPreLoad.Length; j++)
		{
			for (int k = 0; k < array[j].Length; k++)
			{
				Actor component = array[j][k].gameObject.GetComponent<Actor>();
				if (component != null)
				{
					if (component.ActorBA != null)
					{
						component.ActorBA.StopAll();
					}
					component.gameObject.SetActive(false);
					component.UnloadEverything();
				}
			}
		}
		for (int l = 0; l < ObjectsToPreLoad.Length; l++)
		{
			Actor component2 = ObjectsToPreLoad[l].gameObject.GetComponent<Actor>();
			if (component2 != null)
			{
				if (component2.ActorBA != null)
				{
					component2.ActorBA.StopAll();
				}
				component2.gameObject.SetActive(false);
				component2.UnloadEverything();
			}
		}
	}
}
