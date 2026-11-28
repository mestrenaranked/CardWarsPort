public class AdjacentATKBonus : CreatureScript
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
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CardScript.LaneMods[(int)Owner, lane.Index].ATK = Data.Val1;
			}
		}
	}

	public override void Floop()
	{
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
		(target as CreatureScript).ATKMod += Data.Val1;
		return true;
	}
}
