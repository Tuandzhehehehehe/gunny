using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_LongVang : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private int int_5;

	private int int_countdown;

	private bool isBuff;

	public Skill_LongVang(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetAddAttackEquipEffect, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		isBuff = false;
		int_countdown = 3;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.AfterKilledByLiving += Player_AfterKilledByLiving;
		player.BeginSelfTurn += Player_BeginSelfTurn1;
	}

	private void Player_BeginSelfTurn1(Living living)
	{
		if (!isBuff)
		{
			isBuff = true;
			living.Game.method_4(living, base.Info, bool_0: true);
		}
	}

	private void Player_AfterKilledByLiving(Living living, Living target, int damageAmount, int criticalAmount)
	{
		if (criticalAmount > 0 && int_countdown > 0)
		{
			double num = (double)living.MaxBlood * 0.05;
			living.SyncAtTime = true;
			living.AddBlood((int)num);
			living.SyncAtTime = false;
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.AfterKilledByLiving -= Player_AfterKilledByLiving;
		player.BeginSelfTurn -= Player_BeginSelfTurn1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_LongVang) is Skill_LongVang skill_LongVang)
		{
			skill_LongVang.int_2 = ((int_2 > skill_LongVang.int_2) ? int_2 : skill_LongVang.int_2);
			return true;
		}
		return base.Start(living);
	}
}
