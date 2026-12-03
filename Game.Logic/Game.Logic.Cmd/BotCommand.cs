//using Bussiness.Managers;
//using Game.Base.Packets;
//using Game.Logic.Phy.Object;
//using SqlDataProvider.Data;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace Game.Logic.Cmd
//{
//    [GameCommand(143, "战胜关卡中Boss翻牌")]
//    public class BotCommand : ICommandHandler
//    {
//        public static int daocu5;
//        private Random A = new Random();
//        private float kill(int Ax, int Bx)
//        {
//            float time = 1f;
//            if (Math.Abs(Ax - Bx) < 150)
//            {
//                time = 1f;
//            }
//            else if (Math.Abs(Ax - Bx) < 300)
//            {
//                time = 1.5f;
//            }
//            else if (Math.Abs(Ax - Bx) < 500)
//            {
//                time = 2f;
//            }
//            else if (Math.Abs(Ax - Bx) < 700)
//            {
//                time = 2.5f;
//            }
//            else if (Math.Abs(Ax - Bx) < 900)
//            {
//                time = 3f;
//            }
//            else
//            {
//                time = 3.5f;
//            }
//            return time;
//        }
//        public void HandleCommand(BaseGame game, Player player, GSPacketIn packet)
//        {
//            if (game is PVPGame)
//            {
//                PVPGame pVPGame = game as PVPGame;
//                Player[] allPlayers = pVPGame.GetAllPlayers();
//                List<Player> list = new List<Player>();
//                Player[] array = allPlayers;
//                for (int i = 0; i < array.Length; i++)
//                {
//                    Player player2 = array[i];
//                    if (player2.Team != player.Team)
//                    {
//                        list.Add(player2);
//                    }
//                }
//                Random random = new Random();
//                int index = random.Next(0, list.Count);
//                Player player3 = list.ElementAt(index);
//                if (player3.X > player.X)
//                {
//                    player.ChangeDirection(1, 500);
//                }
//                else
//                {
//                    player.ChangeDirection(-1, 500);
//                }
//                Random random2 = new Random();
//                int num = random2.Next(0, 3);
//                float time = 1f;
//                int bombCount; // số  tia
//                int x;
//                int y;
//                int num2 = 0;
//                int num3 = 0;
//                int num4; // số lần dame
//                if (player3.X > player.X)// bot bên trái
//                {
//                    if (Math.Abs(player.X - player3.X) > 1500)
//                    {
//                        num4 = 1;
//                        bombCount = 1;
//                        x = player3.X;
//                        y = player3.Y;
//                        num2 = 10016;
//                        num3 = 10010;
//                        ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(num2);
//                        player.UseItem(item2);
//                        ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(num3);
//                        player.UseItem(item3);
//                        int b = A.Next(1, 3);
//                        if (b == 2)
//                            x = player3.X - A.Next(50, 350);
//                        else
//                            x = player3.X + A.Next(50, 150);
//                    }
//                    else
//                    {
//                        if (Math.Abs(player.X - player3.X) < 50)
//                        {
//                            num4 = 1;
//                            bombCount = 1;
//                            x = player3.X;
//                            y = player3.Y;
//                            num2 = 10016;
//                            num3 = 10010;
//                            ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(num2);
//                            player.UseItem(item2);
//                            ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(num3);
//                            player.UseItem(item3);
//                            int b = A.Next(1, 3);
//                            if (b == 2)
//                                x = player3.X - A.Next(50, 350);
//                            else
//                                x = player3.X + A.Next(50, 350);
//                        }
//                        else
//                        {
//                            bombCount = 1;
//                            int a = A.Next(1, 3);
//                            if (a == 2)
//                            {
//                                num4 = 2;
//                                ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10002);
//                                player.UseItem(item2);
//                            }
//                            else
//                            {
//                                num4 = 3;
//                                ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10001);
//                                player.UseItem(item2);
//                            }
//                            ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(10004);
//                            player.UseItem(item3);
//                            ItemTemplateInfo item4 = ItemMgr.FindItemTemplate(10004);
//                            player.UseItem(item4);
//                            x = player3.X;
//                            y = player3.Y;
//                            time = this.kill(player.X, player3.X);
//                        }
//                    }
//                }
//                else// bot bên phải
//                {
//                    if (Math.Abs(player.X - player3.X) > 1500)
//                    {
//                        num4 = 1;
//                        bombCount = 1;
//                        x = player3.X;
//                        y = player3.Y;
//                        num2 = 10016;
//                        num3 = 10010;
//                        ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(num2);
//                        player.UseItem(item2);
//                        ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(num3);
//                        player.UseItem(item3);
//                        int b = A.Next(1, 3);
//                        if (b == 2)
//                            x = player3.X + A.Next(50, 350);
//                        else
//                            x = player3.X - A.Next(50, 150);
//                    }
//                    else
//                    {
//                        if (player.Y >= (player3.Y + 150))
//                        {
//                            bombCount = 1;
//                            int a = A.Next(1, 3);
//                            if (a == 2)
//                            {
//                                num4 = 2;
//                                ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10002);
//                                player.UseItem(item2);
//                            }
//                            else
//                            {
//                                num4 = 3;
//                                ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10001);
//                                player.UseItem(item2);
//                            }
//                            ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(10004);
//                            player.UseItem(item3);
//                            ItemTemplateInfo item4 = ItemMgr.FindItemTemplate(10004);
//                            player.UseItem(item4);
//                            x = player3.X;
//                            y = player3.Y;
//                            time = this.kill(player.X, player3.X);
//                        }
//                        else
//                        {
//                            if (player.X - player3.X < 800)
//                            {
//                                bombCount = 1;
//                                ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10001);
//                                player.UseItem(item2);
//                                int[] prop = { 10004, 10005, 10006, 10007, 10008 };
//                                /*for (int i = 0; i < prop.Length; i++)
//                                {
//                                    ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(prop[i]);
//                                    player.UseItem(item3);
//                                }*/
//                                foreach (var i in prop)
//                                {
//                                    Console.WriteLine($"Prop Template = {i}");
//                                    ItemTemplateInfo itemProp = ItemMgr.FindItemTemplate(i);
//                                    player.UseItem(itemProp); ;
//                                }
//                                if (A.Next(0, 4) == 2)
//                                {
//                                    ItemTemplateInfo item4 = ItemMgr.FindItemTemplate(10017);
//                                    player.UseItem(item4);
//                                }
//                                //bombCount = 3;
//                                num4 = 3;
//                                x = player3.X;
//                                y = player3.Y;
//                                time = this.kill(player.X, player3.X);
//                            }
//                            else
//                            {
//                                bombCount = 1;
//                                int a = A.Next(1, 3);
//                                if (a == 2)
//                                {
//                                    num4 = 2;
//                                    ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10002);
//                                    player.UseItem(item2);
//                                }
//                                else
//                                {
//                                    num4 = 3;
//                                    ItemTemplateInfo item2 = ItemMgr.FindItemTemplate(10001);
//                                    player.UseItem(item2);
//                                }
//                                ItemTemplateInfo item3 = ItemMgr.FindItemTemplate(10004);
//                                player.UseItem(item3);
//                                ItemTemplateInfo item4 = ItemMgr.FindItemTemplate(10004);
//                                player.UseItem(item4);
//                                x = player3.X;
//                                y = player3.Y;
//                                time = this.kill(player.X, player3.X);
//                            }
//                        }
//                    }
//                }
//                for (int j = 0; j < num4; j++)
//                {
//                    player.ShootPoint(x, y, player.CurrentBall.ID, 1001, 10001, bombCount, time, 2000);
//                }
//                if (player.IsAttacking)
//                {
//                    player.StopAttacking();
//                }
//                GSPacketIn gSPacketIn = new GSPacketIn(91, player.Id);
//                gSPacketIn.WriteByte(143);
//                game.SendToAll(gSPacketIn);
//            }
//        }
//    }
//}

// Decompiled with JetBrains decompiler
// Type: Game.Logic.Cmd.BotCommand
// Assembly: Game.Logic, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7CB02CBF-9A8D-45F4-A081-382DECB3589E
// Assembly location: C:\Users\Hung Pham\Desktop\GunGa\Game.Logic.dll

using Bussiness.Managers;
using Game.Base.Packets;
using Game.Logic.Phy.Object;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Logic.Cmd
{
    [GameCommand(143, "AI Bot PvP Rank Tactical Controller")]
    public class BotCommand : ICommandHandler
    {
        private static readonly object _randLock = new object();
        private static readonly Random _rand = new Random();

        private static int NextRand(int min, int max)
        {
            lock (_randLock)
            {
                return _rand.Next(min, max);
            }
        }

        private static void TryUseItem(Player player, int templateId)
        {
            if (templateId <= 0)
                return;
            ItemTemplateInfo item = ItemMgr.FindItemTemplate(templateId);
            if (item != null)
            {
                player.UseItem(item);
            }
        }

        private static float CalculateFlightTime(int dx)
        {
            if (dx < 180) return 1.0f;
            if (dx < 360) return 1.4f;
            if (dx < 600) return 1.9f;
            if (dx < 850) return 2.4f;
            if (dx < 1100) return 2.9f;
            return 3.4f;
        }

        private static int ComputeHumanAimOffset(int dx, float wind, bool isRankMode, bool isPow)
        {
            int windPenalty = (int)(Math.Abs(wind) * 14f);
            int distPenalty = Math.Min(90, dx / 12);
            int roll = NextRand(0, 100);
            int sign = NextRand(0, 2) == 0 ? -1 : 1;

            int goodChance = isPow ? 50 : (isRankMode ? 45 : 38);
            int nearMissChance = isPow ? 30 : (isRankMode ? 30 : 32);

            if (roll < goodChance)
            {
                // Decent shot: still has human spread (can hit center or graze edge)
                int spread = 35 + Math.Min(25, windPenalty / 3);
                return NextRand(-spread, spread + 1);
            }
            if (roll < goodChance + nearMissChance)
            {
                // Slight miscalculation: lands nearby / grazes / breaks terrain
                int minMiss = 80;
                int maxMiss = 150 + distPenalty / 2 + windPenalty / 2;
                return sign * NextRand(minMiss, maxMiss + 1);
            }

            // Clear miss (misread wind or distance)
            int minWide = 165;
            int maxWide = 275 + distPenalty + windPenalty;
            return sign * NextRand(minWide, maxWide + 1);
        }

        private static int ClampTargetX(BaseGame game, int x)
        {
            int mapWidth = (game.Map != null && game.Map.Bound.Width > 200) ? game.Map.Bound.Width : 1500;
            if (x < 60) return 60;
            if (x > mapWidth - 60) return mapWidth - 60;
            return x;
        }

        public void HandleCommand(BaseGame game, Player player, GSPacketIn packet)
        {
            if (!(game is PVPGame pvpGame) || player == null || !player.IsLiving)
                return;

            List<Player> enemies = new List<Player>();
            foreach (Player p in pvpGame.GetAllPlayers())
            {
                if (p != null && p.IsLiving && !p.IsQuanChien && p.Team != player.Team)
                {
                    enemies.Add(p);
                }
            }

            if (enemies.Count == 0)
            {
                if (player.IsAttacking)
                    player.StopAttacking();
                return;
            }

            bool isRankMode = game.RoomType == eRoomType.EliteGameScore
                || game.GameType == eGameType.Leage
                || game.GameType == eGameType.GuildLeage;

            // Tactical target selection: 60% lowest-HP enemy, 40% nearest alive enemy
            Player target = (NextRand(0, 100) < 60)
                ? enemies.OrderBy(e => e.Blood).First()
                : enemies.OrderBy(e => Math.Abs(e.X - player.X)).First();

            if (target.X > player.X)
                player.ChangeDirection(1, 400);
            else
                player.ChangeDirection(-1, 400);

            int dx = Math.Abs(player.X - target.X);
            double hpRatio = player.MaxBlood > 0 ? (double)player.Blood / player.MaxBlood : 1.0;
            double targetHpRatio = target.MaxBlood > 0 ? (double)target.Blood / target.MaxBlood : 1.0;

            int bombCount = 1;
            int shotWaves = 1;
            int targetX = target.X;
            int targetY = target.Y;
            float time = CalculateFlightTime(dx);
            float wind = game.Wind;

            // 1. Occasional heal when HP is below 35%
            if (hpRatio < 0.35 && NextRand(0, 100) < 40)
            {
                TryUseItem(player, 10010); // Team/Self Heal
            }

            // 2. Too far away (> 1300px) -> Fly closer with Paper Plane
            if (dx > 1300)
            {
                targetX = (player.X <= target.X)
                    ? target.X - NextRand(240, 420)
                    : target.X + NextRand(240, 420);
                targetX = ClampTargetX(game, targetX);
                targetY = target.Y - 100;
                bombCount = 1;
                shotWaves = 1;
                time = 3.2f;
                TryUseItem(player, 10016); // Paper Plane
            }
            // 3. Too close (< 60px) and enemy is NOT almost dead -> Fly to safer range
            else if (dx < 60 && targetHpRatio > 0.25 && NextRand(0, 100) < 60)
            {
                targetX = (player.X <= 700) ? player.X + NextRand(420, 620) : player.X - NextRand(420, 620);
                targetX = ClampTargetX(game, targetX);
                targetY = player.Y - 80;
                bombCount = 1;
                shotWaves = 1;
                time = 3.0f;
                TryUseItem(player, 10016); // Paper Plane
            }
            // 4. Full POW / Ultimate (Dander >= 200) -> Unleash POW with realistic human aim
            else if (player.Dander >= 200 && !player.YHM_UseSkillPet)
            {
                player.UseSpecialSkill();
                player.CurrentShootMinus *= (float)player.CurrentBall.Power;
                player.YHM_UsePow = true;
                if (NextRand(0, 100) < 55)
                {
                    TryUseItem(player, 10004); // +50% damage
                }
                bombCount = 1;
                shotWaves = 1;
                targetX = ClampTargetX(game, target.X + ComputeHumanAimOffset(dx, wind, isRankMode, true));
                targetY = target.Y;
                time = CalculateFlightTime(Math.Abs(targetX - player.X));
            }
            // 5. Balanced human-like attack combos with realistic misses
            else
            {
                int tactic = NextRand(0, 100);
                targetX = ClampTargetX(game, target.X + ComputeHumanAimOffset(dx, wind, isRankMode, false));
                time = CalculateFlightTime(Math.Abs(targetX - player.X));

                if (tactic < 25)
                {
                    // Plain single shot (no buff spam)
                    bombCount = 1;
                    shotWaves = 1;
                }
                else if (tactic < 50)
                {
                    // Light +1 +30% volley
                    bombCount = 1;
                    shotWaves = 2;
                    TryUseItem(player, 10002); // +1 shot
                    TryUseItem(player, 10006); // +30% damage
                }
                else if (tactic < 75)
                {
                    // Medium +1 +40% volley
                    bombCount = 1;
                    shotWaves = 2;
                    TryUseItem(player, 10002); // +1 shot
                    TryUseItem(player, 10005); // +40% damage
                }
                else if (dx >= 140 && dx <= 650 && tactic < 90)
                {
                    // 3-way spread shot (single wave)
                    bombCount = 3;
                    shotWaves = 1;
                    TryUseItem(player, 10003); // 3-way split
                    TryUseItem(player, 10005); // +40% damage
                }
                else
                {
                    // Occasional heavy +2 +50% burst
                    bombCount = 1;
                    shotWaves = 3;
                    TryUseItem(player, 10001); // +2 shots
                    TryUseItem(player, 10004); // +50% damage
                }
            }

            for (int i = 0; i < shotWaves; i++)
            {
                player.ShootPoint(targetX, targetY, player.CurrentBall.ID, 1001, 10001, bombCount, time, 2000);
            }

            if (player.IsAttacking)
            {
                player.StopAttacking();
            }

            GSPacketIn pkg = new GSPacketIn(91, player.Id);
            pkg.WriteByte(143);
            game.SendToAll(pkg);
        }
    }
}

