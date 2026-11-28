using System;

public class DamageTargetHealSelf : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.HasCreaturesInPlay(!Owner) || Damage > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CWList<Lane> candidates = AITargetSelection(!Owner, SelectionType.Creature);
		CreatureScript creatureScript = CardScript.BestCandidateForAttack(candidates, Data.Val1);
		CardScript.LaneMods[(int)(!Owner), creatureScript.CurrentLane.Index].DEF = -Math.Min(creatureScript.Health, Data.Val1);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = Math.Min(Damage, Data.Val2);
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
			creatureScript.Heal(Data.Val2);
		}
		else
		{
			creatureScript.TakeDamage(this, Data.Val1);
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
		if (GameInstance.HasCreaturesInPlay(!Owner))
		{
			if (Owner == PlayerType.User)
			{
				StartTargetSelection(!Owner, SelectionType.Creature, KFFLocalization.Get("!!TAP_CREATURE_TO_ATTACK"));
				return;
			}
			CWList<Lane> candidates = AITargetSelection(!Owner, SelectionType.Creature);
			CreatureScript creatureScript = CardScript.BestCandidateForAttack(candidates, Data.Val1);
			Lane currentLane = creatureScript.CurrentLane;
			DoDamage(currentLane);
		}
		else
		{
			TargetList.Add(this);
			DoEffect();
		}
	}
}
