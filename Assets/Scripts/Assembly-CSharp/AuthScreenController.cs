using System;
using System.Collections;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;

public class AuthScreenController : MonoBehaviour
{
	public ConfirmPopupController GeneralPopup;

	public UIButtonTween GeneralPopupShowTween;

	public UIButtonTween AgeGateShowTween;

	public UIButtonTween LoginOptionsTween;

	public string NextSceneName = "AssetLoader";

	public BusyIconController busyIconController;

	private bool isComplete;

	public static bool AuthStarted;

	private static bool staticInited;

	private void SocialLogin()
	{
		UnityEngine.Debug.Log("Doing SocialLogin");
		PlayerPrefs.DeleteKey("RetrySocialLogin");
		if (SocialManager.Instance.IsPlayerAuthenticated())
		{
			OnPlayerAuthenticated();
		}
		else
		{
			SocialManager.Instance.AuthenticatePlayer(true);
		}
	}

	private void OnPlayerAuthenticated()
	{
		string text = PlayerPrefs.GetString("SocialLogin", null);
		string text2 = SocialManager.Instance.PlayerIdentifierHash();
		if (!string.IsNullOrEmpty(text) && text != text2)
		{
			PlayerInfoScript.ResetPlayerName();
		}
		PlayerPrefs.SetString("SocialLogin", text2);
		SetRetrySocialLoginNextTime();
		if ((bool)DebugFlagsScript.GetInstance() && DebugFlagsScript.GetInstance().resetAchievements)
		{
			TFUtils.DebugLog("resetAchievements is true, attempting to reset...");
			SocialManager.Instance.ResetAllAchievements();
		}
		ClearAuthEvents();
		StartGameLoginFlow();
	}

	private void OnPlayerFailedToAuthenticate(string error)
	{
		UnityEngine.Debug.LogError(error);
		ConfirmPopupController.ClickCallback callback = (bool yes) =>
		{
			if (yes)
			{
				LoginOptionsTween.Play(true);
			}
			else
			{
				PlayerPrefs.DeleteKey("SocialLogin");
				PlayerPrefs.DeleteKey("RetrySocialLogin");
				PlayerPrefs.DeleteKey("user");
				PlayerPrefs.DeleteKey("pass");
				ClearAuthEvents();
				StartGameLoginFlow();
			}
		};
		StartCoroutine(CoroutineShowPopup(error + "\nRetry?", callback));
	}

	private void OnPlayerCreateAccount()
	{
		ConfirmPopupController.ClickCallback callback = (bool yes) =>
		{
			if (yes)
			{
				WWW wWW = new WWW(SQSettings.SERVER_URL + "account/create?user=" + PlayerPrefs.GetString("user") + "&pass=" + PlayerPrefs.GetString("pass"));
				UnityEngine.Debug.Log("Attempting to create player account: " + wWW.url);
				while (!wWW.isDone)
				{
				}
				object obj = null;
				try
				{
					obj = Json.Deserialize(wWW.text);
				}
				catch (Exception)
				{
					OnPlayerFailedToAuthenticate(wWW.error);
				}
				UnityEngine.Debug.Log(obj);
				if (obj == null)
				{
					UnityEngine.Debug.Log(wWW.error);
					OnPlayerFailedToAuthenticate(wWW.error);
				}
				else
				{
					Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
					if (dictionary.ContainsKey("success") && (bool)dictionary["success"])
					{
						UnityEngine.Debug.Log("Account Created");
						SocialLogin();
					}
					else
					{
						UnityEngine.Debug.Log("Authentication failed");
						OnPlayerFailedToAuthenticate((string)dictionary["message"]);
					}
				}
			}
			else
			{
				LoginOptionsTween.Play(true);
			}
		};
		StartCoroutine(CoroutineShowPopup("The account, '" + PlayerPrefs.GetString("user") + "' does not exist.\nWould you like to create it?", callback));
	}

	private void AddAuthEvents()
	{
		SocialManager.Instance.playerAuthenticated += OnPlayerAuthenticated;
		SocialManager.Instance.playerFailedToAuthenticate += OnPlayerFailedToAuthenticate;
	}

	private void ClearAuthEvents()
	{
		SocialManager.Instance.playerAuthenticated -= OnPlayerAuthenticated;
		SocialManager.Instance.playerFailedToAuthenticate -= OnPlayerFailedToAuthenticate;
	}

	private void OnEnable()
	{
		HowOldAreYou.AgeGateDone += OnAgeGateDone;
		LoginOptions.LoginDone += OnLoginDone;
	}

	private void OnDisable()
	{
		HowOldAreYou.AgeGateDone -= OnAgeGateDone;
		LoginOptions.LoginDone -= OnLoginDone;
	}

	private void OnAgeGateDone(int playerAge)
	{
		PlayerPrefs.SetInt("PlayerAge", playerAge);
		if (PlayerInfoScript.GetInstance().IsUnderage)
		{
			PlayerPrefs.DeleteKey("SocialLogin");
			PlayerPrefs.DeleteKey("RetrySocialLogin");
			PlayerPrefs.DeleteKey("user");
			PlayerPrefs.DeleteKey("pass");
			Invoke("StartGameLoginFlow", 0.5f);
		}
		else if (LoginOptionsTween != null)
		{
			LoginOptionsTween.Play(true);
		}
	}

	private void OnLoginDone(string Username, string Password)
	{
		if (Username == string.Empty || Password == string.Empty)
		{
			ConfirmPopupController.ClickCallback callback = (bool yes) =>
			{
				if (yes)
				{
					LoginOptionsTween.Play(true);
				}
				else
				{
					PlayerPrefs.DeleteKey("SocialLogin");
					PlayerPrefs.DeleteKey("RetrySocialLogin");
					PlayerPrefs.DeleteKey("user");
					PlayerPrefs.DeleteKey("pass");
					ClearAuthEvents();
					StartGameLoginFlow();
				}
			};
			StartCoroutine(CoroutineShowPopup("No username or password provided.\nRetry?", callback));
			return;
		}
		PlayerPrefs.SetString("user", Username);
		PlayerPrefs.SetString("pass", Password);
		WWW wWW = new WWW(SQSettings.SERVER_URL + "account/exists?user=" + PlayerPrefs.GetString("user"));
		UnityEngine.Debug.Log("Attempting to authenticate player: " + wWW.url);
		while (!wWW.isDone)
		{
		}
		object message = null;
		UnityEngine.Debug.Log(message);
		if (wWW.text == "true")
		{
			Invoke("SocialLogin", 0.5f);
		}
		else if (wWW.text == "false")
		{
			OnPlayerCreateAccount();
		}
		else
		{
			OnPlayerFailedToAuthenticate("Server did not respond.");
		}
	}

	private IEnumerator CoroutineShowPopup(string message, ConfirmPopupController.ClickCallback callback)
	{
		if (GeneralPopup == null || GeneralPopupShowTween == null)
		{
			if (callback != null)
			{
				yield return null;
				callback(false);
			}
			yield break;
		}
		bool hasResponse = false;
		bool confirmYes = false;
		ConfirmPopupController.ClickCallback interimCallback2 = null;
		interimCallback2 = (bool yes) =>
		{
			ConfirmPopupController generalPopup2 = GeneralPopup;
			generalPopup2.OnSelect = (ConfirmPopupController.ClickCallback)Delegate.Remove(generalPopup2.OnSelect, interimCallback2);
			hasResponse = true;
			confirmYes = yes;
		};
		ConfirmPopupController generalPopup = GeneralPopup;
		generalPopup.OnSelect = (ConfirmPopupController.ClickCallback)Delegate.Combine(generalPopup.OnSelect, interimCallback2);
		GeneralPopup.Label = message;
		GeneralPopupShowTween.Play(true);
		while (!hasResponse)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.5f);
		if (callback != null)
		{
			callback(confirmYes);
		}
	}

	private void StartGameLoginFlow()
	{
		PlayerInfoScript.GetInstance().Login();
		LoadNextLevel();
	}

	public static void SetRetrySocialLoginNextTime()
	{
		if (!PlayerInfoScript.GetInstance().IsUnderage)
		{
			PlayerPrefs.SetString("RetrySocialLogin", "true");
		}
	}

	private static void OnSocialLogout()
	{
		PlayerPrefs.DeleteKey("user");
		PlayerPrefs.DeleteKey("pass");
		PlayerPrefs.DeleteKey("RetrySocialLogin");
		PlayerPrefs.DeleteKey("SocialLogin");
	}

	private void Awake()
	{
		if (!staticInited)
		{
			SocialManager.Instance.playerLoggedOut += OnSocialLogout;
			AddAuthEvents();
			staticInited = true;
		}
	}

	private void Start()
	{
		AuthStarted = true;
		if (busyIconController == null)
		{
			busyIconController = SLOTGame.GetInstance();
		}
		if (!PlayerPrefs.HasKey("PlayerAge") && SocialManager.Instance.IsAgeGateRequired())
		{
			if (AgeGateShowTween != null)
			{
				AgeGateShowTween.Play(true);
			}
		}
		else if (!PlayerPrefs.HasKey("PlayerAge"))
		{
			OnAgeGateDone(100);
		}
		else if (PlayerPrefs.HasKey("RetrySocialLogin"))
		{
			SocialLogin();
		}
		else
		{
			PlayerPrefs.DeleteKey("user");
			PlayerPrefs.DeleteKey("pass");
			PlayerPrefs.DeleteKey("SocialLogin");
			PlayerPrefs.DeleteKey("SocialLogin");
			StartGameLoginFlow();
		}
	}

	private void LoadNextLevel()
	{
		busyIconController.ShowBusyIcon(true);
		SLOTGameSingleton<SLOTSceneManager>.GetInstance().LoadLevelAsync(NextSceneName, LoadLevelDoneCallback);
	}

	private void Update()
	{
		if (!isComplete && PlayerInfoScript.GetInstance().IsReady())
		{
			isComplete = true;
		}
	}

	private void LoadLevelDoneCallback()
	{
		busyIconController.ShowBusyIcon(false);
	}
}
