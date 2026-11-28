using System;

public class DamageOpponentLandscapeVariety : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.LandscapeTypeCount(Owner);
		if (num >= 0 && CurrentLane.OpponentLane.HasCreature())
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.LandscapeTypeCount(Owner);
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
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
		int num = GameInstance.LandscapeTypeCount(Owner);
		creatureScript.TakeDamage(this, Data.Val1 * num);
		return true;
	}
}
