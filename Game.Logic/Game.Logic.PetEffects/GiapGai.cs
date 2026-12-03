using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class GiapGai : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	public GiapGai(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.GiapGai, elementID)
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
			new GiapGaiEQ(int_1, int_4, base.Info.ID.ToString(), IsSendPic).Start(living_0);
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
		bool result;
		if (living.PetEffectList.GetOfType(ePetEffectType.GiapGai) is GiapGai giapGai)
		{
			giapGai.int_2 = ((int_2 > giapGai.int_2) ? int_2 : giapGai.int_2);
			result = true;
		}
		else
		{
			result = base.Start(living);
		}
		if (int_4 == 847)
		{
			living.ThucGiapGai = true;
		}
		return result;
	}
}
