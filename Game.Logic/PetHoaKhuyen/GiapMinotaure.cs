using System;
using Game.Logic.Phy.Object;

namespace Game.Logic.PetEffects
{
	// Token: 0x0200017D RID: 381
	public class GiapMinotaure : BasePetEffect
	{
		// Token: 0x06000BFD RID: 3069 RVA: 0x0004826C File Offset: 0x0004646C
		public GiapMinotaure(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.GiapMinotaure, elementID)
		{
			this.int_1 = count - 1;
			this.int_2 = ((probability == -1) ? 10000 : probability);
			this.int_0 = type;
			this.int_3 = delay;
			this.int_4 = skillId;
			this.elementID_ = elementID;
            switch (skillId)
            {
                case 566:
                case 584:
                case 618:
                case 630:
                    {
                        phantramgiamsatthuong = 1.5;
                        break;
                    }
                case 567:
                case 585:
                case 619:
                case 631:
                    {
                        phantramgiamsatthuong = 2.0;
                        break;
                    }
                case 568:
                case 586:
                    {
                        phantramgiamsatthuong = 2.5;// 5;// 2.5;
                        break;
                    }
                case 617:
                case 629:
                    {
                        phantramgiamsatthuong = 1;
                        break;
                    }
            }
        }

        // Token: 0x06000BFE RID: 3070 RVA: 0x000483B4 File Offset: 0x000465B4
        private void method_0(Living hientai, Living nguoibidanh, ref int int_5, ref int int_6)
        {
            hientai.Game.SendPetBuff(hientai, base.Info, true);
            var sosatthuonggiam = nguoibidanh.Blood * (phantramgiamsatthuong / 100);
            int_5 -= Convert.ToInt32(sosatthuonggiam);
            if (int_5 < 0)
            {
                int_5 = 1;
            }
        }

        // Token: 0x06000BFF RID: 3071 RVA: 0x000483F4 File Offset: 0x000465F4
        protected override void OnAttachedToPlayer(Player player)
        {
            player.BeforeTakeDamage += new LivingTakedDamageEventHandle(method_0);

        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.BeforeTakeDamage -= new LivingTakedDamageEventHandle(method_0);
        }

        // Token: 0x06000C01 RID: 3073 RVA: 0x00048420 File Offset: 0x00046620
        public override bool Start(Living living)
		{
            GiapMinotaure GiapMinotaure = living.PetEffectList.GetOfType(ePetEffectType.GiapMinotaure) as GiapMinotaure;
            bool result;
            if (GiapMinotaure != null)
            {
                GiapMinotaure.int_2 = ((this.int_2 > GiapMinotaure.int_2) ? this.int_2 : GiapMinotaure.int_2);
                result = true;

            }
            else
            {
                result = base.Start(living);
            }
            return result;
        }

		// Token: 0x04000C03 RID: 3075
		private int int_0 = 0;

		// Token: 0x04000C04 RID: 3076
		private int int_1 = 0;

		// Token: 0x04000C05 RID: 3077
		private int int_2 = 0;

		// Token: 0x04000C06 RID: 3078
		private int int_3 = 0;

		// Token: 0x04000C07 RID: 3079
		private int int_4 = 0;

		// Token: 0x04000C08 RID: 3080
		private double phantramgiamsatthuong = 0.0;

		// Token: 0x04000C09 RID: 3081
		private string elementID_;
	}
}
