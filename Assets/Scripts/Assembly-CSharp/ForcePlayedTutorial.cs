public class ForcePlayedTutorial : Entity
{
	private void OnClick()
	{
		DataManager.Instance.PlayedTutorial = true;
		DataManager.Instance.SaveGame();
	}
}
