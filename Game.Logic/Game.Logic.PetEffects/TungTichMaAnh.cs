using System;
using System.Threading;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects;

public class TungTichMaAnh : BasePetEffect
{
	private int int_0;

	private int int_1;

	private int int_2;

	private int int_3;

	private int int_4;

	private double TocDoAdd = 0.0;

	private int BaseTocDo;

	private string elementID_;

	public TungTichMaAnh(int count, int probability, int type, int skillId, int delay, string elementID)
		: base(ePetEffectType.TungTichMaAnh, elementID)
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
				TocDoAdd = 80.0;
			}
		}
		else
		{
			TocDoAdd = 50.0;
		}
	}

	private void method_0(Living living_0)
	{
		if (rand.Next(10000) >= int_2 || living_0.PetEffects.CurrentUseSkill != int_4)
		{
			return;
		}
		foreach (Player allFightPlayer in living_0.Game.GetAllFightPlayers())
		{
			allFightPlayer.FlyTo(allFightPlayer.X, 1, "fly", 0, "", 20);
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			SetPoint(living_0);
		});
		thread.Start();
	}

	private void SetPoint(Living living_0)
	{
		Thread.Sleep(2000);
		foreach (Player allFightPlayer in living_0.Game.GetAllFightPlayers())
		{
			string[] array = allFightPlayer.Game.Map.Info.PosX.Split('|');
			string[] array2 = array[rand.Next(0, array.Length - 1)].Split(',');
			allFightPlayer.SetXY(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]));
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
		if (living.PetEffectList.GetOfType(ePetEffectType.TungTichMaAnh) is TungTichMaAnh tungTichMaAnh)
		{
			tungTichMaAnh.int_2 = ((int_2 > tungTichMaAnh.int_2) ? int_2 : tungTichMaAnh.int_2);
			return true;
		}
		return base.Start(living);
	}
}
