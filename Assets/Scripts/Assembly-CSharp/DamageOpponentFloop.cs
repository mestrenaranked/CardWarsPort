using System;

public class DamageOpponentFloop : CreatureScript
{
	public override bool CanFloop()
	{
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		if (CurrentLane.OpponentLane.HasCreature() && floopCountTurn > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		int floopCountTurn = GameInstance.GetFloopCountTurn(Owner);
		CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1 * floopCountTurn);
	}

	public override void Floop()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		TargetList.Add(creature);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		int num = GameInstance.GetFloopCountTurn(Owner) - 1;
		creatureScript.TakeDamage(this, Data.Val1 * num);
		return true;
	}
}
