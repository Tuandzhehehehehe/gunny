using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class DauAnHoLyEQ : AbstractPetEffect
{
	private int int_0;

	private bool IsTreigger = false;

	private bool IsSendPic;

	private int phantramtangsatthuong;

	private int maxLvAn;

	private int SatThuong;

	public DauAnHoLyEQ(int count, int skilId, string elementID, bool IsSendPic, int SatThuong)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantramtangsatthuong = ybx_PetSkill.P1;
		maxLvAn = ybx_PetSkill.P2;
		this.IsSendPic = IsSendPic;
		this.SatThuong = SatThuong;
	}

	private void method_1(Living living)
	{
		living.Game.method_4(living, base.Info, bool_0: false);
		if (living.levelAnHoly >= 5)
		{
			living.AnHoLy = false;
			living.levelAnHoly = 0;
			Stop();
			return;
		}
		living.ReduceBlood(Convert.ToInt32(SatThuong * phantramtangsatthuong) / 100);
		if (living.Blood <= 0)
		{
			living.Die();
		}
		for (int i = 0; i < living.levelAnHoly; i++)
		{
			living.Game.method_4(living, base.Info, bool_0: true);
		}
		living.levelAnHoly++;
	}

	public override void OnAttached(Living player)
	{
		Player player2 = player as Player;
		player2.BeginSelfTurn += method_1;
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
		player2.BeginSelfTurn -= method_1;
	}

	public override bool Start(Living living)
	{
		living.AnHoLy = true;
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is DauAnHoLyEQ dauAnHoLyEQ)
		{
			dauAnHoLyEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
