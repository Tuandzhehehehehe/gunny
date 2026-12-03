using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class DauKhoTotCungEQEffect : AbstractPetEffect
{
	private int int_0;

	private bool IsUse = false;

	public DauKhoTotCungEQEffect(int count, int skillId, string elementID)
		: base(ePetEffectType.DauKhoTotCungEQEffect, elementID)
	{
		int_0 = count;
	}

	private void method_0(Living living_0)
	{
		int_0--;
		if (int_0 < 0)
		{
			Player player = living_0 as Player;
			player.DauKho = false;
			player.PhanTramDauKho = 0.0;
			player.Game.method_4(living_0, base.Info, bool_0: false);
			Stop();
		}
	}

	public override void OnAttached(Living player)
	{
		player.BeginSelfTurn += method_0;
	}

	public override void OnRemoved(Living player)
	{
		player.BeginSelfTurn -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.DauKhoTotCungEQEffect) is DauKhoTotCungEQEffect dauKhoTotCungEQEffect)
		{
			dauKhoTotCungEQEffect.int_0 = int_0;
			return true;
		}
		return base.Start(living);
	}
}
