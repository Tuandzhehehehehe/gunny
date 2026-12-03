using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class ThienPhu : BasePetEffect
    {
        private int int_0 = 0;
        private int int_1 = 0;
        private int int_2 = 0;
        private int int_3 = 0;
        private int int_4 = 0;
        private double phantramtangsatthuong = 0;
        private double phantramgiamsat = 30;
        private string elementID_;
        public ThienPhu(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.ThienPhu, elementID)
        {
            this.int_1 = count - 1;
            this.int_2 = ((probability == -1) ? 10000 : probability);
            this.int_0 = type;
            this.int_3 = delay;
            this.int_4 = skillId;
            this.elementID_ = elementID;
            switch (skillId)
            {
                case 572:
                    {
                        phantramtangsatthuong = 15;
                        break;
                    }
                case 573:
                    {
                        phantramtangsatthuong = 50;//30
                        break;
                    }
                case 574:
                    {
                        phantramtangsatthuong = 20;
                        break;
                    }
                case 599:
                    {
                        phantramtangsatthuong = 50;//30;
                        break;
                    }
                case 623:
                    {
                        phantramtangsatthuong = 5;
                        break;
                    }
                case 624:
                case 625:
                    {
                        phantramtangsatthuong = 10;
                        break;
                    }
            }
        }
        private void method_0(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
        {
            nguoidanh.Game.SendPetBuff(nguoidanh, base.Info, true);
            int checkgio = (int)nguoidanh.Game.Wind;
            bool tangsatthuong = false;
            if (nguoidanh.Direction == 1)
            {
                if (nguoidanh.Game.Wind > 0)
                {
                    tangsatthuong = true;
                }
                else
                {
                    tangsatthuong = false;
                }
            }
            else
            {
                if (nguoidanh.Game.Wind < 0)
                {
                    tangsatthuong = true;
                }
                else
                {
                    tangsatthuong = false;
                }
            }
            double tongigiatrisatthuong = 0;
            if (checkgio < 0)
            {
                checkgio = checkgio * -1;
            }
            if (checkgio < 1)
            {
                return;
            }
            tongigiatrisatthuong = checkgio * ((phantramtangsatthuong / 100) * int_5);
            if (tangsatthuong)
            {
                int_5 += Convert.ToInt32(tongigiatrisatthuong);
            }
            else
            {
                tongigiatrisatthuong = checkgio * ((phantramgiamsat / 100) * int_5);
                int_5 -= Convert.ToInt32(tongigiatrisatthuong);
            }
        }


        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeforeMakeDamage += new LivingMakeDamageEventHandle(method_0);

        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeforeMakeDamage -= new LivingMakeDamageEventHandle(method_0);
        }

        public override bool Start(Living living)
        {

            ThienPhu ThienPhu = living.PetEffectList.GetOfType(ePetEffectType.ThienPhu) as ThienPhu;
            bool result;
            if (ThienPhu != null)
            {
                ThienPhu.int_2 = ((this.int_2 > ThienPhu.int_2) ? this.int_2 : ThienPhu.int_2);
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
