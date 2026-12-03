using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class HienTeAcThanEQ : AbstractPetEffect
{
	private int int_0;

	private int int_1;

	public HienTeAcThanEQ(int count, int skilId, string elementID)
		: base(ePetEffectType.ContinueDamageEffect, elementID)
	{
		int_0 = count;
		switch (skilId)
		{
		case 202:
			int_1 = 30;
			break;
		case 201:
			int_1 = 20;
			break;
		}
	}

	private void method_0(Living living_0, Living living_1, ref int int_3, ref int int_4)
	{
		int_4 -= int_1 * int_4 / 100;
	}

	public override void OnAttached(Living player)
	{
		player.BeforeTakeDamage += method_0;
	}

	public override void OnRemoved(Living player)
	{
		player.BeforeTakeDamage -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) is HienTeAcThanEQ hienTeAcThanEQ)
		{
			hienTeAcThanEQ.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
