using UnityEngine;

public class StartButtonAccountLabel : MonoBehaviour
{
	private void Start()
	{
		string text = PlayerInfoScript.GetInstance().GetPlayerCode();
		if (text == "ua" || text == string.Empty)
		{
			text = "Guest";
		}
		GetComponent<UILabel>().text = "Logged in as " + text;
	}
}
