using Game.Logic.Effects;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetImunidadeAoGeloEffect : BasePetEffect
    {
        private int count;

        private int probability;

        private int skillid;

        public PetImunidadeAoGeloEffect(int count, int skillId, string elementID) :
            base(ePetEffectType.PetImunidadeAoGeloEffect, elementID)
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
            player.BeginNextTurn += removerGelo;
            player.BeginSelfTurn += beginSelfTurn;
        }

        private void removerGelo(Living living)
        {
            living.EffectList.StopEffect(typeof(IceFronzeEffect));
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= beginSelfTurn;
            player.BeginNextTurn -= removerGelo;
        }

        public override bool Start(Living living)
        {
            PetImunidadeAoGeloEffect petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetImunidadeAoGeloEffect) as PetImunidadeAoGeloEffect;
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