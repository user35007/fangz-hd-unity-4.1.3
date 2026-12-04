using UnityEngine;

public class WeaponViewer : MonoBehaviour
{
	private UIFilledSprite Filler;

	private UISprite WeaponIcon;

	private void Awake()
	{
		WeaponIcon = GameObject.FindGameObjectWithTag("WeaponIcon").GetComponent<UISprite>();
		Filler = GameObject.FindGameObjectWithTag("Filler").GetComponent<UIFilledSprite>();
	}

	public void SetWeapon(string weapon)
	{
		if (WeaponIcon == null)
		{
			WeaponIcon = GameObject.FindGameObjectWithTag("WeaponIcon").GetComponent<UISprite>();
		}
		if (Filler == null)
		{
			Filler = GameObject.FindGameObjectWithTag("Filler").GetComponent<UIFilledSprite>();
		}
		WeaponIcon.spriteName = weapon;
		WeaponIcon.MakePixelPerfect();
	}

	public void SetSweat(float percentage)
	{
		Filler.fillAmount = percentage;
	}
}
