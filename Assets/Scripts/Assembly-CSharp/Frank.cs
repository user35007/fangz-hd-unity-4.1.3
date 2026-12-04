using System.Collections;
using SmoothMoves;
using UnityEngine;

public class Frank : TextureFunctionMonoBehaviour
{
	private enum PlayerWeapon
	{
		bat = 0,
		club = 1,
		shotgun = 2,
		machinegun = 3,
		flamethrower = 4,
		plasmagun = 5,
		bazooka = 6,
		katana = 7,
		lightsaber = 8,
		sword = 9,
		axe = 10,
		chainsaw = 11,
		bowl = 12,
		bird = 13
	}

	public BoneAnimation frankAnimation;

	public GUIText text;

	public Transform Shadow;

	public Transform Motion;

	public AudioSource music;

	public AudioSource sounds;

	public AudioSource soundsLoops;

	public AudioClip backgroundMusic;

	public AudioClip chargeUp;

	public AudioClip ballLoop;

	public AudioClip plasmaShot;

	private Vector3 lastMotionPos = Vector3.zero;

	private void UserTrigger(UserTriggerEvent ute)
	{
	}

	private IEnumerator StartShootLights()
	{
		string[] BackGlow = new string[5] { "BackGlow00", "BackGlow01", "BackGlow02", "BackGlow03", "BackGlow04" };
		string[] FrontGlow = new string[5] { "FrontGlow00", "FrontGlow01", "FrontGlow02", "FrontGlow03", "FrontGlow04" };
		for (int n = 0; n < BackGlow.Length; n++)
		{
			Color c = new Color(1f, 1f, 1f, 0f);
			frankAnimation.SetBoneColor(BackGlow[n], c);
			frankAnimation.SetBoneColor(FrontGlow[n], c);
		}
		frankAnimation.UpdateBoneColors();
		float startTime = Time.time;
		float[] currentPowerBack = new float[5];
		for (int i = 0; i < 5; i++)
		{
			currentPowerBack[i] = 0f;
		}
		bool[] backReachedFullLight = new bool[5];
		for (int j = 0; j < 5; j++)
		{
			backReachedFullLight[j] = false;
		}
		int currentBackLight = 4;
		float incUpSpeed = 4f;
		float incDownSpeed = -2f;
		float inc = 4f;
		float delayBetweenLights = 0.1f;
		Color col = new Color(1f, 1f, 1f, 0f);
		float lastTimeSwitchedLights = Time.time;
		while (Time.time - startTime < 1f)
		{
			currentPowerBack[currentBackLight] += inc * Time.deltaTime;
			backReachedFullLight[currentBackLight] = false;
			if (currentPowerBack[currentBackLight] > 1f)
			{
				currentPowerBack[currentBackLight] = 1f;
				backReachedFullLight[currentBackLight] = true;
			}
			for (int k = 0; k < 5; k++)
			{
				if (k != currentBackLight && backReachedFullLight[k])
				{
					currentPowerBack[k] += incDownSpeed * Time.deltaTime;
					if (currentPowerBack[k] < 0f)
					{
						currentPowerBack[k] = 0f;
						backReachedFullLight[k] = false;
					}
				}
				else if (k != currentBackLight && !backReachedFullLight[k] && currentPowerBack[k] != 0f)
				{
					currentPowerBack[k] += incUpSpeed * Time.deltaTime;
					if (currentPowerBack[k] > 1f)
					{
						currentPowerBack[k] = 1f;
						backReachedFullLight[k] = true;
					}
				}
			}
			for (int l = 0; l < 5; l++)
			{
				col.a = currentPowerBack[l];
				frankAnimation.SetBoneColor(BackGlow[l], col);
			}
			frankAnimation.UpdateBoneColors();
			if (Time.time - lastTimeSwitchedLights > delayBetweenLights)
			{
				currentBackLight--;
				lastTimeSwitchedLights = Time.time;
				if (currentBackLight < 0)
				{
					currentBackLight = 4;
				}
				delayBetweenLights *= 0.9f;
			}
			yield return null;
		}
		startTime = Time.time;
		float[] currentPowerFront = new float[5];
		for (int m = 0; m < 5; m++)
		{
			currentPowerFront[m] = 0f;
		}
		bool[] frontReachedFullLight = new bool[5];
		for (int num = 0; num < 5; num++)
		{
			backReachedFullLight[num] = false;
		}
		int currentFrontLight = 4;
		incUpSpeed = 4f;
		incDownSpeed = -2f;
		inc = 4f;
		delayBetweenLights = 0.1f;
		float roundTripDelay = 0.3f;
		float lastTimeRoundTrip = Time.time;
		bool inRoundTrip = false;
		lastTimeSwitchedLights = Time.time;
		while (Time.time - startTime < 1f)
		{
			if (!inRoundTrip)
			{
				currentPowerFront[currentFrontLight] += inc * Time.deltaTime;
				frontReachedFullLight[currentFrontLight] = false;
				if (currentPowerFront[currentFrontLight] > 1f)
				{
					currentPowerFront[currentFrontLight] = 1f;
					frontReachedFullLight[currentFrontLight] = true;
				}
				for (int num2 = 0; num2 < 5; num2++)
				{
					if (num2 != currentFrontLight && frontReachedFullLight[num2])
					{
						currentPowerFront[num2] += incDownSpeed * Time.deltaTime;
						if (currentPowerFront[num2] < 0f)
						{
							currentPowerFront[num2] = 0f;
							frontReachedFullLight[num2] = false;
						}
					}
					else if (num2 != currentFrontLight && !frontReachedFullLight[num2] && currentPowerFront[num2] != 0f)
					{
						currentPowerFront[num2] += incUpSpeed * Time.deltaTime;
						if (currentPowerFront[num2] > 1f)
						{
							currentPowerFront[num2] = 1f;
							frontReachedFullLight[num2] = true;
						}
					}
				}
				for (int num3 = 0; num3 < 5; num3++)
				{
					col.a = currentPowerFront[num3];
					frankAnimation.SetBoneColor(FrontGlow[num3], col);
				}
				frankAnimation.UpdateBoneColors();
			}
			if (Time.time - lastTimeSwitchedLights > delayBetweenLights)
			{
				currentFrontLight--;
				lastTimeSwitchedLights = Time.time;
				if (currentFrontLight < 0)
				{
					if (!inRoundTrip)
					{
						inRoundTrip = true;
						lastTimeRoundTrip = Time.time;
					}
					if (Time.time - lastTimeRoundTrip > roundTripDelay)
					{
						currentFrontLight = 4;
						inRoundTrip = false;
						lastTimeSwitchedLights = Time.time;
					}
				}
				if (!inRoundTrip)
				{
					delayBetweenLights *= 0.9f;
				}
			}
			yield return null;
			yield return null;
		}
	}

	private IEnumerator AllLightsPulse()
	{
		string[] BackGlow = new string[5] { "BackGlow00", "BackGlow01", "BackGlow02", "BackGlow03", "BackGlow04" };
		string[] FrontGlow = new string[5] { "FrontGlow00", "FrontGlow01", "FrontGlow02", "FrontGlow03", "FrontGlow04" };
		for (int n = 0; n < BackGlow.Length; n++)
		{
			Color c = new Color(1f, 1f, 1f, 1f);
			frankAnimation.SetBoneColor(BackGlow[n], c);
			frankAnimation.SetBoneColor(FrontGlow[n], c);
		}
		frankAnimation.UpdateBoneColors();
		float upSpeed = 15f;
		float downSpeed = 4f;
		Color col = new Color(1f, 1f, 1f, 1f);
		while (true)
		{
			if (col.a > 0f)
			{
				for (int i = 0; i < BackGlow.Length; i++)
				{
					frankAnimation.SetBoneColor(BackGlow[i], col);
					frankAnimation.SetBoneColor(FrontGlow[i], col);
				}
				frankAnimation.UpdateBoneColors();
				col.a -= downSpeed * Time.deltaTime;
				yield return null;
				yield return null;
				continue;
			}
			while (col.a <= 1f)
			{
				for (int j = 0; j < BackGlow.Length; j++)
				{
					frankAnimation.SetBoneColor(BackGlow[j], col);
					frankAnimation.SetBoneColor(FrontGlow[j], col);
				}
				frankAnimation.UpdateBoneColors();
				col.a += upSpeed * Time.deltaTime;
				yield return null;
				yield return null;
			}
			yield return new WaitForSeconds(0.2f);
		}
	}

	private IEnumerator LoopSounds()
	{
		music.clip = backgroundMusic;
		music.loop = true;
		music.volume = 0.3f;
		music.Play();
		yield return new WaitForSeconds(4f);
		while (true)
		{
			sounds.PlayOneShot(chargeUp);
			yield return new WaitForSeconds(chargeUp.length - 2.5f);
			soundsLoops.clip = ballLoop;
			soundsLoops.volume = 1f;
			soundsLoops.loop = true;
			soundsLoops.Play();
			yield return new WaitForSeconds(5f);
			sounds.PlayOneShot(plasmaShot);
			while (soundsLoops.volume > 0f)
			{
				soundsLoops.volume -= 3f * Time.deltaTime;
				yield return null;
			}
			yield return new WaitForSeconds(3f);
		}
	}

	private IEnumerator KatanaAttacks()
	{
		Motion = base.transform.Find("Root/Motion");
		Vector3 startPos = base.transform.position;
		while (true)
		{
			lastMotionPos = Vector3.zero;
			frankAnimation.Play("katana preattack01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["katana preattack01"].length / frankAnimation["katana preattack01"].speed);
			yield return null;
			frankAnimation.Stop("katana preattack01");
			frankAnimation.Play("katana attack01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["katana attack01"].length);
			frankAnimation.Stop("katana attack01");
			frankAnimation.Play("katana preattack02", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana preattack02"].length);
			frankAnimation.Stop("katana preattack02");
			frankAnimation.Play("katana attack02", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana attack02"].length);
			frankAnimation.Stop("katana attack02");
			frankAnimation.Play("katana preattack03", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana preattack03"].length);
			frankAnimation.Stop("katana preattack03");
			frankAnimation.Play("katana attack03", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana attack03"].length);
			frankAnimation.Stop("katana attack03");
			frankAnimation.Play("katana preattack04", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana preattack04"].length);
			frankAnimation.Play("katana attack04", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana attack04"].length);
			frankAnimation.Stop("katana preattack04");
			frankAnimation.Play("katana preattack05_01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["katana preattack05_01"].length);
			frankAnimation.Stop("katana preattack05_01");
			frankAnimation.Play("katana preattack05_02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["katana preattack05_02"].length);
			frankAnimation.Stop("katana preattack05_02");
			frankAnimation.Play("katana preattack05_03", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Stop("katana preattack05_03");
			frankAnimation.Play("katana preattack05_04", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Stop("katana preattack05_04");
			frankAnimation.Play("katana preattack05_05", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Stop("katana preattack05_05");
			frankAnimation.Play("katana preattack05_06", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Stop("katana preattack05_06");
			frankAnimation.Play("katana preattack05_07", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Stop("katana preattack05_07");
			frankAnimation.Play("katana attack05", PlayMode.StopAll);
			yield return new WaitForSeconds(0.5f);
			frankAnimation.Stop("katana attack05");
			frankAnimation.Play("base stop strike front", PlayMode.StopSameLayer);
			frankAnimation.Play("katana stop strike front", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["katana stop strike front"].length);
			frankAnimation.Play("base idle", PlayMode.StopSameLayer);
			frankAnimation.Play("katana idle", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(2f);
		}
	}

	private IEnumerator BatAttacks()
	{
		Motion = base.transform.Find("Root/Motion");
		Vector3 startPos = base.transform.position;
		while (true)
		{
			lastMotionPos = Vector3.zero;
			frankAnimation.Play("bat pre_swing01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing01"].length);
			frankAnimation.Play("bat swing01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing01"].length);
			frankAnimation.Play("bat pre_swing02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing02"].length);
			frankAnimation.Play("bat swing_02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing_02"].length);
			frankAnimation.Play("bat pre_swing03", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing03"].length);
			frankAnimation.Play("bat swing03", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing03"].length);
			frankAnimation.Play("bat pre_swing04_01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing04_01"].length);
			frankAnimation.Play("bat pre_swing04_03", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing04_03"].length);
			frankAnimation.Play("bat swing06", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing06"].length);
			frankAnimation.Play("bat post_swing06_01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat post_swing06_01"].length);
			frankAnimation.Play("bat post_swing06_02", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_03", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_04", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_05", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_06", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat swing_05", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing_05"].length);
			yield return new WaitForSeconds(0.4f);
			frankAnimation.Play("base stop strike back", PlayMode.StopAll);
			frankAnimation.Play("bat stop strike back", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["base stop strike back"].length);
			frankAnimation.Play("base idle", PlayMode.StopSameLayer);
			frankAnimation.Play("bat idle", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(2f);
		}
	}

	private IEnumerator ClubAttacks()
	{
		Motion = base.transform.Find("Root/Motion");
		Vector3 startPos = base.transform.position;
		while (true)
		{
			lastMotionPos = Vector3.zero;
			frankAnimation.Play("club pre attack 01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club pre attack 01"].length);
			frankAnimation.Play("club attack 01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club attack 01"].length);
			frankAnimation.Play("club attack 01 pose", PlayMode.StopAll);
			yield return new WaitForSeconds(0.7f);
			frankAnimation.Play("club pre attack 02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club pre attack 02"].length);
			frankAnimation.Play("club attack 02_00", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club attack 02_00"].length);
			frankAnimation.Play("club attack 02_01", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_02", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_03", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_04", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_05", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_06", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club attack 02_06"].length);
			frankAnimation.Play("club attack 02 pose", PlayMode.StopAll);
			yield return new WaitForSeconds(0.7f);
			frankAnimation.Play("base stop strike front", PlayMode.StopAll);
			frankAnimation.Play("club stop strike front", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["base stop strike back"].length);
			frankAnimation.Play("base idle", PlayMode.StopSameLayer);
			frankAnimation.Play("club idle", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(2f);
		}
	}

	private IEnumerator BazookaAttacks()
	{
		string weapon = "bazooka";
		frankAnimation.Play("bazooka idle shoot", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka idle shoot"].length);
		frankAnimation.Play("bazooka idle reload", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka idle reload"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(weapon + " idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("bazooka idle shoot", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka idle shoot"].length);
		frankAnimation.Play("bazooka idle reload", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka idle reload"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(weapon + " idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base idle to run", PlayMode.StopSameLayer);
		frankAnimation.Play(weapon + " idle to run", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base idle to run"].length);
		frankAnimation.Play("base run", PlayMode.StopSameLayer);
		frankAnimation.Play(weapon + " run", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("bazooka run shoot", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka idle shoot"].length);
		frankAnimation.Play("bazooka run reload", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka run reload"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("bazooka run shoot", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka idle shoot"].length);
		frankAnimation.Play("bazooka run reload", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["bazooka run reload"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base run to idle", PlayMode.StopSameLayer);
		frankAnimation.Play(weapon + " run to idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base run to idle"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(weapon + " idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
	}

	private IEnumerator LightsaberAttacks()
	{
		Motion = base.transform.Find("Root/Motion");
		Vector3 startPos = base.transform.position;
		while (true)
		{
			lastMotionPos = Vector3.zero;
			frankAnimation.Stop("lightsaber glow");
			frankAnimation.Stop("base run");
			frankAnimation.Stop("lightsaber run");
			frankAnimation.Play("lightsaber preattack01", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber preattack01"].length / frankAnimation["lightsaber preattack01"].speed);
			yield return null;
			frankAnimation.Stop("lightsaber preattack01");
			frankAnimation.Play("lightsaber attack01", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber attack01"].length);
			frankAnimation.Stop("lightsaber attack01");
			frankAnimation.Play("lightsaber attack02", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber attack02"].length);
			frankAnimation.Stop("lightsaber attack02");
			frankAnimation.Play("lightsaber preattack03", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber preattack03"].length);
			frankAnimation.Stop("lightsaber preattack03");
			frankAnimation.Play("lightsaber attack03", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber attack03"].length);
			frankAnimation.Stop("lightsaber attack03");
			frankAnimation.Play("lightsaber attack04", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber attack04"].length);
			frankAnimation.Stop("lightsaber preattack04");
			frankAnimation.Play("lightsaber attack05", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber attack05"].length);
			frankAnimation.Stop("lightsaber attack05");
			frankAnimation.Play("lightsaber attack06", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber attack06"].length);
			frankAnimation.Stop("lightsaber attack06");
			frankAnimation.Play("lightsaber glow", PlayMode.StopSameLayer);
			frankAnimation.Play("lightsaber attack06 pose", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(1f);
			frankAnimation.Play("base stop strike front", PlayMode.StopSameLayer);
			frankAnimation.Play("lightsaber stop strike front", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["lightsaber stop strike front"].length);
			frankAnimation.Play("base idle", PlayMode.StopSameLayer);
			frankAnimation.Play("lightsaber idle", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(1f);
			frankAnimation.Stop("base idle");
			frankAnimation.Stop("lightsaber idle");
		}
	}

	private IEnumerator SwordAttacks()
	{
		Motion = base.transform.Find("Root/Motion");
		Vector3 startPos = base.transform.position;
		while (true)
		{
			lastMotionPos = Vector3.zero;
			frankAnimation.Play("sword pre_swing01", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword pre_swing01"].length / frankAnimation["sword pre_swing01"].speed);
			yield return null;
			frankAnimation.Stop("sword pre_swing01");
			frankAnimation.Play("sword swing01", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword swing01"].length);
			yield return null;
			frankAnimation.Stop("sword swing01");
			yield return new WaitForSeconds(0.1f);
			frankAnimation.Play("sword pre_swing02", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword pre_swing02"].length / frankAnimation["sword pre_swing02"].speed);
			yield return null;
			frankAnimation.Stop("sword pre_swing02");
			frankAnimation.Play("sword swing02", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword swing02"].length);
			yield return null;
			frankAnimation.Stop("sword swing02");
			yield return new WaitForSeconds(0.1f);
			frankAnimation.Play("sword pre_swing03_1", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword pre_swing03_1"].length / frankAnimation["sword pre_swing03_1"].speed);
			yield return null;
			frankAnimation.Stop("sword pre_swing03_1");
			frankAnimation.Play("sword pre_swing03_2", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword pre_swing03_2"].length / frankAnimation["sword pre_swing03_2"].speed);
			yield return null;
			frankAnimation.Stop("sword pre_swing03_2");
			frankAnimation.Play("sword swing03", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword swing03"].length);
			yield return null;
			frankAnimation.Stop("sword swing03");
			frankAnimation.Play("sword post swing03", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["sword post swing03"].length);
			yield return null;
			frankAnimation.Stop("sword post swing03");
			frankAnimation.Play("base idle", PlayMode.StopSameLayer);
			frankAnimation.Play("sword idle", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(2f);
			frankAnimation.Stop("base idle");
			frankAnimation.Stop("sword idle");
		}
	}

	private IEnumerator AxeAttacks()
	{
		Motion = base.transform.Find("Root/Motion");
		Vector3 startPos = base.transform.position;
		while (true)
		{
			lastMotionPos = Vector3.zero;
			frankAnimation.Play("axe preattack01", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["axe preattack01"].length / frankAnimation["axe preattack01"].speed);
			yield return null;
			frankAnimation.Stop("sword preattack01");
			frankAnimation.Play("axe attack01", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["axe attack01"].length);
			yield return null;
			frankAnimation.Stop("axe attack01");
			frankAnimation.Play("axe attack02", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["axe attack02"].length);
			yield return null;
			frankAnimation.Stop("axe attack02");
			yield return new WaitForSeconds(0.3f);
			frankAnimation.Play("base stop strike front", PlayMode.StopSameLayer);
			frankAnimation.Play("axe stop strike front", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(frankAnimation["axe stop strike front"].length);
			frankAnimation.Play("base idle", PlayMode.StopSameLayer);
			frankAnimation.Play("axe idle", PlayMode.StopSameLayer);
			yield return new WaitForSeconds(0.2f);
			frankAnimation.Stop("base idle");
			frankAnimation.Stop("axe idle");
		}
	}

	private IEnumerator Start()
	{
		frankAnimation.RegisterUserTriggerDelegate(UserTrigger);
		Shadow = base.transform.Find("Root/Shadow/Shadow_Sprite");
		while (true)
		{
			yield return StartCoroutine(PlayFirearmAnimations(PlayerWeapon.bird));
		}
	}

	private void LateUpdate()
	{
		if (Motion != null)
		{
			Vector3 vector = Motion.transform.localPosition - lastMotionPos;
			if (vector.x < 0f)
			{
				lastMotionPos = Motion.transform.localPosition;
				base.transform.position += vector;
			}
			Motion.transform.localPosition = Vector3.zero;
		}
	}

	private IEnumerator RandomBirdGroundAnim()
	{
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(1f, 2f));
			if (Random.Range(0, 5) < 3)
			{
				frankAnimation.Play("bird ground beep1", PlayMode.StopSameLayer);
			}
			else
			{
				frankAnimation.Play("bird ground beep2", PlayMode.StopSameLayer);
			}
		}
	}

	private IEnumerator RandomBirdAirAnim()
	{
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(1f, 2f));
			if (Random.Range(0, 5) < 3)
			{
				frankAnimation.Play("bird air beep1", PlayMode.StopSameLayer);
			}
			else
			{
				frankAnimation.Play("bird air beep2", PlayMode.StopSameLayer);
			}
		}
	}

	private IEnumerator PlayFirearmAnimations(PlayerWeapon weapon)
	{
		bool hasStartFire = false;
		bool hasReload = false;
		switch (weapon)
		{
		case PlayerWeapon.machinegun:
			hasStartFire = true;
			hasReload = false;
			break;
		case PlayerWeapon.shotgun:
			hasStartFire = false;
			hasReload = true;
			break;
		case PlayerWeapon.flamethrower:
			hasReload = true;
			break;
		}
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle weapon in"), PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		StartCoroutine("RandomBirdAirAnim");
		yield return new WaitForSeconds(Random.Range(2f, 12f));
		StopCoroutine("RandomBirdAirAnim");
		frankAnimation.Play("bird shoot", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["bird shoot"].length);
		yield return null;
		frankAnimation.Play("bird stop shoot", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["bird stop shoot"].length);
		yield return null;
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		StartCoroutine("RandomBirdAirAnim");
		yield return new WaitForSeconds(5f);
		StopCoroutine("RandomBirdAirAnim");
		frankAnimation.Play("base fall01", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " fall01"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base fall02", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " fall02"), PlayMode.StopSameLayer);
		StartCoroutine("RandomBirdGroundAnim");
		yield return new WaitForSeconds(3f);
		StopCoroutine("RandomBirdGroundAnim");
		frankAnimation.Play("base getup", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " getup"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base getup"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base fall02_death", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " fall02_death"), PlayMode.StopSameLayer);
		StartCoroutine("RandomBirdGroundAnim");
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base death twitch", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death twitch"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base death twitch", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death twitch"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(1f);
		StopCoroutine("RandomBirdGroundAnim");
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base idle to run", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle to run"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base idle to run"].length);
		frankAnimation.Play("base run", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " run"), PlayMode.StopSameLayer);
		StartCoroutine("RandomBirdAirAnim");
		yield return new WaitForSeconds(2f);
		frankAnimation.Play(string.Concat(weapon, " run weapon in"), PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " run"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		StopCoroutine("RandomBirdAirAnim");
		frankAnimation.Play("base run to idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " run to idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base run to idle"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base hit1", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " hit1"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base hit1"].length);
		frankAnimation.Play("base stop hit1", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " stop hit1"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base stop hit1"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base hit2", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " hit2"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base hit2"].length);
		frankAnimation.Play("base stop hit2", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " stop hit2"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base stop hit2"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base ko1", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " ko1"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base ko1"].length);
		frankAnimation.Play("base ko2", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " ko2"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base ko2"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base getup", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " getup"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base getup"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base death01", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death01"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death01"].length);
		frankAnimation.Play("base death02", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death02"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death02"].length);
		frankAnimation.Play("base death twitch", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death twitch"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base death twitch", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death twitch"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base death twitch", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " death twitch"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base startjump", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " startjump"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base startjump"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base jumpup", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " jumpup"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base jumpup"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base jumpdown", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " jumpdown"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base jumpdown"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base land", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " land"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base land"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base cakeimpact1", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " ko1"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base cakeimpact1"].length);
		frankAnimation.Play("base ko2", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " ko2"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base ko2"].length);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base getup", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " getup"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(frankAnimation["base getup"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play(string.Concat(weapon, " idle"), PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
	}

	private IEnumerator PlayAllMeleeAnims(bool bat)
	{
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base idle to run", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base idle to run"].length);
		frankAnimation.Play("base run", PlayMode.StopSameLayer);
		frankAnimation.Play("melee run", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(2f);
		frankAnimation.Play("base run to idle", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base run to idle"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base hit1", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base hit1"].length);
		frankAnimation.Play("base stop hit1", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base stop hit1"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base hit2", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base hit2"].length);
		frankAnimation.Play("base stop hit2", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base stop hit2"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base ko1", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base ko1"].length);
		frankAnimation.Play("base ko2", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base ko2"].length);
		frankAnimation.Play("base getup", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base getup"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base death01", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base death01"].length);
		frankAnimation.Play("base death02", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base death02"].length);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base death twitch", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base death twitch", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base death twitch"].length);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base stop strike front", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base stop strike front"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base stop strike back", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base stop strike back"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base fall01", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base fall01"].length);
		frankAnimation.Play("base fall02", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base fall02"].length);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base fall01", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base fall01"].length);
		frankAnimation.Play("base fall02_death", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base fall02_death"].length);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base startjump", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base startjump"].length);
		frankAnimation.Play("base jumpup", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base jumpup"].length);
		frankAnimation.Play("base jumpdown", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base jumpdown"].length);
		frankAnimation.Play("base land", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base land"].length);
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
		frankAnimation.Play("base cakeimpact1", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base cakeimpact1"].length);
		frankAnimation.Play("base ko2", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base ko2"].length);
		frankAnimation.Play("base getup", PlayMode.StopAll);
		yield return new WaitForSeconds(frankAnimation["base getup"].length);
		if (bat)
		{
			frankAnimation.Play("bat pre_swing01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing01"].length);
			frankAnimation.Play("bat swing01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing01"].length);
			frankAnimation.Play("bat pre_swing02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing02"].length);
			frankAnimation.Play("bat swing_02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing_02"].length);
			frankAnimation.Play("bat pre_swing03", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing03"].length);
			frankAnimation.Play("bat swing03", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing03"].length);
			frankAnimation.Play("bat pre_swing04_01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing04_01"].length);
			frankAnimation.Play("bat pre_swing04_03", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat pre_swing04_03"].length);
			frankAnimation.Play("bat swing06", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing06"].length);
			frankAnimation.Play("bat post_swing06_01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat post_swing06_01"].length);
			frankAnimation.Play("bat post_swing06_02", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_03", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_04", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_05", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat post_swing06_06", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("bat swing_05", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["bat swing_05"].length);
			yield return new WaitForSeconds(0.4f);
			frankAnimation.Play("base stop strike back", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["base stop strike back"].length);
			bat = false;
		}
		else
		{
			frankAnimation.Play("club pre attack 01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club pre attack 01"].length);
			frankAnimation.Play("club attack 01", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club attack 01"].length);
			frankAnimation.Play("club attack 01 pose", PlayMode.StopAll);
			yield return new WaitForSeconds(0.7f);
			frankAnimation.Play("club pre attack 02", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club pre attack 02"].length);
			frankAnimation.Play("club attack 02_00", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club attack 02_00"].length);
			frankAnimation.Play("club attack 02_01", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_02", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_03", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_04", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_05", PlayMode.StopAll);
			yield return new WaitForSeconds(0.034f);
			frankAnimation.Play("club attack 02_06", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["club attack 02_06"].length);
			frankAnimation.Play("club attack 02 pose", PlayMode.StopAll);
			yield return new WaitForSeconds(0.7f);
			frankAnimation.Play("base stop strike front", PlayMode.StopAll);
			yield return new WaitForSeconds(frankAnimation["base stop strike back"].length);
			bat = true;
		}
		frankAnimation.Play("base idle", PlayMode.StopSameLayer);
		frankAnimation.Play("melee idle", PlayMode.StopSameLayer);
		yield return new WaitForSeconds(1f);
	}
}
