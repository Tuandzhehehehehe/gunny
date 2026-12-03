using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class DoiCanhAcMaEffect : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double DameAdd = 0.0;

	private string elementID_;

	public DoiCanhAcMaEffect(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.DoiCanhAcMaEffect, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		switch (elementID)
		{
		case "1647":
			DameAdd = 0.8;
			break;
		case "1646":
			DameAdd = 0.5;
			break;
		case "1645":
			DameAdd = 0.2;
			break;
		}
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) < int_2 && living_0.PetEffects.CurrentUseSkill == int_4)
		{
			living_0.PetEffectTrigger = true;
			living_0.Game.method_4(living_0, base.Info, bool_0: true);
			living_0.PetEffects.AddDameValue = Convert.ToInt32(living_0.BaseDamage * DameAdd);
			living_0.BaseDamage += living_0.PetEffects.AddDameValue;
			new DoiCanhAcMaEQEffect(int_1, int_4, elementID_).Start(living_0);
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
		if (living.PetEffectList.GetOfType(ePetEffectType.DoiCanhAcMaEffect) is DoiCanhAcMaEffect doiCanhAcMaEffect)
		{
			doiCanhAcMaEffect.int_2 = ((int_2 > doiCanhAcMaEffect.int_2) ? int_2 : doiCanhAcMaEffect.int_2);
			return true;
		}
		return base.Start(living);
	}
}
