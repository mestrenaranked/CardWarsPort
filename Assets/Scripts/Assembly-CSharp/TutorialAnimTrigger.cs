using UnityEngine;

public class TutorialAnimTrigger : MonoBehaviour
{
	public TutorialTrigger Trigger;

	public bool triggerOnStart;

	private void Start()
	{
		if (triggerOnStart)
		{
			TriggerTutorial();
		}
	}

	private void TriggerTutorial()
	{
		if (gameObject.activeInHierarchy && enabled && TutorialManager.Instance != null)
		{
			TutorialMonitor.Instance.TriggerTutorial(Trigger);
		}
	}

	public bool WillTriggerTutorial()
	{
		if (gameObject.activeInHierarchy && enabled && TutorialManager.Instance != null)
		{
			return TutorialMonitor.Instance.ShouldTriggerTutorial(Trigger);
		}
		return false;
	}
}
