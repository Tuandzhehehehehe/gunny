using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetBlockUseTridente : BasePetEffect
    {
        private int count;

        private int skillid;

        public PetBlockUseTridente(int count, int probability, int skillId, string elementID) :
            base(ePetEffectType.PetBlockUseTridente, elementID)
        {
            this.count = count;
            skillid = skillId;
        }

        private void method_0(Living living_0)
        {
            for (int x = 0; x < count; x++)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, true);
            }

            living_0.AddPetEffect(new PetBlockUseTridenteEffect(count, skillid, ElementInfo.ID.ToString()), 0);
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
            PetBlockUseTridente petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetBlockUseTridente) as PetBlockUseTridente;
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