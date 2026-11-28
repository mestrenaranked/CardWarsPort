public class ActionPointCreatures : SpellScript
{
	private static bool Locked;

	public new static bool CanPlay(PlayerType player, int lane, CardForm card)
	{
		if (Locked)
		{
			return false;
		}
		bool flag = CardScript.CanPlay(player, lane, card);
		if (flag)
		{
			int num = GameState.Instance.CreatureCount(player);
			if (num <= 0)
			{
				flag = false;
			}
			if (player == PlayerType.Opponent && flag)
			{
				GameState.Instance.AddMagicPoints(player, num);
				Locked = true;
				if (!GameState.Instance.HasLegalMove(player))
				{
					flag = false;
				}
				Locked = false;
				GameState.Instance.AddMagicPoints(player, -num);
			}
		}
		return flag;
	}

	public new static int EvaluateLanePlacement(PlayerType player, Lane lane, CardItem item)
	{
		int num = GameState.Instance.CreatureCount(player);
		return GameState.Instance.ScoreBoard() + num - item.Form.DetermineCost(player);
	}

	public override void Cast()
	{
		CWFloopActionManager.GetInstance().DoEffect(this, Owner);
	}

	public override bool DoResult(CardScript target)
	{
		int points = GameInstance.CreatureCount(Owner);
		GameInstance.AddMagicPoints(Owner, points);
		return true;
	}
}
