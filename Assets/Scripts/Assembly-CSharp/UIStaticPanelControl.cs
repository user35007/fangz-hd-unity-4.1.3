using UnityEngine;

[RequireComponent(typeof(UIPanel))]
public class UIStaticPanelControl : MonoBehaviour
{
	private UIPanel mPanel;

	private int mNumberChangingWidgets;

	public int NumberChangingWidgets
	{
		get
		{
			return mNumberChangingWidgets;
		}
		set
		{
			mNumberChangingWidgets = value;
			if (mNumberChangingWidgets == 0)
			{
				mPanel.widgetsAreStatic = true;
			}
			else
			{
				mPanel.widgetsAreStatic = false;
			}
		}
	}

	private void Start()
	{
		mPanel = GetComponent<UIPanel>();
	}
}
