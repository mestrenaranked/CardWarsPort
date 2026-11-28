using System;

public class DamageOpponentIfDamagedLastTurn : CreatureScript
{
	public override bool CanFloop()
	{
		return DamageLastTurn > 0 && GameState.Instance.LaneHasCreature(!Owner, CurrentLane.OpponentLane.Index);
	}

	public override void PopulateLaneMods()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, GetDamageToDeal());
	}

	public override void Floop()
	{
		TargetList.Add(CurrentLane.OpponentLane.GetCreature());
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		(target as CreatureScript).TakeDamage(this, GetDamageToDeal());
		return true;
	}

	private int GetDamageToDeal()
	{
		float num = (float)Data.Val1 / 100f;
		float num2 = (float)DamageLastTurn * num;
		return (int)num2;
	}
}
