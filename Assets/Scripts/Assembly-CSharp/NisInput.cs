using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NisInput : Selectable
{
	public event Action onClick;

	public override void OnPointerDown(PointerEventData eventData)
	{
		eventData.Use();
		UICamera.uguiConsume = true;
		SignalClick();
	}

	private void SignalClick()
	{
		if (onClick != null)
		{
			onClick();
		}
	}

	private void OnSelect(bool selected)
	{
	}
}
