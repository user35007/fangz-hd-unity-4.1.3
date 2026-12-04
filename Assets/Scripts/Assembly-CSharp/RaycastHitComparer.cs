using System.Collections.Generic;
using UnityEngine;

public class RaycastHitComparer : IComparer<RaycastHit>
{
	public int Compare(RaycastHit ra, RaycastHit rb)
	{
		return ra.point.x.CompareTo(rb.point.x);
	}
}
