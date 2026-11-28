public class IncreaseFloopCost : CreatureScript
{
	public override bool CanFloop()
	{
		return true;
	}

	public override int EvaluateAbility()
	{
		int num = GameInstance.ScoreBoard();
		int num2 = GameInstance.ScoreActionPoints(!Owner);
		int num3 = GameState.Instance.CurrentMagicPoints - Data.Form.BaseVal1;
		return num - num2 + num3;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.AddFloopCostMod(Owner, Data.Form.BaseVal1);
		return true;
	}
}
