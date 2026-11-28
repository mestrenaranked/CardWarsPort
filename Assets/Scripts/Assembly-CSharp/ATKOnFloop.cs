public class ATKOnFloop : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int num = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			CreatureScript creature = lane.GetCreature();
			if (creature.CanFloop())
			{
				num = creature.EvaluateAbility();
				int num2 = creature.ATK * 2;
				int num3 = (creature.ATK + item.Val1) * 2;
				num = num - num2 + num3;
			}
			num -= item.Form.DetermineCost(player);
		}
		return num;
	}

	public override void OnCreatureFlooped()
	{
		CreatureScript creature = CurrentLane.GetCreature();
		ModifyATK(creature, Data.Val1);
		TriggerEffects();
	}
}
