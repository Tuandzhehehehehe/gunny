using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetAddDamageEquipEffect_WK : BasePetEffect
{
	private int m_count;

	private int m_currentId;

	private int m_delay;

	private int m_probability;

	private int m_type;

	private int m_value;

	public PetAddDamageEquipEffect_WK(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetAddDamageEquipEffect, elementID)
	{
		m_count = count - 1;
		m_probability = ((probability == -1) ? 10000 : probability);
		m_type = type;
		m_delay = delay;
		m_currentId = skillId;
		switch (skillId)
		{
		case 106:
			m_value = 50;
			break;
		case 137:
			m_value = 150;
			break;
		case 160:
			m_value = 45;
			break;
		case 161:
			m_value = 75;
			break;
		case 162:
			m_value = 115;
			break;
		case 296:
			m_value = 800;
			m_count = 999;
			break;
		case 131:
			m_value = 300;
			m_count = 999;
			break;
		case 130:
			m_value = 150;
			m_count = 999;
			break;
		case 107:
		case 136:
			m_value = 100;
			break;
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += player_AfterKilledByLiving;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= player_AfterKilledByLiving;
	}

	private void player_AfterKilledByLiving(Living living)
	{
		if (rand.Next(10000) < m_probability && living.PetEffects.CurrentUseSkill == m_currentId && living.PetEffects.AddDameValue < m_value)
		{
			living.PetEffectTrigger = true;
			(living as Player).BaseDamage += m_value;
			living.PetEffects.AddDameValue = m_value;
			living.Game.method_11(living, base.Info, bool_1: true, 0);
			new PetAddDamageEquip_WK(m_count, m_currentId, base.Info.ID.ToString()).Start(living);
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetAddDamageEquipEffect) is PetAddDamageEquipEffect_WK petAddDamageEquipEffect)
		{
			petAddDamageEquipEffect.m_probability = ((m_probability > petAddDamageEquipEffect.m_probability) ? m_probability : petAddDamageEquipEffect.m_probability);
			return true;
		}
		return base.Start(living);
	}
}
