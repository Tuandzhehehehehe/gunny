using System;
using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.NPC
{

    public class SimpleNpcFor2002009 : ABrain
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
            int x = random.Next(1310, 1535);
            base.Body.MoveToSpeed(x, base.Body.Y, "walk", 0, 7, Attack);
            base.Body.ChangeDirection(-1, 100);
        }

        public void Attack()
        {
            base.Body.CurrentDamagePlus = 1.2f;
            base.Body.Say("Hãy để chúng trở thành kẻ hầu của ngài", 1, 500);
            base.Body.PlayMovie("beatA", 1000, 2000);
            base.Body.RangeAttacking(base.Body.X - 2000, base.Body.X + 2000, "cry", 4000, null);
        }
    }
}