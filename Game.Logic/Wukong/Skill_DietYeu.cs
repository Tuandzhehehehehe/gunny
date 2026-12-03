using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class Skill_DietYeu : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private int int_5;

	private bool isBuff;

	public Skill_DietYeu(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetAddAttackEquipEffect, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		isBuff = false;
	}

	private void Player_BeginSelfTurn(Living living)
	{
		if (isBuff)
		{
			return;
		}
		isBuff = true;
		foreach (Player allTeamPlayer in living.Game.GetAllTeamPlayers(living))
		{
			if (!allTeamPlayer.IsBuffDietYeu)
			{
				allTeamPlayer.IsBuffDietYeu = true;
				allTeamPlayer.Agility += allTeamPlayer.Agility * 0.15;
				allTeamPlayer.Lucky += allTeamPlayer.Lucky * 0.3;
				allTeamPlayer.BaseDamage += allTeamPlayer.BaseDamage * 0.3;
				allTeamPlayer.Game.method_4(allTeamPlayer, base.Info, bool_0: true);
			}
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginSelfTurn += Player_BeginSelfTurn;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.BeginSelfTurn -= Player_BeginSelfTurn;
		if (!isBuff)
		{
			return;
		}
		foreach (Player allTeamPlayer in player.Game.GetAllTeamPlayers(player))
		{
			allTeamPlayer.IsBuffDietYeu = false;
			allTeamPlayer.Agility -= allTeamPlayer.Agility * 0.15;
			allTeamPlayer.Lucky -= allTeamPlayer.Lucky * 0.3;
			allTeamPlayer.BaseDamage -= allTeamPlayer.BaseDamage * 0.3;
			allTeamPlayer.Game.method_4(allTeamPlayer, base.Info, bool_0: false);
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.Skill_DietYeu) is Skill_DietYeu skill_DietYeu)
		{
			skill_DietYeu.int_2 = ((int_2 > skill_DietYeu.int_2) ? int_2 : skill_DietYeu.int_2);
			return true;
		}
		return base.Start(living);
	}
}
