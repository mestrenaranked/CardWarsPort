using System;

public class DrawCardsTake : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.GetCardsInHand(Owner) < 7 && GameInstance.GetDeck(Owner).CardCount() > 0)
		{
			return true;
		}
		return false;
	}

	public override int EvaluateAbility()
	{
		CardScript.ResetMods();
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Health;
		CardScript.APMods[(int)Owner] = -DetermineFloopCost();
		int num = CardScript.ScoreBoard(Owner);
		int num2 = Math.Min(7 - GameInstance.GetCardsInHand(Owner), Data.Val1 + 1);
		return num + num2 * 3;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.RemoveCardFromPlay(target.Owner, target.CurrentLane.Index, CardType.Creature);
		GameInstance.PlaceCardInHand(target.Owner, target.Data);
		int baseVal = Data.Form.BaseVal1;
		for (int i = 0; i < baseVal; i++)
		{
			GameInstance.DrawCard(Owner);
		}
		return true;
	}
}
