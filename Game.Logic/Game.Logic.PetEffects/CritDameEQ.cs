using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class CritDameEQ : AbstractPetEffect
{
	private int int_0;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private double phantramcong;

	private bool IsEffect = false;

	public CritDameEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantramcong = ybx_PetSkill.P1;
		this.IsSendPic = IsSendPic;
	}

	private void method_0(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
	{
		int_6++;
	}

	private void method_1(Living player)
	{
		Stop();
	}

	public override void OnAttached(Living player)
	{
		Player player2 = player as Player;
		player2.BeforeTakeDamage += method_0;
		player2.BeginSelfTurn += method_1;
	}

	public override void OnRemoved(Living player)
	{
		Player player2 = player as Player;
		player2.BeforeTakeDamage -= method_0;
		player2.BeginSelfTurn -= method_1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is CritDameEQ critDameEQ)
		{
			critDameEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
