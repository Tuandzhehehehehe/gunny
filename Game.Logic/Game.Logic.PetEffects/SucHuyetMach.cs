using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class SucHuyetMach : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	private int phantramgiam;

	private int phantramtru;

	public SucHuyetMach(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.SucHuyetMach, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		this.IsSendPic = IsSendPic;
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skillId).FirstOrDefault();
		int_0 = ybx_PetSkill.P2;
		phantramgiam = ybx_PetSkill.P1;
		phantramtru = ybx_PetSkill.P2;
	}

	private void method_0(Living living_0, Living target, ref int dame, ref int crit)
	{
		int num = dame;
		int dametru = Convert.ToInt32(phantramtru * dame / 100);
		dame -= Convert.ToInt32(phantramgiam * dame / 100);
		new SucHuyetMachEQ(int_1, int_4, base.Info.ID.ToString(), IsSendPic, dametru).Start(living_0);
		living_0.Game.method_4(target, base.Info, bool_0: false);
		living_0.Game.method_4(target, base.Info, bool_0: true);
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.Game.method_11(player, base.Info, bool_1: true, 0);
		player.BeforeTakeDamage += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeforeTakeDamage -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.SucHuyetMach) is SucHuyetMach sucHuyetMach)
		{
			sucHuyetMach.int_2 = ((int_2 > sucHuyetMach.int_2) ? int_2 : sucHuyetMach.int_2);
			return true;
		}
		return base.Start(living);
	}
}
