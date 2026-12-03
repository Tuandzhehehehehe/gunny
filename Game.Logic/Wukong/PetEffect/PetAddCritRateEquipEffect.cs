using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetAddCritRateEquipEffect : BasePetEffect
{
	private int m_count;

	private int m_currentId;

	private int m_delay;

	private int m_probability;

	private int m_type;

	public PetAddCritRateEquipEffect(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetAddCritRateEquipEffect, elementID)
	{
		m_count = count - 1;
		m_probability = ((probability == -1) ? 10000 : probability);
		m_type = type;
		m_delay = delay;
		m_currentId = skillId;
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
		if (rand.Next(10000) < m_probability && living.PetEffects.CurrentUseSkill == m_currentId)
		{
			living.Game.method_11(living, base.Info, bool_1: true, 0);
			new PetAddCritRateEquip(m_count, m_currentId, base.Info.ID.ToString()).Start(living);
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetAddCritRateEquipEffect) is PetAddCritRateEquipEffect petAddCritRateEquipEffect)
		{
			petAddCritRateEquipEffect.m_probability = ((m_probability > petAddCritRateEquipEffect.m_probability) ? m_probability : petAddCritRateEquipEffect.m_probability);
			return true;
		}
		return base.Start(living);
	}
}
