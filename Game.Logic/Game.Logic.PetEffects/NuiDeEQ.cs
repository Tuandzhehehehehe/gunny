using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class NuiDeEQ : AbstractPetEffect
{
	private int int_0;

	private int skillID;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private int p1;

	private int p2;

	private int p3;

	private int p4;

	private bool IsEffect = false;

	public NuiDeEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = 1;
		p1 = ybx_PetSkill.P1;
		p2 = ybx_PetSkill.P2;
		p3 = ybx_PetSkill.P3;
		p4 = ybx_PetSkill.P4;
		this.IsSendPic = IsSendPic;
		skillID = skilId;
	}

	public override void OnAttached(Living player)
	{
		Player player2 = player as Player;
		player2.BeginSelfTurn += P_BeginSelfTurn;
	}

	private void P_BeginSelfTurn(Living living)
	{
		if (int_0 > -1)
		{
			Effect(living);
			int_0--;
		}
		else
		{
			living.Game.method_11(living, base.Info, bool_1: false, 0);
			living.HuyenVu_NuiDe = false;
			Stop();
		}
	}

	public void Effect(Living living)
	{
		living.HuyenVu_NuiDe = true;
		int value = Convert.ToInt32(living.BaseDamage * (double)p1 / 100.0) + Convert.ToInt32(living.BaseGuard * (double)p2 / 100.0);
		living.ReduceBlood(value);
		if (IsSendPic)
		{
			living.Game.method_11(living, base.Info, bool_1: true, 0);
		}
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
	}

	public override bool Start(Living living)
	{
		bool result;
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is NuiDeEQ nuiDeEQ)
		{
			nuiDeEQ.int_0 = int_0;
			result = true;
		}
		else
		{
			result = base.Start(living);
		}
		Effect(living);
		return result;
	}
}
