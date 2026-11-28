public class IncreaseDefenseCritArea : CreatureScript
{
	public override bool CanFloop()
	{
		return (int)GameState.Instance.DefenseAreaCritModifier == 0;
	}

	public override int EvaluateAbility()
	{
		return int.MinValue;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.DefenseAreaCritModifier = (float)Data.Val1 / 100f;
		return true;
	}
}
