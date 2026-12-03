using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetAddCritRateEquip : AbstractPetEffect
{
	private int m_skillId;

	private int m_count;

	private int m_value;

	public PetAddCritRateEquip(int count, int skillId, string elementID)
		: base(ePetEffectType.PetAddCritRateEquip, elementID)
	{
		m_count = count;
		switch (skillId)
		{
		case 136:
			m_value = 30;
			break;
		case 150:
			m_value = 20;
			break;
		case 137:
		case 151:
			m_value = 50;
			m_skillId = skillId;
			if (m_skillId == 309)
			{
				m_value = 220;
			}
			break;
		}
	}

	public override void OnAttached(Living living)
	{
		if (m_skillId == 304)
		{
			(living as Player).PetEffects.CritRate += (int)((double)(living as Player).PetEffects.CritRate * 0.75);
			(living as Player).PetEffects.CriteAdd = 1;
		}
		else if (m_skillId == 309)
		{
			(living as Player).PetEffects.CritRate += (int)((double)(living as Player).PetEffects.CritRate * 0.25);
		}
		else
		{
			(living as Player).PetEffects.CritRate += 30;
		}
		living.BeginSelfTurn += player_BeginFitting;
	}

	public override void OnRemoved(Living living)
	{
		if (m_skillId == 304)
		{
			(living as Player).PetEffects.CritRate -= (int)((double)(living as Player).PetEffects.CritRate * 0.75);
			(living as Player).PetEffects.CriteAdd = 0;
		}
		else if (m_skillId == 309)
		{
			(living as Player).PetEffects.CritRate -= (int)((double)(living as Player).PetEffects.CritRate * 0.25);
		}
		else
		{
			(living as Player).PetEffects.CritRate -= m_value;
		}
		living.BeginSelfTurn -= player_BeginFitting;
	}

	private void player_BeginFitting(Living living)
	{
		m_count--;
		if (m_count < 0)
		{
			living.Game.method_11(living, base.Info, bool_1: false, 0);
			Stop();
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetAddCritRateEquip) is PetAddCritRateEquip petAddCritRateEquip)
		{
			petAddCritRateEquip.m_count = m_count;
			return true;
		}
		return base.Start(living);
	}
}
