using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetImunidadeAoGelo : BasePetEffect
    {
        private int count;

        private int skillid;

        public PetImunidadeAoGelo(int count, int probability, int skillId, string elementID) :
            base(ePetEffectType.PetImunidadeAoGelo, elementID)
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

            living_0.AddPetEffect(new PetImunidadeAoGeloEffect(count, skillid, ElementInfo.ID.ToString()), 0);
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
            PetImunidadeAoGelo petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetImunidadeAoGelo) as PetImunidadeAoGelo;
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