public class BlockSummon : CreatureScript
{
	public override bool CanFloop()
	{
		if (!CurrentLane.OpponentLane.Disabled)
		{
			return true;
		}
		return false;
	}

	public override int EvaluateAbility()
	{
		int num = GameInstance.ScoreBoard();
		int num2 = GameInstance.ScoreLane(CurrentLane);
		int num3 = GameInstance.ScoreLane(CurrentLane.OpponentLane);
		int num4 = num2 - num3;
		return num + num4;
	}

	public override void Floop()
	{
		CurrentLane.OpponentLane.Disabled = true;
		CWFloopActionManager.GetInstance().DoEffect(this, CurrentLane.OpponentLane.Index);
		TargetList.Clear();
	}
}
