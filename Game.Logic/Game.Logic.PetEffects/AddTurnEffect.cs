using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

internal class AddTurnEffect : BasePetEffect
{
	private int int_0;

	private int theluc;

	private int _skillId;

	public AddTurnEffect(int count, int skilId, string elementID)
		: base(ePetEffectType.AddTurnEffect, elementID)
	{
		int_0 = count;
		if (skilId - 449 <= 1)
		{
			goto IL_0053;
		}
		if (skilId - 470 <= 1)
		{
			theluc = 80;
		}
		else if (skilId == 499)
		{
			goto IL_0053;
		}
		goto IL_005b;
		IL_0053:
		theluc = 120;
		goto IL_005b;
		IL_005b:
		_skillId = skilId;
	}

	private void method_0(Living living_0)
	{
		if (living_0 is Player)
		{
			Player player = living_0 as Player;
			player.Game.SendPetBuff(player, base.Info, isActive: true);
			player.Delay = 200;
			(living_0 as Player).Energy = theluc;
			living_0.Game.method_53(living_0, "Thần báo");
		}
		IsTrigger = false;
		Stop();
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginNextTurn += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeginNextTurn -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.AddTurnEffect) is AddTurnEffect addTurnEffect)
		{
			addTurnEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
