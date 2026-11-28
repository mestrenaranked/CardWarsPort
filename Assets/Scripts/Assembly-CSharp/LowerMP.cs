public class LowerMP : CreatureScript
{
	private bool Locked;

	public override bool CanFloop()
	{
		return true;
	}

	public override int EvaluateAbility()
	{
		CardScript.ResetMods();
		CardScript.APMods[(int)Owner] = -DetermineFloopCost();
		CardScript.APMods[(int)(!Owner)] = -Data.Form.BaseVal1;
		return CardScript.ScoreBoard(Owner);
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.AddMagicPoints(!Owner, -Data.Form.BaseVal1, false);
		return true;
	}
}
