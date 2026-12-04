using System.Collections;
using UnityEngine;

public class ParticleTester : MonoBehaviour
{
	public ParticleSystem PS1;

	public ParticleSystem PS2;

	private IEnumerator Start()
	{
		while (true)
		{
			yield return new WaitForSeconds(3f);
			PS1.Play();
			yield return new WaitForSeconds(3f);
			PS1.Stop();
			PS2.Play();
			yield return new WaitForSeconds(3f);
			PS2.Stop();
		}
	}
}
