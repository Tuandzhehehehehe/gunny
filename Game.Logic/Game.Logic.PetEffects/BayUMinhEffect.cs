using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class BayUMinhEffect : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double TocDoAdd = 0.0;

	private int BaseTocDo;

	private string elementID_;

	private bool IsUse = false;

	public BayUMinhEffect(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.BayUMinhEffect, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		if (!(elementID == "1649"))
		{
			if (elementID == "1650")
			{
				TocDoAdd = 20.0;
			}
		}
		else
		{
			TocDoAdd = 15.0;
		}
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) < int_2 && living_0.PetEffects.CurrentUseSkill == int_4)
		{
			IsUse = true;
		}
	}

	private void method_1(Living living_0, Living target, int num1, int num2)
	{
		if (IsUse && target is Player)
		{
			target.PetEffectTrigger = true;
			target.Game.locksreen(target as Player, vaule: false);
			new BayUMinhEQEffect(int_1, int_4, base.Info.ID.ToString()).Start(target);
		}
	}

	private void method_3(Living living)
	{
		IsUse = false;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
		player.AfterKillingLiving += method_1;
		player.BeginSelfTurn += method_3;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
		player.AfterKillingLiving -= method_1;
		player.BeginSelfTurn -= method_3;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.BayUMinhEffect) is BayUMinhEffect bayUMinhEffect)
		{
			bayUMinhEffect.int_2 = ((int_2 > bayUMinhEffect.int_2) ? int_2 : bayUMinhEffect.int_2);
			return true;
		}
		return base.Start(living);
	}
}
