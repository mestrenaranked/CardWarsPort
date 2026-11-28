using System.Collections.Generic;

public class ReturnHandsDrawCardsAddMP : CreatureScript
{
	public override void StartTurn()
	{
		if (GameState.Instance.ExtraMagicPoints > 0)
		{
			GameInstance.AddMagicPoints(Owner, GameState.Instance.ExtraMagicPoints);
			GameState.Instance.ResetExtraMagicPoints();
		}
	}

	public override bool CanFloop()
	{
		return GameState.Instance.ExtraMagicPoints == 0;
	}

	public override int EvaluateAbility()
	{
		int num = GameInstance.ScoreBoard();
		int num2 = GameInstance.ScoreCardsInHand(Owner);
		int num3 = 15 - num2;
		return num + num3;
	}

	public override void Floop()
	{
		GameState.Instance.ExtraMagicPoints = Data.Form.BaseVal2;
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		List<CardItem> hand = GameInstance.GetHand(Owner);
		Deck deck = GameInstance.GetDeck(Owner);
		while (hand.Count > 0)
		{
			CardItem newCard = hand[0];
			deck.AddCard(newCard);
			hand.RemoveAt(0);
		}
		deck.Shuffle();
		for (int i = 0; i < Data.Form.BaseVal1; i++)
		{
			GameInstance.DrawCard(Owner);
		}
		return true;
	}
}
