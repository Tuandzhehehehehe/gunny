using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_BatDong : BasePetEffect
{
	private int m_count;

	private int m_currentId;

	private int m_delay;

	private int m_probability;

	private int m_type;

	private int m_value;

	public Skill_BatDong(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.Skill_BatDong, elementID)
	{
		m_count = count;
		m_probability = ((probability == -1) ? 10000 : probability);
		m_type = type;
		m_delay = delay;
		m_currentId = skillId;
		if (skillId == 310)
		{
			m_value = 20;
		}
		else
		{
			m_value = 10;
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += player_AfterBuffSkill;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.Game.method_11(player, base.Info, bool_1: false, 0);
		player.PlayerBuffSkillPet -= player_AfterBuffSkill;
	}

	private void player_AfterBuffSkill(Living living)
	{
		if (rand.Next(10000) >= m_probability || living.PetEffects.CurrentUseSkill != m_currentId)
		{
			return;
		}
		foreach (Player allEnemyPlayer in living.Game.GetAllEnemyPlayers(living))
		{
			allEnemyPlayer.Game.method_11(living, base.Info, bool_1: true, 0);
			allEnemyPlayer.RemovePetMP(m_value);
			allEnemyPlayer.AddPetEffect(new CASE1017A(1, m_probability, m_type, m_currentId, m_delay, base.Info.ID.ToString()), 0);
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_BatDong) is Skill_BatDong skill_BatDong)
		{
			skill_BatDong.m_probability = ((m_probability > skill_BatDong.m_probability) ? m_probability : skill_BatDong.m_probability);
			return true;
		}
		return base.Start(living);
	}
}
