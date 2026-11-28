using System;
using System.Collections.Generic;

public class ReduceFactionCreatureCostLeader : LeaderScript
{
	public new static bool CanPlay(PlayerType player, int lane, CardForm card)
	{
		bool flag = LeaderScript.CanPlay(player, lane, card);
		if (flag)
		{
			List<CardItem> hand = GameState.Instance.GetHand(player);
			LeaderForm form = GameState.Instance.GetLeader(player).Form;
			foreach (CardItem item in hand)
			{
				if (item.Form.Type == form.forCardType)
				{
					return true;
				}
			}
			return false;
		}
		return flag;
	}

	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		List<CardItem> hand = GameState.Instance.GetHand(player);
		LeaderForm form = GameState.Instance.GetLeader(player).Form;
		return GameState.Instance.ScoreBoard() + hand.Count;
	}

	public override void Cast()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		foreach (int value in Enum.GetValues(typeof(Faction)))
		{
			int? num2 = value;
			int valueOrDefault = num2.GetValueOrDefault();
			Faction? forFaction = Leader.Form.forFaction;
			int? num3 = ((!forFaction.HasValue) ? ((int?)null) : new int?((int)forFaction.Value));
			if (valueOrDefault == num3.GetValueOrDefault() && num2.HasValue == num3.HasValue)
			{
				GameState gameInstance = GameInstance;
				PlayerType owner = Owner;
				CardType? forCardType = Leader.Form.forCardType;
				gameInstance.SetDiscount(owner, forCardType.Value, Leader.Form.BaseVal1, true, (Faction)value);
			}
			else
			{
				GameState gameInstance2 = GameInstance;
				PlayerType owner2 = Owner;
				CardType? forCardType2 = Leader.Form.forCardType;
				gameInstance2.SetDiscount(owner2, forCardType2.Value, Leader.Form.BaseVal2, true, (Faction)value);
			}
		}
		return true;
	}
}
