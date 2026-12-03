using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class ManDemBaoVeEQ : AbstractPetEffect
    {
        private int int_0;

        private int chieusatthuong;

        public ManDemBaoVeEQ(int count, int skilId, string elementID) : base(ePetEffectType.ContinueDamageEffect, elementID)
        {
            this.int_0 = count;
            switch (skilId)
            {
                case 560:
                case 611:
                    {
                        chieusatthuong = 30;
                        break;
                    }
                case 561:
                case 612:
                    {
                        chieusatthuong = 40;
                        break;
                    }
                case 562:
                case 595:
                case 613:
                    {
                        chieusatthuong = 50;
                        break;
                    }
            }
        }

        private void method_0(Living hientai)
        {
            if (int_0 <= 0)
            {
                hientai.Game.SendPetBuff(hientai, base.Info, false);
                this.Stop();
                hientai.HoaKhuyen_ChiuSatThuong = false;
                hientai.HoaKhuyen_PhanTramChiuSatThuong = 0;
            }
            else
            {
                hientai.HoaKhuyen_ChiuSatThuong = true;
                hientai.HoaKhuyen_PhanTramChiuSatThuong = chieusatthuong;
                int_0--;
            }
        }

        public override void OnAttached(Living player)
        {
            player.BeginSelfTurn += new LivingEventHandle(this.method_0);
        }

        public override void OnRemoved(Living player)
        {
            player.BeginSelfTurn -= new LivingEventHandle(this.method_0);
        }

        public override bool Start(Living living)
        {
            ManDemBaoVeEQ ManDemBaoVeEQ = living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) as ManDemBaoVeEQ;
            bool result;
            if (ManDemBaoVeEQ != null)
            {
                ManDemBaoVeEQ.int_0 = this.int_0;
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
