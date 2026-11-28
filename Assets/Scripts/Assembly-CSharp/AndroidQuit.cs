using UnityEngine;

public class AndroidQuit : MonoBehaviour
{
	private void Confirm()
	{
		gameObject.SetActive(false);
		Application.Quit();
	}

	public void Dismiss()
	{
		gameObject.SetActive(false);
	}
}
