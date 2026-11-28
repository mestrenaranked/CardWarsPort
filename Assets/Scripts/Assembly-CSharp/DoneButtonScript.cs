using UnityEngine;

public class DoneButtonScript : MonoBehaviour
{
	private void Start()
	{
		NGUITools.SetActive(gameObject, false);
	}

	private void OnClick()
	{
		NGUITools.SetActive(gameObject, false);
	}
}
