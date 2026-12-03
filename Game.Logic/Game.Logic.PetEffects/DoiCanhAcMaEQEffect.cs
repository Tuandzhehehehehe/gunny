using System;
using Game.Logic.Effects;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class DoiCanhAcMaEQEffect : AbstractPetEffect
{
	private int int_0;

	private bool IsUse = false;

	private double PhanTramTheLucTru = 0.0;

	public DoiCanhAcMaEQEffect(int count, int skillId, string elementID)
		: base(ePetEffectType.DoiCanhAcMaEQEffect, elementID)
	{
		int_0 = count;
		switch (elementID)
		{
		case "1647":
			PhanTramTheLucTru = 0.3;
			break;
		case "1646":
			PhanTramTheLucTru = 0.25;
			break;
		case "1645":
			PhanTramTheLucTru = 0.2;
			break;
		}
	}

	private void method_0(Living living_0)
	{
		int_0--;
		if (int_0 < 0)
		{
			Player player = living_0 as Player;
			player.BaseDamage -= living_0.PetEffects.AddDameValue;
			player.PetEffects.AddDameValue = 0;
			player.Game.method_4(living_0, base.Info, bool_0: false);
			Stop();
		}
	}

	private void method_1(Living source, Living target, int num1, int num2)
	{
		if (!IsUse && target.IsLiving)
		{
			IsUse = true;
			Player player = target as Player;
			int reduce = Convert.ToInt32((double)player.Energy * PhanTramTheLucTru);
			new ReduceStrengthEffect(2, reduce).Start(target);
		}
	}

	public override void OnAttached(Living player)
	{
		player.BeginSelfTurn += method_0;
		player.AfterKillingLiving += method_1;
	}

	public override void OnRemoved(Living player)
	{
		player.BeginSelfTurn -= method_0;
		player.AfterKillingLiving += method_1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.DoiCanhAcMaEQEffect) is DoiCanhAcMaEQEffect doiCanhAcMaEQEffect)
		{
			doiCanhAcMaEQEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
