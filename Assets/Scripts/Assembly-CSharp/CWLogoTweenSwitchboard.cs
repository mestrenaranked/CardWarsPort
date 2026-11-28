using UnityEngine;

public class CWLogoTweenSwitchboard : MonoBehaviour
{
	public TweenScale Tween;

	public float ForwardDuration;

	public float ReverseDuration;

	public float StartX;

	public float StartY;

	public float StartZ;

	public float EndX;

	public float EndY;

	public float EndZ;

	public void ForwardTween()
	{
		Vector3 scale = new Vector3(EndX, EndY, EndZ);
		TweenScale.Begin(gameObject, ForwardDuration, scale);
	}

	public void ReverseTween()
	{
		Vector3 scale = new Vector3(StartX, StartY, StartZ);
		TweenScale.Begin(gameObject, ReverseDuration, scale);
	}
}
