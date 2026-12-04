public class Subway : Entity
{
	private void OnBecameVisible()
	{
		AudioController.Play("SubwayPassing");
		God.Instance.ShakeCamera(4f, 0.02f);
	}
}
