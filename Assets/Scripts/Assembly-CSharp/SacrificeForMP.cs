public class SacrificeForMP : CreatureScript
{
	private bool Locked;

	public override bool CanFloop()
	{
		bool flag = true;
		if (Locked)
		{
			return false;
		}
		if (Owner == PlayerType.Opponent && flag)
		{
			int baseVal = Data.Form.BaseVal1;
			GameState.Instance.AddMagicPoints(Owner, baseVal);
			Locked = true;
			if (!GameState.Instance.HasLegalMove(Owner))
			{
				flag = false;
			}
			Locked = false;
			GameState.Instance.AddMagicPoints(Owner, -baseVal);
		}
		return flag;
	}

	public override int EvaluateAbility()
	{
		CardScript.ResetMods();
		CardScript.LaneMods[(int)Owner, CurrentLane.Index].DEF = -Health;
		CardScript.APMods[(int)Owner] = Data.Form.BaseVal1 - DetermineFloopCost();
		return CardScript.ScoreBoard(Owner);
	}

	public override void Floop()
	{
		TargetList.Add(this);
		DoEffect();
	}

	public override bool DoResult(CardScript target)
	{
		GameInstance.AddMagicPoints(Owner, Data.Form.BaseVal1);
		GameInstance.RemoveCardFromPlay(target.Owner, target.CurrentLane.Index, CardType.Creature);
		GameInstance.DiscardCard(target.Owner, target.Data);
		return true;
	}
}
