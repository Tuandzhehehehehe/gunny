using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class DauKhoTotCung : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double TocDoAdd = 0.0;

	private int BaseTocDo;

	private string elementID_;

	public DauKhoTotCung(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.DauKhoTotCung, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		if (!(elementID == "1657"))
		{
			if (elementID == "1658")
			{
				TocDoAdd = 0.8;
			}
		}
		else
		{
			TocDoAdd = 0.5;
		}
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) >= int_2 || living_0.PetEffects.CurrentUseSkill != int_4)
		{
			return;
		}
		foreach (Player allEnemyPlayer in living_0.Game.GetAllEnemyPlayers(living_0))
		{
			allEnemyPlayer.DauKho = true;
			allEnemyPlayer.PhanTramDauKho = TocDoAdd;
			allEnemyPlayer.Game.method_4(living_0, base.Info, bool_0: true);
			new DauKhoTotCungEQEffect(int_1, int_4, base.Info.ID.ToString()).Start(allEnemyPlayer);
		}
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.PlayerBuffSkillPet += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.PlayerBuffSkillPet -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.DauKhoTotCung) is DauKhoTotCung dauKhoTotCung)
		{
			dauKhoTotCung.int_2 = ((int_2 > dauKhoTotCung.int_2) ? int_2 : dauKhoTotCung.int_2);
			return true;
		}
		return base.Start(living);
	}
}
