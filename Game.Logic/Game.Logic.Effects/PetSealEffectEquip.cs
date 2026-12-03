using Game.Logic.Effects;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetSealEffectEquip : AbstractPetEffect
{
	private int int_0;

	private int _skilId;

	public PetSealEffectEquip(int count, int skilId, string elementID)
		: base(ePetEffectType.PetSealEffectEquip, elementID)
	{
		int_0 = count;
		_skilId = skilId;
	}

	private void method_0(Living living_0, Living living_1, int int_2, int int_3)
	{
		living_1.AddEffect(new SealEffect(2), 0);
		Stop();
	}

	public override void OnAttached(Living player)
	{
		(player as Player).AfterKillingLiving += method_0;
	}

	public override void OnRemoved(Living player)
	{
		(player as Player).AfterKillingLiving -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetSealEffectEquip) is PetSealEffectEquip petSealEffectEquip)
		{
			petSealEffectEquip.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
