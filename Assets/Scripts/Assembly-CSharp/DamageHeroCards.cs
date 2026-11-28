using System;

public class DamageHeroCards : CreatureScript
{
	public override bool CanFloop()
	{
		return true;
	}

	public override void PopulateLaneMods()
	{
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CardScript.HealthMods[(int)(!Owner)] = -Math.Min(GameInstance.GetHealth(!Owner), Data.Val1 * cardsInHand);
	}

	public override void Floop()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, !Owner);
	}

	public override bool DoResult(CardScript target)
	{
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		GameInstance.DealDamage(!Owner, Data.Val1 * cardsInHand);
		return true;
	}
}
