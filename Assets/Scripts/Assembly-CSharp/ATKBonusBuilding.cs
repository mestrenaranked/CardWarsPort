public class ATKBonusBuilding : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			CardScript.ResetMods();
			CardScript.LaneMods[(int)player, lane.Index].ATK = item.Val1;
			CardScript.APMods[(int)player] = -item.Form.DetermineCost(player);
			result = CardScript.ScoreBoard(player);
		}
		return result;
	}

	public override void OnCardEnterPlay(CardScript script)
	{
		if (script == this)
		{
			if (CurrentLane.HasCreature())
			{
				CreatureScript creature = CurrentLane.GetCreature();
				ModifyATK(creature, Data.Val1);
				TriggerEffects();
			}
		}
		else if (script.Data.Form.Type == CardType.Creature && script.CurrentLane == CurrentLane && script.Owner == Owner)
		{
			CreatureScript script2 = script as CreatureScript;
			ModifyATK(script2, Data.Val1);
			TriggerEffects();
		}
	}

	public override void OnCardLeftPlay(CardScript script)
	{
		if (script == this && CurrentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.GetCreature();
			ModifyATK(creature, -Data.Val1);
		}
	}
}
