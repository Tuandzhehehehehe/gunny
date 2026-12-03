using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class PetSkipTurnEquipEffect : BasePetEffect
{
	private int gUmqaKukeP;

	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	public PetSkipTurnEquipEffect(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.PetSkipTurnEquipEffect, elementID)
	{
		int_1 = count;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		gUmqaKukeP = skillId;
	}

	private void method_0(Living living_0)
	{
		if (gUmqaKukeP == 498)
		{
			Player player = living_0 as Player;
			player.AddDander(10);
		}
		living_0.PetEffectTrigger = true;
		living_0.Game.method_4(living_0, base.Info, bool_0: true);
		new PetReduceDamageEquip(int_1, gUmqaKukeP, base.Info.ID.ToString()).Start(living_0);
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerSkipTurn += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerSkipTurn -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetSkipTurnEquipEffect) is PetSkipTurnEquipEffect petSkipTurnEquipEffect)
		{
			petSkipTurnEquipEffect.int_2 = ((int_2 > petSkipTurnEquipEffect.int_2) ? int_2 : petSkipTurnEquipEffect.int_2);
			return true;
		}
		return base.Start(living);
	}
}
