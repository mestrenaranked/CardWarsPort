using System;

public class DamageHeroFloop : CreatureScript
{
	public override bool CanFloop()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		if (floopCountTurn > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		CardScript.HealthMods[(int)(!Owner)] = -Math.Min(GameInstance.GetHealth(!Owner), Data.Val1 * floopCountTurn);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, !Owner);
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.GetFloopCountTurn(Owner) - 1;
		GameInstance.DealDamage(!Owner, Data.Val1 * num);
		return true;
	}
}
