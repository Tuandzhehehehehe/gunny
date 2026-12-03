namespace Game.Logic.Phy.Object;

public delegate void LivingMakeDamageEventHandle(Living source, Living target, ref int damageAmount, ref int criticalAmount);
