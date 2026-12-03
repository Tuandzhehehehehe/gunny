using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetAddMagicAttackEquip : BasePetEffect
    {
        private int count;
        private int skillId;
        private int magicAttack;
        private bool percent;
        private int probability;
        private String elementID;

        public PetAddMagicAttackEquip(int count, int probability, int skillId, string elementID) : base(ePetEffectType.PetAddDamageEquip,
            elementID)
        {
            this.elementID = elementID;
            this.count = count;
            this.skillId = skillId;
            this.probability = ((probability == -1) ? 10000 : probability);
            switch (skillId)
            {
                case 580:
                    magicAttack = 15;
                    percent = true;
                    break;
                case 627:
                    magicAttack = 20;
                    percent = true;
                    break;
            }
        }

        private void method_0(Living living_0)
        {
            if (rand.Next(10000) < probability && living_0.PetEffects.CurrentUseSkill == skillId)
            {
                int value = magicAttack;
                if (percent)
                {
                    value = Convert.ToInt32(living_0.MagicAttack * magicAttack / 100);
                }
                for (int x = 0; x < count; x++)
                {
                    living_0.Game.sendShowPicSkil(living_0, ElementInfo, true);
                }
                living_0.AddPetEffect(new PetAddMagicAttackEquipEffect(count, value, skillId, probability, elementID), 0);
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
            PetAddMagicAttackEquip petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddMagicAttackEquip) as PetAddMagicAttackEquip;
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