using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetBlockUseTridenteEffect : BasePetEffect
    {
        private int count;

        private int probability;

        private int skillid;

        public PetBlockUseTridenteEffect(int count, int skillId, string elementID) :
            base(ePetEffectType.PetBlockUseTridenteEffect, elementID)
        {
            this.count = count;
            this.probability = ((probability == -1) ? 10000 : probability);
            skillid = skillId;
        }

        private void beginSelfTurn(Living living_0)
        {
            count--;
            if (ElementInfo.Pic != -1)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, false);
            }

            if (count < 0)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, false);
                Stop();
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeginSelfTurn += beginSelfTurn;
            //player.lockProp(10003);
            //player.Prop.Remove(10003);
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= beginSelfTurn;
            //player.unlockProp(10003);
        }

        public override bool Start(Living living)
        {
            PetBlockUseTridenteEffect petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetBlockUseTridenteEffect) as PetBlockUseTridenteEffect;
            bool result;
            if (petAddDamageEquip != null)
            {
                petAddDamageEquip.probability =
                    ((probability > petAddDamageEquip.probability) ? probability : petAddDamageEquip.probability);
                result = true;
            }
            else
            {
                result = base.Start(living);
            }

            return result;
        }
    }
}