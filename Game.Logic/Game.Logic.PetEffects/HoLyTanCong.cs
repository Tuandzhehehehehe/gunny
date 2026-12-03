using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class HoLyTanCong : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	public HoLyTanCong(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.HoLyTanCong, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		this.IsSendPic = IsSendPic;
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) < int_2 && living_0.PetEffects.CurrentUseSkill == int_4)
		{
			new HoLyTanCongEQ(int_1, int_4, base.Info.ID.ToString(), IsSendPic).Start(living_0);
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.Game.SendPetBuff(player, base.Info, isActive: true);
		player.PlayerBuffSkillPet += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.HoLyTanCong) is HoLyTanCong hoLyTanCong)
		{
			hoLyTanCong.int_2 = ((int_2 > hoLyTanCong.int_2) ? int_2 : hoLyTanCong.int_2);
			return true;
		}
		return base.Start(living);
	}
}
