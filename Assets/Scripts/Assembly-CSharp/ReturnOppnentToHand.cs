public class ReturnOppnentToHand : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCard((CardType)Data.Form.BaseVal1))
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].DEF = -Enemy.Health;
	}

	public override void Floop()
	{
		CardScript script = CurrentLane.OpponentLane.GetScript((CardType)Data.Form.BaseVal1);
		TargetList.Add(script);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.RemoveCardFromPlay(target.Owner, target.CurrentLane.Index, target.Data.Form.Type);
		if (GameInstance.GetCardsInHand(target.Owner) < 7)
		{
			GameInstance.PlaceCardInHand(target.Owner, target.Data);
		}
		else
		{
			GameInstance.DiscardCard(target.Owner, target.Data);
		}
		return true;
	}
}
