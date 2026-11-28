public class StartTurnHealCreatures : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			CreatureScript creature = lane.GetCreature();
			int num = GameState.Instance.CreatureCount(player);
			if (!creature.InDanger)
			{
				CardScript.ResetMods();
				CardScript.LaneMods[(int)player, lane.Index].DEF = item.Val1 * num;
				CardScript.APMods[(int)player] = -item.Form.DetermineCost(player);
				result = CardScript.ScoreBoard(player);
			}
		}
		return result;
	}

	public override void StartTurn()
	{
		int num = GameState.Instance.CreatureCount(Owner);
		if (CurrentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.GetCreature();
			creature.Heal(Data.Val1 * num);
			TriggerEffects();
		}
	}
}
