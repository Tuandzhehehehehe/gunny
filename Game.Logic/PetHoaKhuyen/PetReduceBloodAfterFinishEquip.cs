using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetReduceBloodAfterFinishEquip : BasePetEffect
    {
        private int count;
        private int skillId;
        private int probability;
        private String elementID;

        public PetReduceBloodAfterFinishEquip(int count, int probability, int skillId, string elementID) : base(ePetEffectType.PetReduceBloodAfterFinishEquip,
            elementID)
        {
            this.elementID = elementID;
            this.count = count;
            this.skillId = skillId;
            this.probability = ((probability == -1) ? 10000 : probability);

        }

        private void method_0(Living living_0)
        {
            if (rand.Next(10000) < probability && living_0.PetEffects.CurrentUseSkill == skillId)
            {
                for (int x = 0; x < count; x++)
                {
                    living_0.Game.sendShowPicSkil(living_0, ElementInfo, true);
                }
                living_0.AddPetEffect(new PetReduceBloodAfterFinishEffect(count, skillId, probability, elementID), 0);
            }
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
            PetReduceBloodAfterFinishEquip petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetReduceBloodAfterFinishEquip) as PetReduceBloodAfterFinishEquip;
            bool result;
            if (petAddDamageEquip != null)
            {
                petAddDamageEquip.count = count;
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