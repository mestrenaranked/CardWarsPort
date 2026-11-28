using System;
using UnityEngine;
using UnityEngine.UI;

public class LoginOptions : MonoBehaviour
{
	public UIButtonTween ShowTween;

	public UIButtonTween HideTween;

	public GameObject TempPasswordLabel;

	public GameObject OKButton;

	private UIInput mUserNameInput;

	private UIInput mPasswordInput;

	private BoxCollider mOKButtonCollider;

	public static event Action<string, string> LoginDone;

	private void Start()
	{
		UIInput[] componentsInChildren = gameObject.GetComponentsInChildren<UIInput>();
		UIInput[] array = componentsInChildren;
		foreach (UIInput uIInput in array)
		{
			if (uIInput.gameObject.name == "Username_Val")
			{
				mUserNameInput = uIInput;
			}
			else if (uIInput.gameObject.name == "Password_Val")
			{
				mPasswordInput = uIInput;
			}
		}
		if (null != OKButton)
		{
			mOKButtonCollider = OKButton.GetComponent<BoxCollider>();
		}
		transform.Find("Labels/Label_Header").gameObject.GetComponent<UILabel>().text = "Register/Login";
	}

	private void Update()
	{
		TempPasswordLabel.GetComponent<Text>().text = mPasswordInput.text;
	}

	public void OnClick()
	{
	}

	public void OnCancel()
	{
		if (LoginDone != null)
		{
			LoginDone(string.Empty, string.Empty);
		}
	}

	public void OnSubmit()
	{
		UIInput componentInChildren = GetComponentInChildren<UIInput>();
		if (null != componentInChildren)
		{
			OnSubmit(componentInChildren.text);
		}
	}

	public void OnSubmit(string inputString)
	{
		if (LoginDone != null)
		{
			LoginDone(mUserNameInput.text, mPasswordInput.text);
		}
		if ((bool)HideTween)
		{
			HideTween.Play(true);
		}
	}
}
