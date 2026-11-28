using System;

public class DrainAdjacentDEFAddATKBonus : CreatureScript
{
	public override bool CanFloop()
	{
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				return true;
			}
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val2;
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CardScript.LaneMods[(int)Owner, lane.Index].DEF = -Math.Min(CardScript.LaneMods[(int)Owner, lane.Index].DEF, Data.Val1);
			}
		}
	}

	public override void Floop()
	{
		TargetList.Add(this);
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CreatureScript creature = lane.GetCreature();
				TargetList.Add(creature);
			}
		}
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			creatureScript.ATKMod += Data.Val2;
		}
		else
		{
			creatureScript.DEFMod -= Data.Val1;
		}
		return true;
	}
}
