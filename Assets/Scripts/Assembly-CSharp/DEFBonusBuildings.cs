using System.Collections.Generic;

public class DEFBonusBuildings : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.CreatureCount(Owner);
		int num2 = GameInstance.BuildingCount(Owner);
		if (num > 0 && num2 > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		int num = GameInstance.BuildingCount(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CardScript.LaneMods[(int)Owner, item.Index].DEF = Data.Val1 * num;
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
		CreatureScript creatureScript = target as CreatureScript;
		int num = GameInstance.BuildingCount(Owner);
		creatureScript.DEFMod += Data.Val1 * num;
		return true;
	}
}
