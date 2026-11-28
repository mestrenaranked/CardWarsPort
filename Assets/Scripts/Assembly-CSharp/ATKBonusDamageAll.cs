using System;
using System.Collections.Generic;

public class ATKBonusDamageAll : CreatureScript
{
	public override bool CanFloop()
	{
		if (Health > Data.Val1)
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
				CardScript.LaneMods[(int)Owner, creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1);
			}
		}
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val2;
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
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.TakeDamage(this, Data.Val1);
		if (creatureScript == this)
		{
			creatureScript.ATKMod += Data.Val2;
		}
		return true;
	}
}
