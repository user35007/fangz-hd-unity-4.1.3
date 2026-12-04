using UnityEngine;

public class SubGUIStarter : MonoBehaviour
{
	public string GUIToActivate;

	public bool OnlyActivateIfMapFlagSet = true;

	private void Start()
	{
		if (!OnlyActivateIfMapFlagSet)
		{
			GUIManager.Instance.DeactivateAll();
			GUIManager.Instance.Activate(GUIToActivate, true);
		}
		else if (DataManager.Instance.StartMainMenuInMap)
		{
			DataManager.Instance.StartMainMenuInMap = false;
			GUIManager.Instance.DeactivateAll();
			GUIManager.Instance.Activate(GUIToActivate, true);
		}
	}
}
