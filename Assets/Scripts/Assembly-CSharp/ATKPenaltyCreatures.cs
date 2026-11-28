using System;

public class ATKPenaltyCreatures : CreatureScript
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
		int num = GameInstance.CreatureCount(!Owner);
		CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].ATK = -Math.Min(Enemy.ATK, Data.Val1 * num);
	}

	public override void Floop()
	{
		TargetList.Add(CurrentLane.OpponentLane.GetCreature());
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		int num = GameInstance.CreatureCount(!Owner);
		(target as CreatureScript).ATKMod -= Data.Val1 * num;
		return true;
	}
}
