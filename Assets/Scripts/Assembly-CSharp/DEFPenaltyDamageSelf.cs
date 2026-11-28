using System;

public class DEFPenaltyDamageSelf : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Math.Min(Health, Data.Val1);
		CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].DEF = -Math.Min(Health, Data.Val2);
	}

	public override void Floop()
	{
		TargetList.Add(this);
		TargetList.Add(CurrentLane.OpponentLane.GetCreature());
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			creatureScript.TakeDamage(this, Data.Val1);
		}
		else
		{
			creatureScript.DEFMod -= Data.Val2;
		}
		return true;
	}
}
