using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
[ExecuteInEditMode]
public class QuickEdit_VertHandleScript : MonoBehaviour
{
	public bool isActive;

	public bool isSelected;

	public int[] myVertIndices;

	public QuickEdit_VertHandleScript()
	{
		myVertIndices = new int[0];
	}

	public virtual void Activate()
	{
		isActive = true;
	}

	public virtual void AddVertIndex(int vertIndex)
	{
		UnityScript.Lang.Array array = new UnityScript.Lang.Array();
		array = myVertIndices;
		array.Add(vertIndex);
		myVertIndices = (int[])array.ToBuiltin(typeof(int));
	}

	public virtual void UpdateAttachedVerts(Mesh theMesh)
	{
		Vector3[] vertices = theMesh.vertices;
		int i = 0;
		int[] array = myVertIndices;
		for (int length = array.Length; i < length; i++)
		{
			vertices[array[i]] = transform.parent.InverseTransformPoint(transform.position);
		}
		theMesh.vertices = vertices;
	}

	public virtual void OnDrawGizmos()
	{
		if (isActive)
		{
			if (isSelected)
			{
				Gizmos.DrawIcon(transform.position, "6by7/VertOn.tga", false);
			}
			else
			{
				Gizmos.DrawIcon(transform.position, "6by7/VertOff.tga", false);
			}
		}
	}

	public virtual void Main()
	{
	}
}
