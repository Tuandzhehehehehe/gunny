using System;
using System.ComponentModel;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects.Element.Passives;

public class PetAddDamageOnPlayerAboveOrBellowOfMe_Passive : BasePetEffect
{
	private int m_probability;

	private int damagePerPixel;

	private int pixels;

	private PlayerAboveOrBelow AboveOrBelow;

	public PetAddDamageOnPlayerAboveOrBellowOfMe_Passive(int probability, string elementID)
		: base(ePetEffectType.PetAddDamageOnPlayerAboveOrBellowOfMe_Passive, elementID)
	{
		m_probability = ((probability == -1) ? 10000 : probability);
		switch (elementID)
		{
		case "1809":
			damagePerPixel = 10;
			pixels = 100;
			AboveOrBelow = PlayerAboveOrBelow.BELLOW;
			break;
		case "1808":
			damagePerPixel = 8;
			pixels = 100;
			AboveOrBelow = PlayerAboveOrBelow.ABOVE;
			break;
		case "1807":
			damagePerPixel = 6;
			pixels = 100;
			AboveOrBelow = PlayerAboveOrBelow.ABOVE;
			break;
		case "1725":
			damagePerPixel = 30;
			pixels = 100;
			AboveOrBelow = PlayerAboveOrBelow.BELLOW;
			break;
		case "1724":
			damagePerPixel = 20;
			pixels = 100;
			AboveOrBelow = PlayerAboveOrBelow.ABOVE;
			break;
		case "1723":
			damagePerPixel = 10;
			pixels = 100;
			AboveOrBelow = PlayerAboveOrBelow.ABOVE;
			break;
		}
	}

	public override bool Start(Living living)
	{
		if (living.PetEffectList.GetOfType(ePetEffectType.PetAddDamageOnPlayerAboveOrBellowOfMe_Passive) is PetAddDamageOnPlayerAboveOrBellowOfMe_Passive petAddDamageOnPlayerAboveOrBellowOfMe_Passive)
		{
			petAddDamageOnPlayerAboveOrBellowOfMe_Passive.m_probability = ((m_probability > petAddDamageOnPlayerAboveOrBellowOfMe_Passive.m_probability) ? m_probability : petAddDamageOnPlayerAboveOrBellowOfMe_Passive.m_probability);
			return true;
		}
		return base.Start(living);
	}

	protected override void OnAttachedToPlayer(Player player)
	{
		player.OnMakeDamageEvent += player_OnMakeDamageEvent;
		player.BeginSelfTurn += player_BeginSelfTurn;
	}

	protected override void OnRemovedFromPlayer(Player player)
	{
		player.OnMakeDamageEvent -= player_OnMakeDamageEvent;
	}

	private void player_BeginSelfTurn(Living living)
	{
		living.Game.SendPetBuff(living, base.ElementInfo, isActive: true);
		living.BeginSelfTurn -= player_BeginSelfTurn;
	}

	private void player_OnMakeDamageEvent(Living target, Living source, ref int damageamount, ref int criticalamount)
	{
		int num = 0;
		if (AboveOrBelow == PlayerAboveOrBelow.ABOVE)
		{
			if (source.X < target.X)
			{
				int num2 = Math.Abs(target.Y - source.Y);
				num = damagePerPixel * num2 / pixels;
			}
		}
		else if (AboveOrBelow == PlayerAboveOrBelow.BELLOW && source.X > target.X)
		{
			int num3 = Math.Abs(target.Y - source.Y);
			num = damagePerPixel * num3 / pixels;
		}
		damageamount += damageamount * num / 100;
		criticalamount += criticalamount * num / 100;
	}

	static PetAddDamageOnPlayerAboveOrBellowOfMe_Passive()
	{
		LicenseManager.Validate(typeof(PetAddDamageOnPlayerAboveOrBellowOfMe_Passive));
	}
}
