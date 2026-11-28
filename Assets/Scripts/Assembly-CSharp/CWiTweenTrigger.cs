using UnityEngine;

public class CWiTweenTrigger : MonoBehaviour
{
	public GameObject[] tweenTargets;

	public string tweenName;

	public string tweenNameOnPressTrue;

	public string tweenNameOnPressFalse;

	private void Start()
	{
	}

	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			TriggerTweens(tweenNameOnPressTrue);
		}
		else
		{
			TriggerTweens(tweenNameOnPressFalse);
		}
	}

	public void OnClick()
	{
		TriggerTweens(tweenName);
	}

	public void TriggerTweens(string tweenName)
	{
		if (!(tweenName != string.Empty))
		{
			return;
		}
		GameObject[] array = tweenTargets;
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			if (gameObject.activeInHierarchy)
			{
				iTweenEvent iTweenEvent2 = iTweenEvent.GetEvent(gameObject, tweenName);
				if (iTweenEvent2 != null)
				{
					iTweenEvent2.Play();
				}
			}
		}
	}

	private void Update()
	{
	}
}
