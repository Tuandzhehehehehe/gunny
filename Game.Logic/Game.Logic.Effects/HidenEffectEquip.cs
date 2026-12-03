using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class HidenEffectEquip : BasePetEffect
{
	private int int_0;

	private int phantram = 0;

	private int count = 1;

	public HidenEffectEquip(int count, int skilId, string elementID)
		: base(ePetEffectType.HidenEffect, elementID)
	{
	}

	private void method_0(Living living_0)
	{
		Player player = living_0 as Player;
		player.IsHide = true;
		count--;
		if (count < 0)
		{
			player.IsHide = false;
			Stop();
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginNextTurn += method_0;
		method_0(player);
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeginNextTurn -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.HidenEffect) is HidenEffectEquip hidenEffectEquip)
		{
			hidenEffectEquip.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
