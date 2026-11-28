using System;

public class DamageOpponentTheirBuildings : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.BuildingCount(!Owner);
		if (CurrentLane.OpponentLane.HasCreature() && num > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.BuildingCount(!Owner);
		CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].DEF = -Math.Min(Enemy.Health, Data.Val1 * num);
	}

	public override void Floop()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.BuildingCount(!Owner);
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.TakeDamage(this, Data.Val1 * num);
		return true;
	}
}
