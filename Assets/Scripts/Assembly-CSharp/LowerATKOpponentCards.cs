using System;

public class LowerATKOpponentCards : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int cardsInHand = GameInstance.GetCardsInHand(!Owner);
		CardScript.LaneMods[(int)(!Owner), CurrentLane.OpponentLane.Index].ATK = -Math.Min(Enemy.ATK, Data.Val1 * cardsInHand);
	}

	public override void Floop()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		int cardsInHand = GameInstance.GetCardsInHand(!Owner);
		creatureScript.ATKMod -= Data.Val1 * cardsInHand;
		return true;
	}
}
