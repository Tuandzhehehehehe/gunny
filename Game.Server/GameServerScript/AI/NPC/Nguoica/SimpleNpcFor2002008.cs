using System;
using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.NPC
{

    public class SimpleNpcFor2002008 : ABrain
    {
        protected Player m_targer;

        private static Random random = new Random();

        public override void OnBeginSelfTurn()
        {
            base.OnBeginSelfTurn();
        }

        public override void OnBeginNewTurn()
        {
            base.OnBeginNewTurn();
        }

        public override void OnCreated()
        {
            base.OnCreated();
        }

        public override void OnStartAttacking()
        {
            base.OnStartAttacking();
            MovetoRandom();
        }

        public override void OnStopAttacking()
        {
            base.OnStopAttacking();
        }

        public void MovetoRandom()
        {
            int x = random.Next(1356, 1968);
            base.Body.MoveToSpeed(x, base.Body.Y, "walk", 0, 10, Attack);
        }

        public void Attack()
        {
            base.Body.CurrentDamagePlus = 1.2f;
            base.Body.Say("Tấn công", 1, 500);
            Player player = base.Game.FindRandomPlayer();
            if (player == null)
            {
                return;
            }
            base.Body.ChangeDirection(base.Body.FindDirection(player), 100);
            int num = 2000;
            for (int i = 0; i < 3; i++)
            {
                if (base.Body.ShootPoint(player.X, player.Y, 632, 1000, 10000, 1, 4f, num + 500))
                {
                    base.Body.PlayMovie("beatA", num - 500, 0);
                }
                num += 2000;
            }
        }
    }
}
