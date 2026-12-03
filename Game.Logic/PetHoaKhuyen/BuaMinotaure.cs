using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class BuaMinotaure : BasePetEffect
    {
        private int int_0 = 0;
        private int int_1 = 0;
        private int int_2 = 0;
        private int int_3 = 0;
        private int int_4 = 0;
        private int count = 0;
        private int skillId;
        private double phantramtangsatthuong = 0;
        private double phantramtangsatthuong_max = 0;
        private string elementID_;
        public BuaMinotaure(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.BuaMinotaure, elementID)
        {
            this.int_1 = count - 1;
            this.int_2 = ((probability == -1) ? 10000 : probability);
            this.int_0 = type;
            this.int_3 = delay;
            this.int_4 = skillId;
            this.elementID_ = elementID;
            this.skillId = skillId;
            switch (skillId)
            {
                case 569:
                    {
                        phantramtangsatthuong = 10;
                        phantramtangsatthuong_max = 150;// 120;
                        break;
                    }
                case 570:
                    {
                        phantramtangsatthuong = 40;//20
                        phantramtangsatthuong_max = 150;// 120;
                        break;
                    }
                case 571:
                    {
                        phantramtangsatthuong = 50;// 30;
                        phantramtangsatthuong_max = 150;// 120;
                        break;
                    }
                case 620:
                    {
                        phantramtangsatthuong = 6;
                        phantramtangsatthuong_max = 60;
                        break;
                    }
                case 621:
                    {
                        phantramtangsatthuong = 8;
                        phantramtangsatthuong_max = 60;
                        break;
                    }
                case 622:
                    {
                        phantramtangsatthuong = 10;
                        phantramtangsatthuong_max = 60;
                        break;
                    }
            }
        }

        private void enviarImg(Living living)
        {
            living.Game.sendShowPicSkil(living, ElementInfo, true);
            living.BeginNextTurn -= enviarImg;
        }
        private void method_0(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
        {
            if (nguoidanh.Y < nguoibidanh.Y && (nguoibidanh.Y - nguoidanh.Y) > 100)
            {
                double tangsatthuong = Math.Round((double)((nguoibidanh.Y - nguoidanh.Y) / 100)) * (phantramtangsatthuong / 100);
                if (tangsatthuong > (phantramtangsatthuong_max / 100))
                {
                    tangsatthuong = (phantramtangsatthuong_max / 100);
                }
                int_5 += Convert.ToInt32(int_5 * tangsatthuong);
            }
        }


        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeforeMakeDamage += new LivingMakeDamageEventHandle(method_0);
            if (count == -1)
            {
                player.AddPetEffect(new PetReduceTakeDamageEquip(count, skillId, Info.ID.ToString()), 0);
                player.BeginNextTurn += enviarImg;
            }
        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeforeMakeDamage -= new LivingMakeDamageEventHandle(method_0);
        }

        public override bool Start(Living living)
        {

            BuaMinotaure BuaMinotaure = living.PetEffectList.GetOfType(ePetEffectType.BuaMinotaure) as BuaMinotaure;
            bool result;
            if (BuaMinotaure != null)
            {
                BuaMinotaure.int_2 = ((this.int_2 > BuaMinotaure.int_2) ? this.int_2 : BuaMinotaure.int_2);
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
