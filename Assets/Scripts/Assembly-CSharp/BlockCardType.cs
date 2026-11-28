using System.Collections.Generic;

public class BlockCardType : SpellScript
{
	public new static bool CanPlay(PlayerType player, int lane, CardForm card)
	{
		if (CardScript.CanPlay(player, lane, card) && GameState.Instance.IsCastingEnabled(!player, (CardType)card.BaseVal1))
		{
			return true;
		}
		return false;
	}

	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		List<CardItem> hand = GameState.Instance.GetHand(!player);
		int num = 0;
		foreach (CardItem item2 in hand)
		{
			if (item2.Form.Type == (CardType)item.Form.BaseVal1)
			{
				num++;
			}
		}
		return GameState.Instance.ScoreBoard() + num * 3 - item.Form.DetermineCost(player);
	}

	public override void Cast()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, !Owner);
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.EnableCasting(!Owner, (CardType)Data.Form.BaseVal1, false);
		return true;
	}
}
