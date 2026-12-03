using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class GiapMaLinhEffect : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double DameAdd = 0.0;

	private string elementID_;

	private double BaseDame = 0.0;

	public GiapMaLinhEffect(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.GiapMaLinhEffect, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		if (!(elementID == "1655"))
		{
			if (elementID == "1656")
			{
				DameAdd = 0.2;
			}
		}
		else
		{
			DameAdd = 0.3;
		}
	}

	private void method_0(Living source, Living target, ref int num1, ref int num2)
	{
		int num3 = Convert.ToInt32((double)source.MaxBlood * DameAdd);
		if (num1 > num3)
		{
			num1 = num3;
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeforeTakeDamage += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeforeTakeDamage -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.GiapMaLinhEffect) is GiapMaLinhEffect giapMaLinhEffect)
		{
			giapMaLinhEffect.int_2 = ((int_2 > giapMaLinhEffect.int_2) ? int_2 : giapMaLinhEffect.int_2);
			return true;
		}
		return base.Start(living);
	}
}
