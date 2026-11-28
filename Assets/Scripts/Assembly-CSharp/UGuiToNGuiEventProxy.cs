using UnityEngine;
using UnityEngine.EventSystems;

public class UGuiToNGuiEventProxy : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	public void OnPointerDown(PointerEventData eventData)
	{
		gameObject.SendMessage("OnPress", true, SendMessageOptions.DontRequireReceiver);
		eventData.Use();
		UICamera.uguiConsume = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		gameObject.SendMessage("OnPress", false, SendMessageOptions.DontRequireReceiver);
		eventData.Use();
		UICamera.uguiConsume = true;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		gameObject.SendMessage("OnHover", true, SendMessageOptions.DontRequireReceiver);
		eventData.Use();
		UICamera.uguiConsume = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		gameObject.SendMessage("OnHover", false, SendMessageOptions.DontRequireReceiver);
		eventData.Use();
		UICamera.uguiConsume = true;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		gameObject.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		eventData.Use();
		UICamera.uguiConsume = true;
	}
}
