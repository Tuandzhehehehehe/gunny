using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class ThucTinhHuyetAnhEffect : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double TocDoAdd = 0.0;

	private int BaseTocDo;

	private string elementID_;

	public ThucTinhHuyetAnhEffect(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.ThucTinhHuyetAnhEffect, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		if (!(elementID == "1649"))
		{
			if (elementID == "1650")
			{
				TocDoAdd = 20.0;
			}
		}
		else
		{
			TocDoAdd = 15.0;
		}
	}

	private void method_0(Living living_0)
	{
		Player player = living_0 as Player;
		player.PlayerDetail.PlayerCharacter.TocDo = BaseTocDo;
		if (living_0.Blood < living_0.MaxBlood)
		{
			int num = 100 - living_0.Blood * 100 / living_0.MaxBlood;
			int num2 = num / 5;
			player.AddDelay(-Convert.ToInt32((double)num2 * TocDoAdd));
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginSelfTurn += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeginSelfTurn -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ThucTinhHuyetAnhEffect) is ThucTinhHuyetAnhEffect thucTinhHuyetAnhEffect)
		{
			thucTinhHuyetAnhEffect.int_2 = ((int_2 > thucTinhHuyetAnhEffect.int_2) ? int_2 : thucTinhHuyetAnhEffect.int_2);
			return true;
		}
		return base.Start(living);
	}
}
