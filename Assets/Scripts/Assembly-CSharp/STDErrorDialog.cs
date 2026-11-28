using UnityEngine;

public class STDErrorDialog : MonoBehaviour
{
	public delegate void OnClickedDelegate();

	public GameObject errorText;

	public GameObject showErrorObj;

	public GameObject hideErrorObj;

	private static STDErrorDialog g_stdErrorDialog;

	public static STDErrorDialog GetInstance()
	{
		return g_stdErrorDialog;
	}

	private void Awake()
	{
		if (g_stdErrorDialog == null)
		{
			g_stdErrorDialog = this;
		}
	}

	public void ShowError(string error, OnClickedDelegate callback)
	{
		if (!(showErrorObj == null))
		{
			if (errorText != null)
			{
				SQUtils.SetLabel(errorText, error);
			}
			STDErrorRetry[] componentsInChildren = GetComponentsInChildren<STDErrorRetry>(true);
			STDErrorRetry[] array = componentsInChildren;
			STDErrorRetry[] array2 = array;
			foreach (STDErrorRetry sTDErrorRetry in array2)
			{
				sTDErrorRetry.callback = callback;
			}
			UIButtonTween component = showErrorObj.GetComponent<UIButtonTween>();
			NGUITools.SetActive(gameObject, true);
			component.Play(true);
		}
	}
}
