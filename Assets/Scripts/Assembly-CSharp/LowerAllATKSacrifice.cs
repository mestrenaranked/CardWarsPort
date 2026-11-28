using System;
using System.Collections.Generic;

public class LowerAllATKSacrifice : CreatureScript
{
	public override bool CanFloop()
	{
		if (GameInstance.HasCreaturesInPlay(!Owner))
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		List<Lane> lanes = GameInstance.GetLanes(!Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CardScript.LaneMods[(int)(!Owner), item.Index].ATK = -Math.Min(Enemy.ATK, Data.Val1);
			}
		}
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Health;
	}

	public override void Floop()
	{
		List<Lane> lanes = GameInstance.GetLanes(!Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				TargetList.Add(creature);
			}
		}
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			GameInstance.RemoveCardFromPlay(target.Owner, target.CurrentLane.Index, CardType.Creature);
			GameInstance.DiscardCard(target.Owner, target.Data);
		}
		else
		{
			creatureScript.ATKMod -= Data.Val1;
		}
		return true;
	}
}
