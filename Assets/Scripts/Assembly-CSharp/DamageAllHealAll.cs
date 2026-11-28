using System;
using System.Collections.Generic;

public class DamageAllHealAll : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.CreatureCount(Owner);
		int num2 = GameInstance.CreatureCount(!Owner);
		if (num > 0 || num2 > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				CardScript.LaneMods[(int)Owner, item.Index].DEF = Math.Min(creature.Health, Data.Val2);
			}
		}
		lanes = GameInstance.GetLanes(!Owner);
		foreach (Lane item2 in lanes)
		{
			if (item2.HasCreature())
			{
				CreatureScript creature2 = item2.GetCreature();
				CardScript.LaneMods[(int)(!Owner), item2.Index].DEF = -Math.Min(creature2.Health, Data.Val1);
			}
		}
	}

	public override void Floop()
	{
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				TargetList.Add(creature);
			}
		}
		lanes = GameInstance.GetLanes(!Owner);
		foreach (Lane item2 in lanes)
		{
			if (item2.HasCreature())
			{
				CreatureScript creature2 = item2.GetCreature();
				TargetList.Add(creature2);
			}
		}
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript.Owner == Owner)
		{
			creatureScript.Heal(Data.Val2);
		}
		else
		{
			creatureScript.TakeDamage(this, Data.Val1);
		}
		return true;
	}
}
