public class ReturnToHandSacrifice : BuildingScript
{
	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			CreatureScript creature = lane.GetCreature();
			result = creature.Data.EvaluateLanePlacement(player, lane);
		}
		return result;
	}

	public override void OnCreatureDied(CardItem creature)
	{
		GameInstance.PlaceCardInHand(Owner, creature);
		GameInstance.RemoveCardFromDiscardPile(Owner, creature);
		TriggerEffects();
		GameInstance.DiscardCard(Owner, Data);
		GameInstance.RemoveCardFromPlay(Owner, CurrentLane.Index, CardType.Building);
	}
}
