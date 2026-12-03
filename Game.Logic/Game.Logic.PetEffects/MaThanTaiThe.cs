using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class MaThanTaiThe : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double TocDoAdd = 0.0;

	private int BaseTocDo;

	private string elementID_;

	public MaThanTaiThe(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.MaThanTaiThe, elementID)
	{
		int_1 = count - 1;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
	}

	private void method_0(Living living_0, Living target, int num1, int num2)
	{
		Player player = living_0 as Player;
		player.AddPetMP(2);
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.AfterKilledByLiving += method_0;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.AfterKilledByLiving -= method_0;
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.MaThanTaiThe) is MaThanTaiThe maThanTaiThe)
		{
			maThanTaiThe.int_2 = ((int_2 > maThanTaiThe.int_2) ? int_2 : maThanTaiThe.int_2);
			return true;
		}
		return base.Start(living);
	}
}
