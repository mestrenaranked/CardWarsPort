using UnityEngine;

public class CWTombstoneScript : MonoBehaviour
{
	public GameObject tombStone;

	private GameObject tombStoneObj;

	public float delay = 3f;

	private PanelManagerBattle panelMgrBattle;

	private void Start()
	{
		panelMgrBattle = PanelManagerBattle.GetInstance();
	}

	public void SpawnTombStone()
	{
		GameObject gameObject = Resources.Load("Props/" + tombStone.name, typeof(GameObject)) as GameObject;
		if (gameObject != null)
		{
			tombStoneObj = Object.Instantiate(gameObject, transform.position, transform.rotation);
			tombStoneObj.transform.parent = transform;
			if (tombStone.name == "GoldBag")
			{
				tombStoneObj.transform.localRotation = Quaternion.Euler(0f, -50f, 0f);
			}
		}
		if (tombStone.name.Contains("Loot"))
		{
			Transform parent = tombStoneObj.transform.parent;
			parent.GetComponent<Collider>().enabled = false;
			Collider[] componentsInChildren = tombStoneObj.GetComponentsInChildren<Collider>();
			Collider[] array = componentsInChildren;
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				collider.enabled = true;
			}
			tombStoneObj.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
	}

	private void FlyingCard()
	{
		GameObject gameObject = Resources.Load("Props/" + panelMgrBattle.flyingCard.name, typeof(GameObject)) as GameObject;
		if (gameObject != null)
		{
			GameObject gameObject2 = Object.Instantiate(gameObject);
			gameObject2.transform.parent = panelMgrBattle.flyingCardDestination.transform.parent;
		}
	}
}
