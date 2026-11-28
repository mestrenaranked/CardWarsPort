public class ResetSelf : CreatureScript
{
	public override bool CanFloop()
	{
		if (Damage > 0 || ATKMod != 0 || DEFMod != 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = Damage - DEFMod;
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = -ATKMod;
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.Heal(creatureScript.Damage);
		creatureScript.ATKMod = 0;
		creatureScript.DEFMod = 0;
		return true;
	}
}
