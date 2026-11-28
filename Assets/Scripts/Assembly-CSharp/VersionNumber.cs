using UnityEngine;

public class VersionNumber : MonoBehaviour
{
	private UILabel mVersion;

	private void Start()
	{
		mVersion = gameObject.GetComponent<UILabel>();
		if ((bool)mVersion)
		{
			mVersion.text = "Version: " + Application.version;
		}
	}
}
