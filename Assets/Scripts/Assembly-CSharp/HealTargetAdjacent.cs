using System;
using System.Collections.Generic;

public class HealTargetAdjacent : CreatureScript
{
	public override bool CanFloop()
	{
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
		CWList<Lane> cWList = AITargetSelection(Owner, SelectionType.Creature);
		CreatureScript creatureScript = CardScript.BestCandidateForHealing(cWList, Data.Val1, true);
		cWList.Remove(creatureScript.CurrentLane);
		CreatureScript secondTarget = CardScript.BestCandidateForHealing(cWList, Data.Val1, true);
		creatureScript = MaximizeAdjacentTargets(creatureScript, secondTarget);
		CardScript.LaneMods[(int)Owner, creatureScript.CurrentLane.Index].DEF = Math.Min(creatureScript.Damage, Data.Val1);
		Lane[] adjacentLanes = creatureScript.CurrentLane.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CreatureScript creature = lane.GetCreature();
				CardScript.LaneMods[(int)Owner, lane.Index].DEF = Math.Min(creature.Damage, Data.Val1);
			}
		}
	}

	public override bool SelectionFilter(Lane candidate)
	{
		if (candidate.HasCreature())
		{
			CreatureScript creature = candidate.GetCreature();
			if (creature.Damage > 0)
			{
				return true;
			}
		}
		Lane[] adjacentLanes = candidate.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				CreatureScript creature2 = lane.GetCreature();
				if (creature2.Damage > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void DoHealing(Lane target)
	{
		CreatureScript creature = target.GetCreature();
		TargetList.Add(creature);
		Lane[] adjacentLanes = target.AdjacentLanes;
		Lane[] array = adjacentLanes;
		foreach (Lane lane in array)
		{
			if (lane != null && lane.HasCreature())
			{
				creature = lane.GetCreature();
				if (creature.Damage > 0)
				{
					TargetList.Add(creature);
				}
			}
		}
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.Heal(Data.Val1);
		return true;
	}

	public override void OnTargetSelected(Lane target)
	{
		DoHealing(target);
		EndTargetSelection();
	}

	public override void Floop()
	{
		if (Owner == PlayerType.User)
		{
			StartTargetSelection(Owner, SelectionType.Creature, KFFLocalization.Get("!!TAP_CREATURE_TO_HEAL"));
			return;
		}
		CWList<Lane> cWList = AITargetSelection(Owner, SelectionType.Creature);
		CreatureScript creatureScript = CardScript.BestCandidateForHealing(cWList, Data.Val1, true);
		cWList.Remove(creatureScript.CurrentLane);
		CreatureScript secondTarget = CardScript.BestCandidateForHealing(cWList, Data.Val1, true);
		creatureScript = MaximizeAdjacentTargets(creatureScript, secondTarget);
		Lane currentLane = creatureScript.CurrentLane;
		DoHealing(currentLane);
	}
}
