using Bussiness;
using Game.Logic.Actions;
using Game.Logic.Effects;
using Game.Logic.Phy.Object;
using System;

namespace Game.Logic.PetEffects
{
    public class HacAmEQ : AbstractPetEffect
    {
        private int int_0;

        private int chieusatthuong;
        private bool bool_0 = false;
        public HacAmEQ(int count, int skilId, string elementID) : base(ePetEffectType.ContinueDamageEffect, elementID)
        {
            this.int_0 = count;
        }

        private void method_0(Player player_0)
        {
            if (int_0 <= 0)
            {
                this.Stop();
            }
            else
            {
                if (player_0.CurrentBall.ID != 3)
                {
                    player_0.SetBall(4);
                    player_0.Game.method_53(player_0, LanguageMgr.GetTranslation("AttackEffect.Success", new object[0]));
                    player_0.Game.AddAction(new LivingSayAction(player_0, LanguageMgr.GetTranslation("AtomBombEquipEffect.msg", new object[0]), 9, 0, 1000));
                }

                int_0--;
            }
        }

        public override void OnAttached(Living player)
        {
            var p = player as Player;
            p.PlayerShoot += new PlayerEventHandle(this.method_0);
        }

        public override void OnRemoved(Living player)
        {
            var p = player as Player;
            p.PlayerShoot -= new PlayerEventHandle(this.method_0);
        }

        public override bool Start(Living living)
        {
            HacAmEQ HacAmEQ = living.PetEffectList.GetOfType(ePetEffectType.ContinueDamageEffect) as HacAmEQ;
            bool result;
            if (HacAmEQ != null)
            {
                HacAmEQ.int_0 = this.int_0;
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
