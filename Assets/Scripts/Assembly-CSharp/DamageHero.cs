using System;

public class DamageHero : CreatureScript
{
	public override bool CanFloop()
	{
		return true;
	}

	public override void PopulateLaneMods()
	{
		CardScript.HealthMods[(int)(!Owner)] = -Math.Min(GameInstance.GetHealth(!Owner), Data.Val1);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, !Owner);
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.DealDamage(!Owner, Data.Val1);
		return true;
	}
}
