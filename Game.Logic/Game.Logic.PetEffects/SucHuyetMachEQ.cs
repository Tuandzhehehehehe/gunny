using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class SucHuyetMachEQ : AbstractPetEffect
{
	private int int_0;

	private bool bool_0 = false;

	private bool IsSendPic;

	private double chisocong;

	private double phantramcong;

	private bool IsEffect = false;

	private int dametru;

	public SucHuyetMachEQ(int count, int skilId, string elementID, bool IsSendPic, int dametru)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantramcong = ybx_PetSkill.P1;
		this.IsSendPic = IsSendPic;
		this.dametru = dametru;
	}

	private void method_1(Living player)
	{
		player.ReduceBlood(dametru);
		player.Game.method_4(player, base.Info, bool_0: false);
		Stop();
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
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is SucHuyetMachEQ sucHuyetMachEQ)
		{
			sucHuyetMachEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
