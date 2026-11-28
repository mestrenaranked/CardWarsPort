public class ATKDEFBonus : CreatureScript
{
	public override bool CanFloop()
	{
		return true;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val1;
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = Data.Val2;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.ATKMod += Data.Val1;
		creatureScript.DEFMod += Data.Val2;
		return true;
	}
}
