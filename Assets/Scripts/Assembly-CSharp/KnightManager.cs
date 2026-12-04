using System.Collections.Generic;
using UnityEngine;

public class KnightManager : MonoBehaviour
{
	private List<RandomKnight> _knights;

	public GameObject knightPrefab;

	public int numKnights;

	public Rect bounds;

	private void Start()
	{
		_knights = new List<RandomKnight>();
		for (int i = 0; i < numKnights; i++)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(knightPrefab);
			RandomKnight componentInChildren = gameObject.GetComponentInChildren<RandomKnight>();
			componentInChildren.Initialize(this);
			_knights.Add(componentInChildren);
		}
	}

	private void Update()
	{
		foreach (RandomKnight knight in _knights)
		{
			knight.FrameUpdate();
		}
	}
}
