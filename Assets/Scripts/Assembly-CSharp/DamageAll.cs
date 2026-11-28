using System;
using System.Collections.Generic;

public class DamageAll : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.HasCreaturesInPlay(!Owner))
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		List<Lane> lanes = GameInstance.GetLanes(!Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				CardScript.LaneMods[(int)(!Owner), item.Index].DEF = -Math.Min(creature.Health, Data.Val1);
			}
		}
	}

	public override void Floop()
	{
		List<Lane> lanes = GameInstance.GetLanes(!Owner);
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
		return true;
	}
}
