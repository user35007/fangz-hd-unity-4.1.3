using UnityEngine;

public class ColoredLight : MonoBehaviour
{
	private Light _light;

	private ParticleSystem _particleSystem;

	public Color color;

	private void Start()
	{
		_light = base.gameObject.GetComponentInChildren<Light>();
		_particleSystem = base.gameObject.GetComponentInChildren<ParticleSystem>();
		_light.color = color;
		_particleSystem.startColor = color;
	}

	private void Update()
	{
	}
}
