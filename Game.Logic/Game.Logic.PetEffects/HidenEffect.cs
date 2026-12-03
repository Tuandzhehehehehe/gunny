using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class HidenEffect : BasePetEffect
{
	private int int_0;

	private int phantram = 0;

	private int count = 1;

	private int _skilId;

	public HidenEffect(int count, int skilId, string elementID)
		: base(ePetEffectType.HidenEffect, elementID)
	{
		int_0 = count;
		_skilId = skilId;
		if (skilId - 451 > 1)
		{
			if (skilId - 472 <= 1)
			{
				phantram = 80;
				return;
			}
			if (skilId != 500)
			{
				return;
			}
		}
		phantram = 40;
	}

	private void method_0(Living living_0)
	{
		Player player = living_0 as Player;
		int num = player.Blood * 100 / player.MaxBlood;
		if (num <= phantram && !player.YbxPetEffectTrigger)
		{
			player.YbxPetEffectTrigger = true;
			new HidenEffectEquip(int_0, _skilId, base.Info.ID.ToString()).Start(living_0);
		}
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
		if (living.PetEffectList.GetOfType(ePetEffectType.HidenEffect) is HidenEffect hidenEffect)
		{
			hidenEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
