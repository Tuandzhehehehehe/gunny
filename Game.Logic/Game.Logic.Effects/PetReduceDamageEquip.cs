using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetReduceDamageEquip : AbstractPetEffect
{
	private int m_count;

	private int m_value;

	public PetReduceDamageEquip(int count, int skillId, string elementID)
		: base(ePetEffectType.PetReduceDamageEquip, elementID)
	{
		m_count = count;
		switch (skillId)
		{
		case 50:
		case 53:
			m_value = 100;
			break;
		case 52:
		case 55:
			m_value = 300;
			break;
		case 164:
			m_value = 250;
			break;
		case 165:
			m_value = 350;
			break;
		case 51:
		case 54:
		case 163:
			m_value = 200;
			break;
		}
	}

	public override void OnAttached(Living player)
	{
		player.BeforeTakeDamage += player_BeforeTakeDamage;
		player.BeginSelfTurn += player_SelfTurn;
	}

	public override void OnRemoved(Living player)
	{
		player.BeforeTakeDamage -= player_BeforeTakeDamage;
		player.BeginSelfTurn += player_SelfTurn;
	}

	private void player_BeforeTakeDamage(Living living, Living source, ref int damageAmount, ref int criticalAmount)
	{
		damageAmount -= m_value;
	}

	private void player_SelfTurn(Living living)
	{
		m_count--;
		if (m_count < 0)
		{
			Stop();
		}
		if (m_count < 0)
		{
			m_count = 0;
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetReduceDamageEquip) is PetReduceDamageEquip petReduceDamageEquip)
		{
			petReduceDamageEquip.m_count = m_count;
			return true;
		}
		return base.Start(living);
	}
}
