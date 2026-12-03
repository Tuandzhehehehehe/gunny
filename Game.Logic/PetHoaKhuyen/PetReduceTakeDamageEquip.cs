using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class PetReduceTakeDamageEquip : AbstractPetEffect
    {
        private int int_0;

        private int int_1;

        private double int_2;

        private int int_5;

        private bool percent;

        private bool passiva;

        public PetReduceTakeDamageEquip(int count, int skillId, string elementID) : base(
            ePetEffectType.PetReduceTakeDamageEquip, elementID)
        {
            int_0 = count;
            int_1 = skillId;
            int_2 = 500;
            passiva = int_0 == -1;
            switch (skillId)
            {
                case 163:
                    break;
                case 164:
                    int_2 = 650;
                    break;
                case 165:
                    int_2 = 750;
                    return;
                case 270:
                    int_2 = 10;
                    percent = true;
                    break;
                case 271:
                    int_2 = 20;
                    percent = true;
                    break;

                case 566:
                    int_2 = 1.5;
                    percent = true;
                    return;
                case 567:
                    int_2 = 2;
                    percent = true;
                    break;
                case 568:
                    int_2 = 2.5;
                    percent = true;
                    break;
                case 617:
                    int_2 = 1;
                    return;
                case 618:
                    int_2 = 1.5;
                    percent = true;
                    break;
                case 619:
                    int_2 = 2;
                    percent = true;
                    break;
            }
        }

        private void method_0(Living living_0, Living living_1, ref int damage, ref int criticalDamage)
        {
            double value = int_2;
            if (percent)
            {
                value = Convert.ToInt32(int_2 / 100 * damage);
                if (new Random().Next(100) <= int_5)
                {
                    criticalDamage = 0;
                }
            }

            if (passiva)
            {
                living_0.PetEffectTrigger = true;
                living_0.Game.sendShowPicSkil(living_0, Info, true);
            }
            damage -= (int)value;
        }

        private void method_1(Living living_0)
        {
            if (passiva)
            {
                living_0.PetEffectTrigger = true;
                living_0.Game.sendShowPicSkil(living_0, Info, false);
                return;
            }
            int_0--;
            if (int_0 < 0)
            {
                living_0.Game.sendShowPicSkil(living_0, Info, false);
                Stop();
            }
        }

        public override void OnAttached(Living player)
        {
            player.BeforeTakeDamage += method_0;
            player.BeginSelfTurn += method_1;
        }

        public override void OnRemoved(Living player)
        {
            player.BeforeTakeDamage -= method_0;
            player.BeginSelfTurn += method_1;
        }

        public override bool Start(Living living)
        {
            PetReduceTakeDamageEquip petReduceTakeDamageEquip =
                living.PetEffectList.GetOfType(ePetEffectType.PetReduceTakeDamageEquip) as PetReduceTakeDamageEquip;
            bool result;
            if (petReduceTakeDamageEquip != null)
            {
                petReduceTakeDamageEquip.int_0 = int_0;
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