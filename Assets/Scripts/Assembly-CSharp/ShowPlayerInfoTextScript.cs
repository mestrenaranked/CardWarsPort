using UnityEngine;

public class ShowPlayerInfoTextScript : MonoBehaviour
{
	public string PlayerInfoField;

	private void Start()
	{
		UILabel[] componentsInChildren = gameObject.GetComponentsInChildren<UILabel>();
		UILabel[] array = componentsInChildren;
		UILabel[] array2 = array;
		foreach (UILabel uILabel in array2)
		{
			uILabel.text = PlayerInfoScript.GetInstance().GetValue(PlayerInfoField);
		}
	}
}
