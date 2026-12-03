using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class BayUMinhEQEffect : AbstractPetEffect
{
	private int int_0;

	private bool IsUse = false;

	private int skillId;

	public BayUMinhEQEffect(int count, int skillId_, string elementID)
		: base(ePetEffectType.BayUMinhEQEffect, elementID)
	{
		int_0 = count;
		skillId = skillId_;
	}

	private void method_0(Living living_0)
	{
		int_0--;
		if (int_0 < 0)
		{
			Player player = living_0 as Player;
			player.Game.locksreen(player, vaule: true);
			Stop();
		}
	}

	private void method_1(Living source, Living target, ref int num1, ref int num2)
	{
		int num3 = 20;
		if (skillId == 520)
		{
			num3 = 30;
		}
		num1 -= Convert.ToInt32(num1 * num3 / 100);
	}

	public override void OnAttached(Living player)
	{
		player.BeginSelfTurn += method_0;
		player.BeforeTakeDamage += method_1;
	}

	public override void OnRemoved(Living player)
	{
		player.BeginSelfTurn -= method_0;
		player.BeforeTakeDamage -= method_1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.BayUMinhEQEffect) is BayUMinhEQEffect bayUMinhEQEffect)
		{
			bayUMinhEQEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
