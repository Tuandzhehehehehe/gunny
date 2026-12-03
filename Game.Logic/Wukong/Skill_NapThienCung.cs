using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_NapThienCung : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private int int_5;

	private int int_countdown;

	private bool isBuff;

	public Skill_NapThienCung(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetAddAttackEquipEffect, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		isBuff = false;
		int_countdown = 3;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += Player_PlayerBuffSkillPet;
	}

	private void Player_PlayerBuffSkillPet(Player player)
	{
		if (player.PetEffects.CurrentUseSkill != int_4)
		{
			return;
		}
		foreach (Player allTeamPlayer in player.Game.GetAllTeamPlayers(player))
		{
			double num = (double)allTeamPlayer.MaxBlood * 0.05;
			allTeamPlayer.SyncAtTime = true;
			allTeamPlayer.AddBlood((int)num);
			allTeamPlayer.SyncAtTime = false;
		}
		foreach (Player allEnemyPlayer in player.Game.GetAllEnemyPlayers(player))
		{
			double num2 = (double)allEnemyPlayer.MaxBlood * 0.2;
			allEnemyPlayer.SyncAtTime = true;
			allEnemyPlayer.ReducedBlood(-(int)num2);
			allEnemyPlayer.SyncAtTime = false;
		}
	}

	private void Player_BeginSelfTurn1(Living living)
	{
		if (!isBuff)
		{
			isBuff = true;
			living.Game.method_4(living, base.Info, bool_0: true);
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= Player_PlayerBuffSkillPet;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_NapThienCung) is Skill_NapThienCung skill_NapThienCung)
		{
			skill_NapThienCung.int_2 = ((int_2 > skill_NapThienCung.int_2) ? int_2 : skill_NapThienCung.int_2);
			return true;
		}
		return base.Start(living);
	}
}
