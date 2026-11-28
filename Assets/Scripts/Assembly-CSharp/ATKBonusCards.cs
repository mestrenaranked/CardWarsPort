public class ATKBonusCards : BuildingScript
{
	private int prevCount;

	private bool Initialized;

	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int result = GameState.Instance.ScoreBoard() - item.Form.DetermineCost(player);
		if (lane.HasCreature())
		{
			int cardsInHand = GameState.Instance.GetCardsInHand(!player);
			CardScript.ResetMods();
			CardScript.LaneMods[(int)player, lane.Index].ATK = item.Val1 * cardsInHand;
			CardScript.APMods[(int)player] = -item.Form.DetermineCost(player);
			result = CardScript.ScoreBoard(player);
		}
		return result;
	}

	public override void OnCardEnterPlay(CardScript script)
	{
		int cardsInHand = GameInstance.GetCardsInHand(!Owner);
		if (script == this)
		{
			if (CurrentLane.HasCreature())
			{
				CreatureScript creature = CurrentLane.GetCreature();
				ModifyATK(creature, Data.Val1 * cardsInHand);
				TriggerEffects();
			}
			Initialized = true;
		}
		else if (script.Data.Form.Type == CardType.Creature && script.CurrentLane == CurrentLane)
		{
			CreatureScript script2 = script as CreatureScript;
			ModifyATK(script2, Data.Val1 * cardsInHand);
			TriggerEffects();
		}
		prevCount = cardsInHand;
	}

	public override void Update()
	{
		base.Update();
		if (!Initialized)
		{
			return;
		}
		int cardsInHand = GameInstance.GetCardsInHand(!Owner);
		if (cardsInHand != prevCount)
		{
			int num = cardsInHand - prevCount;
			if (CurrentLane.HasCreature())
			{
				CreatureScript creature = CurrentLane.GetCreature();
				ModifyATK(creature, Data.Val1 * num);
				TriggerEffects();
			}
			prevCount = cardsInHand;
		}
	}

	public override void OnCardLeftPlay(CardScript script)
	{
		int cardsInHand = GameInstance.GetCardsInHand(!Owner);
		if (script == this && CurrentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.GetCreature();
			ModifyATK(creature, -Data.Val1 * cardsInHand);
		}
	}
}
