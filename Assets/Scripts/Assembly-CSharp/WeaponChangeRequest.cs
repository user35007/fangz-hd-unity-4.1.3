public class WeaponChangeRequest
{
	public WeaponName weaponName;

	public float time;

	public WeaponChangeRequest(WeaponName wn, float t)
	{
		weaponName = wn;
		time = t;
	}
}
