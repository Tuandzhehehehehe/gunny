using System;
using System.Collections.Generic;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class LuaDietHon : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	private int phantram;

	public LuaDietHon(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.LuaDietHon, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		this.IsSendPic = IsSendPic;
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skillId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantram = ybx_PetSkill.P1;
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) >= int_2 || living_0.PetEffects.CurrentUseSkill != int_4)
		{
			return;
		}
		List<Player> list = living_0.Game.FindAllEnemyAnHoLy(living_0);
		foreach (Player item in list)
		{
			item.Game.method_4(item, base.Info, bool_0: true);
			item.Game.SendPetBuff(item, base.Info, isActive: true);
			int value = Convert.ToInt32(living_0.BaseDamage * (double)phantram / 100.0);
			item.ReduceBlood(value);
			item.Game.method_4(item, base.Info, bool_0: false);
			item.Game.SendPetBuff(item, base.Info, isActive: false);
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.LuaDietHon) is LuaDietHon luaDietHon)
		{
			luaDietHon.int_2 = ((int_2 > luaDietHon.int_2) ? int_2 : luaDietHon.int_2);
			return true;
		}
		return base.Start(living);
	}
}
