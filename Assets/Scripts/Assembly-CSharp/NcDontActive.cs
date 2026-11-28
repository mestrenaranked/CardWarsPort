using UnityEngine;

public class NcDontActive : NcEffectBehaviour
{
	private void Awake()
	{
		Object.Destroy(gameObject);
	}

	private void OnEnable()
	{
	}
}
