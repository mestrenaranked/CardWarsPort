using UnityEngine;

public class LowEndDeviceSwitch : MonoBehaviour
{
	private void Update()
	{
		if (SLOTGame.IsLowEndDevice())
		{
			if (gameObject.GetComponent<Renderer>().enabled && CWBattleSequenceController.GetInstance().camAlignFlag)
			{
				gameObject.GetComponent<Renderer>().enabled = false;
			}
			else if (!gameObject.GetComponent<Renderer>().enabled && !CWBattleSequenceController.GetInstance().camAlignFlag)
			{
				gameObject.GetComponent<Renderer>().enabled = true;
			}
		}
	}
}
