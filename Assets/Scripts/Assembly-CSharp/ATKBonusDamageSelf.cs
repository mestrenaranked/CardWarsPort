using System;

public class ATKBonusDamageSelf : CreatureScript
{
	public override bool CanFloop()
	{
		if (Health > Data.Val1)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Math.Min(Health, Data.Val1);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val2;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.TakeDamage(this, Data.Val1);
		creatureScript.ATKMod += Data.Val2;
		return true;
	}
}
