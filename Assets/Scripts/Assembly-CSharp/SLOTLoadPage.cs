using System.Collections.Generic;
using UnityEngine;

public class SLOTLoadPage : MonoBehaviour
{
	public const string BLUEPRINTS_FOLDER = "Blueprints";

	public string JSON_file;

	public string ID_column_name;

	public string ID_From_PlayerInfo;

	private void Start()
	{
		PlayerInfoScript instance = PlayerInfoScript.GetInstance();
		string value = instance.GetValue(ID_From_PlayerInfo);
		Dictionary<string, object>[] array = SQUtils.ReadJSONData(JSON_file);
		Dictionary<string, object>[] array2 = array;
		Dictionary<string, object>[] array3 = array2;
		foreach (Dictionary<string, object> dictionary in array3)
		{
			if (!dictionary.ContainsKey(ID_column_name))
			{
				continue;
			}
			string text = (string)dictionary[ID_column_name];
			if (value != null)
			{
				if (text == value)
				{
					FillInComponents(gameObject, dictionary);
					break;
				}
			}
			else
			{
				Transform transform = base.transform.Find(text);
				if (transform != null)
				{
					FillInComponents(transform.gameObject, dictionary);
				}
			}
		}
	}

	public static void FillInComponents(GameObject go, Dictionary<string, object> dict)
	{
		UILabel[] componentsInChildren = go.GetComponentsInChildren<UILabel>();
		UISprite[] componentsInChildren2 = go.GetComponentsInChildren<UISprite>();
		foreach (string key in dict.Keys)
		{
			bool flag = false;
			UILabel[] array = componentsInChildren;
			UILabel[] array2 = array;
			foreach (UILabel uILabel in array2)
			{
				if (uILabel.name == key)
				{
					uILabel.text = (string)dict[key];
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			UISprite[] array3 = componentsInChildren2;
			UISprite[] array4 = array3;
			foreach (UISprite uISprite in array4)
			{
				if (uISprite.name == key)
				{
					uISprite.spriteName = (string)dict[key];
					flag = true;
					break;
				}
			}
		}
	}
}
