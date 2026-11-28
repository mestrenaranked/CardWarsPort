using UnityEngine;

public class DweebSlideInScript : MonoBehaviour
{
	private BattlePhaseManager phaseMgr;

	private void Start()
	{
		phaseMgr = BattlePhaseManager.GetInstance();
		transform.localPosition = new Vector3(1110f, transform.localPosition.y, transform.localPosition.z);
	}

	private void Update()
	{
		if (phaseMgr.Phase == BattlePhase.P1Setup)
		{
			transform.localPosition = new Vector3(Mathf.Lerp(transform.localPosition.x, 600f, Time.deltaTime * 10f), transform.localPosition.y, transform.localPosition.z);
			if (transform.localPosition.x < 601f)
			{
				transform.localPosition = new Vector3(600f, transform.localPosition.y, transform.localPosition.z);
				Object.Destroy(this);
			}
		}
	}
}
