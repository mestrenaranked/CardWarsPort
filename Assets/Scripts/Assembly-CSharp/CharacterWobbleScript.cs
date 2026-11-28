using UnityEngine;

public class CharacterWobbleScript : MonoBehaviour
{
	private float Wobble = 1f;

	private bool WobbleBack = true;

	private void Update()
	{
		if (!(transform.position.y < 1000f))
		{
			return;
		}
		if (WobbleBack)
		{
			Wobble -= Time.deltaTime;
			if (Wobble < -1f)
			{
				WobbleBack = false;
			}
		}
		else
		{
			Wobble += Time.deltaTime;
			if (Wobble > 1f)
			{
				WobbleBack = true;
			}
		}
		transform.eulerAngles = new Vector3(Wobble, transform.eulerAngles.y, transform.eulerAngles.z);
	}
}
