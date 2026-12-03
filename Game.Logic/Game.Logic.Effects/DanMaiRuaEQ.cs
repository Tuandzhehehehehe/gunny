using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class DanMaiRuaEQ : AbstractPetEffect
{
	private int int_0;

	private int skillID;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private double phantramcong;

	private bool IsEffect = false;

	public DanMaiRuaEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = 1;
		phantramcong = ybx_PetSkill.P1;
		this.IsSendPic = IsSendPic;
		skillID = skilId;
	}

	public override void OnAttached(Living player)
	{
		Player player2 = player as Player;
		player2.BeforeMakeDamage += P_BeforeMakeDamage;
	}

	private void P_BeforeMakeDamage(Living nguoidanh, Living nguoibidanh, ref int damageAmount, ref int criticalAmount)
	{
		if (int_0 > 0 && damageAmount > 0)
		{
			damageAmount += Convert.ToInt32((double)damageAmount * phantramcong) / 100;
			criticalAmount = 1;
			int_0--;
		}
		else
		{
			Stop();
		}
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is DanMaiRuaEQ danMaiRuaEQ)
		{
			danMaiRuaEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
