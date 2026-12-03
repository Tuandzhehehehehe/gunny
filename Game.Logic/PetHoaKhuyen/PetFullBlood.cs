using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetFullBlood : BasePetEffect
    {
        private int count;

        public PetFullBlood(string elementID) :
            base(ePetEffectType.PetFullBlood, elementID)
        {
            this.count = count;
        }

        private void method_0(Living living_0)
        {
            living_0.BeginSelfTurn += restaurarVida;
        }

        private void restaurarVida(Living living)
        {
            living.SyncAtTime = true;
            living.AddBlood(living.MaxBlood);
            living.SyncAtTime = false;
            living.BeginSelfTurn -= restaurarVida;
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
            PetFullBlood petAddDamageEquip = living.PetEffectList.GetOfType(ePetEffectType.PetFullBlood) as PetFullBlood;
            bool result;
            if (petAddDamageEquip != null)
            {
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