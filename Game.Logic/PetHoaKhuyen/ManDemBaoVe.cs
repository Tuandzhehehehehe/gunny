using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class ManDemBaoVe : BasePetEffect
    {
        private int int_0 = 0;
        private int int_1 = 0;
        private int int_2 = 0;
        private int int_3 = 0;
        private int int_4 = 0;

        private string elementID_;
        public ManDemBaoVe(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.ManDemBaoVe, elementID)
        {
            this.int_1 = count - 1;
            this.int_2 = ((probability == -1) ? 10000 : probability);
            this.int_0 = type;
            this.int_3 = delay;
            this.int_4 = skillId;
            this.elementID_ = elementID;

        }

        private void method_0(Living living_0)
        {
            if (this.rand.Next(10000) < this.int_2 && living_0.PetEffects.CurrentUseSkill == this.int_4)
            {
                living_0.PetEffectTrigger = true;
                living_0.Game.SendPetBuff(living_0, base.Info, true);
                new ManDemBaoVeEQ(this.int_1, this.int_4, base.Info.ID.ToString()).Start(living_0);
            }
        }

        protected override void OnAttachedToPlayer(Player player)
        {
            player.PlayerBuffSkillPet += new PlayerEventHandle(method_0);

        }

        protected override void OnRemovedFromPlayer(Player player)
        {
            player.PlayerBuffSkillPet -= new PlayerEventHandle(method_0);
        }

        public override bool Start(Living living)
        {

            ManDemBaoVe ManDemBaoVe = living.PetEffectList.GetOfType(ePetEffectType.ManDemBaoVe) as ManDemBaoVe;
            bool result;
            if (ManDemBaoVe != null)
            {
                ManDemBaoVe.int_2 = ((this.int_2 > ManDemBaoVe.int_2) ? this.int_2 : ManDemBaoVe.int_2);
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
