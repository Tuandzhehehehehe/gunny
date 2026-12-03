using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class DanhTraoEQ : AbstractPetEffect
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

	public DanhTraoEQ(int count, int skilId, string elementID, bool IsSendPic)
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
		if (int_0 > 0)
		{
			Effect(living);
			int_0--;
		}
		else
		{
			living.Game.method_4(living, base.Info, bool_0: false);
			Stop();
		}
	}

	public void Effect(Living living)
	{
		int num = Convert.ToInt32(living.BaseDamage * (double)p1 / 100.0);
		if (num > p3)
		{
			num = p3;
		}
		living.AddBlood(num);
		foreach (Player allTeamPlayer in living.Game.GetAllTeamPlayers(living))
		{
			if (allTeamPlayer.IsLiving && allTeamPlayer != living)
			{
				allTeamPlayer.AddBlood(p2);
			}
		}
		if (IsSendPic)
		{
			living.Game.method_4(living, base.Info, bool_0: false);
			living.Game.method_4(living, base.Info, bool_0: true);
		}
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
	}

	public override bool Start(Living living)
	{
		bool result;
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is DanhTraoEQ danhTraoEQ)
		{
			danhTraoEQ.int_0 = int_0;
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
