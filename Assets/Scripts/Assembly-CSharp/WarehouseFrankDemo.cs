using System.Collections;
using UnityEngine;

public class WarehouseFrankDemo : Actor
{
	private enum State
	{
		Idle = 0,
		Running = 1,
		Attacking = 2
	}

	private bool mIsChangingWeapons;

	private WeaponName mCurrentDemoWeapon;

	private WeaponName mNextDemoWeapon;

	private State mCurrentState;

	private Player mPlayer;

	private string mWeaponIdle;

	private string mWeaponIdleToRun;

	private string mWeaponRun;

	private string mWeaponRunSlow;

	private string mWeaponRunToIdle;

	private string mWeaponInIdle;

	private string mWeaponInRun;

	private Transform mMotion;

	private Vector3 mInitPos;

	private float mInitScale;

	private float mWarehouseFrankScale = 1f;

	private float mWarehouseFrankXOffset;

	private float mWarehouseFrankCurrentScale = 1f;

	private float mWarehouseFrankCurrentXOffset;

	private new void Start()
	{
		StartJob(PlayerBlink());
		PlayAnimation("idle no weapons");
	}

	private IEnumerator WeaponIdleRunAnimations()
	{
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.MinRandomIdleRunInterval, mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.MaxRandomIdleRunInterval));
			if (mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomIdleRunAnimation.Length > 0 && !mIsChangingWeapons)
			{
				if (mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomAnimationSound.Length > 0)
				{
					int soundNumber = Random.Range(0, mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomAnimationSound.Length);
					AudioController.Play(mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomAnimationSound[soundNumber]);
				}
				int animNumber = Random.Range(0, mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomIdleRunAnimation.Length);
				PlayAnimation(mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomIdleRunAnimation[animNumber]);
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mPlayer.GetWeapon(mCurrentDemoWeapon).FireArmAnimations.RandomIdleRunAnimation[animNumber])));
			}
		}
	}

	private IEnumerator AdjustScaleAndOffset()
	{
		while (true)
		{
			mWarehouseFrankCurrentScale = Mathf.Lerp(mWarehouseFrankCurrentScale, mWarehouseFrankScale, Time.deltaTime * 10f);
			mWarehouseFrankCurrentXOffset = Mathf.Lerp(mWarehouseFrankCurrentXOffset, mWarehouseFrankXOffset, Time.deltaTime * 10f);
			mTransform.localScale = new Vector3(mWarehouseFrankCurrentScale, mWarehouseFrankCurrentScale, mWarehouseFrankCurrentScale);
			mTransform.position = mInitPos + new Vector3(mWarehouseFrankCurrentXOffset, 0f, 0f);
			yield return null;
		}
	}

	private void SetScaleAndOffset(WeaponName weapon, State state)
	{
		switch (weapon)
		{
		case WeaponName.Bat:
		case WeaponName.Bird:
		case WeaponName.Bowl:
		case WeaponName.Machinegun:
		case WeaponName.Pistol:
			switch (state)
			{
			case State.Idle:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0f;
				break;
			case State.Running:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.1f;
				break;
			}
			break;
		case WeaponName.Bazooka:
			switch (state)
			{
			case State.Idle:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.17f;
				break;
			case State.Running:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.17f;
				break;
			}
			break;
		case WeaponName.Chainsaw:
			switch (state)
			{
			case State.Idle:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.2f;
				break;
			case State.Running:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.2f;
				break;
			}
			break;
		case WeaponName.Club:
		case WeaponName.Axe:
		case WeaponName.Shotgun:
		case WeaponName.Revolver:
			switch (state)
			{
			case State.Idle:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.1f;
				break;
			case State.Running:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.1f;
				break;
			}
			break;
		case WeaponName.Sword:
		case WeaponName.Katana:
		case WeaponName.Flamethrower:
		case WeaponName.Plasmagun:
		case WeaponName.Lightsaber:
			switch (state)
			{
			case State.Idle:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.12f;
				break;
			case State.Running:
				mWarehouseFrankScale = mInitScale;
				mWarehouseFrankXOffset = 0.12f;
				break;
			}
			break;
		case WeaponName.Minigun:
			mWarehouseFrankScale = mInitScale;
			mWarehouseFrankXOffset = 0.25f;
			break;
		}
	}

	private void SetDemoWeapon(WeaponName weaponName)
	{
		mCurrentDemoWeapon = weaponName;
		mWeaponIdle = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.WeaponIdle;
		mWeaponIdleToRun = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.WeaponIdleToRun;
		mWeaponRun = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.WeaponRun;
		mWeaponRunSlow = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.WeaponRunSlow;
		mWeaponRunToIdle = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.WeaponRunToIdle;
		mWeaponInIdle = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.IdleWeaponIn;
		mWeaponInRun = mPlayer.GetWeapon(mCurrentDemoWeapon).BaseAnimations.RunWeaponIn;
		SetScaleAndOffset(weaponName, State.Idle);
	}

	private void SwitchWeapon(WeaponName weaponName)
	{
	}

	private IEnumerator SwitchWeaponCo()
	{
		if (mCurrentState == State.Running)
		{
			PlayAnimation(mWeaponInRun);
			PlayAnimation(mWeaponRun);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mWeaponInRun)));
			if (mCurrentState == State.Running)
			{
				PlayAnimation(mWeaponRun);
			}
		}
		else
		{
			PlayAnimation(mWeaponInIdle);
			PlayAnimation(mWeaponIdle);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mWeaponInIdle)));
			if (mCurrentState == State.Idle)
			{
				ActorBA[mPlayer.BaseIdle].time = 0f;
				ActorBA[mWeaponIdle].time = 0f;
				PlayAnimation(mPlayer.BaseIdle);
				PlayAnimation(mWeaponIdle);
			}
		}
		mIsChangingWeapons = false;
	}

	private IEnumerator PlayWeaponAnimations(WeaponAnimation[] weaponAnims)
	{
		for (int n = 0; n < weaponAnims.Length; n++)
		{
			if (weaponAnims[n].SwingSound != string.Empty)
			{
				AudioController.Play(weaponAnims[n].SwingSound);
			}
			if (weaponAnims[n].GruntSound != string.Empty)
			{
				AudioController.Play(weaponAnims[n].GruntSound);
			}
			if (weaponAnims[n].AnimTime == 0f)
			{
				PlayAnimation(weaponAnims[n].Anim, PlayMode.StopAll);
				for (int m = 0; m < weaponAnims[n].ConcurrentAnimations.Length; m++)
				{
					PlayAnimation(weaponAnims[n].ConcurrentAnimations[m]);
				}
				yield return StartCoroutine(StartJobAsCoroutine(WaitForAnimPlusOneFrame(weaponAnims[n].Anim)));
			}
			else
			{
				PlayAnimation(weaponAnims[n].Anim, PlayMode.StopAll);
				for (int i = 0; i < weaponAnims[n].ConcurrentAnimations.Length; i++)
				{
					PlayAnimation(weaponAnims[n].ConcurrentAnimations[i]);
				}
				yield return new WaitForSeconds(weaponAnims[n].AnimTime);
			}
		}
		yield return null;
	}

	public void WeaponSwitch(WeaponName weapon)
	{
		if (weapon != mCurrentDemoWeapon)
		{
			SwitchWeapon(weapon);
		}
	}

	private IEnumerator PlayerBlink()
	{
		while (true)
		{
			yield return new WaitForSeconds(Random.Range(0.5f, 2.5f));
			if (ActorBA != null)
			{
				PlayAnimation("blink");
			}
		}
	}

	private IEnumerator DemoCo()
	{
		SwitchWeapon(mCurrentDemoWeapon);
		ActorBA.Play(mPlayer.BaseIdle);
		ActorBA.Play(mWeaponIdle);
		yield return new WaitForSeconds(1f);
		while (true)
		{
			mCurrentState = State.Idle;
			SetScaleAndOffset(mCurrentDemoWeapon, mCurrentState);
			ActorBA.Play(mPlayer.BaseIdle);
			ActorBA.Play(mWeaponIdle);
			yield return new WaitForSeconds(Random.Range(2.5f, 5f));
			mCurrentState = State.Running;
			if (ActorBA.IsPlaying(mWeaponInIdle))
			{
				float animTime = ActorBA[mWeaponInIdle].time;
				StopAnimation(mWeaponInIdle);
				ActorBA[mWeaponInRun].time = animTime;
				PlayAnimation(mWeaponInRun);
			}
			SetScaleAndOffset(mCurrentDemoWeapon, mCurrentState);
			PlayAnimation(mPlayer.BaseIdleToRun);
			PlayAnimation(mWeaponIdleToRun);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mPlayer.BaseIdleToRun)));
			ActorBA.Play(mPlayer.BaseRun);
			ActorBA.Play(mWeaponRun);
			yield return new WaitForSeconds(Random.Range(2.5f, 5f));
			mCurrentState = State.Idle;
			SetScaleAndOffset(mCurrentDemoWeapon, mCurrentState);
			if (ActorBA.IsPlaying(mWeaponInRun))
			{
				float animTime2 = ActorBA[mWeaponInRun].time;
				StopAnimation(mWeaponInRun);
				ActorBA[mWeaponInIdle].time = animTime2;
				PlayAnimation(mWeaponInIdle);
			}
			ActorBA.Play(mPlayer.BaseRunToIdle);
			ActorBA.Play(mWeaponRunToIdle);
			yield return StartCoroutine(StartJobAsCoroutine(WaitForAnim(mPlayer.BaseRunToIdle)));
		}
	}
}
