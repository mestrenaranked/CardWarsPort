using System;

public class DamageOpponentDiscardPile : CreatureScript
{
	public override bool CanFloop()
	{
		int count = GameInstance.GetDiscardPile(Owner).Count;
		if (count >= Data.Form.BaseVal2 && CurrentLane.OpponentLane.HasCreature())
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		int num = GameInstance.GetDiscardPile(Owner).Count / Data.Form.BaseVal2;
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1 * num);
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
		int num = GameInstance.GetDiscardPile(Owner).Count / Data.Form.BaseVal2;
		creatureScript.TakeDamage(this, Data.Val1 * num);
		return true;
	}
}
