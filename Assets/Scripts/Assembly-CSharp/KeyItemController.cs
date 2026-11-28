using System;
using UnityEngine;

public class KeyItemController : MonoBehaviour
{
	public UILabel Label;

	public UISprite Icon;

	public GameObject Highlight;

	[HideInInspector]
	public KeyRingItem keyRingItem;

	public event Action<KeyItemController> OnSelectEvent;

	public void OnClick()
	{
		if (OnSelectEvent != null)
		{
			OnSelectEvent(this);
		}
	}

	public void EnableHighlight(bool b)
	{
		Highlight.SetActive(b);
	}

	public void SetData(KeyRingItem ringItem)
	{
		keyRingItem = ringItem;
		Label.text = KFFLocalization.Get(ringItem.Name);
		Icon.spriteName = ringItem.Icon;
	}
}
