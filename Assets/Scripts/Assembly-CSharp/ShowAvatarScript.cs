using UnityEngine;

public class ShowAvatarScript : MonoBehaviour
{
	private void Start()
	{
		UISprite[] componentsInChildren = gameObject.GetComponentsInChildren<UISprite>();
		UISprite[] array = componentsInChildren;
		UISprite[] array2 = array;
		foreach (UISprite uISprite in array2)
		{
			uISprite.spriteName = PlayerInfoScript.GetInstance().Avatar;
		}
	}
}
