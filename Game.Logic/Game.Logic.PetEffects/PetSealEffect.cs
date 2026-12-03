using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetSealEffect : BasePetEffect
{
	private int int_0;

	private int _skilId;

	private string _elementID;

	public PetSealEffect(int count, int skilId, string elementID)
		: base(ePetEffectType.PetSealEffect, elementID)
	{
		int_0 = count;
		_skilId = skilId;
		_elementID = elementID;
	}

	private void method_0(Player living_0)
	{
		if (living_0.Game is PVPGame && living_0.PetEffects.CurrentUseSkill == _skilId)
		{
			new PetSealEffectEquip(2, _skilId, _elementID).Start(living_0);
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
		if (living.PetEffectList.GetOfType(ePetEffectType.PetSealEffect) is PetSealEffect petSealEffect)
		{
			petSealEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
