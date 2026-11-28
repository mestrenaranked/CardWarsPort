public class EmptyLaneATKBonus : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.EmptyLaneCount(Owner);
		if (num > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.EmptyLaneCount(Owner);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val1 * num;
	}

	public override void Floop()
	{
		int num = GameInstance.EmptyLaneCount(Owner);
		ATKMod += num * Data.Val1;
	}
}
