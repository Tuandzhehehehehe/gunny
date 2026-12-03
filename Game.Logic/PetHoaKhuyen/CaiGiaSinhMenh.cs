using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class CaiGiaSinhMenh : BasePetEffect
    {
        private int int_0 = 0;
        private int int_1 = 0;
        private int int_2 = 0;
        private int int_3 = 0;
        private int int_4 = 0;

        private string elementID_;
        public CaiGiaSinhMenh(int count, int probability, int type, int skillId, int delay, string elementID) : base(ePetEffectType.CaiGiaSinhMenh, elementID)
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
                living_0.Game.method_4(living_0, base.Info, true);
                living_0.BaseMaCong = living_0.MagicAttack;
                new CaiGiaSinhMenhEQ(this.int_1, this.int_4, base.Info.ID.ToString()).Start(living_0);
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

            CaiGiaSinhMenh CaiGiaSinhMenh = living.PetEffectList.GetOfType(ePetEffectType.CaiGiaSinhMenh) as CaiGiaSinhMenh;
            bool result;
            if (CaiGiaSinhMenh != null)
            {
                CaiGiaSinhMenh.int_2 = ((this.int_2 > CaiGiaSinhMenh.int_2) ? this.int_2 : CaiGiaSinhMenh.int_2);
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
