using System;
using System.Collections.Generic;

public class HealTargetCards : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.GetCardsInHand(Owner) == 0)
		{
			return false;
		}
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
		CWList<Lane> candidates = AITargetSelection(Owner, SelectionType.Creature);
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CreatureScript creatureScript = CardScript.BestCandidateForHealing(candidates, Data.Val1 * cardsInHand, true);
		CardScript.LaneMods[(int)Owner, creatureScript.CurrentLane.Index].DEF = Math.Min(creatureScript.Damage, Data.Val1 * cardsInHand);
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
		return false;
	}

	private void DoHealing(Lane target)
	{
		CreatureScript creature = target.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.Heal(Data.Val1 * cardsInHand);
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
		CWList<Lane> candidates = AITargetSelection(Owner, SelectionType.Creature);
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CreatureScript creatureScript = CardScript.BestCandidateForHealing(candidates, Data.Val1 * cardsInHand, true);
		Lane currentLane = creatureScript.CurrentLane;
		DoHealing(currentLane);
	}
}
