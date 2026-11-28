using System;

public class DamageOpponentHealSelf : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature() || Damage > 0)
		{
			return true;
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		if (Enemy != null)
		{
			CardScript.LaneMods[(int)(!Owner), Enemy.CurrentLane.Index].DEF = -Math.Min(Enemy.Health, Data.Val1);
		}
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = Math.Min(Damage, Data.Val2);
	}

	public override void Floop()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
			TargetList.Add(creature);
		}
		if (Damage > 0)
		{
			TargetList.Add(this);
		}
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript == this)
		{
			creatureScript.Heal(Data.Val2);
		}
		else
		{
			creatureScript.TakeDamage(this, Data.Val1);
		}
		return true;
	}
}
