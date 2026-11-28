using UnityEngine;

public class ShowLastPlayerName : MonoBehaviour
{
	private void Start()
	{
		string text = PlayerInfoScript.LoadPlayerName();
		if (string.IsNullOrEmpty(text))
		{
			text = KFFLocalization.Get("!!TYPE_HERE");
		}
		UILabel[] componentsInChildren = gameObject.GetComponentsInChildren<UILabel>();
		UILabel[] array = componentsInChildren;
		UILabel[] array2 = array;
		foreach (UILabel uILabel in array2)
		{
			uILabel.text = text;
		}
	}
}
