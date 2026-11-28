using UnityEngine;

public class GatchaRevealScript : MonoBehaviour
{
	private CardItem CardData;

	public bool Reveal;

	public GameObject CardObj;

	public float Rotation;

	public bool Premium;

	public TweenTransform prizeTween;

	public GameObject Flair1;

	public GameObject Flair2;

	public GameObject Flair3;

	public GameObject Flair4;

	public GameObject Flair5;

	public GameObject FlairTweenController;

	public Transform DisplayFlair;

	public Transform HiddenFlair;

	private bool revealDelay;

	private float interval;

	private float counter;

	private UITexture texture;

	public GameObject LeaderCardObj;

	public bool tweenPlayed;

	private void OnEnable()
	{
		Reveal = false;
		Rotation = 0f;
		tweenPlayed = false;
		if (Flair1 != null)
		{
			Flair1.transform.position = HiddenFlair.position;
			NGUITools.SetActive(Flair1, false);
		}
		if (Flair2 != null)
		{
			Flair2.transform.position = HiddenFlair.position;
			NGUITools.SetActive(Flair2, false);
		}
		if (Flair3 != null)
		{
			Flair3.transform.position = HiddenFlair.position;
			NGUITools.SetActive(Flair3, false);
		}
		if (Flair4 != null)
		{
			Flair4.transform.position = HiddenFlair.position;
			NGUITools.SetActive(Flair4, false);
		}
		if (Flair5 != null)
		{
			Flair5.transform.position = HiddenFlair.position;
			NGUITools.SetActive(Flair5, false);
		}
		if (CardObj != null)
		{
			UISprite[] componentsInChildren = CardObj.GetComponentsInChildren<UISprite>(true);
			UISprite[] array = componentsInChildren;
			UISprite[] array2 = array;
			foreach (UISprite uISprite in array2)
			{
				uISprite.enabled = false;
			}
			UILabel[] componentsInChildren2 = CardObj.GetComponentsInChildren<UILabel>(true);
			UILabel[] array3 = componentsInChildren2;
			UILabel[] array4 = array3;
			foreach (UILabel uILabel in array4)
			{
				uILabel.enabled = false;
			}
			TweenScale[] componentsInChildren3 = CardObj.GetComponentsInChildren<TweenScale>(true);
			TweenScale[] array5 = componentsInChildren3;
			TweenScale[] array6 = array5;
			foreach (TweenScale tweenScale in array6)
			{
				tweenScale.enabled = false;
			}
			UITexture[] componentsInChildren4 = CardObj.GetComponentsInChildren<UITexture>();
			UITexture[] array7 = componentsInChildren4;
			UITexture[] array8 = array7;
			foreach (UITexture uITexture in array8)
			{
				uITexture.enabled = false;
			}
		}
		if (LeaderCardObj != null)
		{
			UISprite[] componentsInChildren5 = LeaderCardObj.GetComponentsInChildren<UISprite>(true);
			UISprite[] array9 = componentsInChildren5;
			UISprite[] array10 = array9;
			foreach (UISprite uISprite2 in array10)
			{
				uISprite2.enabled = false;
			}
			UILabel[] componentsInChildren6 = LeaderCardObj.GetComponentsInChildren<UILabel>(true);
			UILabel[] array11 = componentsInChildren6;
			UILabel[] array12 = array11;
			foreach (UILabel uILabel2 in array12)
			{
				uILabel2.enabled = false;
			}
			TweenScale[] componentsInChildren7 = LeaderCardObj.GetComponentsInChildren<TweenScale>(true);
			TweenScale[] array13 = componentsInChildren7;
			TweenScale[] array14 = array13;
			foreach (TweenScale tweenScale2 in array14)
			{
				tweenScale2.enabled = false;
			}
			UITexture[] componentsInChildren8 = LeaderCardObj.GetComponentsInChildren<UITexture>();
			UITexture[] array15 = componentsInChildren8;
			UITexture[] array16 = array15;
			foreach (UITexture uITexture2 in array16)
			{
				uITexture2.enabled = false;
			}
		}
	}

	public void RevealCardAfterDelay(float delay)
	{
		counter = 0f;
		interval = delay;
		revealDelay = true;
	}

	public void RevealCard()
	{
		if (Reveal || tweenPlayed)
		{
			return;
		}
		Reveal = true;
		CWGachaController instance = CWGachaController.GetInstance();
		PlayerInfoScript instance2 = PlayerInfoScript.GetInstance();
		instance.canChooseChest = true;
		string text = instance.cardID;
		if (instance.OpenPremiumChestForFree)
		{
			instance.OpenPremiumChestForFree = false;
			text = "Building_ComfyCave";
		}
		if (instance.OpenPremiumChestWithKey)
		{
			instance.OpenPremiumChestWithKey = false;
		}
		CardForm card = CardDataManager.Instance.GetCard(text);
		CardData = new CardItem(card);
		if (SQUtils.StartsWith(text, "leader_"))
		{
			LeaderItem leaderItem = LeaderManager.Instance.AddNewLeader(text);
			if (leaderItem != null)
			{
				UpdateLeader(leaderItem);
			}
		}
		else
		{
			instance2.DeckManager.AddCard(CardData);
			UpdateCard();
		}
		TweenScale[] componentsInChildren = CardObj.GetComponentsInChildren<TweenScale>(true);
		TweenScale[] array = componentsInChildren;
		TweenScale[] array2 = array;
		foreach (TweenScale tweenScale in array2)
		{
			tweenScale.enabled = true;
		}
		componentsInChildren = LeaderCardObj.GetComponentsInChildren<TweenScale>(true);
		TweenScale[] array3 = componentsInChildren;
		TweenScale[] array4 = array3;
		foreach (TweenScale tweenScale2 in array4)
		{
			tweenScale2.enabled = true;
		}
		NGUITools.SetActive(prizeTween.gameObject, true);
		prizeTween.Play(true);
		prizeTween.Reset();
		tweenPlayed = true;
		TutorialMonitor.Instance.TriggerTutorial(TutorialTrigger.GatchaTutorialSave);
		PlayerInfoScript.GetInstance().Save();
	}

	private void OnClick()
	{
	}

	public void UpdateLeader(LeaderItem leader)
	{
		if (LeaderCardObj != null)
		{
			CWDeckHeroSelection.FillCardInfo(LeaderCardObj, leader);
		}
	}

	public void UpdateCard()
	{
		if (FlairTweenController != null)
		{
			UIButtonTween component = FlairTweenController.GetComponent<UIButtonTween>();
			if (component != null)
			{
				switch (CardData.Form.Rarity)
				{
				case 1:
					component.tweenTarget = Flair1;
					break;
				case 2:
					component.tweenTarget = Flair2;
					break;
				case 3:
					component.tweenTarget = Flair3;
					break;
				case 4:
					component.tweenTarget = Flair4;
					break;
				case 5:
					component.tweenTarget = Flair5;
					break;
				}
			}
		}
		if (CardObj != null)
		{
			FillCardInfo(CardObj, CardData);
		}
	}

	private void Update()
	{
		if (revealDelay)
		{
			counter += Time.deltaTime;
			if (counter > interval)
			{
				revealDelay = false;
				RevealCard();
			}
		}
	}

	public void FillCardInfo(GameObject obj, CardItem card)
	{
		UISprite[] componentsInChildren = obj.GetComponentsInChildren<UISprite>(true);
		FactionData factionData = FactionManager.Instance.GetFactionData(card.Form.Faction);
		Color factionColor = factionData.FactionColor;
		UISprite[] array = componentsInChildren;
		UISprite[] array2 = array;
		foreach (UISprite uISprite in array2)
		{
			switch (uISprite.name)
			{
			case "Card_Frame_Gold":
				uISprite.spriteName = card.Form.GetCardQualityFrameSprite();
				uISprite.enabled = uISprite.spriteName.Length > 0;
				break;
			case "Card_Frame":
				uISprite.enabled = true;
				SQUtils.SetIcon(uISprite.gameObject, factionData.CardFrameAtlas, factionData.CardFrameSprite, factionData.CardFrameColor);
				break;
			case "Icon_ATK":
			case "Icon_DEF":
				uISprite.enabled = card.Form.Type == CardType.Creature;
				break;
			case "Frame_ATK":
			case "Frame_DEF":
			{
				Color color2 = Color.Lerp(factionColor, Color.white, 0.5f);
				uISprite.color = color2;
				uISprite.enabled = card.Form.Type == CardType.Creature;
				break;
			}
			case "Icon_FACT":
				uISprite.spriteName = factionData.LandscapeIcon;
				uISprite.enabled = uISprite.spriteName.Length > 0;
				break;
			case "Icon_Magic":
				uISprite.enabled = true;
				break;
			case "BG_Name":
			case "BG_Type":
			{
				uISprite.enabled = true;
				Color color = Color.Lerp(factionColor, Color.white, 0.5f);
				uISprite.color = color;
				break;
			}
			case "star1":
				uISprite.enabled = card.Form.Rarity >= 1;
				break;
			case "star2":
				uISprite.enabled = card.Form.Rarity >= 2;
				break;
			case "star3":
				uISprite.enabled = card.Form.Rarity >= 3;
				break;
			case "star4":
				uISprite.enabled = card.Form.Rarity >= 4;
				break;
			case "star5":
				uISprite.enabled = card.Form.Rarity >= 5;
				break;
			case "ATK_BG":
				uISprite.enabled = card.Form.Type == CardType.Creature;
				break;
			case "HPBarFront":
				uISprite.enabled = card.Form.Type == CardType.Creature;
				break;
			}
		}
		UILabel[] componentsInChildren2 = obj.GetComponentsInChildren<UILabel>(true);
		UILabel[] array3 = componentsInChildren2;
		UILabel[] array4 = array3;
		foreach (UILabel uILabel in array4)
		{
			switch (uILabel.name)
			{
			case "ATK_Label":
				uILabel.enabled = true;
				uILabel.text = ((card.Form.Type == CardType.Creature) ? card.ATK.ToString() : string.Empty);
				break;
			case "Cost_Label":
				uILabel.color = new Color(232f / 255f, 157f / 255f, 254f / 255f);
				uILabel.enabled = true;
				uILabel.text = card.Form.Cost.ToString();
				break;
			case "Floop_Cost_Label":
				uILabel.enabled = true;
				uILabel.text = ((card.Form.Type == CardType.Creature) ? card.Form.FloopCost.ToString() : string.Empty);
				break;
			case "Floop_Desc_Label":
				uILabel.enabled = true;
				uILabel.text = ((card.Form.Type == CardType.Creature) ? card.Form.RawDescription.ToString() : string.Empty);
				break;
			case "DEF_Label":
				uILabel.enabled = true;
				uILabel.text = ((card.DEF == 0) ? string.Empty : card.DEF.ToString());
				break;
			case "Floop_Label":
				uILabel.enabled = true;
				uILabel.text = ((card.Form.Type == CardType.Creature) ? card.Form.CostDescription : string.Empty);
				break;
			case "Desc_Label":
				uILabel.enabled = true;
				uILabel.text = card.Description;
				break;
			case "Name_Label":
				uILabel.enabled = true;
				uILabel.text = card.Form.Name;
				break;
			case "Faction_Label":
				uILabel.enabled = true;
				uILabel.text = card.Form.Faction.ToString();
				break;
			case "Type_Label":
				uILabel.enabled = true;
				uILabel.text = KFFLocalization.Get("!!" + card.Form.Type.ToString().ToUpper());
				break;
			case "LevelNum_Label":
				uILabel.enabled = true;
				uILabel.text = card.Level.ToString();
				break;
			}
		}
		UITexture[] componentsInChildren3 = obj.GetComponentsInChildren<UITexture>(true);
		string text;
		if (card.Form.Type != CardType.Creature)
		{
			if (card.Form.Type == CardType.Building)
			{
				text = "Buildings/";
			}
			else
			{
				text = ((card.Form.Type == CardType.Spell) ? "Spells/" : string.Empty);
			}
		}
		else
		{
			text = "Creatures/" + card.Form.Faction.ToString() + "/";
		}
		UITexture[] array5 = componentsInChildren3;
		UITexture[] array6 = array5;
		foreach (UITexture uITexture in array6)
		{
			switch (uITexture.name)
			{
			case "Card_Art":
			{
				uITexture.enabled = true;
				texture = uITexture;
				Texture2D mainTexture = SLOTGameSingleton<SLOTResourceManager>.GetInstance().LoadResource("Textures/CardArt/" + text + card.Form.SpriteName) as Texture2D;
				uITexture.mainTexture = mainTexture;
				break;
			}
			case "Card_Art_Glimmer":
			case "Card_Glimmer":
				if (card != null && card.Form != null && card.Form.HasGlimmer())
				{
					uITexture.enabled = true;
					uITexture.gameObject.SetActive(true);
				}
				else
				{
					uITexture.gameObject.SetActive(false);
				}
				break;
			}
		}
	}

	public void ShowBlankCard(GameObject obj, CardItem card)
	{
		UISprite[] componentsInChildren = obj.GetComponentsInChildren<UISprite>(true);
		UISprite[] array = componentsInChildren;
		UISprite[] array2 = array;
		foreach (UISprite uISprite in array2)
		{
			switch (uISprite.name)
			{
			case "Card_Art":
				uISprite.enabled = false;
				break;
			case "Card_Frame":
				uISprite.spriteName = "CardBack";
				break;
			case "Card_Frame_Combat":
				uISprite.enabled = false;
				break;
			case "Icon_ATK":
			case "Icon_DEF":
				uISprite.enabled = false;
				break;
			case "Frame_ATK":
			case "Frame_DEF":
				uISprite.enabled = false;
				break;
			case "Icon_FACT":
				uISprite.enabled = false;
				break;
			case "Icon_Magic":
				uISprite.enabled = false;
				break;
			case "BG_Name":
			case "BG_Type":
				uISprite.enabled = false;
				break;
			case "star1":
				uISprite.enabled = false;
				break;
			case "star2":
				uISprite.enabled = false;
				break;
			case "star3":
				uISprite.enabled = false;
				break;
			case "star4":
				uISprite.enabled = false;
				break;
			case "star5":
				uISprite.enabled = false;
				break;
			case "ATK_BG":
				uISprite.enabled = false;
				break;
			case "HPBarFront":
				uISprite.enabled = false;
				break;
			}
		}
		UILabel[] componentsInChildren2 = obj.GetComponentsInChildren<UILabel>(true);
		UILabel[] array3 = componentsInChildren2;
		UILabel[] array4 = array3;
		foreach (UILabel uILabel in array4)
		{
			switch (uILabel.name)
			{
			case "ATK_Label":
				uILabel.text = string.Empty;
				break;
			case "Cost_Label":
				uILabel.text = string.Empty;
				break;
			case "DEF_Label":
				uILabel.text = string.Empty;
				break;
			case "Floop_Label":
				uILabel.text = string.Empty;
				break;
			case "Desc_Label":
				uILabel.text = string.Empty;
				break;
			case "Name_Label":
				uILabel.text = string.Empty;
				break;
			case "Faction_Label":
				uILabel.text = string.Empty;
				break;
			case "Type_Label":
				uILabel.text = string.Empty;
				break;
			case "LevelNum_Label":
				uILabel.text = string.Empty;
				break;
			case "DEF_sc_Label":
				uILabel.text = string.Empty;
				break;
			case "HP_sc_Label":
				uILabel.text = string.Empty;
				break;
			case "ATK_sc_Label":
				uILabel.text = string.Empty;
				break;
			case "slash":
				uILabel.text = string.Empty;
				break;
			case "Floop_Cost_Label":
				uILabel.text = string.Empty;
				break;
			}
		}
		UITexture[] componentsInChildren3 = obj.GetComponentsInChildren<UITexture>();
		UITexture[] array5 = componentsInChildren3;
		UITexture[] array6 = array5;
		foreach (UITexture uITexture in array6)
		{
			uITexture.enabled = false;
		}
	}

	private void OnDisable()
	{
		if (texture != null)
		{
			Texture mainTexture = texture.mainTexture;
			texture.mainTexture = null;
			Resources.UnloadAsset(mainTexture);
		}
	}
}
