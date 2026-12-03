
using Game.Logic.PetEffects;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetHoaKhuyen
{
    public class PetChangeDamageWind : AbstractPetEffect
    {
        private int m_added;

        public PetChangeDamageWind(int skillId, string elementID)
          : base(ePetEffectType.PetChangeDamageWind, elementID)
        {
            switch (skillId)
            {
                case 572:
                    this.m_added = 15;
                    break;
                case 573:
                    this.m_added = 30;
                    break;
                case 623:
                    this.m_added = 5;
                    break;
                case 624:
                    this.m_added = 10;
                    break;
            }
        }

        public override bool Start(Living living) => living.PetEffectList.GetOfType(ePetEffectType.PetChangeDamageWind) is PetChangeDamageWind || base.Start(living);

        public override void OnAttached(Living living)
        {
            living.BeginNextTurn += new LivingEventHandle(this.player_BeginNextTurn);
            living.OnMakeDamageEvent += new LivingTakedDamageEventHandle(this.player_OnMakeDamageEvent);
        }

        private void player_BeginNextTurn(Living living)
        {
            living.Game.sendShowPicSkil(living, this.ElementInfo, true);
            living.BeginNextTurn -= new LivingEventHandle(this.player_BeginNextTurn);
        }

        private void player_OnMakeDamageEvent(
          Living living,
          Living target,
          ref int damageAmount,
          ref int criticalAmount)
        {
            float wind = living.Game.Wind;
            int num1 = living.X > target.X ? 1 : -1;
            if ((double)wind > 0.0 && num1 < 0)
                this.m_added = 10;
            else if ((double)wind < 0.0 && num1 > 0)
                this.m_added = 10;
            float num2 = (float)((double)wind * (double)this.m_added / 100.0) * (float)num1;
            damageAmount = (int)((double)damageAmount * (1.0 + (double)num2));
            criticalAmount = (int)((double)criticalAmount * (1.0 + (double)num2));
        }

        public override void OnRemoved(Living living) => living.OnMakeDamageEvent -= new LivingTakedDamageEventHandle(this.player_OnMakeDamageEvent);
    }
}
