using System;

public class LowerDEFFloop : CreatureScript
{
	public override bool CanFloop()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		if (GameInstance.HasCreaturesInPlay(!Owner) && floopCountTurn > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CWList<Lane> candidates = AITargetSelection(!Owner, SelectionType.Creature);
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		CreatureScript creatureScript = CardScript.BestCandidateForAttack(candidates, Data.Val1 * floopCountTurn);
		CardScript.LaneMods[(int)(!Owner), creatureScript.CurrentLane.Index].DEF = -Math.Min(creatureScript.Health, Data.Val1 * floopCountTurn);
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
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.GetFloopCountTurn(Owner) - 1;
		(target as CreatureScript).DEFMod -= Data.Val1 * num;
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
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		CWList<Lane> candidates = AITargetSelection(!Owner, SelectionType.Creature);
		CreatureScript creatureScript = CardScript.BestCandidateForAttack(candidates, Data.Val1 * floopCountTurn);
		Lane currentLane = creatureScript.CurrentLane;
		DoDamage(currentLane);
	}
}
