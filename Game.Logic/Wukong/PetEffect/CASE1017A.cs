using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class CASE1017A : BasePetEffect
{
	private int m_type = 0;

	private int m_count = 0;

	private int m_probability = 0;

	private int m_delay = 0;

	private int m_coldDown = 0;

	private int m_currentId;

	private int m_added = 0;

	public CASE1017A(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.CASE1017A, elementID)
	{
		m_count = count;
		m_coldDown = count;
		m_probability = ((probability == -1) ? 10000 : probability);
		m_type = type;
		m_delay = delay;
		m_currentId = skillId;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.CASE1017A) is CASE1017A cASE1017A)
		{
			cASE1017A.m_probability = ((m_probability > cASE1017A.m_probability) ? m_probability : cASE1017A.m_probability);
			return true;
		}
		return base.Start(living);
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginSelfTurn += Player_BeginSelfTurn;
		player.Game.SendPlayerPicture(player, 23, state: true);
		player.PlayerClearBuffSkillPet += Player_PlayerClearBuffSkillPet;
		player.SyncAtTime = true;
		player.SpeedMultX(0);
		player.SyncAtTime = false;
	}

	private void Player_PlayerClearBuffSkillPet(Player player)
	{
		Stop();
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.SyncAtTime = true;
		player.SpeedMultX(3);
		player.SyncAtTime = false;
		player.BeginSelfTurn -= Player_BeginSelfTurn;
		player.Game.SendPlayerPicture(player, 23, state: false);
	}

	private void Player_BeginSelfTurn(Living living)
	{
		m_count--;
		if (m_count < 0)
		{
			Stop();
		}
	}
}
