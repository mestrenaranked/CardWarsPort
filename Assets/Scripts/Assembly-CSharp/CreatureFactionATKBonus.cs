public class CreatureFactionATKBonus : CreatureScript
{
	public override bool CanFloop()
	{
		int num = GameInstance.CreatureFactionCount(Owner, (Faction)Data.Form.BaseVal2);
		if (num > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.CreatureFactionCount(Owner, (Faction)Data.Form.BaseVal2);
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
		int num = GameInstance.CreatureFactionCount(Owner, (Faction)Data.Form.BaseVal2);
		creatureScript.ATKMod += num * Data.Val1;
		return true;
	}
}
