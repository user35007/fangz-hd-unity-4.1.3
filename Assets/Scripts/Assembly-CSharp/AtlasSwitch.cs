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
				Atlases[i].dummyAtlas.replacement = (UIAtlas)Resources.Load(Atlases[i].SDAtlas, typeof(UIAtlas));
				Atlases[i].dummyAtlas.replacement.spriteMaterial.mainTexture = (Texture)Resources.Load(Atlases[i].SDAtlas, typeof(Texture));
				break;
			case RunningResolution.UHD:
				Atlases[i].dummyAtlas.replacement = (UIAtlas)Resources.Load(Atlases[i].UHDAtlas, typeof(UIAtlas));
				Atlases[i].dummyAtlas.replacement.spriteMaterial.mainTexture = (Texture)Resources.Load(Atlases[i].UHDAtlas, typeof(Texture));
				break;
			case RunningResolution.HDLC:
				Atlases[i].dummyAtlas.replacement = (UIAtlas)Resources.Load(Atlases[i].HDLowColorAtlas, typeof(UIAtlas));
				Atlases[i].dummyAtlas.replacement.spriteMaterial.mainTexture = (Texture)Resources.Load(Atlases[i].HDLowColorAtlas, typeof(Texture));
				break;
			default:
				Atlases[i].dummyAtlas.replacement = (UIAtlas)Resources.Load(Atlases[i].HDAtlas, typeof(UIAtlas));
				Atlases[i].dummyAtlas.replacement.spriteMaterial.mainTexture = (Texture)Resources.Load(Atlases[i].HDAtlas, typeof(Texture));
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
				Fonts[i].dummyFont.replacement = (UIFont)Resources.Load(Fonts[i].SDFont, typeof(UIFont));
				break;
			case RunningResolution.UHD:
				Fonts[i].dummyFont.replacement = (UIFont)Resources.Load(Fonts[i].UHDFont, typeof(UIFont));
				break;
			case RunningResolution.HDLC:
				Fonts[i].dummyFont.replacement = (UIFont)Resources.Load(Fonts[i].HDLowColorFont, typeof(UIFont));
				break;
			default:
				Fonts[i].dummyFont.replacement = (UIFont)Resources.Load(Fonts[i].HDFont, typeof(UIFont));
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
					Texture texture2 = (Texture)Resources.Load(Materials[i].SDTexture + " mask", typeof(Texture));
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
				Materials[i].dummyMaterial.mainTexture = (Texture)Resources.Load(Materials[i].SDTexture, typeof(Texture));
				continue;
			case RunningResolution.UHD:
				if (!Materials[i].AndroidDontChangeShader)
				{
					Texture texture = (Texture)Resources.Load(Materials[i].UHDTexture + " mask", typeof(Texture));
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
				Materials[i].dummyMaterial.mainTexture = (Texture)Resources.Load(Materials[i].UHDTexture, typeof(Texture));
				continue;
			case RunningResolution.HDLC:
				if (!Materials[i].AndroidDontChangeShader)
				{
					Texture texture3 = (Texture)Resources.Load(Materials[i].HDLowColorTexture + " mask", typeof(Texture));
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
				Materials[i].dummyMaterial.mainTexture = (Texture)Resources.Load(Materials[i].HDLowColorTexture, typeof(Texture));
				continue;
			}
			if (!Materials[i].AndroidDontChangeShader)
			{
				Texture texture4 = (Texture)Resources.Load(Materials[i].HDTexture + " mask", typeof(Texture));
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
			Materials[i].dummyMaterial.mainTexture = (Texture)Resources.Load(Materials[i].HDTexture, typeof(Texture));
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
