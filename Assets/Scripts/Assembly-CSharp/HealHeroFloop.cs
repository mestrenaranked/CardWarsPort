using System;

public class HealHeroFloop : CreatureScript
{
	public override bool CanFloop()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		if (GameInstance.GetHealth(Owner) < GameInstance.GetMaxHealth(Owner) && floopCountTurn > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		CardScript.HealthMods[(int)Owner] = Math.Min(GameInstance.GetMaxHealth(Owner) - GameInstance.GetHealth(Owner), Data.Val1 * floopCountTurn);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.GetFloopCountTurn(Owner) - 1;
		GameInstance.DealDamage(Owner, -Data.Val1 * num);
		return true;
	}
}
