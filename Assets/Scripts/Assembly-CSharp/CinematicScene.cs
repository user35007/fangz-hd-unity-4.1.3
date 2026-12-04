public abstract class CinematicScene : Entity
{
	public bool DidDialog;

	protected Player mPlayer;

	protected ActorCamera mActorCamera;

	public abstract void Scene();

	public abstract void Cleanup();
}
