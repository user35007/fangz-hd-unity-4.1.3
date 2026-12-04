using UnityEngine;

public class ResolutionObjectChooser : MonoBehaviour
{
	public GameObject SDObject;

	public GameObject HDObject;

	public GameObject UHDObject;

	private GameObject mChosenObject;

	public GameObject ChosenObject
	{
		get
		{
			return mChosenObject;
		}
	}

	private void Activate()
	{
		switch (AtlasSwitch.CurrentResolution)
		{
		case RunningResolution.SD:
			SDObject.SetActiveRecursively(true);
			HDObject.SetActiveRecursively(false);
			UHDObject.SetActiveRecursively(false);
			mChosenObject = SDObject;
			break;
		case RunningResolution.HD:
		case RunningResolution.HDLC:
			SDObject.SetActiveRecursively(false);
			HDObject.SetActiveRecursively(true);
			UHDObject.SetActiveRecursively(false);
			mChosenObject = HDObject;
			break;
		case RunningResolution.UHD:
			SDObject.SetActiveRecursively(false);
			HDObject.SetActiveRecursively(false);
			UHDObject.SetActiveRecursively(true);
			mChosenObject = UHDObject;
			break;
		default:
			SDObject.SetActiveRecursively(false);
			HDObject.SetActiveRecursively(false);
			UHDObject.SetActiveRecursively(true);
			mChosenObject = UHDObject;
			break;
		}
	}

	private void Awake()
	{
		Activate();
	}

	private void OnEnable()
	{
		Activate();
	}
}
