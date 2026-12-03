using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class XoayLuaEQ : AbstractPetEffect
{
	private int int_0;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private double phantramcong;

	private bool IsEffect = false;

	public XoayLuaEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantramcong = ybx_PetSkill.P1;
		this.IsSendPic = IsSendPic;
	}

	private void method_1(Living player)
	{
		foreach (Living item in player.Game.Map.FindAllNearestEnemy(player.shootX, player.shootY, 210.0, player))
		{
			if (item.AnHoLy)
			{
				item.levelAnHoly++;
				item.Game.method_4(item, base.Info, bool_0: false);
				for (int i = 0; i < item.levelAnHoly; i++)
				{
					item.Game.method_4(item, base.Info, bool_0: true);
				}
			}
			else
			{
				item.levelAnHoly = 1;
				new DauAnHoLyEQ(5, 778, "2578", IsSendPic, Convert.ToInt16(item.BaseDamage)).Start(item);
			}
		}
		Stop();
	}

	public override void OnAttached(Living player)
	{
		Player player2 = player as Player;
		player2.AfterPlayerShooted += method_1;
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
		player2.AfterPlayerShooted -= method_1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is XoayLuaEQ xoayLuaEQ)
		{
			xoayLuaEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
