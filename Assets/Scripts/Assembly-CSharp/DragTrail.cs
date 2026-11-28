using UnityEngine;

public class DragTrail : MonoBehaviour
{
	public LineRenderer lineRendererPrefab;

	private LineRenderer lineRenderer;

	private void Start()
	{
		lineRenderer = Object.Instantiate(lineRendererPrefab, transform.position, transform.rotation);
		lineRenderer.transform.parent = transform;
		lineRenderer.enabled = false;
	}

	private void Update()
	{
		if (lineRenderer.enabled)
		{
			lineRenderer.SetPosition(1, transform.position);
		}
	}

	private void OnDrag(DragGesture gesture)
	{
		if (gesture.Phase == ContinuousGesturePhase.Started)
		{
			lineRenderer.enabled = true;
			lineRenderer.SetPosition(0, transform.position);
			lineRenderer.SetPosition(1, transform.position);
			lineRenderer.SetWidth(0.01f, transform.localScale.x);
		}
		else if (gesture.Phase == ContinuousGesturePhase.Ended)
		{
			lineRenderer.enabled = false;
		}
	}
}
