using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetAddDamageEquipEffect : BasePetEffect
    {
        private int int_0;
        private int danoAdicionado;

        public PetAddDamageEquipEffect(int count, int skillId, int dano, string elementID) : base(ePetEffectType.PetAddDamageEquipEffect,
            elementID)
        {
            int_0 = count;
            danoAdicionado = dano;
        }

        private void method_0(Living player)
        {
            int_0--;
            if (ElementInfo.Pic != -1)
            {
                player.Game.sendShowPicSkil(player, ElementInfo, false);
            }
            if (int_0 < 0)
            {
                player.Game.sendShowPicSkil(player, ElementInfo, false);
                player.BaseDamage -= danoAdicionado;
                Stop();
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.BaseDamage += danoAdicionado;
            player.BeginSelfTurn += method_0;
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeginSelfTurn -= method_0;
        }

        public override bool Start(Living living)
        {
            PetAddDamageEquipEffect petAddDamageEquipEffect =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddDamageEquipEffect) as PetAddDamageEquipEffect;
            bool result;
            if (petAddDamageEquipEffect != null)
            {
                petAddDamageEquipEffect.int_0 = int_0;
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