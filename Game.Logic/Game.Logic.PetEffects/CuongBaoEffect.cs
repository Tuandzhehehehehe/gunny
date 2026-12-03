using System.Collections.Generic;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class CuongBaoEffect : BasePetEffect
{
	private int phantrammau;

	private bool IsActive = false;

	private int phantramtruphongthu;

	private int _skillId;

	public CuongBaoEffect(int count, int skilId, string elementID)
		: base(ePetEffectType.CuongBaoEffect, elementID)
	{
		switch (skilId)
		{
		case 458:
			phantrammau = 80;
			phantramtruphongthu = 60;
			break;
		case 457:
			phantrammau = 80;
			phantramtruphongthu = 40;
			break;
		case 502:
			phantrammau = 50;
			phantramtruphongthu = 65;
			break;
		case 479:
			phantrammau = 80;
			phantramtruphongthu = 40;
			break;
		case 478:
			phantrammau = 80;
			phantramtruphongthu = 30;
			break;
		}
		_skillId = skilId;
	}

	private void method_0(Player living_0)
	{
		if (living_0.PetEffects.CurrentUseSkill == _skillId)
		{
			int value = living_0.Blood * phantrammau / 100;
			living_0.ReduceBlood(value);
			IsActive = true;
		}
	}

	private void method_1(Living living_0)
	{
		if (living_0.PetEffects.CurrentUseSkill != _skillId)
		{
			return;
		}
		List<Player> allEnemyPlayers = living_0.Game.GetAllEnemyPlayers(living_0);
		if (!IsActive)
		{
			return;
		}
		IsActive = false;
		foreach (Player item in allEnemyPlayers)
		{
			item.IsCuongbao = true;
			item.PhanTramCuongbao = phantramtruphongthu;
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
		player.BeforePlayerShoot += method_1;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= method_0;
		player.BeforePlayerShoot -= method_1;
	}

	public override bool Start(Living living)
	{
		return living.PetEffectList.GetOfType(ePetEffectType.CuongBaoEffect) is CuongBaoEffect || base.Start(living);
	}
}
