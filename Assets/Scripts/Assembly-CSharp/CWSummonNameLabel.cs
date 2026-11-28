using UnityEngine;

public class CWSummonNameLabel : MonoBehaviour
{
	private void OnEnable()
	{
		GameState instance = GameState.Instance;
		CardScript summoning = instance.GetSummoning();
		UILabel component = GetComponent<UILabel>();
		component.text = ((summoning != null) ? summoning.Data.Form.Name : string.Empty);
	}

	private void Update()
	{
	}
}
