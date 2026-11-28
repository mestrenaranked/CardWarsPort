public class ATKDEFBonusEmptyLanes : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			int num = GameState.Instance.EmptyLaneCount(player);
			CardScript.ResetMods();
			CardScript.LaneMods[(int)player, lane.Index].ATK = item.Val1 * num;
			CardScript.LaneMods[(int)player, lane.Index].DEF = item.Val2 * num;
			CardScript.APMods[(int)player] = -item.Form.DetermineCost(player);
			result = CardScript.ScoreBoard(player);
		}
		return result;
	}

	public override void OnCardEnterPlay(CardScript script)
	{
		int num = GameInstance.EmptyLaneCount(Owner);
		if (script == this)
		{
			if (CurrentLane.HasCreature())
			{
				CreatureScript creature = CurrentLane.GetCreature();
				ModifyATK(creature, Data.Val1 * num);
				ModifyDEF(creature, Data.Val2 * num);
				TriggerEffects();
			}
		}
		else if (script.Data.Form.Type == CardType.Creature)
		{
			if (script.CurrentLane == CurrentLane)
			{
				CreatureScript creature2 = CurrentLane.GetCreature();
				ModifyATK(creature2, Data.Val1 * num);
				ModifyDEF(creature2, Data.Val2 * num);
				TriggerEffects();
			}
			else if (CurrentLane.HasCreature())
			{
				CreatureScript creature3 = CurrentLane.GetCreature();
				ModifyATK(creature3, -Data.Val1);
				ModifyDEF(creature3, -Data.Val2);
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
				ModifyATK(creature, -Data.Val1 * num);
				ModifyDEF(creature, -Data.Val2 * num);
			}
		}
		else if (script.Data.Form.Type == CardType.Creature && script.CurrentLane != CurrentLane && CurrentLane.HasCreature())
		{
			CreatureScript creature2 = CurrentLane.GetCreature();
			ModifyATK(creature2, Data.Val1);
			ModifyDEF(creature2, Data.Val2);
			TriggerEffects();
		}
	}
}
