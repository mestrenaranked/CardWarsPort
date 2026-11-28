using System;

public class LowerDEFOpponent : CreatureScript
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
		CardScript.LaneMods[(int)(!Owner), CurrentLane.OpponentLane.Index].DEF = -Math.Min(Enemy.Health, Data.Val1);
	}

	public override void Floop()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		(target as CreatureScript).DEFMod -= Data.Val1;
		return true;
	}
}
