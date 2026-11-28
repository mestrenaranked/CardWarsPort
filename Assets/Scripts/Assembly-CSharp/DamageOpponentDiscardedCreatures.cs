using System;

public class DamageOpponentDiscardedCreatures : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature() && GameInstance.DiscardPileContains(!Owner, CardType.Creature))
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		int num = GameInstance.DiscardCount(!Owner, CardType.Creature);
		CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1 * num);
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
		int num = GameInstance.DiscardCount(!Owner, CardType.Creature);
		creatureScript.TakeDamage(this, Data.Val1 * num);
		return true;
	}
}
