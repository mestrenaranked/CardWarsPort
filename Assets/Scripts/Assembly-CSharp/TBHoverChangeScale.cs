using UnityEngine;

public class TBHoverChangeScale : MonoBehaviour
{
	public float hoverScaleFactor = 1.5f;

	private Vector3 originalScale = Vector3.one;

	private void Start()
	{
		originalScale = transform.localScale;
	}

	private void OnFingerHover(FingerHoverEvent e)
	{
		if (e.Phase == FingerHoverPhase.Enter)
		{
			transform.localScale = hoverScaleFactor * originalScale;
		}
		else
		{
			transform.localScale = originalScale;
		}
	}
}
