using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class SoTruongKungfuEffect : BasePetEffect
{
	private int maphap = 0;

	private int phantramcongmau = 0;

	private int Index = 0;

	private bool IsThuctinh = false;

	private int phantramhientai = 0;

	public SoTruongKungfuEffect(int count, int skilId, string elementID)
		: base(ePetEffectType.SoTruongKungfuEffect, elementID)
	{
		switch (skilId)
		{
		case 503:
			maphap = 4;
			phantramcongmau = 5;
			IsThuctinh = true;
			break;
		case 480:
			maphap = 2;
			break;
		case 459:
			maphap = 4;
			break;
		}
	}

	private void method_0(Living living_0)
	{
		Player player = living_0 as Player;
		player.Game.method_4(player, base.Info, bool_0: true);
		player.PetMP += maphap;
		int num = player.Blood * 100 / player.MaxBlood;
		int num2 = num - phantramhientai;
		phantramhientai = num;
		if (phantramhientai < 80)
		{
			double num3 = player.BaseDamage * (double)num2 / 100.0;
			player.BaseDamage += num3;
		}
		if (IsThuctinh && Index < 10)
		{
			int num4 = player.MaxBlood * phantramcongmau / 100;
			if (player.DauKho)
			{
				num4 -= Convert.ToInt32((double)num4 * player.PhanTramDauKho);
			}
			player.AddBlood(num4);
		}
		Index++;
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
		return living.PetEffectList.GetOfType(ePetEffectType.SoTruongKungfuEffect) is SoTruongKungfuEffect || base.Start(living);
	}
}
