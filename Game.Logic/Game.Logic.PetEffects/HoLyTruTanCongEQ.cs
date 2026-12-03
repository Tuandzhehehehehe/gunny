using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class HoLyTruTanCongEQ : AbstractPetEffect
{
	private int count;

	private bool bool_0 = false;

	private bool IsSendPic;

	private int chisocong;

	private double phantramcong;

	private bool IsEffect = false;

	public HoLyTruTanCongEQ(int count, int skilId, string elementID, bool IsSendPic)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skilId).FirstOrDefault();
		this.count = ybx_PetSkill.P3;
		phantramcong = ybx_PetSkill.P2;
		this.IsSendPic = IsSendPic;
	}

	private void method_0(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
	{
		if (!IsEffect)
		{
			IsEffect = true;
			nguoidanh.BaseDamage = nguoidanh.FistBaseDamage;
			nguoidanh.BaseDamage += chisocong;
		}
	}

	private void method_1(Living player)
	{
		player.BaseDamage = player.FistBaseDamage;
		IsEffect = false;
		player.Game.SendPetBuff(player, base.Info, isActive: true);
		if (count <= 0)
		{
			Stop();
			player.Game.SendPetBuff(player, base.Info, isActive: false);
		}
		count--;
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
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is HoLyTruTanCongEQ hoLyTruTanCongEQ)
		{
			hoLyTruTanCongEQ.count = count;
			return true;
		}
		return base.Start(living);
	}
}
