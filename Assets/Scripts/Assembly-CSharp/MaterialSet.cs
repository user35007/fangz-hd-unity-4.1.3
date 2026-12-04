using System;
using UnityEngine;

[Serializable]
public class MaterialSet
{
	public Material dummyMaterial;

	public string SDTexture;

	public string HDTexture;

	public string HDLowColorTexture;

	public string UHDTexture;

	public bool Unloadable;

	public bool AndroidDontChangeShader;
}
