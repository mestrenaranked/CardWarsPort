using UnityEngine;

public class RestorePurchasesButtonScript : MonoBehaviour
{
	private void Awake()
	{
		gameObject.SetActive(false);
	}

	private void OnClick()
	{
		Singleton<PurchaseManager>.Instance.RestorePurchases();
	}
}
