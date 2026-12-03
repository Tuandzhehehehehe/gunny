using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetAddDamageEquip_WK : AbstractPetEffect
{
	private int m_count;

	public PetAddDamageEquip_WK(int count, int skillId, string elementID)
		: base(ePetEffectType.PetAddDamageEquip, elementID)
	{
		m_count = count;
	}

	public override void OnAttached(Living player)
	{
		player.BeginSelfTurn += player_SelfTurn;
	}

	public override void OnRemoved(Living player)
	{
		player.BeginSelfTurn -= player_SelfTurn;
	}

	private void player_SelfTurn(Living living)
	{
		m_count--;
		if (m_count < 0)
		{
			(living as Player).BaseDamage -= living.PetEffects.AddDameValue;
			living.PetEffects.AddDameValue = 0;
			living.Game.method_11(living, base.Info, bool_1: false, 0);
			Stop();
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetAddDamageEquip) is PetAddDamageEquip_WK petAddDamageEquip)
		{
			petAddDamageEquip.m_count = m_count;
			return true;
		}
		return base.Start(living);
	}
}
