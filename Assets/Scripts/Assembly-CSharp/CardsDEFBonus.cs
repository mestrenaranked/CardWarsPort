public class CardsDEFBonus : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.GetCardsInHand(Owner) > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = Data.Val1 * cardsInHand;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		int cardsInHand = GameInstance.GetCardsInHand(Owner);
		creatureScript.DEFMod += cardsInHand * Data.Val1;
		return true;
	}
}
