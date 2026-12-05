using UnityEngine;

public class AtlasSwitch : MonoBehaviour
{
	public const float MaxScreenSize = 11f;

	private static AtlasSwitch mInstance;

	[HideInInspector]
	public static bool IsTablet;

	public static bool Is43;

	public static RunningResolution CurrentResolution;

	public static bool IsPowerful;

	public static float ScreenSize;

	public Material EmptyMaterial;

	public AtlasSet[] Atlases;

	public FontSet[] Fonts;

	public MaterialSet[] Materials;

	public bool ForceSD;

	public bool ForceHD;

	public bool ForceHDLowColor;

	public bool ForceUHD;

	public bool ForceIsTablet;

	public bool ForceIs43;

	public bool ForceIsPowerful;

	public bool ForceNull;

	public float ForcedScreenSize;

	public static AtlasSwitch Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = Object.FindObjectOfType(typeof(AtlasSwitch)) as AtlasSwitch;
				if (mInstance == null)
				{
					MonoBehaviour.print("No Atlas Switch found.");
				}
			}
			return mInstance;
		}
	}

	private void OnEnable()
	{
	}

	private void Awake()
	{
		Application.targetFrameRate = 60;
		CurrentResolution = DetectResolution();
		SwitchAtlases(CurrentResolution);
		SwitchFonts(CurrentResolution);
		SwitchMaterials(CurrentResolution);
		if (ForceIsTablet)
		{
			IsTablet = true;
			if (ForcedScreenSize == 0f)
			{
				ScreenSize = 10f;
			}
			else
			{
				ScreenSize = ForcedScreenSize;
			}
		}
		if (ForceIs43)
		{
			Is43 = true;
		}
		if (ForceIsPowerful)
		{
			IsPowerful = true;
		}
	}

	private RunningResolution DetectResolution()
	{
		Resolution currentResolution = Screen.currentResolution;
		if (ForceNull)
		{
			return RunningResolution.NULL;
		}
		if (currentResolution.width <= 500 || ForceSD || ForceHDLowColor)
		{
			return RunningResolution.HDLC;
		}
		if (currentResolution.width > 1600 || ForceUHD)
		{
			if (ParamsGetter.maxTextureSize >= 4096)
			{
				return RunningResolution.UHD;
			}
			return RunningResolution.HD;
		}
		if (SystemInfo.systemMemorySize > 300)
		{
			return RunningResolution.HD;
		}
		return RunningResolution.HDLC;
	}

	private bool IsTabletDevice()
	{
		float num = (float)Screen.width / Screen.dpi;
		float num2 = (float)Screen.height / Screen.dpi;
		float num3 = (ScreenSize = Mathf.Sqrt(num * num + num2 * num2));
		if (ScreenSize > 11f)
		{
			ScreenSize = 11f;
		}
		return num3 > 8f;
	}

	private bool Is43AspectRatio()
	{
		float num = (float)Screen.width / (float)Screen.height;
		return (double)num < 1.4;
	}

	private void SwitchAtlases(RunningResolution runningResolution)
	{
		for (int i = 0; i < Atlases.Length; i++)
		{
			switch (runningResolution)
			{
			case RunningResolution.NULL:
				Atlases[i].dummyAtlas.replacement = null;
				break;
			case RunningResolution.UNLOAD:
				if (!Atlases[i].Unloadable && Atlases[i].dummyAtlas != null)
				{
					Resources.UnloadAsset(Atlases[i].dummyAtlas.replacement.spriteMaterial.mainTexture);
					Atlases[i].dummyAtlas.replacement.spriteMaterial.mainTexture = null;
				}
				break;
			case RunningResolution.SD:
				ApplyAtlas(Atlases[i], Atlases[i].SDAtlas);
				break;
			case RunningResolution.UHD:
				ApplyAtlas(Atlases[i], Atlases[i].UHDAtlas);
				break;
			case RunningResolution.HDLC:
				ApplyAtlas(Atlases[i], Atlases[i].HDLowColorAtlas);
				break;
			default:
				ApplyAtlas(Atlases[i], Atlases[i].HDAtlas);
				break;
			}
		}
	}

	private void SwitchFonts(RunningResolution runningResolution)
	{
		for (int i = 0; i < Fonts.Length; i++)
		{
			switch (runningResolution)
			{
			case RunningResolution.NULL:
				Fonts[i].dummyFont.replacement = null;
				break;
			case RunningResolution.UNLOAD:
				if (!Fonts[i].Unloadable && Fonts[i].dummyFont != null)
				{
					Fonts[i].dummyFont.replacement = null;
					Fonts[i].dummyFont = null;
				}
				break;
			case RunningResolution.SD:
				ApplyFont(Fonts[i], Fonts[i].SDFont);
				break;
			case RunningResolution.UHD:
				ApplyFont(Fonts[i], Fonts[i].UHDFont);
				break;
			case RunningResolution.HDLC:
				ApplyFont(Fonts[i], Fonts[i].HDLowColorFont);
				break;
			default:
				ApplyFont(Fonts[i], Fonts[i].HDFont);
				break;
			}
		}
	}

	private void SwitchMaterials(RunningResolution runningResolution)
	{
		for (int i = 0; i < Materials.Length; i++)
		{
			string text = Materials[i].dummyMaterial.name;
			int num = text.LastIndexOf(" ");
			if (num != -1 && num + 1 < text.Length)
			{
				string text2 = text.Substring(num + 1, text.Length - num - 1);
				if (text2.Equals("opaque"))
				{
					Materials[i].AndroidDontChangeShader = true;
				}
			}
			switch (runningResolution)
			{
			case RunningResolution.NULL:
				Materials[i].dummyMaterial.mainTexture = null;
				if (Materials[i].dummyMaterial.HasProperty("_Mask") && Materials[i].dummyMaterial.GetTexture("_Mask") != null)
				{
					Materials[i].dummyMaterial.SetTexture("_Mask", null);
				}
				continue;
			case RunningResolution.UNLOAD:
				if (!Materials[i].Unloadable)
				{
					if (Materials[i].dummyMaterial != null)
					{
						Resources.UnloadAsset(Materials[i].dummyMaterial.mainTexture);
						Materials[i].dummyMaterial.mainTexture = null;
					}
					if (Materials[i].dummyMaterial.HasProperty("_Mask") && Materials[i].dummyMaterial.GetTexture("_Mask") != null)
					{
						Resources.UnloadAsset(Materials[i].dummyMaterial.GetTexture("_Mask"));
						Materials[i].dummyMaterial.SetTexture("_Mask", null);
					}
				}
				continue;
			case RunningResolution.SD:
				if (!Materials[i].AndroidDontChangeShader)
				{
					Texture texture2 = LoadRes<Texture>(Materials[i].SDTexture + " mask");
					if (texture2 != null)
					{
						Materials[i].dummyMaterial.shader = Shader.Find("==/Alpha Green");
						Materials[i].dummyMaterial.SetTexture("_Mask", texture2);
					}
					else
					{
						Materials[i].dummyMaterial.shader = Shader.Find("tk2d/BlendVertexColor");
					}
				}
				ApplyMaterialTexture(Materials[i], Materials[i].SDTexture);
				continue;
			case RunningResolution.UHD:
				if (!Materials[i].AndroidDontChangeShader)
				{
					Texture texture = LoadRes<Texture>(Materials[i].UHDTexture + " mask");
					if (texture != null)
					{
						Materials[i].dummyMaterial.shader = Shader.Find("==/Alpha Green");
						Materials[i].dummyMaterial.SetTexture("_Mask", texture);
					}
					else
					{
						Materials[i].dummyMaterial.shader = Shader.Find("tk2d/BlendVertexColor");
					}
				}
				ApplyMaterialTexture(Materials[i], Materials[i].UHDTexture);
				continue;
			case RunningResolution.HDLC:
				if (!Materials[i].AndroidDontChangeShader)
				{
					Texture texture3 = LoadRes<Texture>(Materials[i].HDLowColorTexture + " mask");
					if (texture3 != null)
					{
						Materials[i].dummyMaterial.shader = Shader.Find("==/Alpha Green");
						Materials[i].dummyMaterial.SetTexture("_Mask", texture3);
					}
					else
					{
						Materials[i].dummyMaterial.shader = Shader.Find("tk2d/BlendVertexColor");
					}
				}
				ApplyMaterialTexture(Materials[i], Materials[i].HDLowColorTexture);
				continue;
			}
			if (!Materials[i].AndroidDontChangeShader)
			{
				Texture texture4 = LoadRes<Texture>(Materials[i].HDTexture + " mask");
				if (texture4 != null)
				{
					Materials[i].dummyMaterial.shader = Shader.Find("==/Alpha Green");
					Materials[i].dummyMaterial.SetTexture("_Mask", texture4);
				}
				else
				{
					Materials[i].dummyMaterial.shader = Shader.Find("tk2d/BlendVertexColor");
				}
			}
			ApplyMaterialTexture(Materials[i], Materials[i].HDTexture);
		}
	}

	private static T LoadRes<T>(string path) where T : Object
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		Object obj = Resources.Load(path, typeof(T));
		if (obj is T)
		{
			return (T)(object)obj;
		}
		string lower = path.ToLowerInvariant();
		if (lower != path)
		{
			obj = Resources.Load(lower, typeof(T));
			if (obj is T)
			{
				return (T)(object)obj;
			}
		}
		int num = lower.LastIndexOf('/');
		if (num <= 0)
		{
			return null;
		}
		string folder = lower.Substring(0, num);
		string assetName = lower.Substring(num + 1);
		Object[] all = Resources.LoadAll(folder);
		if (all == null)
		{
			return null;
		}
		for (int i = 0; i < all.Length; i++)
		{
			if (all[i] == null || !string.Equals(all[i].name, assetName, System.StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (all[i] is T)
			{
				return (T)(object)all[i];
			}
			GameObject go = all[i] as GameObject;
			if (go != null)
			{
				Object component = go.GetComponent(typeof(T));
				if (component is T)
				{
					return (T)(object)component;
				}
			}
		}
		return null;
	}

	private static void ApplyAtlas(AtlasSet set, string path)
	{
		if (set == null || set.dummyAtlas == null)
		{
			return;
		}
		UIAtlas atlas = LoadRes<UIAtlas>(path);
		if (atlas == null)
		{
			Debug.LogWarning("[AtlasSwitch] atlas not found: " + path);
			return;
		}
		set.dummyAtlas.replacement = atlas;
		Texture texture = LoadRes<Texture>(path);
		if (texture == null)
		{
			texture = LoadRes<Texture>(path + " texture");
		}
		if (texture != null && atlas.spriteMaterial != null)
		{
			atlas.spriteMaterial.mainTexture = texture;
		}
	}

	private static void ApplyFont(FontSet set, string path)
	{
		if (set == null || set.dummyFont == null)
		{
			return;
		}
		UIFont font = LoadRes<UIFont>(path);
		if (font == null)
		{
			Debug.LogWarning("[AtlasSwitch] font not found: " + path);
			return;
		}
		set.dummyFont.replacement = font;
	}

	private static void ApplyMaterialTexture(MaterialSet set, string path)
	{
		if (set == null || set.dummyMaterial == null)
		{
			return;
		}
		Texture texture = LoadRes<Texture>(path);
		if (texture == null)
		{
			texture = LoadRes<Texture>(path + " texture");
		}
		if (texture != null)
		{
			set.dummyMaterial.mainTexture = texture;
		}
	}

	public void UnloadEverything()
	{
		CurrentResolution = RunningResolution.UNLOAD;
		SwitchAtlases(CurrentResolution);
		SwitchFonts(CurrentResolution);
		SwitchMaterials(CurrentResolution);
	}
}
