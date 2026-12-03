using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class MietThiEQ : AbstractPetEffect
{
	private int int_0;

	private int skillID;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private int phantramcong;

	private int phantramcong2;

	private bool IsEffect = false;

	public MietThiEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = 2;
		phantramcong = ybx_PetSkill.P1;
		phantramcong2 = ybx_PetSkill.P2;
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
			if (IsSendPic)
			{
				living.Game.method_4(living, base.Info, bool_0: false);
				living.Game.method_4(living, base.Info, bool_0: true);
			}
			int_0--;
		}
		else
		{
			living.MietThi = false;
			living.MietThi_PhanTram = 0;
			living.MietThi_HP = 0;
			living.Game.method_4(living, base.Info, bool_0: false);
			Stop();
		}
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
	}

	public override bool Start(Living living)
	{
		bool result;
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is MietThiEQ mietThiEQ)
		{
			mietThiEQ.int_0 = int_0;
			result = true;
		}
		else
		{
			result = base.Start(living);
		}
		if (!living.MietThi)
		{
			living.MietThi = true;
			living.MietThi_PhanTram = phantramcong;
			living.MietThi_HP = phantramcong2;
		}
		return result;
	}
}
