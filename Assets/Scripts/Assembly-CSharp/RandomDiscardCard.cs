using System.Collections.Generic;
using UnityEngine;

public class RandomDiscardCard : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.GetCardsInHand(Owner) >= 7)
		{
			return false;
		}
		List<CardItem> discardPile = GameState.Instance.GetDiscardPile(Owner);
		if (discardPile.Count > 0)
		{
			return true;
		}
		return false;
	}

	private int ScoreCards()
	{
		List<CardItem> discardPile = GameState.Instance.GetDiscardPile(Owner);
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		int num = 0;
		int num2 = 0;
		foreach (CardItem item in discardPile)
		{
			if (item.Form.Type == CardType.Spell)
			{
				if (item.Form.CanPlay(Owner, -1))
				{
					num += item.EvaluateLanePlacement(Owner, null);
					num2++;
				}
				else
				{
					num += GameInstance.ScoreBoard() - item.Form.DetermineCost(Owner);
					num2++;
				}
				continue;
			}
			foreach (Lane item2 in lanes)
			{
				num += item.EvaluateLanePlacement(Owner, item2);
				num2++;
			}
		}
		return num / num2;
	}

	public override int EvaluateAbility()
	{
		return ScoreCards();
	}

	private void TakeCard(CardItem item)
	{
		GameState.Instance.RemoveCardFromDiscardPile(Owner, item);
		GameState.Instance.PlaceCardInHand(Owner, item);
		DoEffect();
	}

	public override void Floop()
	{
		List<CardItem> discardPile = GameState.Instance.GetDiscardPile(Owner);
		int index = Random.Range(0, discardPile.Count);
		CardItem item = discardPile[index];
		TakeCard(item);
	}
}
