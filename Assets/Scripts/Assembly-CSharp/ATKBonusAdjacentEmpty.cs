public class ATKBonusAdjacentEmpty : CreatureScript
{
	public override bool CanFloop()
	{
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && !lane.HasCreature())
			{
				return true;
			}
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = 0;
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && !lane.HasCreature())
			{
				num++;
			}
		}
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val1 * num;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		int num = 0;
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && !lane.HasCreature())
			{
				num++;
			}
		}
		creatureScript.ATKMod += num * Data.Val1;
		return true;
	}
}
