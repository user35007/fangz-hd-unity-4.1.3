using System.Collections;
using UnityEngine;

public class MainMenuLightningControl : Entity
{
	public UISprite LightningSprite;

	public GameObject LightningScreen;

	public string LightningSound;

	private bool mHasInitialized;

	private long mLightningJobId;

	private void OnEnable()
	{
		LightningSprite.gameObject.SetActive(false);
		LightningScreen.SetActive(false);
		mLightningJobId = StartJob(Lightning());
	}

	private void OnDisable()
	{
		StopJob(mLightningJobId);
	}

	private IEnumerator Lightning()
	{
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(2f, 5f));
			AudioController.Play(LightningSound);
			LightningSprite.gameObject.SetActive(true);
			LightningSprite.spriteName = "Lightning00";
			yield return new WaitForSeconds(1f / 30f);
			LightningScreen.SetActiveRecursively(true);
			yield return new WaitForSeconds(1f / 30f);
			LightningScreen.SetActiveRecursively(false);
			LightningSprite.spriteName = "Lightning01";
			yield return new WaitForSeconds(1f / 30f);
			LightningScreen.SetActiveRecursively(true);
			yield return new WaitForSeconds(1f / 30f);
			LightningScreen.SetActiveRecursively(false);
			LightningSprite.spriteName = "Lightning02";
			yield return new WaitForSeconds(1f / 30f);
			LightningSprite.gameObject.SetActive(false);
		}
	}
}
