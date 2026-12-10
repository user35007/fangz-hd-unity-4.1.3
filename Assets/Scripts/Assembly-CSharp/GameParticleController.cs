using System.Collections;
using UnityEngine;

public class GameParticleController : Entity
{
	private static GameParticleController mInstance;

	private Transform mPlayerTransform;

	private Transform mPlayerTextTransform;

	private Transform mFirearmTip;

	private Transform mFirearmBack;

	private Transform mShotgunTip;

	public GameObject[] BloodSplats;

	public ParticleSystem BloodDropEmitter;

	public GameObject MachinegunTrailEmitterLeft;

	private Transform mMachinegunTrailEmitterLeftTransform;

	private ParticleSystem mMachineGunTrailPSLeft;

	public Vector3 MachinegunTrailOffsetLeft;

	public GameObject MachinegunTrailEmitterRight;

	private Transform mMachinegunTrailEmitterRightTransform;

	private ParticleSystem mMachineGunTrailPSRight;

	public Vector3 MachinegunTrailOffsetRight;

	public GameObject MachinegunShellEmitterRight;

	private Transform mMachineGunShellEmitterRightTransform;

	private ParticleSystem mMachineGunShellPSRight;

	public Vector3 MachineGunShellRightOffset;

	public GameObject MachinegunShellEmitterLeft;

	private Transform mMachineGunShellEmitterLeftTransform;

	private ParticleSystem mMachineGunShellPSLeft;

	public Vector3 MachineGunShellLeftOffset;

	public GameObject MinigunTrailEmitterLeft;

	private Transform mMinigunTrailEmitterLeftTransform;

	private ParticleSystem mMinigunTrailPSLeft;

	public Vector3 MinigunTrailOffsetLeft;

	public GameObject MinigunTrailEmitterRight;

	private Transform mMinigunTrailEmitterRightTransform;

	private ParticleSystem mMinigunTrailPSRight;

	public Vector3 MinigunTrailOffsetRight;

	public GameObject MinigunShellEmitterRight;

	private Transform mMinigunShellEmitterRightTransform;

	private ParticleSystem mMinigunShellPSRight;

	public Vector3 MinigunShellRightOffset;

	public GameObject MinigunShellEmitterLeft;

	private Transform mMinigunShellEmitterLeftTransform;

	private ParticleSystem mMinigunShellPSLeft;

	public Vector3 MinigunShellLeftOffset;

	public GameObject RevolverTrailEmitterLeft;

	private Transform mRevolverTrailEmitterLeftTransform;

	private ParticleSystem mRevolverTrailPSLeft;

	public Vector3 RevolverTrailOffsetLeft;

	public GameObject RevolverTrailEmitterRight;

	private Transform mRevolverTrailEmitterRightTransform;

	private ParticleSystem mRevolverTrailPSRight;

	public Vector3 RevolverTrailOffsetRight;

	public GameObject RevolverShellEmitterRight;

	private Transform mRevolverShellEmitterRightTransform;

	private ParticleSystem mRevolverShellPSRight;

	public Vector3 RevolverShellRightOffset;

	public GameObject RevolverShellEmitterLeft;

	private Transform mRevolverShellEmitterLeftTransform;

	private ParticleSystem mRevolverShellPSLeft;

	public Vector3 RevolverShellLeftOffset;

	public GameObject PistolTrailEmitterLeft;

	private Transform mPistolTrailEmitterLeftTransform;

	private ParticleSystem mPistolTrailPSLeft;

	public Vector3 PistolTrailOffsetLeft;

	public GameObject PistolTrailEmitterRight;

	private Transform mPistolTrailEmitterRightTransform;

	private ParticleSystem mPistolTrailPSRight;

	public Vector3 PistolTrailOffsetRight;

	public GameObject PistolShellEmitterRight;

	private Transform mPistolShellEmitterRightTransform;

	private ParticleSystem mPistolShellPSRight;

	public Vector3 PistolShellRightOffset;

	public GameObject PistolShellEmitterLeft;

	private Transform mPistolShellEmitterLeftTransform;

	private ParticleSystem mPistolShellPSLeft;

	public Vector3 PistolShellLeftOffset;

	public GameObject ShotgunTrailsLeftContainer;

	public Vector3 ShotgunTrailsLeftOffset;

	private Transform mShotgunTrailsLeftContainerTransform;

	public ParticleSystem[] ShotgunTrailsPSLeft;

	public GameObject ShotgunTrailsRightContainer;

	public Vector3 ShotgunTrailsRightOffset;

	private Transform mShotgunTrailsRightContainerTransform;

	public ParticleSystem[] ShotgunTrailsPSRight;

	public GameObject ShotgunShellEmitterRight;

	private Transform mShotgunShellEmitterRightTransform;

	private ParticleSystem mShotgunShellPSRight;

	public Vector3 ShotgunShellRightOffset;

	public GameObject ShotgunShellEmitterLeft;

	private Transform mShotgunShellEmitterLeftTransform;

	private ParticleSystem mShotgunShellPSLeft;

	public Vector3 ShotgunShellLeftOffset;

	public GameObject Shockwave;

	public Vector3 ShockwaveOffsetLeft;

	public Vector3 ShockwaveOffsetRight;

	private GameObject mBirdShockwave;

	private long mShockwaveJobId;

	public bool DoingBirdShockWave;

	public GameObject PlasmagunBall;

	public Vector3 PlasmagunBallOffset;

	public GameObject PlasmagunBallAndRay;

	public Vector3 PlasmagunBallAndRayOffset;

	private GameObject mPlasmagunBall;

	private GameObject mPlasmagunBallAndRay;

	private long mGrowBallJobId;

	private bool mIsRay;

	public GameObject BazookaBackLeftSmoke;

	public Vector3 BazookaBackLeftSmokeOffset;

	public GameObject BazookaBackRightSmoke;

	public Vector3 BazookaBackRightSmokeOffset;

	public GameObject SparksPrefab;

	public GameObject ExplosionPrefab;

	public Vector3 ExplosionOffset;

	public GameObject MeleeHitPrefab;

	public GameObject LoveHitPrefab;

	public GameObject CriticalHitPrefab;

	public GameObject BillsPrefab;

	public GameObject LevelUpPS;

	private Transform mLevelUpPSTransform;

	public GameObject ScreenTextPrefab;

	public GameObject ScreenTextLevelUpPrefab;

	private HUDText mText;

	private GameObject mPlayerMoneyGO;

	private HUDText mPlayerMoneyHUDText;

	private long mMachinegunTrailJobId;

	private long mMinigunTrailJobId;

	private long mAllDeactivateJobId;

	private Vector3 mCriticalHitScale = Vector3.one;

	private float[] mCriticalHitSizes;

	private float[] mCriticalHitSpeeds;

	private bool mDidCacheCriticalHitScale;

	public static GameParticleController Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = Object.FindObjectOfType(typeof(GameParticleController)) as GameParticleController;
				if (mInstance == null)
				{
					MonoBehaviour.print("A Game Particle Controller needs to exist in the scene.");
				}
			}
			return mInstance;
		}
	}

	public void UnloadEverything()
	{
		PoolableObject[] allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(MeleeHitPrefab, true);
		PoolableObject[] array = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject in array)
		{
			Object.Destroy(poolableObject.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(BillsPrefab, true);
		PoolableObject[] array2 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject2 in array2)
		{
			Object.Destroy(poolableObject2.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(LoveHitPrefab, true);
		PoolableObject[] array3 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject3 in array3)
		{
			Object.Destroy(poolableObject3.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(CriticalHitPrefab, true);
		PoolableObject[] array4 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject4 in array4)
		{
			Object.Destroy(poolableObject4.gameObject);
		}
		for (int m = 0; m < BloodSplats.Length; m++)
		{
			allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(BloodSplats[m], true);
			PoolableObject[] array5 = allPoolableObjectsOfMyKind;
			foreach (PoolableObject poolableObject5 in array5)
			{
				Object.Destroy(poolableObject5.gameObject);
			}
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(Shockwave, true);
		PoolableObject[] array6 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject6 in array6)
		{
			Object.Destroy(poolableObject6.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(BazookaBackRightSmoke, true);
		PoolableObject[] array7 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject7 in array7)
		{
			Object.Destroy(poolableObject7.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(BazookaBackLeftSmoke, true);
		PoolableObject[] array8 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject8 in array8)
		{
			Object.Destroy(poolableObject8.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(SparksPrefab, true);
		PoolableObject[] array9 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject9 in array9)
		{
			Object.Destroy(poolableObject9.gameObject);
		}
		allPoolableObjectsOfMyKind = ObjectPoolController.GetAllPoolableObjectsOfMyKind(ExplosionPrefab, true);
		PoolableObject[] array10 = allPoolableObjectsOfMyKind;
		foreach (PoolableObject poolableObject10 in array10)
		{
			Object.Destroy(poolableObject10.gameObject);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mPlayerTransform = GameObject.FindGameObjectWithTag("Player").transform;
		mPlayerTextTransform = mPlayerTransform.Find("Text");
		mFirearmTip = mPlayerTransform.Find("Frank/Root/Motion/Everything/Weapon front");
		mShotgunTip = mPlayerTransform.Find("Frank/Root/Motion/Everything/Upper part/Left arm/Weapon/WeaponGlow");
		mFirearmBack = mPlayerTransform.Find("Frank/Root/Motion/Everything/Weapon back");
		mMachinegunTrailEmitterLeftTransform = MachinegunTrailEmitterLeft.transform;
		mMachinegunTrailEmitterRightTransform = MachinegunTrailEmitterRight.transform;
		mMachineGunShellEmitterLeftTransform = MachinegunShellEmitterLeft.transform;
		mMachineGunShellEmitterRightTransform = MachinegunShellEmitterRight.transform;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mMachinegunTrailEmitterLeftTransform.position = mFirearmTip.position + MachinegunTrailOffsetLeft;
		mMachinegunTrailEmitterLeftTransform.parent = mFirearmTip;
		mMachineGunShellEmitterLeftTransform.position = mFirearmBack.position + MachineGunShellLeftOffset;
		mMachineGunShellEmitterLeftTransform.parent = mFirearmBack;
		mMachinegunTrailEmitterRightTransform.position = mFirearmTip.position + MachinegunTrailOffsetRight;
		mMachinegunTrailEmitterRightTransform.parent = mFirearmTip;
		mPlayerTransform.localScale = new Vector3(1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mMachineGunShellEmitterRightTransform.position = mFirearmBack.position + MachineGunShellRightOffset;
		mMachineGunShellEmitterRightTransform.parent = mFirearmBack;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mMachineGunTrailPSLeft = MachinegunTrailEmitterLeft.GetComponent<ParticleSystem>();
		mMachineGunTrailPSRight = MachinegunTrailEmitterRight.GetComponent<ParticleSystem>();
		mMachineGunShellPSLeft = MachinegunShellEmitterLeft.GetComponent<ParticleSystem>();
		mMachineGunShellPSRight = MachinegunShellEmitterRight.GetComponent<ParticleSystem>();
		mMinigunTrailEmitterLeftTransform = MinigunTrailEmitterLeft.transform;
		mMinigunTrailEmitterRightTransform = MinigunTrailEmitterRight.transform;
		mMinigunShellEmitterLeftTransform = MinigunShellEmitterLeft.transform;
		mMinigunShellEmitterRightTransform = MinigunShellEmitterRight.transform;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mMinigunTrailEmitterLeftTransform.position = mFirearmTip.position + MinigunTrailOffsetLeft;
		mMinigunTrailEmitterLeftTransform.parent = mFirearmTip;
		mMinigunShellEmitterLeftTransform.position = mFirearmBack.position + MinigunShellLeftOffset;
		mMinigunShellEmitterLeftTransform.parent = mFirearmBack;
		mMinigunTrailEmitterRightTransform.position = mFirearmTip.position + MinigunTrailOffsetRight;
		mMinigunTrailEmitterRightTransform.parent = mFirearmTip;
		mPlayerTransform.localScale = new Vector3(1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mMinigunShellEmitterRightTransform.position = mFirearmBack.position + MinigunShellRightOffset;
		mMinigunShellEmitterRightTransform.parent = mFirearmBack;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mMinigunTrailPSLeft = MinigunTrailEmitterLeft.GetComponent<ParticleSystem>();
		mMinigunTrailPSRight = MinigunTrailEmitterRight.GetComponent<ParticleSystem>();
		mMinigunShellPSLeft = MinigunShellEmitterLeft.GetComponent<ParticleSystem>();
		mMinigunShellPSRight = MinigunShellEmitterRight.GetComponent<ParticleSystem>();
		mRevolverTrailEmitterLeftTransform = RevolverTrailEmitterLeft.transform;
		mRevolverTrailEmitterRightTransform = RevolverTrailEmitterRight.transform;
		mRevolverShellEmitterLeftTransform = RevolverShellEmitterLeft.transform;
		mRevolverShellEmitterRightTransform = RevolverShellEmitterRight.transform;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mRevolverTrailEmitterLeftTransform.position = mFirearmTip.position + RevolverTrailOffsetLeft;
		mRevolverTrailEmitterLeftTransform.parent = mFirearmTip;
		mRevolverShellEmitterLeftTransform.position = mFirearmBack.position + RevolverShellLeftOffset;
		mRevolverShellEmitterLeftTransform.parent = mFirearmBack;
		mRevolverTrailEmitterRightTransform.position = mFirearmTip.position + RevolverTrailOffsetRight;
		mRevolverTrailEmitterRightTransform.parent = mFirearmTip;
		mPlayerTransform.localScale = new Vector3(1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mRevolverShellEmitterRightTransform.position = mFirearmBack.position + RevolverShellRightOffset;
		mRevolverShellEmitterRightTransform.parent = mFirearmBack;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mRevolverTrailPSLeft = RevolverTrailEmitterLeft.GetComponent<ParticleSystem>();
		mRevolverTrailPSRight = RevolverTrailEmitterRight.GetComponent<ParticleSystem>();
		mRevolverShellPSLeft = RevolverShellEmitterLeft.GetComponent<ParticleSystem>();
		mRevolverShellPSRight = RevolverShellEmitterRight.GetComponent<ParticleSystem>();
		mPistolTrailEmitterLeftTransform = PistolTrailEmitterLeft.transform;
		mPistolTrailEmitterRightTransform = PistolTrailEmitterRight.transform;
		mPistolShellEmitterLeftTransform = PistolShellEmitterLeft.transform;
		mPistolShellEmitterRightTransform = PistolShellEmitterRight.transform;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mPistolTrailEmitterLeftTransform.position = mFirearmTip.position + PistolTrailOffsetLeft;
		mPistolTrailEmitterLeftTransform.parent = mFirearmTip;
		mPistolShellEmitterLeftTransform.position = mFirearmBack.position + PistolShellLeftOffset;
		mPistolShellEmitterLeftTransform.parent = mFirearmBack;
		mPistolTrailEmitterRightTransform.position = mFirearmTip.position + PistolTrailOffsetRight;
		mPistolTrailEmitterRightTransform.parent = mFirearmTip;
		mPlayerTransform.localScale = new Vector3(1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mPistolShellEmitterRightTransform.position = mFirearmBack.position + PistolShellRightOffset;
		mPistolShellEmitterRightTransform.parent = mFirearmBack;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mPistolTrailPSLeft = PistolTrailEmitterLeft.GetComponent<ParticleSystem>();
		mPistolTrailPSRight = PistolTrailEmitterRight.GetComponent<ParticleSystem>();
		mPistolShellPSLeft = PistolShellEmitterLeft.GetComponent<ParticleSystem>();
		mPistolShellPSRight = PistolShellEmitterRight.GetComponent<ParticleSystem>();
		mShotgunTrailsLeftContainerTransform = ShotgunTrailsLeftContainer.transform;
		mShotgunTrailsRightContainerTransform = ShotgunTrailsRightContainer.transform;
		mShotgunTrailsLeftContainerTransform.position = mShotgunTip.position + ShotgunTrailsLeftOffset;
		mShotgunTrailsLeftContainerTransform.parent = mShotgunTip;
		mShotgunTrailsRightContainerTransform.position = mShotgunTip.position + ShotgunTrailsRightOffset;
		mShotgunTrailsRightContainerTransform.parent = mShotgunTip;
		mShotgunShellEmitterLeftTransform = ShotgunShellEmitterLeft.transform;
		mShotgunShellEmitterRightTransform = ShotgunShellEmitterRight.transform;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mShotgunShellEmitterLeftTransform.position = mFirearmBack.position + ShotgunShellLeftOffset;
		mShotgunShellEmitterLeftTransform.parent = mFirearmBack;
		mPlayerTransform.localScale = new Vector3(1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mShotgunShellEmitterRightTransform.position = mFirearmBack.position + ShotgunShellRightOffset;
		mShotgunShellEmitterRightTransform.parent = mFirearmBack;
		mPlayerTransform.localScale = new Vector3(-1f, mPlayerTransform.localScale.y, mPlayerTransform.localScale.z);
		mShotgunShellPSLeft = ShotgunShellEmitterLeft.GetComponent<ParticleSystem>();
		mShotgunShellPSRight = ShotgunShellEmitterRight.GetComponent<ParticleSystem>();
		mLevelUpPSTransform = LevelUpPS.transform;
	}

	protected override void Start()
	{
		base.Start();
		mPlayerMoneyGO = NGUITools.AddChild(HUDRoot.go, ScreenTextPrefab);
		mPlayerMoneyHUDText = mPlayerMoneyGO.GetComponentInChildren<HUDText>();
	}

	public void ShowScreenText(object o, Color c, float time, Transform trans, bool combine = false)
	{
		GameObject gameObject = NGUITools.AddChild(HUDRoot.go, ScreenTextPrefab);
		mText = gameObject.GetComponentInChildren<HUDText>();
		UIFollowTarget uIFollowTarget = gameObject.AddComponent<UIFollowTarget>();
		uIFollowTarget.target = trans;
		ObjectDestroyer objectDestroyer = gameObject.AddComponent<ObjectDestroyer>();
		objectDestroyer.TimeToDestroy = 3f;
		mText.Add(o, c, time, combine);
	}

	public void ShowPlayerMoney(object o, Color c, float time, Transform trans)
	{
		if (mPlayerMoneyGO.GetComponent<UIFollowTarget>() == null)
		{
			UIFollowTarget uIFollowTarget = mPlayerMoneyGO.AddComponent<UIFollowTarget>();
			uIFollowTarget.target = trans;
		}
		mPlayerMoneyHUDText.Add(o, c, time);
	}

	public void ShowScreenTextLevelUp()
	{
		GameObject gameObject = NGUITools.AddChild(HUDRoot.go, ScreenTextLevelUpPrefab);
		mText = gameObject.GetComponentInChildren<HUDText>();
		UIFollowTarget uIFollowTarget = gameObject.AddComponent<UIFollowTarget>();
		uIFollowTarget.target = mPlayerTextTransform;
		ObjectDestroyer objectDestroyer = gameObject.AddComponent<ObjectDestroyer>();
		objectDestroyer.TimeToDestroy = 3f;
		mText.Add("LEVEL UP!", Color.white, 0f);
	}

	// Confirmation for a typed cheat code. A plain HUD label high above the
	// character: HUDText stacks and animates entries meant to follow a world
	// target, which garbles a long fixed message, so this is a single label
	// that simply fades out.
	public void ShowCheatText(string text)
	{
		if (HUDRoot.go == null)
		{
			return;
		}
		GameObject gameObject = NGUITools.AddChild(HUDRoot.go);
		gameObject.name = "Cheat Text";
		gameObject.transform.localPosition = new Vector3(0f, 264f, 0f);
		gameObject.transform.localScale = Vector3.one;
		UILabel uILabel = gameObject.AddComponent<UILabel>();
		// The LEVEL UP! prefab uses the Hobo Big font, which only carries the
		// handful of glyphs that phrase needs. The menu's Damaged Goods face has
		// the full alphabet, so the toast uses that one at the same scale.
		UIFont uIFont = Resources.Load("materials/ngui fonts/hd/damaged goods/Damaged Goods Font HD", typeof(UIFont)) as UIFont;
		if (uIFont == null)
		{
			HUDText hUDText = ScreenTextLevelUpPrefab.GetComponent<HUDText>();
			if (hUDText != null)
			{
				uIFont = hUDText.font;
			}
		}
		if (uIFont != null)
		{
			uILabel.font = uIFont;
			// UILabel draws glyphs in font pixels, so the transform has to carry
			// the font's own scale (the same product HUDText uses).
			float num = (!(uIFont.atlas != null)) ? ((float)uIFont.size) : ((float)uIFont.size * uIFont.atlas.pixelSize);
			float num2 = num * 1.3f;
			gameObject.transform.localScale = new Vector3(num2, num2, 1f);
		}
		uILabel.pivot = UIWidget.Pivot.Center;
		uILabel.depth = 1000;
		uILabel.color = new Color(0.45f, 1f, 0.7f, 1f);
		uILabel.text = text;
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 1f;
		tweenAlpha.delay = 2.2f;
		ObjectDestroyer objectDestroyer = gameObject.AddComponent<ObjectDestroyer>();
		objectDestroyer.TimeToDestroy = 4.2f;
	}

	public void Splat(float minXForce, float maxXForce, float minYForce, float maxYForce, int minParticles, int maxParticles, Vector3 pos, Transform parent, bool inCartoonPlane, float scale = 1f)
	{
		Vector3 zero = Vector3.zero;
		GameObject gameObject = ObjectPoolController.Instantiate(position: (!(parent != null)) ? pos : parent.TransformPoint(pos), prefab: BloodSplats[UnityEngine.Random.Range(0, BloodSplats.Length)], quaternion: Quaternion.identity);
		if (gameObject != null)
		{
			tk2dAnimatedSprite component = gameObject.GetComponent<tk2dAnimatedSprite>();
			component.Play();
			gameObject.transform.parent = parent;
			StartJob(DestroyGo(gameObject, (float)component.CurrentClip.frames.Length / component.CurrentClip.fps));
		}
		int num = UnityEngine.Random.Range(minParticles, maxParticles + 1);
		Color32 color = Color.white;
		for (int i = 0; i < num; i++)
		{
			ParticleSystem.Particle particle = new ParticleSystem.Particle
			{
				angularVelocity = 0f,
				color = BloodDropEmitter.startColor,
				lifetime = BloodDropEmitter.startLifetime
			};
			if (parent != null)
			{
				particle.position = parent.TransformPoint(pos);
			}
			else
			{
				particle.position = pos;
			}
			particle.randomSeed = (uint)UnityEngine.Random.Range(0, int.MaxValue);
			particle.rotation = 0f;
			// Cheat code tinyterrors: the emitter lives in world space, so the
			// drops are sized and thrown by hand instead of by a parent scale.
			particle.size = BloodDropEmitter.startSize * scale;
			particle.startLifetime = BloodDropEmitter.startLifetime;
			particle.velocity = new Vector3(UnityEngine.Random.Range(minXForce, maxXForce) * scale, UnityEngine.Random.Range(minYForce, maxYForce) * scale, UnityEngine.Random.Range(-0.3f, 0.65f) * scale);
			BloodDropEmitter.Emit(particle);
		}
	}

	public void Squirt(bool initialSplat, float minXForce, float maxXForce, float minYForce, float maxYForce, int minParticles, int maxParticles, float emissionRate, float emitTime, Vector3 pos, Transform parent, float scale = 1f)
	{
		if (initialSplat)
		{
			Vector3 zero = Vector3.zero;
			GameObject gameObject = ObjectPoolController.Instantiate(position: (!(parent != null)) ? pos : parent.TransformPoint(pos), prefab: BloodSplats[UnityEngine.Random.Range(0, BloodSplats.Length)], quaternion: Quaternion.identity);
			if (gameObject != null)
			{
				tk2dAnimatedSprite component = gameObject.GetComponent<tk2dAnimatedSprite>();
				component.Play();
				gameObject.transform.parent = parent;
				StartJob(DestroyGo(gameObject, (float)component.CurrentClip.frames.Length / component.CurrentClip.fps));
			}
		}
		StartJob(SquirtCo(minXForce, maxXForce, minYForce, maxYForce, minParticles, maxParticles, emissionRate, emitTime, pos, parent, scale));
	}

	private IEnumerator SquirtCo(float minXForce, float maxXForce, float minYForce, float maxYForce, int minParticles, float maxParticles, float emissionRate, float emitTime, Vector3 pos, Transform parent, float scale)
	{
		float endTime = Time.time + emitTime;
		float delay = 1f / emissionRate;
		while (Time.time < endTime)
		{
			int numParticles = (int)UnityEngine.Random.Range(minParticles, maxParticles + 1f);
			for (int i = 0; i < numParticles; i++)
			{
				ParticleSystem.Particle p = new ParticleSystem.Particle
				{
					angularVelocity = 0f,
					color = BloodDropEmitter.startColor,
					lifetime = BloodDropEmitter.startLifetime
				};
				if (parent != null)
				{
					p.position = parent.TransformPoint(pos);
				}
				else
				{
					p.position = pos;
				}
				p.randomSeed = (uint)UnityEngine.Random.Range(0, int.MaxValue);
				p.rotation = 0f;
				// Cheat code tinyterrors: same as Splat, the drops live in world
				// space, so size and throw are scaled explicitly.
				p.size = BloodDropEmitter.startSize * scale;
				p.startLifetime = BloodDropEmitter.startLifetime;
				p.velocity = new Vector3(UnityEngine.Random.Range(minXForce, maxXForce) * scale, UnityEngine.Random.Range(minYForce, maxYForce) * scale, UnityEngine.Random.Range(-0.3f, 0.65f) * scale);
				BloodDropEmitter.Emit(p);
			}
			yield return new WaitForSeconds(delay);
		}
		yield return null;
	}

	public void ShotgunShell()
	{
		if (mPlayerTransform.localScale.x == -1f)
		{
			if (!ShotgunShellEmitterLeft.activeSelf)
			{
				ShotgunShellEmitterLeft.SetActive(true);
			}
			mShotgunShellPSLeft.Emit(1);
		}
		else
		{
			if (!ShotgunShellEmitterRight.activeSelf)
			{
				ShotgunShellEmitterRight.SetActive(true);
			}
			mShotgunShellPSRight.Emit(1);
		}
	}

	public void ShotgunBlast()
	{
		mShotgunTrailsLeftContainerTransform.eulerAngles = Vector3.zero;
		mShotgunTrailsRightContainerTransform.eulerAngles = Vector3.zero;
		if (mPlayerTransform.localScale.x == -1f)
		{
			for (int i = 0; i < ShotgunTrailsPSRight.Length; i++)
			{
				if (!ShotgunTrailsPSRight[i].gameObject.activeSelf)
				{
					ShotgunTrailsPSRight[i].gameObject.SetActive(true);
				}
				ShotgunTrailsPSRight[i].Emit(1);
			}
			return;
		}
		for (int j = 0; j < ShotgunTrailsPSLeft.Length; j++)
		{
			if (!ShotgunTrailsPSLeft[j].gameObject.activeSelf)
			{
				ShotgunTrailsPSLeft[j].gameObject.SetActive(true);
			}
			ShotgunTrailsPSLeft[j].Emit(1);
		}
	}

	public void RevolverBlast()
	{
		if (mPlayerTransform.localScale.x == -1f)
		{
			if (!RevolverTrailEmitterRight.activeSelf)
			{
				RevolverTrailEmitterRight.SetActive(true);
			}
			mRevolverTrailPSRight.Emit(1);
			if (!RevolverShellEmitterLeft.activeSelf)
			{
				RevolverShellEmitterLeft.SetActive(true);
			}
			mRevolverShellPSLeft.Emit(1);
		}
		else
		{
			if (!RevolverTrailEmitterLeft.activeSelf)
			{
				RevolverTrailEmitterLeft.SetActive(true);
			}
			mRevolverTrailPSLeft.Emit(1);
			if (!RevolverShellEmitterRight.activeSelf)
			{
				RevolverShellEmitterRight.SetActive(true);
			}
			mRevolverShellPSRight.Emit(1);
		}
	}

	public void PistolBlast()
	{
		if (mPlayerTransform.localScale.x == -1f)
		{
			if (!PistolTrailEmitterRight.activeSelf)
			{
				PistolTrailEmitterRight.SetActive(true);
			}
			mPistolTrailPSRight.Emit(1);
			if (!PistolShellEmitterLeft.activeSelf)
			{
				PistolShellEmitterLeft.SetActive(true);
			}
			mPistolShellPSLeft.Emit(1);
		}
		else
		{
			if (!PistolTrailEmitterLeft.activeSelf)
			{
				PistolTrailEmitterLeft.SetActive(true);
			}
			mPistolTrailPSLeft.Emit(1);
			if (!PistolShellEmitterRight.activeSelf)
			{
				PistolShellEmitterRight.SetActive(true);
			}
			mPistolShellPSRight.Emit(1);
		}
	}

	public void BirdShockwave()
	{
		mShockwaveJobId = StartJob(BirdShockwaveCo());
	}

	private IEnumerator BirdShockwaveCo()
	{
		DoingBirdShockWave = true;
		if (mPlayerTransform.localScale.x == 1f)
		{
			GameObject go = ObjectPoolController.Instantiate(Shockwave, mFirearmTip.position + ShockwaveOffsetLeft, Quaternion.identity);
			if (go != null)
			{
				go.transform.parent = mFirearmTip;
				mBirdShockwave = go;
				mBirdShockwave.GetComponent<ParticleSystem>().Simulate(0.5f);
				mBirdShockwave.GetComponent<ParticleSystem>().Play();
			}
		}
		else
		{
			GameObject go2 = ObjectPoolController.Instantiate(Shockwave, mFirearmTip.position + ShockwaveOffsetRight, Quaternion.identity);
			if (go2 != null)
			{
				go2.transform.parent = mFirearmTip;
				mBirdShockwave = go2;
				mBirdShockwave.GetComponent<ParticleSystem>().Simulate(0.5f);
				mBirdShockwave.GetComponent<ParticleSystem>().Play();
			}
		}
		God.Instance.ShakeCamera(2.5f, 0.1f);
		GameObject goToDestroy = mBirdShockwave;
		yield return new WaitForSeconds(1.2f);
		goToDestroy.GetComponent<ParticleSystem>().Stop();
		yield return new WaitForSeconds(0.9f);
		DoingBirdShockWave = false;
		yield return new WaitForSeconds(1.1f);
		ObjectPoolController.Destroy(goToDestroy);
	}

	public void BirdShockwaveStop()
	{
		StopJob(mShockwaveJobId);
		StartJob(BirdShockwaveStopCo());
	}

	private IEnumerator BirdShockwaveStopCo()
	{
		if (mBirdShockwave != null)
		{
			GameObject goToDestroy = mBirdShockwave;
			ParticleSystem shockwave = goToDestroy.GetComponent<ParticleSystem>();
			shockwave.playbackSpeed = 2f;
			shockwave.Stop();
			yield return new WaitForSeconds(2f);
			shockwave.playbackSpeed = 1f;
			ObjectPoolController.Destroy(goToDestroy);
		}
	}

	public void StartMinigunTrail()
	{
		StopJob(mMinigunTrailJobId);
		if (mPlayerTransform.localScale.x == -1f)
		{
			MinigunTrailEmitterRight.SetActive(true);
			MinigunShellEmitterLeft.SetActive(true);
		}
		else
		{
			MinigunTrailEmitterLeft.SetActive(true);
			MinigunShellEmitterRight.SetActive(true);
		}
		mMinigunTrailJobId = StartJob(MinigunTrailCo());
	}

	private IEnumerator MinigunTrailCo()
	{
		while (true)
		{
			if (mPlayerTransform.localScale.x == -1f)
			{
				if (!MinigunTrailEmitterRight.activeSelf)
				{
					MinigunTrailEmitterRight.SetActive(true);
				}
				mMinigunTrailPSRight.Emit(1);
				if (!MinigunShellEmitterLeft.activeSelf)
				{
					MinigunShellEmitterLeft.SetActive(true);
				}
				mMinigunShellPSLeft.Emit(1);
			}
			else
			{
				if (!MinigunTrailEmitterLeft.activeSelf)
				{
					MinigunTrailEmitterLeft.SetActive(true);
				}
				mMinigunTrailPSLeft.Emit(1);
				if (!MinigunShellEmitterRight.activeSelf)
				{
					MinigunShellEmitterRight.SetActive(true);
				}
				mMinigunShellPSRight.Emit(1);
			}
			yield return new WaitForSeconds(0.05f);
		}
	}

	public void StopMinigunTrail()
	{
		StopJob(mMinigunTrailJobId);
	}

	public void StartMachinegunTrail()
	{
		StopJob(mMachinegunTrailJobId);
		if (mPlayerTransform.localScale.x == -1f)
		{
			MachinegunTrailEmitterRight.SetActive(true);
			MachinegunShellEmitterLeft.SetActive(true);
		}
		else
		{
			MachinegunTrailEmitterLeft.SetActive(true);
			MachinegunShellEmitterRight.SetActive(true);
		}
		mMachinegunTrailJobId = StartJob(MachinegunTrailCo());
	}

	private IEnumerator MachinegunTrailCo()
	{
		while (true)
		{
			if (mPlayerTransform.localScale.x == -1f)
			{
				if (!MachinegunTrailEmitterRight.activeSelf)
				{
					MachinegunTrailEmitterRight.SetActive(true);
				}
				mMachineGunTrailPSRight.Emit(1);
				if (!MachinegunShellEmitterLeft.activeSelf)
				{
					MachinegunShellEmitterLeft.SetActive(true);
				}
				mMachineGunShellPSLeft.Emit(1);
			}
			else
			{
				if (!MachinegunTrailEmitterLeft.activeSelf)
				{
					MachinegunTrailEmitterLeft.SetActive(true);
				}
				mMachineGunTrailPSLeft.Emit(1);
				if (!MachinegunShellEmitterRight.activeSelf)
				{
					MachinegunShellEmitterRight.SetActive(true);
				}
				mMachineGunShellPSRight.Emit(1);
			}
			yield return new WaitForSeconds(0.1f);
		}
	}

	public void StopMachinegunTrail()
	{
		StopJob(mMachinegunTrailJobId);
	}

	public void BazookaBlast()
	{
		StartJob(BazookaBlastCo());
	}

	private IEnumerator BazookaBlastCo()
	{
		GameObject go;
		if (mPlayerTransform.localScale.x == 1f)
		{
			go = ObjectPoolController.Instantiate(BazookaBackRightSmoke, mFirearmBack.position + BazookaBackRightSmokeOffset, Quaternion.identity);
			if (go != null)
			{
				go.transform.parent = mFirearmBack;
			}
		}
		else
		{
			go = ObjectPoolController.Instantiate(BazookaBackLeftSmoke, mFirearmBack.position + BazookaBackLeftSmokeOffset, Quaternion.identity);
			if (go != null)
			{
				go.transform.parent = mFirearmBack;
			}
		}
		yield return new WaitForSeconds(2f);
		if (go != null)
		{
			go.transform.parent = null;
			ObjectPoolController.Destroy(go);
		}
	}

	public void PlasmagunBallLoop(bool ray, float DurationOfRay = 0f, int layer = 0)
	{
		mIsRay = ray;
		if (ray)
		{
			mPlasmagunBallAndRay = ObjectPoolController.Instantiate(PlasmagunBallAndRay, mFirearmTip.position + PlasmagunBallOffset, Quaternion.identity);
			if (mPlasmagunBallAndRay != null)
			{
				mPlasmagunBallAndRay.SetActive(true);
				PlasmaGunTrail component = mPlasmagunBallAndRay.GetComponent<PlasmaGunTrail>();
				component.Duration = DurationOfRay;
				component.Layer = layer;
				component.Shoot();
				mPlasmagunBallAndRay.transform.parent = mFirearmTip;
			}
		}
		else
		{
			mPlasmagunBall = ObjectPoolController.Instantiate(PlasmagunBall, mFirearmTip.position + PlasmagunBallOffset, Quaternion.identity);
			if (mPlasmagunBall != null)
			{
				mPlasmagunBall.SetActive(true);
				mPlasmagunBall.transform.parent = mFirearmTip;
				mGrowBallJobId = StartJob(GrowBall());
			}
		}
	}

	private IEnumerator GrowBall()
	{
		ParticleEmitter pe = mPlasmagunBall.GetComponent<ParticleEmitter>();
		float minSize = pe.minSize;
		float maxSize = pe.maxSize;
		float minSizeDelta = minSize * 3f;
		float maxSizeDelta = maxSize * 3f;
		float lastTime = Time.time;
		float minSize2 = (pe.maxSize = 0f);
		pe.minSize = minSize2;
		while (Time.time - lastTime < 1f / 3f)
		{
			pe.minSize += minSizeDelta * Time.deltaTime;
			pe.maxSize += maxSizeDelta * Time.deltaTime;
			yield return null;
		}
		pe.minSize = minSize;
		pe.maxSize = maxSize;
	}

	public void PlasmagunStopBallLoop()
	{
		StartJob(StopBallLoopCo(), true, true, false);
	}

	private IEnumerator StopBallLoopCo()
	{
		StopJob(mGrowBallJobId);
		if (!mIsRay)
		{
			if (mPlasmagunBall != null)
			{
				PlasmaGunTrail pgt = mPlasmagunBall.GetComponent<PlasmaGunTrail>();
				if (pgt != null)
				{
					pgt.Duration = 0f;
					yield return new WaitForSeconds(0.2f);
				}
				yield return null;
				ObjectPoolController.Destroy(mPlasmagunBall);
			}
		}
		else if (mPlasmagunBallAndRay != null)
		{
			ObjectPoolController.Destroy(mPlasmagunBallAndRay);
		}
	}

	public void Sparks(Vector3 pos)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(SparksPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			StartJob(DestroyGo(gameObject, 0.3f));
		}
	}

	public void Sparks(Vector3 pos, Transform parent)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(SparksPrefab);
		if (gameObject != null)
		{
			if (parent != null)
			{
				gameObject.transform.parent = parent;
				gameObject.transform.localPosition = pos;
			}
			StartJob(DestroyGo(gameObject, 0.3f));
		}
	}

	public void Explosion(Vector3 pos)
	{
		God.Instance.ShakeCamera(1f, 0.15f);
		GameObject gameObject = ObjectPoolController.Instantiate(ExplosionPrefab, pos + ExplosionOffset, Quaternion.Euler(new Vector3(-90f, 0f, 0f)));
		if (gameObject != null)
		{
			StartJob(DestroyGo(gameObject, 3.3f));
		}
	}

	public void Explosion(Vector3 pos, Transform parent)
	{
		God.Instance.ShakeCamera(1f, 0.15f);
		GameObject gameObject = ObjectPoolController.Instantiate(ExplosionPrefab, pos + ExplosionOffset, Quaternion.Euler(new Vector3(-90f, 0f, 0f)));
		if (gameObject != null)
		{
			if (parent != null)
			{
				gameObject.transform.parent = parent;
				gameObject.transform.localPosition = pos;
			}
			StartJob(DestroyGo(gameObject, 3.3f));
		}
	}

	public void MeleeHit(Vector3 pos)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(MeleeHitPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			StartJob(DestroyGo(gameObject, 0.3f));
		}
	}

	public void MeleeHit(Vector3 pos, Transform parent)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(MeleeHitPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.transform.parent = parent;
			StartJob(DestroyGo(gameObject, 0.3f));
		}
	}

	public void Billing(Vector3 pos)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(BillsPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.GetComponent<ParticleEmitter>().Emit();
			StartJob(DestroyGo(gameObject, 1.2f));
		}
	}

	public void LoveHit(Vector3 pos)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(LoveHitPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			StartJob(DestroyGo(gameObject, 2f));
		}
	}

	public void LoveHit(Vector3 pos, Transform parent)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(LoveHitPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.transform.parent = parent;
			StartJob(DestroyGo(gameObject, 2f));
		}
	}

	public void CriticalHit(Vector3 pos)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(CriticalHitPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			ApplyEnemyEffectScale(gameObject);
			StartJob(DestroyGo(gameObject, 0.7f));
		}
	}

	public void CriticalHit(Vector3 pos, Transform parent)
	{
		GameObject gameObject = ObjectPoolController.Instantiate(CriticalHitPrefab, pos, Quaternion.identity);
		if (gameObject != null)
		{
			ApplyEnemyEffectScale(gameObject);
			gameObject.transform.parent = parent;
			StartJob(DestroyGo(gameObject, 0.7f));
		}
	}

	// Cheat code tinyterrors: the chunks a shrunken enemy leaves behind have to
	// shrink with it. Pooled effects keep their settings between uses, so the
	// instance start size and speed are re-applied from the prefab's own values.
	// The transform is left alone: scaling it does not resize Unity 4 particles.
	private void ApplyEnemyEffectScale(GameObject go)
	{
		if (!mDidCacheCriticalHitScale)
		{
			if (CriticalHitPrefab != null)
			{
				mCriticalHitScale = CriticalHitPrefab.transform.localScale;
				ParticleSystem[] componentsInChildren = CriticalHitPrefab.GetComponentsInChildren<ParticleSystem>(true);
				mCriticalHitSizes = new float[componentsInChildren.Length];
				mCriticalHitSpeeds = new float[componentsInChildren.Length];
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					mCriticalHitSizes[i] = componentsInChildren[i].startSize;
					mCriticalHitSpeeds[i] = componentsInChildren[i].startSpeed;
				}
			}
			mDidCacheCriticalHitScale = true;
		}
		float num = CheatCodes.EnemyEffectScale;
		go.transform.localScale = mCriticalHitScale;
		ParticleSystem[] array = go.GetComponentsInChildren<ParticleSystem>(true);
		for (int j = 0; j < array.Length && j < mCriticalHitSizes.Length; j++)
		{
			array[j].startSize = mCriticalHitSizes[j] * num;
			array[j].startSpeed = mCriticalHitSpeeds[j] * num;
		}
	}

	public void LevelUp()
	{
		ShowScreenTextLevelUp();
		mLevelUpPSTransform.parent = mPlayerTransform;
		mLevelUpPSTransform.localPosition = new Vector3(0.0498f * mPlayerTransform.localScale.x, 0.5321961f, 0f);
		LevelUpPS.SetActive(true);
		LevelUpPS.GetComponent<ParticleSystem>().Play();
	}

	private IEnumerator DestroyGo(GameObject go, float time)
	{
		yield return new WaitForSeconds(time);
		if (go != null)
		{
			ObjectPoolController.Destroy(go);
		}
	}
}
