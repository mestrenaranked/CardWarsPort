public class BlockFloop : CreatureScript
{
	public override bool CanFloop()
	{
		if (CurrentLane.OpponentLane.HasCreature())
		{
			CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
			if (!creature.FloopBlocked)
			{
				return true;
			}
		}
		return false;
	}

	public override int EvaluateAbility()
	{
		if (Enemy is BlockFloop)
		{
			return int.MinValue;
		}
		int num = GameInstance.ScoreBoard();
		int num2 = 0;
		if (Enemy.CanFloop())
		{
			int num3 = Enemy.EvaluateAbility();
			num2 = num3 - num;
		}
		return num + num2;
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
		creatureScript.FloopBlocked = true;
		return true;
	}
}
