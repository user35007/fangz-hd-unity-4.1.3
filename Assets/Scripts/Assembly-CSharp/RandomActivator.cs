using UnityEngine;

public class RandomActivator : MonoBehaviour
{
	public RAContainer[] Containers;

	public void Energize()
	{
		RAContainer[] containers = Containers;
		foreach (RAContainer rAContainer in containers)
		{
			int max = rAContainer.GOs.Length;
			int num = Random.Range(0, max);
			GameObject[] gOs = rAContainer.GOs;
			foreach (GameObject gameObject in gOs)
			{
				gameObject.SetActive(false);
			}
			rAContainer.GOs[num].SetActive(true);
		}
	}
}
