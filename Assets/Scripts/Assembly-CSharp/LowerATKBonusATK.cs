using System;

public class LowerATKBonusATK : CreatureScript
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
		CardScript.LaneMods[(int)(!Owner), CurrentLane.OpponentLane.Index].ATK = -Math.Min(Enemy.ATK, Data.Val1);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Data.Val2;
	}

	public override void Floop()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			creatureScript.ATKMod += Data.Val2;
		}
		else
		{
			creatureScript.ATKMod -= Data.Val1;
		}
		return true;
	}
}
