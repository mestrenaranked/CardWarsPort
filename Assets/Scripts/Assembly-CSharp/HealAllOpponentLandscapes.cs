using System;
using System.Collections.Generic;

public class HealAllOpponentLandscapes : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.LandscapeCount(!Owner, (LandscapeType)Data.Form.BaseVal2);
		if (num <= 0)
		{
			return false;
		}
		List<Lane> lanes = GameState.Instance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				if (creature.Damage > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.LandscapeCount(!Owner, (LandscapeType)Data.Form.BaseVal2);
		List<Lane> lanes = GameState.Instance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				CardScript.LaneMods[(int)Owner, creature.CurrentLane.Index].DEF = Math.Min(creature.Damage, Data.Val1 * num);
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
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.LandscapeCount(!Owner, (LandscapeType)Data.Form.BaseVal2);
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.Heal(Data.Val1 * num);
		return true;
	}
}
