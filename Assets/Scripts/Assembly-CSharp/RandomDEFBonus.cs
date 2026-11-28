using System.Collections.Generic;
using UnityEngine;

public class RandomDEFBonus : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.HasCreaturesInPlay(Owner))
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
				CardScript.LaneMods[(int)Owner, item.Index].DEF = (Data.Val1 + Data.Val2) / 2;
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
		(target as CreatureScript).DEFMod += Random.Range(Data.Val1, Data.Val2 + 1);
		return true;
	}
}
