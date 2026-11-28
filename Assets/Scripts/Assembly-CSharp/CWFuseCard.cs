using UnityEngine;

public class CWFuseCard : MonoBehaviour
{
	public static CardItem chosenCard;

	private bool grayed;

	public CardItem card;

	public string cardName;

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
		if (card.IsNew)
		{
			card.IsNew = false;
			CWDeckCard.ShowNewFlag(gameObject, false);
		}
		if (!Grayed)
		{
			chosenCard = card;
		}
	}

	private void SetGray(bool isGray)
	{
		Color color = new Color(0.2f, 0.2f, 0.2f, 1f);
		UISprite[] componentsInChildren = gameObject.GetComponentsInChildren<UISprite>(true);
		UISprite[] array = componentsInChildren;
		UISprite[] array2 = array;
		foreach (UISprite uISprite in array2)
		{
			uISprite.color = (isGray ? color : Color.white);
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
}
