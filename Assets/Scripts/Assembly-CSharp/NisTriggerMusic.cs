using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("NIS/TriggerMusic")]
public class NisTriggerMusic : NisComponent
{
	public float playDelaySecs;

	public bool toggleMusicOnPlay = true;

	public AudioSource target;

	public bool autoPlay;

	private bool playing;

	private WeakReference lastMusicSourceRef = new WeakReference(null);

	private void Start()
	{
		if (autoPlay)
		{
			Play();
		}
	}

	protected virtual void OnNisPlay()
	{
		Play();
	}

	private void Play()
	{
		if (isActiveAndEnabled)
		{
			StartCoroutine(CoroutinePlay());
		}
	}

	private IEnumerator CoroutinePlay()
	{
		if (playing)
		{
			yield break;
		}
		SLOTAudioManager audioMan = SLOTGameSingleton<SLOTAudioManager>.GetInstance();
		AudioSource targetAudio = ((target == null) ? GetComponent<AudioSource>() : target);
		playing = true;
		if (playDelaySecs > 0f)
		{
			yield return new WaitForSeconds(playDelaySecs);
		}
		if (audioMan == null)
		{
			SetComplete();
			yield break;
		}
		if (toggleMusicOnPlay)
		{
			AudioSource audioSource = lastMusicSourceRef.Target as AudioSource;
			if (audioSource != null)
			{
				if (targetAudio != null)
				{
					audioMan.StopMusic(targetAudio);
				}
				audioMan.PlayMusic(audioSource, audioSource.clip);
				lastMusicSourceRef.Target = null;
			}
			else
			{
				lastMusicSourceRef.Target = audioMan.LastMusicAudioSource;
				audioMan.StopMusic(audioMan.LastMusicAudioSource);
				if (targetAudio != null)
				{
					audioMan.PlayMusic(targetAudio, targetAudio.clip);
				}
			}
		}
		else if (targetAudio != null && !targetAudio.isPlaying)
		{
			audioMan.StopMusic(audioMan.LastMusicAudioSource);
			audioMan.PlayMusic(targetAudio, targetAudio.clip);
			lastMusicSourceRef.Target = null;
		}
		playing = false;
		SetComplete();
	}
}
