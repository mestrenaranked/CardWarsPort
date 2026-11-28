using System;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;

public class SocialManager
{
	public enum AchievementIDs
	{
		AT_HERO_2,
		AT_HERO_5,
		AT_HERO_15,
		AT_HERO_30,
		AT_HERO_50,
		AT_QUEST_3,
		AT_QUEST_8,
		AT_QUEST_15,
		AT_QUEST_30,
		AT_QUEST_50,
		AT_QUEST_99,
		AT_ARENA,
		AT_ARENA_50,
		AT_ARENA_10,
		AT_ARENA_1,
		AT_ALL_HEROS
	}

	private static SocialManager instance;

	private bool authed;

	public static SocialManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new SocialManager();
			}
			return instance;
		}
	}

	public event Action playerAuthenticated;

	public event Action<string> playerFailedToAuthenticate;

	public event Action playerLoggedOut;

	public event Action playerAccountDoesNotExist;

	public virtual void AuthenticatePlayer(bool silent)
	{
		authed = false;
		WWW wWW = new WWW(SQSettings.SERVER_URL + "account/auth?user=" + PlayerPrefs.GetString("user") + "&pass=" + PlayerPrefs.GetString("pass"));
		UnityEngine.Debug.Log("Attempting to authenticate player: " + wWW.url);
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
			playerAuthenticationFailed(wWW.error);
		}
		UnityEngine.Debug.Log(obj);
		if (obj == null)
		{
			UnityEngine.Debug.Log(wWW.error);
			playerAuthenticationFailed(wWW.error);
			return;
		}
		Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
		if (dictionary.ContainsKey("success") && (bool)dictionary["success"])
		{
			UnityEngine.Debug.Log("Authentication successful");
			playerDidAuthenticate();
		}
		else
		{
			UnityEngine.Debug.Log("Authentication failed");
			playerAuthenticationFailed((string)dictionary["message"]);
		}
	}

	public virtual bool IsPlayerAuthenticated()
	{
		return authed;
	}

	public virtual string PlayerIdentifier()
	{
		return string.Empty;
	}

	public virtual string PlayerIdentifierHash()
	{
		return string.Empty;
	}

	public virtual bool IsAgeGateRequired()
	{
		return false;
	}

	public virtual bool IsRetryAuth(string error)
	{
		return false;
	}

	public virtual void ReportAchievement(AchievementIDs aID, float aPercent = 100f)
	{
	}

	public virtual void ShowAchievements()
	{
	}

	public virtual void ShowBannerAchievement()
	{
	}

	public virtual void ResetAllAchievements()
	{
	}

	public void playerDidLogOut()
	{
		if (playerLoggedOut != null)
		{
			authed = false;
			playerLoggedOut();
		}
	}

	protected void playerDidAuthenticate()
	{
		if (playerAuthenticated != null)
		{
			authed = true;
			playerAuthenticated();
		}
	}

	protected void playerAuthenticationFailed(string error)
	{
		if (playerFailedToAuthenticate != null)
		{
			authed = false;
			playerFailedToAuthenticate(error);
		}
	}

	protected void playerAccountNotExist()
	{
		if (playerAccountDoesNotExist != null)
		{
			authed = false;
			playerAccountDoesNotExist();
		}
	}
}
