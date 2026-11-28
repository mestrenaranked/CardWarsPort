using System;

public class HealHeroATK : CreatureScript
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
		CardScript.HealthMods[(int)Owner] = Math.Min(GameInstance.GetMaxHealth(Owner) - GameInstance.GetHealth(Owner), ATK);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.DealDamage(Owner, -ATK);
		return true;
	}
}
