using System;

public class HealHero : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.GetHealth(Owner) < GameInstance.GetMaxHealth(Owner))
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.HealthMods[(int)Owner] = Math.Min(GameInstance.GetMaxHealth(Owner) - GameInstance.GetHealth(Owner), Data.Val1);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.DealDamage(Owner, -Data.Val1);
		return true;
	}
}
