using System;

public class ConvertOpponentAttToHP : CreatureScript
{
	public override bool CanFloop()
	{
		return CurrentLane.OpponentLane.HasCreature();
	}

	public override void PopulateLaneMods()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = Math.Min(Damage, creature.ATK);
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.Heal(target.CurrentLane.OpponentLane.GetCreature().ATK);
		return true;
	}
}
