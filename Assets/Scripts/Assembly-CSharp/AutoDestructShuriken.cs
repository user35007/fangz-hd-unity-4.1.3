using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class AutoDestructShuriken : MonoBehaviour
{
	private void Update()
	{
		if (!base.particleSystem.IsAlive(true))
		{
			ObjectPoolController.Destroy(base.gameObject);
		}
	}
}
