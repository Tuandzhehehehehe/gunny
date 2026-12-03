using System;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class ThuLinhHon : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	private double phantramgiam;

	public ThuLinhHon(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.ThuLinhHon, elementID)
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
		phantramgiam = ybx_PetSkill.P1 / 10;
	}

	private void method_0(Living living_0, Living target, ref int dame, ref int crit)
	{
		int num = dame;
		int num2 = 0;
		for (int i = 0; i < target.TieuHoLyMaPhapDung; i++)
		{
			num2 += Convert.ToInt32(phantramgiam * (double)target.Blood / 100.0);
		}
		dame -= num2;
		living_0.Game.method_4(target, base.Info, bool_0: false);
		living_0.Game.method_4(target, base.Info, bool_0: true);
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeforeTakeDamage += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeforeTakeDamage -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ThuLinhHon) is ThuLinhHon thuLinhHon)
		{
			thuLinhHon.int_2 = ((int_2 > thuLinhHon.int_2) ? int_2 : thuLinhHon.int_2);
			return true;
		}
		return base.Start(living);
	}
}
