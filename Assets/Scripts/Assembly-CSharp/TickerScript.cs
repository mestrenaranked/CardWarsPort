using UnityEngine;

public class TickerScript : MonoBehaviour
{
	public UILabel Label;

	public float Speed = 1f;

	private void Start()
	{
		transform.position = new Vector3(3.375f + 0.25f * (float)Label.text.Length, transform.position.y, transform.position.z);
	}

	private void Update()
	{
		transform.position = new Vector3(transform.position.x - Speed * Time.deltaTime, transform.position.y, transform.position.z);
		if (transform.position.x < -3.375f - 0.25f * (float)Label.text.Length)
		{
			transform.position = new Vector3(3.375f + 0.25f * (float)Label.text.Length, transform.position.y, transform.position.z);
		}
	}
}
