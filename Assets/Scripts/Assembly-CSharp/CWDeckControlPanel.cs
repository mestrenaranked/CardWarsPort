using UnityEngine;

public class CWDeckControlPanel : MonoBehaviour
{
	private CWDeckController deckCtlr;

	private void Awake()
	{
		deckCtlr = CWDeckController.GetInstance();
	}

	public void OpenPanel()
	{
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "table")
			{
				uIButtonTween.Play(true);
			}
		}
	}

	public void ClosePanel()
	{
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "table")
			{
				uIButtonTween.Play(false);
			}
		}
	}

	public void RaisePanel()
	{
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "panelMove")
			{
				uIButtonTween.Play(true);
			}
		}
	}

	public void LowerPanel()
	{
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "panelMove")
			{
				uIButtonTween.Play(false);
			}
		}
	}

	public void PlacePanelLow()
	{
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "panelMove")
			{
				uIButtonTween.tweenTarget.transform.localPosition = uIButtonTween.tweenTarget.GetComponent<TweenPosition>().from;
			}
		}
	}

	public void PlacePanelHigh()
	{
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "panelMove")
			{
				uIButtonTween.tweenTarget.transform.localPosition = uIButtonTween.tweenTarget.GetComponent<TweenPosition>().to;
			}
		}
	}

	public void RaiseBar()
	{
		if (deckCtlr == null)
		{
			deckCtlr = CWDeckController.GetInstance();
		}
		if (gameObject.name == "BuildingControl")
		{
			deckCtlr.buildingBarPos = BuildingPos.Up;
		}
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "bar")
			{
				uIButtonTween.Play(true);
			}
		}
	}

	public void LowerBar()
	{
		if (deckCtlr == null)
		{
			deckCtlr = CWDeckController.GetInstance();
		}
		if (gameObject.name == "BuildingControl")
		{
			deckCtlr.buildingBarPos = BuildingPos.Down;
		}
		UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
		UIButtonTween[] array = components;
		UIButtonTween[] array2 = array;
		foreach (UIButtonTween uIButtonTween in array2)
		{
			if (uIButtonTween.label == "bar")
			{
				uIButtonTween.Play(false);
			}
		}
	}
}
