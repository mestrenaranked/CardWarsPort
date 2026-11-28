using UnityEngine;

public class DamageScript : MonoBehaviour
{
	public UILabel Label;

	public float Momentum;

	public Vector3 StartPosition;

	private void Start()
	{
		Momentum = -11f;
		Label = GetComponent<UILabel>();
		StartPosition = transform.localPosition;
	}

	public void UpdateLabel(int Damage)
	{
		transform.localPosition = new Vector3(StartPosition.x, StartPosition.y, 0f);
		Label.text = Damage.ToString();
		Momentum = 10f;
	}

	private void Update()
	{
		if (Momentum > -20f)
		{
			Momentum -= Time.deltaTime * 20f;
			Label.color = new Color(1f, 0f, 0f, 1f + Momentum * 0.1f);
			if (StartPosition.x > 0f)
			{
				transform.localPosition = new Vector3(transform.localPosition.x + Time.deltaTime * 100f, transform.localPosition.y + Momentum, transform.localPosition.z);
			}
			else
			{
				transform.localPosition = new Vector3(transform.localPosition.x - Time.deltaTime * 100f, transform.localPosition.y + Momentum, transform.localPosition.z);
			}
		}
	}
}
