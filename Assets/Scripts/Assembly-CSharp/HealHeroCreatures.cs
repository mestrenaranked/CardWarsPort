using System;

public class HealHeroCreatures : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.GetHealth(Owner) < GameInstance.GetMaxHealth(Owner) && GameInstance.HasCreaturesInPlay(Owner))
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.CreatureCount(Owner);
		CardScript.HealthMods[(int)Owner] = Math.Min(GameInstance.GetMaxHealth(Owner) - GameInstance.GetHealth(Owner), Data.Val1 * num);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.CreatureCount(Owner);
		GameInstance.DealDamage(Owner, -(Data.Val1 * num));
		return true;
	}
}
