using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetAddDamageEquip : BasePetEffect
    {
        private int count;

        private int int_2;

        private int int_4;

        private int dano;

        private bool percent = false;

        public PetAddDamageEquip(int count, int probability, int skillId, string elementID) :
            base(ePetEffectType.PetAddDamageEquip, elementID)
        {
            this.count = count - 1;
            int_2 = ((probability == -1) ? 10000 : probability);
            int_4 = skillId;
            switch (skillId)
            {
                case 106:
                    dano = 15;
                    break;
                case 107:
                    dano = 25;
                    break;
                case 130:
                    dano = 150;
                    break;
                case 131:
                    dano = 300;
                    break;
                case 136:
                    dano = 100;
                    break;
                case 137:
                    dano = 150;
                    break;
                case 160:
                    dano = 45;
                    break;
                case 161:
                    dano = 75;
                    break;
                case 162:
                    dano = 115;
                    break;
                case 273:
                    dano = 30;
                    percent = true;
                    break;
                case 611:
                    dano = 30;
                    percent = true;
                    break;
                case 612:
                    dano = 40;
                    percent = true;
                    break;
                case 613:
                    dano = 50;
                    percent = true;
                    break;
                case 560:
                    dano = 30;
                    percent = true;
                    break;
                case 561:
                    dano = 40;
                    percent = true;
                    break;
                case 562:
                    dano = 50;
                    percent = true;
                    break;
                case 580:
                    dano = 15;
                    percent = true;
                    break;
                case 627:
                    dano = 20;
                    percent = true;
                    break;
            }
        }

        private void method_0(Living living_0)
        {
            if (rand.Next(10000) < int_2 && living_0.PetEffects.CurrentUseSkill == int_4)
            {
                int value = dano;
                if (percent)
                {
                    value = Convert.ToInt32(living_0.BaseDamage * dano / 100);
                }

                for (int x = 0; x < count; x++)
                {
                    living_0.Game.sendShowPicSkil(living_0, Info, true);
                }
                living_0.AddPetEffect(new PetAddDamageEquipEffect(count, int_4, value, Info.ID.ToString()), 0);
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
            PetAddDamageEquip petAddDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetAddDamageEquip) as PetAddDamageEquip;
            bool result;
            if (petAddDamageEquip != null)
            {
                petAddDamageEquip.int_2 =
                    ((int_2 > petAddDamageEquip.int_2) ? int_2 : petAddDamageEquip.int_2);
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