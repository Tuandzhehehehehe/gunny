using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class CaiGiaSinhMenhEQ : AbstractPetEffect
    {
        private int int_0;

        private double phantramtang = 0;
        private double phantramgiammau = 0;

        public CaiGiaSinhMenhEQ(int count, int skilId, string elementID) : base(ePetEffectType.ContinueDamageEffect, elementID)
        {
            this.int_0 = count;
            switch (skilId)
            {
                case 580:
                    {
                        phantramtang = 0.35;
                        phantramgiammau = 0.2;
                        break;
                    }
                case 627:
                    {
                        phantramtang = 0.2;
                        phantramgiammau = 0.3;
                        break;
                    }
            }
        }

        private void method_0(Living hientai)
        {
            var p = hientai as Player;
            if (int_0 <= 0)
            {
                this.Stop();
                p.MagicAttack = p.BaseMaCong;
                int trumau = Convert.ToInt16(phantramgiammau * p.Blood);
                if (trumau > p.Blood)
                {
                    trumau = p.Blood - 1;
                }
                p.ReduceBlood(trumau);
                Console.WriteLine("Skill Khuyen Dang Su Dung");
            }
            else
            {
                int_0--;

                p.MagicAttack += p.MagicAttack * phantramtang;
            }
        }
        private void method_1(Living nguoidanh, Living nguoibidanh, ref int int_5, ref int int_6)
        {
            int_5 += Convert.ToInt32(int_5 * phantramtang);
        }
        public override void OnAttached(Living player)
        {
            player.BeginSelfTurn += new LivingEventHandle(this.method_0);
            player.BeforeMakeDamage += new LivingMakeDamageEventHandle(method_1);
        }

        public override void OnRemoved(Living player)
        {
            player.BeginSelfTurn -= new LivingEventHandle(this.method_0);
            player.BeforeMakeDamage -= new LivingMakeDamageEventHandle(method_1);
        }

        public override bool Start(Living living)
        {
            CaiGiaSinhMenhEQ CaiGiaSinhMenhEQ = living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) as CaiGiaSinhMenhEQ;
            bool result;
            if (CaiGiaSinhMenhEQ != null)
            {
                CaiGiaSinhMenhEQ.int_0 = this.int_0;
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
