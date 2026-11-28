using System.Collections.Generic;

public class HealAllSacrifice : CreatureScript
{
	public override bool CanFloop()
	{
		List<Lane> lanes = GameState.Instance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				if (creature != this && creature.Damage > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void PopulateLaneMods()
	{
		List<Lane> lanes = GameState.Instance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				CardScript.LaneMods[(int)Owner, item.Index].DEF = creature.Damage;
			}
		}
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Health;
	}

	public override void Floop()
	{
		List<Lane> lanes = GameInstance.GetLanes(Owner);
		foreach (Lane item in lanes)
		{
			if (item.HasCreature())
			{
				CreatureScript creature = item.GetCreature();
				if (creature != this)
				{
					TargetList.Add(creature);
				}
			}
		}
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript != this)
		{
			creatureScript.Heal(creatureScript.Damage);
		}
		else
		{
			GameInstance.RemoveCardFromPlay(target.Owner, target.CurrentLane.Index, CardType.Creature);
			GameInstance.DiscardCard(target.Owner, target.Data);
		}
		return true;
	}
}
