using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_DauThangPhat : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private int int_5;

	private bool isBuff;

	private int countAdd;

	public Skill_DauThangPhat(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetAddAttackEquipEffect, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		isBuff = false;
		countAdd = 0;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerUserPropItem += Player_PlayerUserPropItem;
		player.BeginSelfTurn += Player_BeginSelfTurn;
	}

	private void Player_BeginSelfTurn(Living living)
	{
		countAdd = 0;
		if (!isBuff)
		{
			isBuff = true;
			living.Game.method_4(living, base.Info, bool_0: true);
		}
	}

	private void Player_PlayerUserPropItem(Player player)
	{
		if (int_4 == 315)
		{
			player.AddPetMP(1);
			player.AddDander(2);
		}
		else if (countAdd < 5)
		{
			countAdd++;
			player.AddPetMP(1);
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerUserPropItem -= Player_PlayerUserPropItem;
		player.BeginSelfTurn -= Player_BeginSelfTurn;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_DauThangPhat) is Skill_DauThangPhat skill_DauThangPhat)
		{
			skill_DauThangPhat.int_2 = ((int_2 > skill_DauThangPhat.int_2) ? int_2 : skill_DauThangPhat.int_2);
			return true;
		}
		return base.Start(living);
	}
}
