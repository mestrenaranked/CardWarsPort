using System;

public class DamageAndTakeCard : CreatureScript
{
	private CardItem card;

	public override bool CanFloop()
	{
		return GameInstance.GetCardsInHand(Owner) < 7 && GameState.Instance.LaneHasCreature(!Owner, CurrentLane.OpponentLane.Index);
	}

	public override void Floop()
	{
		card = null;
		TargetList.Add(CurrentLane.OpponentLane.GetCreature());
		DoEffect();
	}

	public override void PopulateLaneMods()
	{
		CreatureScript creature = CurrentLane.OpponentLane.GetCreature();
		CardScript.LaneMods[(int)(!Owner), creature.CurrentLane.Index].DEF = -Math.Min(creature.Health, Data.Val1);
	}

	public override bool DoResult(CardScript target)
	{
		CreatureScript creatureScript = target as CreatureScript;
		if (creatureScript.Health <= Data.Val1)
		{
			card = target.Data;
		}
		creatureScript.TakeDamage(this, Data.Val1);
		return true;
	}

	public override void OnCreatureDied(CardItem deadCard)
	{
		if (deadCard == card)
		{
			GameInstance.PlaceCardInHand(Owner, deadCard);
			GameInstance.RemoveCardFromDiscardPile(!Owner, deadCard);
			card = null;
		}
	}
}
