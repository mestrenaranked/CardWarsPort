using UnityEngine;

public class CWDeckHero : MonoBehaviour
{
	private bool selected;

	private bool grayed;

	private bool responsive = true;

	public GameObject RadioParentObject;

	public LeaderItem leader;

	public bool NonSelectable;

	public bool Responsive
	{
		get
		{
			return responsive;
		}
		set
		{
			responsive = value;
		}
	}

	public bool Selected
	{
		get
		{
			return selected;
		}
		set
		{
			selected = value;
			if (selected)
			{
				UnsetAllSiblings();
			}
			SQUtils.SetActive(gameObject, "Panel/Panel/InUse", selected);
		}
	}

	public bool Grayed
	{
		get
		{
			return grayed;
		}
		set
		{
			grayed = value;
			SetGray(grayed);
		}
	}

	public void OnClick()
	{
		if (!Grayed && Responsive && !NonSelectable)
		{
			Selected = !Selected;
		}
	}

	private void SetGray(bool isGray)
	{
		Color color = new Color(0.2f, 0.2f, 0.2f, 1f);
		Color color2 = (isGray ? color : Color.white);
		UISprite[] componentsInChildren = gameObject.GetComponentsInChildren<UISprite>(true);
		UISprite[] array = componentsInChildren;
		UISprite[] array2 = array;
		foreach (UISprite uISprite in array2)
		{
			uISprite.color = color2;
		}
		UILabel[] componentsInChildren2 = gameObject.GetComponentsInChildren<UILabel>(true);
		UILabel[] array3 = componentsInChildren2;
		UILabel[] array4 = array3;
		foreach (UILabel uILabel in array4)
		{
			string text = uILabel.name;
			if (text != null && text == "HP_Label")
			{
				uILabel.color = color2;
			}
		}
	}

	private void SetEnabled(string name, bool isEnabled)
	{
		Transform transform = base.transform.Find(name);
		if (!(transform == null))
		{
			UISprite component = transform.gameObject.GetComponent<UISprite>();
			if (!(component == null))
			{
				component.enabled = isEnabled;
			}
		}
	}

	private void UnsetAllSiblings()
	{
		if (RadioParentObject == null)
		{
			return;
		}
		CWDeckHero[] componentsInChildren = RadioParentObject.GetComponentsInChildren<CWDeckHero>(true);
		CWDeckHero[] array = componentsInChildren;
		CWDeckHero[] array2 = array;
		foreach (CWDeckHero cWDeckHero in array2)
		{
			if (!(cWDeckHero == this))
			{
				cWDeckHero.Selected = false;
			}
		}
	}
}
