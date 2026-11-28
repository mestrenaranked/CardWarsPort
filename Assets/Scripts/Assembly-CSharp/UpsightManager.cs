using System;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;

public class UpsightManager : MonoBehaviour
{
	public static event Action<Dictionary<string, object>> openRequestSucceededEvent;

	public static event Action<string> openRequestFailedEvent;

	public static event Action<string> contentWillDisplayEvent;

	public static event Action<string> contentDidDisplayEvent;

	public static event Action<string> contentRequestLoadedEvent;

	public static event Action<string, string> contentRequestFailedEvent;

	public static event Action<string> contentPreloadSucceededEvent;

	public static event Action<string, string> contentPreloadFailedEvent;

	public static event Action<int> badgeCountRequestSucceededEvent;

	public static event Action<string> badgeCountRequestFailedEvent;

	public static event Action trackInAppPurchaseSucceededEvent;

	public static event Action<string> trackInAppPurchaseFailedEvent;

	public static event Action reportCustomEventSucceededEvent;

	public static event Action<string> reportCustomEventFailedEvent;

	public static event Action<string, string> contentDismissedEvent;

	public static event Action<UpsightPurchase> makePurchaseEvent;

	public static event Action<Dictionary<string, object>> dataOptInEvent;

	public static event Action<UpsightReward> unlockedRewardEvent;

	public static event Action<string, string, string> pushNotificationWithContentReceivedEvent;

	public static event Action<string> pushNotificationWithUrlReceivedEvent;

	static UpsightManager()
	{
		try
		{
			GameObject gameObject = new GameObject("UpsightManager");
			gameObject.AddComponent<UpsightManager>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		catch (UnityException)
		{
		}
	}

	public static void noop()
	{
	}

	private void openRequestSucceeded(string json)
	{
		if (openRequestSucceededEvent != null)
		{
			openRequestSucceededEvent(Json.Deserialize(json) as Dictionary<string, object>);
		}
	}

	private void openRequestFailed(string error)
	{
		if (openRequestFailedEvent != null)
		{
			openRequestFailedEvent(error);
		}
	}

	private void contentWillDisplay(string placementID)
	{
		if (contentWillDisplayEvent != null)
		{
			contentWillDisplayEvent(placementID);
		}
	}

	private void contentDidDisplay(string placementID)
	{
		if (contentDidDisplayEvent != null)
		{
			contentDidDisplayEvent(placementID);
		}
	}

	private void contentRequestLoaded(string placementID)
	{
		if (contentRequestLoadedEvent != null)
		{
			contentRequestLoadedEvent(placementID);
		}
	}

	private void contentRequestFailed(string json)
	{
		if (contentRequestFailedEvent != null)
		{
			Dictionary<string, object> dictionary = Json.Deserialize(json) as Dictionary<string, object>;
			if (dictionary != null && dictionary.ContainsKey("error") && dictionary.ContainsKey("placement"))
			{
				contentRequestFailedEvent(dictionary["placement"].ToString(), dictionary["error"].ToString());
			}
		}
	}

	private void contentPreloadSucceeded(string placementID)
	{
		if (contentPreloadSucceededEvent != null)
		{
			contentPreloadSucceededEvent(placementID);
		}
	}

	private void contentPreloadFailed(string json)
	{
		if (contentPreloadFailedEvent != null)
		{
			Dictionary<string, object> dictionary = Json.Deserialize(json) as Dictionary<string, object>;
			if (dictionary != null && dictionary.ContainsKey("error") && dictionary.ContainsKey("placement"))
			{
				contentPreloadFailedEvent(dictionary["placement"].ToString(), dictionary["error"].ToString());
			}
		}
	}

	private void metadataRequestSucceeded(string json)
	{
		if (badgeCountRequestSucceededEvent != null)
		{
			Dictionary<string, object> dictionary = Json.Deserialize(json) as Dictionary<string, object>;
			if (dictionary != null && dictionary.ContainsKey("notification"))
			{
				Dictionary<string, object> dictionary2 = dictionary["notification"] as Dictionary<string, object>;
				if (dictionary2.ContainsKey("type") && dictionary2.ContainsKey("value"))
				{
					badgeCountRequestSucceededEvent(int.Parse(dictionary2["value"].ToString()));
					return;
				}
			}
		}
		badgeCountRequestFailedEvent("No badge count could be found for the placement");
	}

	private void metadataRequestFailed(string error)
	{
		if (badgeCountRequestFailedEvent != null)
		{
			badgeCountRequestFailedEvent(error);
		}
	}

	private void trackInAppPurchaseSucceeded(string empty)
	{
		if (trackInAppPurchaseSucceededEvent != null)
		{
			trackInAppPurchaseSucceededEvent();
		}
	}

	private void trackInAppPurchaseFailed(string error)
	{
		if (trackInAppPurchaseFailedEvent != null)
		{
			trackInAppPurchaseFailedEvent(error);
		}
	}

	private void reportCustomEventSucceeded(string empty)
	{
		if (reportCustomEventSucceededEvent != null)
		{
			reportCustomEventSucceededEvent();
		}
	}

	private void reportCustomEventFailed(string error)
	{
		if (reportCustomEventFailedEvent != null)
		{
			reportCustomEventFailedEvent(error);
		}
	}

	private void contentDismissed(string json)
	{
		if (contentDismissedEvent != null)
		{
			Dictionary<string, object> dictionary = Json.Deserialize(json) as Dictionary<string, object>;
			if (dictionary != null && dictionary.ContainsKey("dismissType") && dictionary.ContainsKey("placement"))
			{
				contentDismissedEvent(dictionary["placement"].ToString(), dictionary["dismissType"].ToString());
			}
		}
	}

	private void makePurchase(string json)
	{
		if (makePurchaseEvent != null)
		{
			makePurchaseEvent(UpsightPurchase.purchaseFromJson(json));
		}
	}

	private void dataOptIn(string json)
	{
		if (dataOptInEvent != null)
		{
			dataOptInEvent(Json.Deserialize(json) as Dictionary<string, object>);
		}
	}

	private void unlockedReward(string json)
	{
		if (unlockedRewardEvent != null)
		{
			unlockedRewardEvent(UpsightReward.rewardFromJson(json));
		}
	}

	private void pushNotificationWithContentReceived(string json)
	{
		if (pushNotificationWithContentReceivedEvent == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = Json.Deserialize(json) as Dictionary<string, object>;
		if (dictionary != null && dictionary.ContainsKey("messageID") && dictionary.ContainsKey("contentUnitID"))
		{
			string arg = string.Empty;
			if (dictionary.ContainsKey("campaignID") && dictionary["campaignID"] != null)
			{
				arg = dictionary["campaignID"].ToString();
			}
			pushNotificationWithContentReceivedEvent(dictionary["messageID"].ToString(), dictionary["contentUnitID"].ToString(), arg);
		}
	}

	private void pushNotificationWithUrlReceived(string url)
	{
		if (pushNotificationWithUrlReceivedEvent != null)
		{
			pushNotificationWithUrlReceivedEvent(url);
		}
	}
}
