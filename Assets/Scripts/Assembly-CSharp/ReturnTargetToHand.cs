public class ReturnTargetToHand : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.HasCardTypeInPlay(!Owner, (CardType)Data.Form.BaseVal1))
		{
			return true;
		}
		return false;
	}

	public override int EvaluateAbility()
	{
		CWList<Lane> candidates = AITargetSelection(!Owner, (SelectionType)Data.Form.BaseVal1);
		CardScript cardScript = null;
		int num = 0;
		CardScript.ResetMods();
		CardScript.APMods[(int)Owner] = -DetermineFloopCost();
		if (Data.Form.BaseVal1 == 0)
		{
			cardScript = CardScript.BestCandidateForAttack(candidates, -1);
			CardScript.LaneMods[(int)(!Owner), cardScript.CurrentLane.Index].DEF = -((CreatureScript)cardScript).Health;
			num = CardScript.ScoreBoard(Owner);
		}
		else
		{
			cardScript = CardScript.BestBuildingSacrifice(candidates);
			((BuildingScript)cardScript).StopTriggerEffects();
			cardScript.OnCardLeftPlay(cardScript);
			num = CardScript.ScoreBoard(Owner);
			cardScript.OnCardEnterPlay(cardScript);
			((BuildingScript)cardScript).ResumeTriggerEffects();
		}
		return num;
	}

	public override bool SelectionFilter(Lane candidate)
	{
		if (candidate.HasCard((CardType)Data.Form.BaseVal1))
		{
			return true;
		}
		return false;
	}

	private void ReturnToHand(Lane target)
	{
		CardScript script = target.GetScript((CardType)Data.Form.BaseVal1);
		TargetList.Add(script);
		DoEffect();
	}

	public override void OnTargetSelected(Lane target)
	{
		ReturnToHand(target);
		EndTargetSelection();
	}

	public override void Floop()
	{
		if (Owner == PlayerType.User)
		{
			StartTargetSelection(!Owner, (SelectionType)Data.Form.BaseVal1, KFFLocalization.Get("!!PICK_A_TARGET"));
			return;
		}
		CWList<Lane> candidates = AITargetSelection(!Owner, (SelectionType)Data.Form.BaseVal1);
		CreatureScript creatureScript = CardScript.BestCandidateForAttack(candidates, -1);
		ReturnToHand(creatureScript.CurrentLane);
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
