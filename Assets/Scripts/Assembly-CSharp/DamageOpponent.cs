using System;

public class DamageOpponent : CreatureScript
{
	public override bool CanFloop()
	{
		return CurrentLane.OpponentLane.HasCreature();
	}

	public override void PopulateLaneMods()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1);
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
		creatureScript.TakeDamage(this, Data.Val1);
		return true;
	}
}
