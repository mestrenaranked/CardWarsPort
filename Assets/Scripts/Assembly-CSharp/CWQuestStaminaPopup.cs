using UnityEngine;

public class CWQuestStaminaPopup : MonoBehaviour
{
	public GameObject ButtonOK;

	private void OnEnable()
	{
		if (!(ButtonOK == null))
		{
			bool flag = PlayerInfoScript.GetInstance().Gems > 0;
			float val = (flag ? 1f : 0.4f);
			SQUtils.SetGray(ButtonOK, val);
			ButtonOK.GetComponent<Collider>().enabled = flag;
		}
	}
}
