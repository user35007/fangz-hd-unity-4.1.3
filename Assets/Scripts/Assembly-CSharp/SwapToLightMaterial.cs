using SmoothMoves;
using UnityEngine;

public class SwapToLightMaterial : MonoBehaviour
{
	private BoneAnimation _boneAnimation;

	public Material originalKnightMaterial;

	public Material newKnightMaterial;

	public Material originalWeaponsMaterial;

	public Material newWeaponsMaterial;

	private void Start()
	{
		_boneAnimation = base.gameObject.GetComponent<BoneAnimation>();
		_boneAnimation.SwapMaterial(originalKnightMaterial, newKnightMaterial);
		_boneAnimation.SwapMaterial(originalWeaponsMaterial, newWeaponsMaterial);
	}

	private void Update()
	{
	}
}
