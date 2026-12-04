using System.Collections;
using UnityEngine;

public class PanelStaticTimer : MonoBehaviour
{
	public float TimeNotStatic;

	private void Start()
	{
		StartCoroutine(NotStatic());
	}

	private IEnumerator NotStatic()
	{
		UIPanel panel = GetComponent<UIPanel>();
		panel.widgetsAreStatic = false;
		yield return new WaitForSeconds(TimeNotStatic);
		panel.widgetsAreStatic = true;
	}
}
