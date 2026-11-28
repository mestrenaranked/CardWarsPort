public class DestroyEntityForAction : SpellScript
{
	private static bool Locked;

	public new static bool CanPlay(PlayerType player, int lane, CardForm card)
	{
		if (Locked)
		{
			return false;
		}
		bool flag = CardScript.CanPlay(player, lane, card);
		if (flag)
		{
			int num = GameState.Instance.CardCount(player, (CardType)card.BaseVal1);
			if (num <= 0)
			{
				flag = false;
			}
			if (player == PlayerType.Opponent && flag)
			{
				GameState.Instance.AddMagicPoints(player, 4);
				Locked = true;
				if (!GameState.Instance.HasLegalMove(player))
				{
					flag = false;
				}
				Locked = false;
				GameState.Instance.AddMagicPoints(player, -4);
			}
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
		int num = -item.Form.DetermineCost(player) + 4;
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
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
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
		if (target != null)
		{
			GameInstance.RemoveCardFromPlay(Owner, target.CurrentLane.Index, (CardType)Data.Form.BaseVal1);
			GameInstance.DiscardCard(Owner, target.Data);
		}
		else
		{
			GameInstance.AddMagicPoints(Owner, 4);
		}
		return true;
	}
}
