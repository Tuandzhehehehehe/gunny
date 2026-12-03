using System;
using System.Collections.Generic;
using Game.Logic;
using Game.Logic.AI;
using Game.Logic.Phy.Object;

namespace GameServerScript.AI.NPC
{

    public class SimpleNpcFor2002010 : ABrain
    {
        protected Player m_targer;

        private static Random random = new Random();

        private int turn = 0;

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
            if (turn < 2)
            {
                MovetoRandom();
                turn++;
            }
            else
            {
                HoiMau();
                turn = 0;
            }
        }

        public override void OnStopAttacking()
        {
            base.OnStopAttacking();
        }

        public void HoiMau()
        {
            base.Body.Say("Hỡi Poseidon, hãy ban cho chúng con sức mạnh của biển!", 1, 500);
            base.Body.PlayMovie("beatB", 1000, 2000);
            base.Body.CallFuction(HoiMauAll, 3000);
        }

        public void HoiMauAll()
        {
            List<SimpleNpc> list = ((PVEGame)base.Game).FindAllNpc2();
            foreach (SimpleNpc item in list)
            {
                item.AddBlood(284191);
            }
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