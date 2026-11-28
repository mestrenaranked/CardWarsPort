using System;
using System.Collections.Generic;

public class TargetATKBonusATK : CreatureScript
{
	public override bool CanFloop()
	{
		List<Lane> lanes = GameState.Instance.GetLanes(!Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				return true;
			}
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CWList<Lane> candidates = AITargetSelection(!Owner, SelectionType.Creature);
		CreatureScript creatureScript = BestCandidateForCrippling(candidates, Data.Val1);
		CardScript.LaneMods[(int)(!Owner), creatureScript.CurrentLane.Index].ATK = -Math.Min(creatureScript.ATK, Data.Val1);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val2;
	}

	public override bool SelectionFilter(Lane candidate)
	{
		if (candidate.HasCreature())
		{
			return true;
		}
		return false;
	}

	private void DoDamage(Lane target)
	{
		CreatureScript creature = target.GetCreature();
		TargetList.Add(creature);
		TargetList.Add(this);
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
			creatureScript.ATKMod -= Data.Val1;
		}
		return true;
	}

	public override void OnTargetSelected(Lane target)
	{
		DoDamage(target);
		EndTargetSelection();
	}

	public override void Floop()
	{
		if (Owner == PlayerType.User)
		{
			StartTargetSelection(!Owner, SelectionType.Creature, KFFLocalization.Get("!!TAP_CREATURE_TO_ATTACK"));
			return;
		}
		CWList<Lane> candidates = AITargetSelection(!Owner, SelectionType.Creature);
		CreatureScript creatureScript = BestCandidateForCrippling(candidates, Data.Val1);
		Lane currentLane = creatureScript.CurrentLane;
		DoDamage(currentLane);
	}
}
