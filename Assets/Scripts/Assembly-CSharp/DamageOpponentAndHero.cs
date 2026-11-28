using System;

public class DamageOpponentAndHero : CreatureScript
{
	public override bool CanFloop()
	{
		return true;
	}

	public override void PopulateLaneMods()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
			CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1);
		}
		CardScript.HealthMods[(int)(!Owner)] = -Math.Min(GameInstance.GetHealth(!Owner), Data.Val1);
	}

	public override void Floop()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
			TargetList.Add(creature);
			DoEffect();
		}
		else
		{
			CWFloopActionManager.GetInstance().DoEffect(this, !Owner);
		}
	}

	public override bool DoResult(CardScript target)
	{
		if (target != null)
		{
			CreatureScript creatureScript = target as CreatureScript;
			creatureScript.TakeDamage(this, Data.Val1);
		}
		GameInstance.DealDamage(!Owner, Data.Val1);
		return true;
	}
}
