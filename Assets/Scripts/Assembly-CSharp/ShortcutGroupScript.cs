using UnityEngine;

public class ShortcutGroupScript : MonoBehaviour
{
	private void LateUpdate()
	{
		transform.position = new Vector3(0f, transform.position.y, transform.position.z);
	}
}
