using System.Collections.Generic;

public class ATKBonusCreatureFactionNextBattle : CreatureScript
{
	public override void StartTurn()
	{
		if (!Used)
		{
			return;
		}
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				if (creature.Data.Form.Faction == (Faction)Data.Form.BaseVal2)
				{
					creature.ATKMod -= Data.Val1;
				}
			}
		}
		Used = false;
	}

	public override bool CanFloop()
	{
		if (!Used)
		{
			int num = GameInstance.CreatureFactionCount(Owner, (Faction)Data.Form.BaseVal2);
			if (num > 0)
			{
				return true;
			}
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
				if (creature.Data.Form.Faction == (Faction)Data.Form.BaseVal2)
				{
					CardScript.LaneMods[(int)Owner, item.Index].ATK = Data.Val1;
				}
			}
		}
	}

	public override void Floop()
	{
		Used = true;
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				if (creature.Data.Form.Faction == (Faction)Data.Form.BaseVal2)
				{
					TargetList.Add(creature);
				}
			}
		}
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		(target as CreatureScript).ATKMod += Data.Val1;
		return true;
	}
}
