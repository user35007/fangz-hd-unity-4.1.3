using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIManager : Entity
{
	private static GUIManager mInstance;

	public GameObject[] GUIs;

	private Dictionary<string, int> mGUI;

	public static GUIManager Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = Object.FindObjectOfType(typeof(GUIManager)) as GUIManager;
				if (mInstance == null)
				{
					MonoBehaviour.print("No GUI Manager found!");
				}
			}
			return mInstance;
		}
	}

	private new void Awake()
	{
		base.Awake();
		mGUI = new Dictionary<string, int>();
		for (int i = 0; i < GUIs.Length; i++)
		{
			if (GUIs[i] != null)
			{
				mGUI.Add(GUIs[i].name, i);
			}
		}
		for (int j = 1; j < GUIs.Length; j++)
		{
			Activate(GUIs[j].name, false);
		}
	}

	public void ActivateControls(string guiName, bool activate)
	{
		Collider[] componentsInChildren = GUIs[mGUI[guiName]].GetComponentsInChildren<Collider>(true);
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			collider.enabled = activate;
		}
	}

	public void ActivateCameras(string guiName, bool activate)
	{
		Camera[] componentsInChildren = GUIs[mGUI[guiName]].GetComponentsInChildren<Camera>(true);
		Camera[] array = componentsInChildren;
		foreach (Camera camera in array)
		{
			camera.enabled = activate;
		}
	}

	public void Exchange(string oldGUI, string newGUI, bool activateControls = true)
	{
		if (activateControls)
		{
			ActivateControls(oldGUI, false);
		}
		StartJob(ExchangeCo(oldGUI, newGUI, activateControls));
	}

	private IEnumerator ExchangeCo(string oldGui, string newGui, bool activateControls)
	{
		ActivateControls(oldGui, false);
		God.Instance.FadeOut(0.2f);
		yield return new WaitForSeconds(0.2f);
		Activate(oldGui, false);
		Activate(newGui, true);
		yield return null;
		yield return null;
		Entity entity = GUIs[mGUI[newGui]].GetComponent<Entity>();
		IGUI gr = entity as IGUI;
		if (gr != null)
		{
			while (!gr.IsReady())
			{
				yield return null;
			}
			gr.OnEnableCallback();
			God.Instance.FadeIn(0.2f);
			yield return new WaitForSeconds(0.2f);
		}
		else
		{
			God.Instance.FadeIn(0.2f);
			yield return new WaitForSeconds(0.2f);
		}
		if (activateControls)
		{
			ActivateControls(newGui, true);
		}
	}

	public void ActivateAll()
	{
		for (int i = 0; i < GUIs.Length; i++)
		{
			Entity component = GUIs[i].GetComponent<Entity>();
			IGUI iGUI = component as IGUI;
			if (iGUI != null)
			{
				if (!iGUI.CanBeDisabled())
				{
					ActivateControls(GUIs[i].name, true);
					ActivateCameras(GUIs[i].name, true);
				}
				else
				{
					GUIs[i].gameObject.SetActive(true);
				}
			}
			else
			{
				GUIs[i].gameObject.SetActive(true);
			}
		}
	}

	public void DeactivateAll()
	{
		for (int i = 0; i < GUIs.Length; i++)
		{
			Entity component = GUIs[i].GetComponent<Entity>();
			IGUI iGUI = component as IGUI;
			if (iGUI != null)
			{
				if (!iGUI.CanBeDisabled())
				{
					ActivateControls(GUIs[i].name, false);
					ActivateCameras(GUIs[i].name, false);
				}
				else
				{
					GUIs[i].gameObject.SetActive(false);
				}
			}
			else
			{
				GUIs[i].gameObject.SetActive(false);
			}
		}
	}

	public void Activate(string GUI, bool active)
	{
		Entity component = GUIs[mGUI[GUI]].GetComponent<Entity>();
		IGUI iGUI = component as IGUI;
		if (iGUI != null)
		{
			if (!iGUI.CanBeDisabled())
			{
				ActivateControls(GUIs[mGUI[GUI]].name, active);
				ActivateCameras(GUIs[mGUI[GUI]].name, active);
			}
			else
			{
				GUIs[mGUI[GUI]].gameObject.SetActive(active);
			}
		}
		else
		{
			GUIs[mGUI[GUI]].gameObject.SetActive(active);
		}
	}

	public void DestroyAll()
	{
		for (int i = 0; i < GUIs.Length; i++)
		{
			GameObject obj = GUIs[i];
			GUIs[i] = null;
			Object.Destroy(obj);
		}
	}
}
