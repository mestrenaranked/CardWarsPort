using UnityEngine;

public class DebugDisplayAnimValue : MonoBehaviour
{
	public int player;

	public UILabel animName;

	public UILabel currentTime;

	public UILabel animLength;

	public UILabel faceAnimName;

	public UILabel faceCurrentTime;

	private GameObject character;

	public UILabel characterName;

	public Animation anim;

	private CWCharacterAnimController animController;

	private bool initialized;

	private void Start()
	{
		animController = CWCharacterAnimController.GetInstance();
	}

	private void Refresh()
	{
		bool flag = false;
		foreach (AnimationState item in anim)
		{
			if (anim.IsPlaying(item.name))
			{
				SetDisplayValue(item);
				flag = true;
			}
		}
		if (!flag)
		{
			SetDisplayValue(null);
		}
	}

	private void SetDisplayValue(AnimationState ani)
	{
		animName.text = ((ani != null) ? ani.name : string.Empty);
		float num = ((ani != null) ? (Mathf.Round(ani.time * 100f) / 100f) : 0f);
		currentTime.text = num.ToString();
		animLength.text = ((ani != null) ? ani.length.ToString() : string.Empty);
		characterName.text = character.name;
		faceAnimName.text = ((player == 0) ? animController.P1FaceAnim : animController.P2FaceAnim);
		faceCurrentTime.text = ((player == 0) ? animController.P1FaceTime.ToString() : animController.P2FaceTime.ToString());
	}

	private void Update()
	{
		SessionManager instance = SessionManager.GetInstance();
		if (instance.IsReady())
		{
			initialized = true;
		}
		if (initialized)
		{
			if (animController == null)
			{
				animController = CWCharacterAnimController.GetInstance();
			}
			character = animController.playerCharacters[player];
			anim = character.GetComponent<Animation>();
			if (character != null)
			{
				Refresh();
			}
		}
	}
}
