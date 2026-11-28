using System.Collections.Generic;

public class ShuffleHand : CreatureScript
{
	public override bool CanFloop()
	{
		return true;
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
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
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
		for (int i = 0; i < 5; i++)
		{
			GameInstance.DrawCard(Owner);
		}
		return true;
	}
}
