using System;

public class HealAdjacentHPAndDiscard : CreatureScript
{
	public override bool CanFloop()
	{
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CreatureScript creature = lane.GetCreature();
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
		Lane[] adjacentLanes = CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CreatureScript creature = lane.GetCreature();
				CardScript.LaneMods[(int)Owner, lane.Index].DEF = Math.Min(creature.Damage, Data.Val1);
			}
		}
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Health;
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
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			GameInstance.RemoveCardFromPlay(target.Owner, target.CurrentLane.Index, CardType.Creature);
			GameInstance.DiscardCard(target.Owner, target.Data);
		}
		else
		{
			creatureScript.Heal(DEF);
		}
		return true;
	}
}
