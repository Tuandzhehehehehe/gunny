using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_BanDao : BasePetEffect
{
	private double m_added = 0.0;

	private bool is_buff = false;

	private int m_count;

	private int m_currentId;

	private int m_delay;

	private int m_probability;

	private int m_type;

	private int m_value;

	public Skill_BanDao(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.Skill_BanDao, elementID)
	{
		m_count = count;
		m_probability = ((probability == -1) ? 10000 : probability);
		m_type = type;
		m_delay = delay;
		m_currentId = skillId;
		is_buff = false;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += player_AfterBuffSkill;
		player.BeginSelfTurn += Player_BeginSelfTurn;
		player.BeforePlayerShoot += Player_BeforePlayerShoot;
	}

	private void Player_BeforePlayerShoot(Player player)
	{
		if (is_buff)
		{
			if (m_currentId == 309)
			{
				m_added = player.BaseDamage * 1.2;
			}
			else
			{
				m_added = player.BaseDamage * 0.8;
			}
			player.BaseDamage += m_added;
		}
	}

	private void Player_BeginSelfTurn(Living living)
	{
		if (is_buff)
		{
			is_buff = false;
			living.BaseDamage -= m_added;
			m_added = 0.0;
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= player_AfterBuffSkill;
		player.BeginSelfTurn -= Player_BeginSelfTurn;
		player.BeforePlayerShoot -= Player_BeforePlayerShoot;
	}

	private void player_AfterBuffSkill(Living living)
	{
		if (rand.Next(10000) < m_probability && living.PetEffects.CurrentUseSkill == m_currentId)
		{
			is_buff = true;
			int num;
			int count;
			if (m_currentId == 309)
			{
				num = 25000;
				count = 3;
			}
			else
			{
				num = 20000;
				count = 2;
			}
			if (rand.Next(100000) < num)
			{
				new PetAddCritRateEquip(count, m_currentId, base.Info.ID.ToString()).Start(living);
			}
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_BanDao) is Skill_BanDao skill_BanDao)
		{
			skill_BanDao.m_probability = ((m_probability > skill_BanDao.m_probability) ? m_probability : skill_BanDao.m_probability);
			return true;
		}
		return base.Start(living);
	}
}
