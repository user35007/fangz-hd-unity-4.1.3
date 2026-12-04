using UnityEngine;

public class PauseButton : MonoBehaviour
{
	public GameObject PauseMenu;

	public void OnClick()
	{
		AudioController.PauseAll();
		Time.timeScale = 0f;
		GUIManager.Instance.ActivateControls("Ingame GUI", false);
		PauseMenu.SetActive(true);
	}
}
