using Game.Logic.Actions;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class MietThi : BasePetEffect
{
	private int int_0 = 0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private int int_4 = 0;

	private string elementID_;

	private bool IsSendPic;

	public MietThi(int count, int probability, int type, int skillId, int delay, string elementID, bool IsSendPic = true)
		: base(ePetEffectType.MietThi, elementID)
	{
		int_1 = 2;
		int_2 = ((probability == -1) ? 10000 : probability);
		int_0 = type;
		int_3 = delay;
		int_4 = skillId;
		elementID_ = elementID;
		this.IsSendPic = IsSendPic;
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.BeginSelfTurn += Player_BeginSelfTurn;
	}

	private void Player_BeginSelfTurn(Living living)
	{
		if (int_1 > 0)
		{
			int_1--;
		}
		else if ((living as Player).PetMP >= 50)
		{
			living.Game.AddAction(new LivingSayAction(living, "Kích hoạt Skill Miệt thị", 9, 0, 1000));
			new MietThiEQ(int_1, int_4, base.Info.ID.ToString(), IsSendPic).Start(living);
			int_1 = 2;
		}
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.MietThi) is MietThi mietThi)
		{
			mietThi.int_2 = ((int_2 > mietThi.int_2) ? int_2 : mietThi.int_2);
			return true;
		}
		return base.Start(living);
	}
}
