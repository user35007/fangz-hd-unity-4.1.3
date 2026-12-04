public class ResumeGameButton : Entity
{
	public void OnClick()
	{
		GUIManager.Instance.ActivateControls("Pause menu home GUI", false);
	}

	public void FinishedPlayingAnimation()
	{
		GUIManager.Instance.Exchange("Pause menu home GUI", "Ingame GUI");
	}
}
