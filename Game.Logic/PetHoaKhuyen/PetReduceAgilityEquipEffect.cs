using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
    public class PetReduceAgilityEquipEffect : BasePetEffect
    {
        private int int_1;

        private int int_2;

        private int int_4;

        public PetReduceAgilityEquipEffect(int count, int probability, int type, int skillId, int delay,
            string elementID) : base(ePetEffectType.PetReduceAgilityEquipEffect, elementID)
        {
            int_1 = count - 1;
            int_2 = ((probability == -1) ? 10000 : probability);
            int_4 = skillId;
        }

        private void method_0(Living p)
        {
            if (rand.Next(10000) < int_2 && p.PetEffects.CurrentUseSkill == int_4)
            {
                p.PetEffectTrigger = true;
                p.Game.sendShowPicSkil(p, Info, true);
                new PetReduceAgilityEquip(int_1, int_4, Info.ID.ToString()).Start(p);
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
            PetReduceAgilityEquipEffect petAddCritRateEquipEffect =
                living.PetEffectList.GetOfType(ePetEffectType.PetReduceAgilityEquipEffect) as
                    PetReduceAgilityEquipEffect;
            bool result;
            if (petAddCritRateEquipEffect != null)
            {
                petAddCritRateEquipEffect.int_2 =
                    ((int_2 > petAddCritRateEquipEffect.int_2) ? int_2 : petAddCritRateEquipEffect.int_2);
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