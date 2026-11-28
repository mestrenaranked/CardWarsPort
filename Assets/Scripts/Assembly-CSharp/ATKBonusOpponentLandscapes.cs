public class ATKBonusOpponentLandscapes : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.LandscapeCount(!Owner, (LandscapeType)Data.Form.BaseVal2);
		if (num > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.LandscapeCount(!Owner, (LandscapeType)Data.Form.BaseVal2);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val1 * num;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.LandscapeCount(!Owner, (LandscapeType)Data.Form.BaseVal2);
		(target as CreatureScript).ATKMod += Data.Val1 * num;
		return true;
	}
}
