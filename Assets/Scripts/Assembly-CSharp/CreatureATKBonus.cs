public class CreatureATKBonus : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.CreatureCount(Owner);
		if (num > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.CreatureCount(Owner);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val1 * num;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		int num = GameInstance.CreatureCount(Owner);
		creatureScript.ATKMod += num * Data.Val1;
		return true;
	}
}
