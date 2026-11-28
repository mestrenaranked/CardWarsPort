using System;

public class DamageOpponentCards : CreatureScript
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
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		CardScript.LaneMods[(int)(!Owner), CurrentLane.OpponentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1 * cardsInHand);
	}

	public override void Floop()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.TakeDamage(this, Data.Val1 * cardsInHand);
		return true;
	}
}
