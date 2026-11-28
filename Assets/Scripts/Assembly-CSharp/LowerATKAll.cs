using System;
using System.Collections.Generic;

public class LowerATKAll : CreatureScript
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
				CardScript.LaneMods[(int)(!Owner), item.Index].ATK = -Math.Min(item.GetCreature().ATK, Data.Val1);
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
		(target as CreatureScript).ATKMod -= Data.Val1;
		return true;
	}
}
