using UnityEngine;

public class DebugFingerGestureOn : MonoBehaviour
{
	private DebugFlagsScript debugFlag;

	public GameObject[] targetTweens;

	public GameObject oldCards;

	public GameObject newCards;

	private bool fingureGestureOn;

	private void Start()
	{
		debugFlag = DebugFlagsScript.GetInstance();
	}

	private void setTweenStatus(bool enable)
	{
		GameObject[] array = targetTweens;
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			if (!(gameObject != null))
			{
				continue;
			}
			UIButtonTween[] components = gameObject.GetComponents<UIButtonTween>();
			UIButtonTween[] array3 = components;
			UIButtonTween[] array4 = array3;
			foreach (UIButtonTween uIButtonTween in array4)
			{
				if (uIButtonTween.tweenTarget == oldCards)
				{
					uIButtonTween.enabled = !enable;
				}
				if (uIButtonTween.tweenTarget == newCards)
				{
					uIButtonTween.enabled = enable;
				}
			}
		}
	}

	private void Update()
	{
		if (debugFlag.fingerGesture && !fingureGestureOn)
		{
			setTweenStatus(true);
			fingureGestureOn = true;
		}
		if (!debugFlag.fingerGesture && fingureGestureOn)
		{
			setTweenStatus(false);
			fingureGestureOn = false;
		}
	}
}
