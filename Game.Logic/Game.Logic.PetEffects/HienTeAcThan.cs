using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class HienTeAcThan : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double BaseDame = 0.0;

	private double TocDoAdd = 0.0;

	private int BaseTocDo;

	private bool IsUse = false;

	private bool IsSet = false;

	private string elementID_;

	public HienTeAcThan(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.HienTeAcThan, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		if (!(elementID == "1659"))
		{
			if (elementID == "1660")
			{
				TocDoAdd = 0.03;
			}
		}
		else
		{
			TocDoAdd = 0.01;
		}
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) < int_2 && living_0.PetEffects.CurrentUseSkill == int_4)
		{
			IsUse = true;
		}
	}

	private void method_1(Living living)
	{
		IsUse = false;
		living.HienTeHacAm = false;
		if (!IsSet)
		{
			IsSet = true;
			BaseDame = living.BaseDamage;
		}
		else
		{
			living.BaseDamage = BaseDame;
		}
	}

	private void method_2(Player living1)
	{
		if (IsUse)
		{
			living1.HienTeHacAm = true;
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
		player.BeginSelfTurn += method_1;
		player.BeforePlayerShoot += method_2;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= method_0;
		player.BeginSelfTurn -= method_1;
		player.BeforePlayerShoot -= method_2;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.HienTeAcThan) is HienTeAcThan hienTeAcThan)
		{
			hienTeAcThan.int_2 = ((int_2 > hienTeAcThan.int_2) ? int_2 : hienTeAcThan.int_2);
			return true;
		}
		return base.Start(living);
	}
}
