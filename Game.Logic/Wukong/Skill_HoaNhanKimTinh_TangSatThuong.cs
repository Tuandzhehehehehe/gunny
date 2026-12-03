using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_HoaNhanKimTinh_TangSatThuong : BasePetEffect
{
	private int m_count;

	private int m_currentId;

	private int m_delay;

	private int m_probability;

	private int m_type;

	private int m_value;

	public Skill_HoaNhanKimTinh_TangSatThuong(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.Skill_HoaNhanKimTinh_TangSatThuong, elementID)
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
		if (rand.Next(10000) < m_probability && living.PetEffects.CurrentUseSkill == m_currentId && (living.Game.RoomType == eRoomType.Match || living.Game.RoomType == eRoomType.Freedom))
		{
			int num = 30;
			if (m_currentId != 312)
			{
				num = 20;
			}
			living.BaseDamage += num;
			living.PetEffects.AddDameValue = num;
			new PetAddDamageEquip_WK(2, m_currentId, base.Info.ID.ToString()).Start(living);
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_HoaNhanKimTinh_TangSatThuong) is Skill_HoaNhanKimTinh_TangSatThuong skill_HoaNhanKimTinh_TangSatThuong)
		{
			skill_HoaNhanKimTinh_TangSatThuong.m_probability = ((m_probability > skill_HoaNhanKimTinh_TangSatThuong.m_probability) ? m_probability : skill_HoaNhanKimTinh_TangSatThuong.m_probability);
			return true;
		}
		return base.Start(living);
	}
}
