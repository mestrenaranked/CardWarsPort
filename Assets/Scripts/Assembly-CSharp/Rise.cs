using UnityEngine;

public class Rise : MonoBehaviour
{
	public float StartHeight;

	private void Start()
	{
		transform.position = new Vector3(transform.position.x, StartHeight, transform.position.z);
	}

	private void Update()
	{
		transform.position = new Vector3(transform.position.x, transform.position.y + Time.deltaTime * 10f, transform.position.z);
		if (transform.position.y > 0f)
		{
			transform.position = new Vector3(0f, 0f, 0f);
			Object.Destroy(this);
		}
	}
}
