public class EqualizeATK : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int aTK = ATK - Enemy.ATK;
		CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].ATK = aTK;
	}

	public override void Floop()
	{
		TargetList.Add(CurrentLane.OpponentLane.GetCreature());
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		int baseATK = creatureScript.Data.Form.BaseATK;
		int aTKMod = ATK - baseATK;
		creatureScript.ATKMod = aTKMod;
		return true;
	}
}
