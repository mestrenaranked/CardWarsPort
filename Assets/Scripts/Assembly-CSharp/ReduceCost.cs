public class ReduceCost : SpellScript
{
	public new static bool CanPlay(PlayerType player, int lane, CardForm card)
	{
		bool flag = CardScript.CanPlay(player, lane, card);
		if (flag)
		{
			if (GameState.Instance.GetCardsInHand(player) > 1)
			{
				return true;
			}
			return false;
		}
		return flag;
	}

	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int cardsInHand = GameState.Instance.GetCardsInHand(player);
		return GameState.Instance.ScoreBoard() + cardsInHand - item.Form.DetermineCost(player);
	}

	public override void Cast()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.SetDiscount(Owner, CardType.None, 1);
		return true;
	}
}
