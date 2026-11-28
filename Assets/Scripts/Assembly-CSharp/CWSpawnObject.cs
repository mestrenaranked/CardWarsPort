using System.Collections;
using UnityEngine;

public class CWSpawnObject : MonoBehaviour
{
	public string resourceName;

	public GameObject prefab;

	public Transform parentTr;

	public float delay;

	public bool onEnable;

	private void Start()
	{
	}

	private void OnEnable()
	{
		if (onEnable)
		{
			StartCoroutine(SpawnObject(parentTr));
		}
	}

	private void OnClick()
	{
		StartCoroutine(SpawnObject(parentTr));
	}

	private IEnumerator SpawnObject(Transform parentTr)
	{
		yield return new WaitForSeconds(delay);
		if (parentTr == null)
		{
			parentTr = transform;
		}
		GameObject objData = Resources.Load("Props/" + resourceName, typeof(GameObject)) as GameObject;
		if (objData == null)
		{
			objData = Resources.Load("Particles/" + resourceName, typeof(GameObject)) as GameObject;
		}
		if (objData != null)
		{
			if (objData != null)
			{
				GameObject gameObject = Object.Instantiate(objData, parentTr.position, parentTr.rotation);
				gameObject.transform.parent = parentTr;
			}
		}
		else if (prefab != null)
		{
			GameObject gameObject2 = SLOTGame.InstantiateFX(prefab, parentTr.position, parentTr.rotation) as GameObject;
			gameObject2.transform.parent = parentTr;
		}
		Animation[] anims = GetComponentsInChildren<Animation>();
		SummonScript summonScript = GetComponentInChildren<SummonScript>();
		bool wasPlaying = false;
		bool played = false;
		Animation[] array = anims;
		Animation[] array2 = array;
		foreach (Animation animation in array2)
		{
			if (summonScript != null)
			{
				if ((bool)animation.GetClip(summonScript.Intro))
				{
					wasPlaying = wasPlaying || animation.IsPlaying(summonScript.Intro);
					animation.Play(summonScript.Intro);
					played = played || animation.IsPlaying(summonScript.Intro);
				}
				if ((bool)animation.GetClip(summonScript.Idle))
				{
					wasPlaying = wasPlaying || animation.IsPlaying(summonScript.Idle);
					animation.PlayQueued(summonScript.Idle);
					played = played || animation.IsPlaying(summonScript.Idle);
				}
			}
			else
			{
				wasPlaying = wasPlaying || (animation.clip != null && animation.IsPlaying(animation.clip.name));
				animation.Play();
				played = played || (animation.clip != null && animation.IsPlaying(animation.clip.name));
			}
		}
		if (!wasPlaying && played && summonScript != null && summonScript.SpawnAudio != null && summonScript.GetComponent<AudioSource>() != null)
		{
			SLOTGameSingleton<SLOTAudioManager>.GetInstance().PlaySound(summonScript.GetComponent<AudioSource>(), summonScript.SpawnAudio, true, false, SLOTAudioManager.AudioType.SFX);
		}
	}

	private void Update()
	{
	}
}
