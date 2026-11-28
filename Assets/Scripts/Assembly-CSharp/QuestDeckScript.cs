using UnityEngine;

public class QuestDeckScript : MonoBehaviour
{
	private void Update()
	{
		PlayerInfoScript instance = PlayerInfoScript.GetInstance();
		UILabel componentInChildren = gameObject.GetComponentInChildren<UILabel>();
		if (instance != null && componentInChildren != null)
		{
			componentInChildren.text = string.Format(KFFLocalization.Get("!!FORMAT_QUESTDECKSCRIPT"), instance.SelectedDeck + 1);
		}
	}
}
