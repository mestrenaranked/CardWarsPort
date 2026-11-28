public class HealingFactor : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			CreatureScript creature = lane.GetCreature();
			if (creature.Enemy != null)
			{
				result = GameState.Instance.ScoreBoard();
				int num = creature.Health - creature.Enemy.ATK;
				int num2 = creature.Health * 2 - creature.Enemy.ATK;
				result = result - num + num2;
				result -= item.Form.DetermineCost(player);
			}
			else
			{
				result = GameState.Instance.ScoreBoard();
				int health = creature.Health;
				int num3 = creature.Health * 2;
				result = result - health + num3;
				result -= item.Form.DetermineCost(player);
			}
		}
		return result;
	}

	public override void OnCardEnterPlay(CardScript script)
	{
		if (script == this)
		{
			if (CurrentLane.HasCreature())
			{
				CurrentLane.GetCreature().HealingFactor *= 2f;
				TriggerEffects();
			}
		}
		else if (script.Data.Form.Type == CardType.Creature && script.CurrentLane == CurrentLane)
		{
			(script as CreatureScript).HealingFactor *= 2f;
			TriggerEffects();
		}
	}

	public override void OnCardLeftPlay(CardScript script)
	{
		if (script == this && CurrentLane.HasCreature())
		{
			CurrentLane.GetCreature().HealingFactor /= 2f;
		}
	}
}
