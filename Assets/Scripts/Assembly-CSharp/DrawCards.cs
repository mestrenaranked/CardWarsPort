using System;

public class DrawCards : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameState.Instance.GetCardsInHand(Owner) < 7 && GameInstance.GetDeck(Owner).CardCount() > 0)
		{
			return true;
		}
		return false;
	}

	public override int EvaluateAbility()
	{
		int num = GameInstance.ScoreBoard();
		int num2 = Math.Min(7 - GameInstance.GetCardsInHand(Owner), Data.Val1);
		return num + num2 * 3;
	}

	public override void Floop()
	{
		int baseVal = Data.Form.BaseVal1;
		for (int i = 0; i < baseVal; i++)
		{
			GameInstance.DrawCard(Owner);
		}
		DoEffect();
	}
}
