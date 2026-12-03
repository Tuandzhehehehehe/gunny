using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class HoLyTanCongEQ : AbstractPetEffect
{
	private int int_0;

	private int skillID;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private double phantramcong;

	private bool IsEffect = false;

	public HoLyTanCongEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantramcong = ybx_PetSkill.P1;
		this.IsSendPic = IsSendPic;
		skillID = skilId;
	}

	private void method_0(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
	{
		if (IsEffect)
		{
			return;
		}
		IsEffect = true;
		nguoidanh.BaseDamage = nguoidanh.FistBaseDamage;
		chisocong = phantramcong * nguoidanh.BaseDamage / 100.0;
		nguoidanh.BaseDamage += chisocong;
		if (nguoibidanh.AnHoLy)
		{
			nguoibidanh.levelAnHoly++;
			nguoibidanh.Game.method_4(nguoibidanh, base.Info, bool_0: false);
			for (int i = 0; i < nguoibidanh.levelAnHoly; i++)
			{
				nguoibidanh.Game.method_4(nguoibidanh, base.Info, bool_0: true);
			}
		}
		else
		{
			nguoibidanh.levelAnHoly = 1;
			new DauAnHoLyEQ(5, 778, "2578", IsSendPic, Convert.ToInt16(nguoidanh.BaseDamage)).Start(nguoibidanh);
		}
		new CritDameEQ(1, skillID, base.Info.ID.ToString(), IsSendPic: true).Start(nguoibidanh);
		int_6 = 1;
	}

	private void method_1(Living player)
	{
		player.BaseDamage = player.FistBaseDamage;
		Stop();
	}

	public override void OnAttached(Living player)
	{
		Player player2 = player as Player;
		player2.BeforeMakeDamage += method_0;
		player2.BeginSelfTurn += method_1;
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
		player2.BeforeMakeDamage -= method_0;
		player2.BeginSelfTurn -= method_1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is HoLyTanCongEQ hoLyTanCongEQ)
		{
			hoLyTanCongEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
