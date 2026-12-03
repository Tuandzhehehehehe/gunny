using System.Linq;
using Game.Logic.Phy.Object;
using Game.Server.Managers;
using SqlDataProvider.Model;

namespace Game.Logic.PetEffects;

public class BatLai : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private int p1;

	private int p2;

	private int p3;

	private int p4;

	private string elementID_;

	private bool IsSendPic;

	private int countTakeDame = 0;

	public BatLai(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.BatLai, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		this.IsSendPic = IsSendPic;
		Ybx_PetSkill ybx_PetSkill = SealPetMgrLogic._PetSkills.Where((Ybx_PetSkill p) => p.SkillID == skillId).FirstOrDefault();
		int_0 = 1;
		p1 = ybx_PetSkill.P1;
		p2 = ybx_PetSkill.P2;
		p3 = ybx_PetSkill.P3;
		p4 = ybx_PetSkill.P4;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginNextTurn += Player_BeginNextTurn;
		player.BeforeTakeDamage += Player_BeforeTakeDamage;
	}

	private void Player_BeginNextTurn(Living living)
	{
		if (living.BatLai_DaBaoVe)
		{
			living.BatLai_BaoVe = false;
		}
	}

	private void Player_BeforeTakeDamage(Living living, Living source, ref int damageAmount, ref int criticalAmount)
	{
		if (countTakeDame < p3)
		{
			int value = p1;
			if (p1 > p4)
			{
				value = p4;
			}
			Player player = living as Player;
			player.AddPetMP(value);
			int result = 0;
			int result2 = 0;
			int.TryParse((player.Defence * (double)p2 / 100.0).ToString(), out result);
			player.Defence += result;
			int.TryParse((player.BaseGuard * (double)p2 / 100.0).ToString(), out result2);
			player.Defence += result2;
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
	}

	public override bool Start(Living living)
	{
		bool result;
		if (living.PetEffectList.GetOfType(ePetEffectType.BatLai) is BatLai batLai)
		{
			batLai.int_2 = ((int_2 > batLai.int_2) ? int_2 : batLai.int_2);
			result = true;
		}
		else
		{
			result = base.Start(living);
		}
		if (int_4 == 851)
		{
			living.BatLai_BaoVe = true;
			living.BatLai_DaBaoVe = false;
		}
		return result;
	}
}
