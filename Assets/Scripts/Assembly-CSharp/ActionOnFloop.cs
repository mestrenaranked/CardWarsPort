public class ActionOnFloop : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			CreatureScript creature = lane.GetCreature();
			if (creature.CanFloop())
			{
				result = creature.EvaluateAbility();
				result -= item.Form.DetermineCost(player);
				result += item.Val1;
			}
		}
		return result;
	}

	public override void OnCreatureFlooped()
	{
		GameInstance.AddMagicPoints(Owner, Data.Form.BaseVal1);
		TriggerEffects();
	}
}
