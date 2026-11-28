public class ATKBonusFloopTurn : CreatureScript
{
	public override bool CanFloop()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		if (floopCountTurn > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val1 * floopCountTurn;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.GetFloopCountTurn(Owner) - 1;
		ATKMod += num * Data.Val1;
		return true;
	}
}
