public class DEFBonusCreaturesBuilding : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			int num = GameState.Instance.CreatureCount(player);
			CardScript.ResetMods();
			CardScript.LaneMods[(int)player, lane.Index].DEF = item.Val1 * num;
			CardScript.APMods[(int)player] = -item.Form.DetermineCost(player);
			result = CardScript.ScoreBoard(player);
		}
		return result;
	}

	public override void OnCardEnterPlay(CardScript script)
	{
		int num = GameInstance.CreatureCount(Owner);
		if (script == this)
		{
			if (CurrentLane.HasCreature())
			{
				CreatureScript creature = CurrentLane.GetCreature();
				ModifyDEF(creature, Data.Val1 * num);
				TriggerEffects();
			}
		}
		else if (script.Data.Form.Type == CardType.Creature)
		{
			if (script.CurrentLane == CurrentLane)
			{
				CreatureScript script2 = script as CreatureScript;
				ModifyDEF(script2, Data.Val1 * num);
				TriggerEffects();
			}
			else if (CurrentLane.HasCreature())
			{
				CreatureScript creature2 = CurrentLane.GetCreature();
				ModifyDEF(creature2, Data.Val1);
				TriggerEffects();
			}
		}
	}

	public override void OnCardLeftPlay(CardScript script)
	{
		int num = GameInstance.CreatureCount(Owner);
		if (script == this)
		{
			if (CurrentLane.HasCreature())
			{
				CreatureScript creature = CurrentLane.GetCreature();
				ModifyDEF(creature, -Data.Val1 * num);
			}
		}
		else if (script.Data.Form.Type == CardType.Creature && script.CurrentLane != CurrentLane && CurrentLane.HasCreature())
		{
			CreatureScript creature2 = CurrentLane.GetCreature();
			ModifyDEF(creature2, -Data.Val1);
			TriggerEffects();
		}
	}
}
