using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetAddMagicAttackEquipEffect : BasePetEffect
    {
        private int probability;

        private int skillId;

        private int magicAttack;
        private int count;

        public PetAddMagicAttackEquipEffect(int count, int magicAttack, int skillId, int probability, string elementID) : base(ePetEffectType.PetAddAttackEquipEffect, elementID)
        {
            this.probability = ((probability == -1) ? 10000 : probability);
            this.skillId = skillId;
            this.count = count;
            this.magicAttack = magicAttack;
        }

        private void method_0(Living living_0)
        {
            count--;
            if (ElementInfo.Pic != -1)
            {
                living_0.Game.sendShowPicSkil(living_0, ElementInfo, false);
            }
            if (count < 0)
            {
                living_0.Game.sendShowPicSkil(living_0, ElementInfo, false);
                living_0.MagicAttack -= magicAttack;
                Stop();
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.MagicAttack += magicAttack;
            player.BeginSelfTurn += method_0;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= method_0;
        }

        public override bool Start(Living living)
        {
            PetAddMagicAttackEquipEffect petAddMagicAttackEquipEffect = living.PetEffectList.GetOfType(ePetEffectType.PetAddMagicAttackEquipEffect) as PetAddMagicAttackEquipEffect;
            bool result;
            if (petAddMagicAttackEquipEffect != null)
            {
                petAddMagicAttackEquipEffect.probability = ((probability > petAddMagicAttackEquipEffect.probability) ? probability : petAddMagicAttackEquipEffect.probability);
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
