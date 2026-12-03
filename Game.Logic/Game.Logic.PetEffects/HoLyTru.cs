using System.Collections.Generic;
using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class HoLyTru : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	private int phantram;

	private int solananthan = 0;

	public HoLyTru(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.HoLyTru, elementID)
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
		phantram = ybx_PetSkill.P1;
		solananthan = ybx_PetSkill.P4;
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) >= int_2 || living_0.PetEffects.CurrentUseSkill != int_4)
		{
			return;
		}
		List<Player> list = living_0.Game.FindAllEnemyAnHoLy(living_0);
		int num = 0;
		foreach (Player item in list)
		{
			num += item.levelAnHoly;
			item.AnHoLy = false;
			item.levelAnHoly = 0;
		}
		switch (num)
		{
		case 3:
			new HoLyHidenEffectEquip(solananthan, int_4, base.Info.ID.ToString()).Start(living_0);
			break;
		case 4:
			new HoLyTruTanCongEQ(1, int_4, base.Info.ID.ToString(), IsSendPic: true).Start(living_0);
			break;
		case 5:
			new AddTurnEffect(1, int_4, base.Info.ID.ToString()).Start(living_0);
			break;
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.HoLyTru) is HoLyTru hoLyTru)
		{
			hoLyTru.int_2 = ((int_2 > hoLyTru.int_2) ? int_2 : hoLyTru.int_2);
			return true;
		}
		return base.Start(living);
	}
}
