using System;

public class ATKPenaltySacrifice : CreatureScript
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
		CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].ATK = -Math.Min(Enemy.ATK, Data.Val1);
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Health;
	}

	public override void Floop()
	{
		TargetList.Add(CurrentLane.OpponentLane.GetCreature());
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
