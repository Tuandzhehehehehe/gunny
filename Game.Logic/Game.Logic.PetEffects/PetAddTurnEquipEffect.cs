using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetAddTurnEquipEffect : BasePetEffect
{
	private int int_0;

	private int theluc;

	private int _skilId;

	public PetAddTurnEquipEffect(int count, int skilId, string elementID)
		: base(ePetEffectType.PetAddTurnEquipEffect, elementID)
	{
		int_0 = count;
		_skilId = skilId;
		if (skilId - 449 > 1)
		{
			if (skilId - 470 <= 1)
			{
				theluc = 80;
				return;
			}
			if (skilId != 499)
			{
				return;
			}
		}
		theluc = 120;
	}

	private void method_0(Player living_0)
	{
		if (living_0.PetEffects.CurrentUseSkill == _skilId)
		{
			living_0.ReduceDander(50);
			new AddTurnEffect(int_0, _skilId, base.Info.ID.ToString()).Start(living_0);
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
		if (living.PetEffectList.GetOfType(ePetEffectType.PetAddTurnEquipEffect) is PetAddTurnEquipEffect petAddTurnEquipEffect)
		{
			petAddTurnEquipEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
