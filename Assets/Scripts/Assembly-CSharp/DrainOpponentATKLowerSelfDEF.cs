using System;

public class DrainOpponentATKLowerSelfDEF : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature() && Enemy.ATK > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CardScript.LaneMods[(int)(!Owner), CurrentLane.OpponentLane.Index].ATK = -Math.Min(Enemy.ATK, Enemy.ATK / 2);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].ATK = Enemy.ATK / 2;
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Math.Min(Enemy.ATK, Enemy.ATK / 2);
	}

	public override void Floop()
	{
		TargetList.Add(this);
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			if (Enemy.ATK == 1)
			{
				creatureScript.ATKMod++;
				creatureScript.DEFMod--;
			}
			else
			{
				creatureScript.ATKMod += Enemy.ATK / 2;
				creatureScript.DEFMod -= Enemy.ATK / 2;
			}
		}
		else if (Enemy.ATK == 1)
		{
			creatureScript.ATKMod--;
		}
		else
		{
			creatureScript.ATKMod -= Enemy.ATK / 2;
		}
		return true;
	}
}
