using System.Collections;
using UnityEngine;

public class QuestsMenu : MonoBehaviour
{
	public GameObject OfflineStatus;

	private void TweenDone()
	{
		StartCoroutine(TweenDoneCoroutine());
	}

	private IEnumerator TweenDoneCoroutine()
	{
		yield return null;
		if (enabled && base.gameObject.activeInHierarchy)
		{
			GameObject gameObject = GameObject.Find("Menu Main Camera");
			if (gameObject != null && gameObject.activeInHierarchy && gameObject.GetComponent<Camera>() != null && gameObject.GetComponent<Camera>().enabled)
			{
				base.gameObject.SendMessage("TriggerTutorial", SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	public void Update()
	{
		if (null != OfflineStatus)
		{
			SessionManager instance = SessionManager.GetInstance();
			if (null != instance)
			{
				OfflineStatus.SetActive(!SocialManager.Instance.IsPlayerAuthenticated());
			}
		}
	}
}
