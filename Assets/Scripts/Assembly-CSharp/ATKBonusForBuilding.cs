public class ATKBonusForBuilding : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.BuildingCount(Owner) > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CWList<Lane> candidates = AITargetSelection(Owner, SelectionType.Creature);
		int num = GameInstance.BuildingCount(Owner);
		CreatureScript creatureScript = BestCandidateForATKBonus(candidates, Data.Val1 * num);
		CardScript.LaneMods[(int)Owner, creatureScript.CurrentLane.Index].ATK = Data.Val1 * num;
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
		int num = GameInstance.BuildingCount(Owner);
		(target as CreatureScript).ATKMod += Data.Val1 * num;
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
			StartTargetSelection(Owner, SelectionType.Creature, KFFLocalization.Get("!!TAP_CREATURE_TO_BOOST_ATTACK"));
			return;
		}
		CWList<Lane> candidates = AITargetSelection(Owner, SelectionType.Creature);
		CreatureScript creatureScript = BestCandidateForATKBonus(candidates, Data.Val1);
		Lane currentLane = creatureScript.CurrentLane;
		DoDamage(currentLane);
	}
}
