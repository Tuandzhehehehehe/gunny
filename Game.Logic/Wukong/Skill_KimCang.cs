using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_KimCang : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private int int_5;

	private int int_countdown;

	private bool isBuff;

	public Skill_KimCang(int count, int probability, int type, int skillId, int delay, string elementID)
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
		player.BeforeTakeDamage += Player_BeforeTakeDamage;
		player.BeginSelfTurn += Player_BeginSelfTurn1;
	}

	private void Player_BeforeTakeDamage(Living living, Living source, ref int damageAmount, ref int criticalAmount)
	{
		if (damageAmount > 0)
		{
			Random random = new Random();
			double num = (double)damageAmount * 0.3;
			double num2 = (double)criticalAmount * 0.3;
			damageAmount -= (int)num;
			criticalAmount -= (int)num2;
			if (criticalAmount < 0)
			{
				criticalAmount = 0;
			}
			if (random.Next(100000) < 50000 && !living.IsNoHole)
			{
				new PetNoHoleEffect(1, base.Info.ID.ToString()).Start(living);
			}
		}
	}

	private void Player_BeginSelfTurn1(Living living)
	{
		if (!isBuff)
		{
			isBuff = true;
			living.Game.method_4(living, base.Info, bool_0: true);
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeforeTakeDamage -= Player_BeforeTakeDamage;
		player.BeginSelfTurn -= Player_BeginSelfTurn1;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_KimCang) is Skill_KimCang skill_KimCang)
		{
			skill_KimCang.int_2 = ((int_2 > skill_KimCang.int_2) ? int_2 : skill_KimCang.int_2);
			return true;
		}
		return base.Start(living);
	}
}
