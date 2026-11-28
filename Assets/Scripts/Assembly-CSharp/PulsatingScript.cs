using UnityEngine;

public class PulsatingScript : MonoBehaviour
{
	private bool Grow;

	private void Update()
	{
		if (Grow)
		{
			transform.localScale = new Vector3(transform.localScale.x + Time.deltaTime * 0.1f, transform.localScale.y + Time.deltaTime * 0.1f, transform.localScale.z + Time.deltaTime * 0.1f);
			if (transform.localScale.x > 1f)
			{
				transform.localScale = new Vector3(1f, 1f, 1f);
				Grow = false;
			}
		}
		else
		{
			transform.localScale = new Vector3(transform.localScale.x - Time.deltaTime * 0.1f, transform.localScale.y - Time.deltaTime * 0.1f, transform.localScale.z - Time.deltaTime * 0.1f);
			if ((double)transform.localScale.x < 0.9)
			{
				transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
				Grow = true;
			}
		}
	}
}
