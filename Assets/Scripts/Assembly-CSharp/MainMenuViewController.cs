using System;
using System.Collections;
using UnityEngine;

public class MainMenuViewController : Entity
{
	public GameObject LeaderboardButton;

	public GameObject AchievementsButton;

	public GameObject CreditsButton;

	public GameObject CampaignButton;

	public GameObject OptionsButton;

	public GameObject SurvivalButton;

	private bool mHasInitialized;

	private IEnumerator RegisterPlay()
	{
		string url = "http://gamewhizzes.com/register.php";
		WWWForm form = new WWWForm();
		form.AddField("UniqueID", SystemInfo.deviceUniqueIdentifier);
		form.AddField("Language", "Android");
		form.AddField("Jailbroken", "Android");
		form.AddField("Cracked", "Android");
		if (Application.platform == RuntimePlatform.Android)
		{
			form.AddField("Platform", "Android");
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			form.AddField("Platform", "iOS");
		}
		form.AddField("DeviceModel", SystemInfo.deviceModel);
		form.AddField("OperatingSystem", SystemInfo.operatingSystem);
		form.AddField("ProcessorCount", SystemInfo.processorCount);
		form.AddField("ProcessorType", SystemInfo.processorType);
		form.AddField("MemorySize", SystemInfo.systemMemorySize);
		form.AddField("GraphicsDeviceID", SystemInfo.graphicsDeviceID);
		form.AddField("GraphicsDeviceName", SystemInfo.graphicsDeviceName);
		form.AddField("GraphicsDeviceVendorID", SystemInfo.graphicsDeviceVendorID);
		form.AddField("GraphicsDeviceVendor", SystemInfo.graphicsDeviceVendor);
		form.AddField("GraphicsDeviceVersion", SystemInfo.graphicsDeviceVersion);
		form.AddField("GraphicsMemorySize", SystemInfo.graphicsMemorySize);
		form.AddField("GraphicsPixelFillRate", SystemInfo.graphicsPixelFillrate);
		form.AddField("GraphicsShaderLevel", SystemInfo.graphicsShaderLevel);
		form.AddField("GraphicsMaxTextureSize", SystemInfo.maxTextureSize);
		form.AddField("GraphicsNPOTSupport", SystemInfo.npotSupport.ToString());
		form.AddField("RenderTargetCount", SystemInfo.supportedRenderTargetCount);
		form.AddField("Support3DTextures", SystemInfo.supports3DTextures.ToString());
		form.AddField("Accelerometer", SystemInfo.supportsAccelerometer.ToString());
		form.AddField("ComputeShaders", SystemInfo.supportsComputeShaders.ToString());
		form.AddField("Gyroscope", SystemInfo.supportsGyroscope.ToString());
		form.AddField("ImageEffects", SystemInfo.supportsImageEffects.ToString());
		form.AddField("Instancing", SystemInfo.supportsInstancing.ToString());
		form.AddField("LocationService", SystemInfo.supportsLocationService.ToString());
		form.AddField("RenderTextures", SystemInfo.supportsRenderTextures.ToString());
		form.AddField("Shadows", SystemInfo.supportsShadows.ToString());
		form.AddField("VertexPrograms", SystemInfo.supportsVertexPrograms.ToString());
		form.AddField("Vibration", SystemInfo.supportsVibration.ToString());
		WWW www = new WWW(url, form);
		yield return www;
		if (www.error == null)
		{
			DataManager.Instance.RegisteredAtGamewhizzes = true;
			Debug.Log("WWW Ok!: " + www.text);
		}
		else
		{
			Debug.Log("WWW Error: " + www.error);
		}
		yield return null;
	}

	private new IEnumerator Start()
	{
		// RegisterPlay posts the device details to the mobile backend. There is
		// no desktop endpoint, so the request only produced a "necessary data
		// rewind" WWW error on Windows. Skip it outside mobile.
		bool mobile = Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
		if (mobile && !DataManager.Instance.RegisteredAtGamewhizzes)
		{
			StartJob(RegisterPlay());
		}
		yield return null;
	}

	private void HeapStretching(int mb)
	{
		object[] array = new object[1024 * mb];
		for (int i = 0; i < 1024 * mb; i++)
		{
			array[i] = new byte[1024];
		}
		array = null;
	}

	private void OnEnable()
	{
		if (!mHasInitialized)
		{
			mHasInitialized = true;
			UIEventListener uIEventListener = UIEventListener.Get(LeaderboardButton);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(LeaderboardButtonClick));
			UIEventListener uIEventListener2 = UIEventListener.Get(AchievementsButton);
			uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(AchievementsButtonClick));
			UIEventListener uIEventListener3 = UIEventListener.Get(CreditsButton);
			uIEventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener3.onClick, new UIEventListener.VoidDelegate(CreditsButtonClick));
			UIEventListener uIEventListener4 = UIEventListener.Get(CampaignButton);
			uIEventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener4.onClick, new UIEventListener.VoidDelegate(CampaignButtonClick));
			UIEventListener uIEventListener5 = UIEventListener.Get(OptionsButton);
			uIEventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener5.onClick, new UIEventListener.VoidDelegate(OptionsButtonClick));
			UIEventListener uIEventListener6 = UIEventListener.Get(SurvivalButton);
			uIEventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener6.onClick, new UIEventListener.VoidDelegate(SurvivalButtonClick));
		}
	}

	private void LeaderboardButtonClick(GameObject go)
	{
		DataManager.Instance.ShowLeaderboards();
	}

	private void AchievementsButtonClick(GameObject go)
	{
		DataManager.Instance.ShowAchievements();
	}

	private void CreditsButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Main menu", "Credits");
	}

	private void CampaignButtonClick(GameObject go)
	{
		DataManager.Instance.SelectedSurvival = false;
		GUIManager.Instance.Exchange("Main menu", "Map GUI");
	}

	private void SurvivalButtonClick(GameObject go)
	{
		DataManager.Instance.SelectedSurvival = true;
		GUIManager.Instance.Exchange("Main menu", "Map GUI");
	}

	private void OptionsButtonClick(GameObject go)
	{
		GUIManager.Instance.Exchange("Main menu", "Settings GUI");
	}
}
