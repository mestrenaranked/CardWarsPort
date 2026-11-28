public class DestroyEntityForCards : SpellScript
{
	public new static bool CanPlay(PlayerType player, int lane, CardForm card)
	{
		bool flag = CardScript.CanPlay(player, lane, card);
		if (flag)
		{
			if (GameState.Instance.CardCount(player, (CardType)card.BaseVal1) > 0 && GameState.Instance.GetDeck(player).CardCount() > 0)
			{
				return true;
			}
			return false;
		}
		return flag;
	}

	private static CWList<Lane> AIStaticSelection(PlayerType player, CardItem item)
	{
		CWList<Lane> cWList = new CWList<Lane>();
		GameState instance = GameState.Instance;
		for (int i = 0; i < 4; i++)
		{
			Lane lane = instance.GetLane(player, i);
			if (lane.HasCard((CardType)item.Form.BaseVal1))
			{
				cWList.Add(lane);
			}
		}
		return cWList;
	}

	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		CWList<Lane> candidates = AIStaticSelection(player, item);
		CardScript cardScript = null;
		CardScript.ResetMods();
		int num = -item.Form.DetermineCost(player) + item.Form.BaseVal2 * 3;
		if (item.Form.BaseVal1 == 0)
		{
			cardScript = CardScript.BestSacrifice(candidates);
			CardScript.LaneMods[(int)player, cardScript.CurrentLane.Index].DEF = -((CreatureScript)cardScript).Health;
			return CardScript.ScoreBoard(player) + num;
		}
		BuildingScript buildingScript = CardScript.BestBuildingSacrifice(candidates);
		cardScript = buildingScript;
		buildingScript.StopTriggerEffects();
		cardScript.OnCardLeftPlay(cardScript);
		int result = GameState.Instance.ScoreBoard() + num;
		cardScript.OnCardEnterPlay(cardScript);
		buildingScript.ResumeTriggerEffects();
		return result;
	}

	public override bool SelectionFilter(Lane candidate)
	{
		if (candidate.HasCard((CardType)Data.Form.BaseVal1))
		{
			return true;
		}
		return false;
	}

	private void SacrificeTarget(Lane target)
	{
		CardScript script = target.GetScript((CardType)Data.Form.BaseVal1);
		TargetList.Add(script);
		DoEffect();
	}

	public override void OnTargetSelected(Lane target)
	{
		SacrificeTarget(target);
		EndTargetSelection();
	}

	public override void Cast()
	{
		if (Owner == PlayerType.User)
		{
			StartTargetSelection(Owner, (SelectionType)Data.Form.BaseVal1, KFFLocalization.Get("!!PICK_A_SACRIFICE"));
			return;
		}
		CWList<Lane> candidates = AITargetSelection(Owner, (SelectionType)Data.Form.BaseVal1);
		CardScript cardScript = null;
		cardScript = ((Data.Form.BaseVal1 == 0) ? ((CardScript)CardScript.BestSacrifice(candidates)) : ((CardScript)CardScript.BestBuildingSacrifice(candidates)));
		SacrificeTarget(cardScript.CurrentLane);
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.RemoveCardFromPlay(Owner, target.CurrentLane.Index, (CardType)Data.Form.BaseVal1);
		GameInstance.DiscardCard(Owner, target.Data);
		for (int i = 0; i < Data.Form.BaseVal2; i++)
		{
			GameInstance.DrawCard(Owner);
		}
		return true;
	}
}
