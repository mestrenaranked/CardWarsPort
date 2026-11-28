using System;
using System.Collections.Generic;

public class DamageRandom : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.HasCreaturesInPlay(!Owner))
		{
			return true;
		}
		return false;
	}

	public override int EvaluateAbility()
	{
		List<Lane> lanes = GameInstance.GetLanes(!Owner);
		int num = 0;
		int num2 = 0;
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				CardScript.ResetMods();
				CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1);
				CardScript.APMods[(int)Owner] = -DetermineFloopCost();
				num += CardScript.ScoreBoard(Owner);
				num2++;
			}
		}
		return num / num2;
	}

	public override void Floop()
	{
		List<Lane> lanes = GameInstance.GetLanes(!Owner);
		CWList<CreatureScript> cWList = new CWList<CreatureScript>();
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				cWList.Add(creature);
			}
		}
		lanes = GameInstance.GetLanes(Owner);
		foreach (Lane item2 in lanes)
		{
			if (item2.HasCreature())
			{
				CreatureScript creature2 = item2.GetCreature();
				cWList.Add(creature2);
			}
		}
		TargetList.Add(cWList.RandomItem());
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		creatureScript.TakeDamage(this, Data.Val1);
		return true;
	}
}
