using UnityEngine;

public class DebugDeckCamera : MonoBehaviour
{
	public GameObject FlyDeckButton;

	public GameObject TblDeckButton;

	public bool useFly;

	private void OnEnable()
	{
		GameObject gameObject = null;
		gameObject = ((!useFly) ? FlyDeckButton : TblDeckButton);
		if (gameObject != null)
		{
			NGUITools.SetActive(gameObject, false);
		}
	}
}
