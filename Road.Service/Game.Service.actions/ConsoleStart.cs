using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Bussiness;
using Bussiness.Managers;
using Game.Base;
using Game.Base.Packets;
using Game.Logic;
using Game.Server;
using Game.Server.ConsortiaTask;
using Game.Server.GameObjects;
using Game.Server.Managers;
using Game.Server.Packets;
using Game.Server.Rooms;
using log4net;
using SqlDataProvider.Data;
using Game.Server.GMActives;
using Game.Server.LittleGame;
using Game.Logic.Phy.Object;

namespace Game.Service.actions
{
	public class ConsoleStart : IAction
	{
		private delegate int ConsoleCtrlDelegate(ConsoleEvent ctrlType);

		private enum ConsoleEvent
		{
			Ctrl_C,
			Ctrl_Break,
			Close,
			Logoff,
			Shutdown
		}

		private GameServerConfig config;

		private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		private static Timer _timer;

		private static int _count;

		private static ConsoleCtrlDelegate handler;

		public string Name => "--start";

		public string Syntax => "--start [-config=./config/serverconfig.xml]";

		public string Description => "Starts the DOL server in console mode";

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetStdHandle(int nStdHandle);

		[DllImport("kernel32.dll")]
		private static extern bool ReadConsoleW(IntPtr hConsoleInput, [Out] byte[] lpBuffer, uint nNumberOfCharsToRead, out uint lpNumberOfCharsRead, IntPtr lpReserved);

		public static IntPtr GetWin32InputHandle()
		{
			return GetStdHandle(-10);
		}
        private static void OpenFormInThread()
        {
        }

        public void OnAction(Hashtable parameters)
		{
            Console.WriteLine("                        _ooOoo_");
            Console.WriteLine("                       o8888888o");
            Console.WriteLine("                       88\" . \"88");
            Console.WriteLine("                       (| -_- |)");
            Console.WriteLine("                       O\\  =  /O");
            Console.WriteLine("                    ____/`---'\\____");
            Console.WriteLine("                  .'  \\\\|     |//  `.");
            Console.WriteLine("                 /  \\\\|||  :  |||//  \\");
            Console.WriteLine("                /  _||||| -:- |||||_  \\");
            Console.WriteLine("                |   | \\\\\\  -  /'| |   |");
            Console.WriteLine("                | _|  `\\`---'//  |_ |");
            Console.WriteLine("                \\  .-\\__ `-.-'__/-.  /");
            Console.WriteLine("              ___`. .'  /--.--\\  `. .'___");
            Console.WriteLine("           .\"\" '<  `.___\\_<|>_/___.' _> \\\"\".");
            Console.WriteLine("          | | :  `- \\`.;`\\ _/; .'/ /  .' ; |");
            Console.WriteLine("          \\  \\ `-.   \\_\\_`. _.'_/_/  -' _.' /");
            Console.WriteLine("===========`-.`___`-.__\\ \\___  /__.-'_.'_.-'================");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Title = ConfigurationManager.AppSettings["Title"];
			GameServer.CreateInstance(config = new GameServerConfig());
			GameServer.Instance.Start();
			GameServer.KeepRunning = true;
			FusionCombined.ListCombinedFusion();
			Console.WriteLine("May chu da khoi dong!");
			ConsoleClient client = new ConsoleClient();
			while (GameServer.KeepRunning)
			{
				try
				{
					handler = ConsoleCtrHandler;
					SetConsoleCtrlHandler(handler, add: true);
					Console.Write("> ");
					string line = Console.ReadLine();
					if (line == null)
					{
						System.Threading.Thread.Sleep(5000);
						continue;
					}
					switch (line.Split(' ')[0])
					{
						case "exit":
							GameServer.KeepRunning = false;
							continue;
						case "totemHonor":
							if (TotemHonorMgr.ReLoad())
								Console.WriteLine("Done");
							else
								Console.WriteLine("Error");
							continue;
						case "toteminfo":
							if (TotemMgr.ReLoad())
							{
								Console.WriteLine("OK");
							}
							else
							{
								Console.WriteLine("NO");
							}
							continue;
						case "cp":
							{
								GameClient[] clients = GameServer.Instance.GetAllClients();
								int clientCount = ((clients != null) ? clients.Length : 0);
								GamePlayer[] players = WorldMgr.GetAllPlayers();
								int playerCount = ((players != null) ? players.Length : 0);
								List<BaseRoom> allUsingRoom = RoomMgr.GetAllUsingRoom();
								int roomCount = 0;
								int gameCount = 0;
								foreach (BaseRoom r in allUsingRoom)
								{
									if (!r.IsEmpty)
									{
										roomCount++;
										if (r.IsPlaying)
										{
											gameCount++;
										}
									}
								}
								double memoryCount = GC.GetTotalMemory(forceFullCollection: false);
								Console.WriteLine($"Total Clients/Players:{clientCount}/{playerCount}");
								Console.WriteLine($"Total Rooms/Games:{roomCount}/{gameCount}");
								Console.WriteLine($"Total Momey Used:{memoryCount / 1024.0 / 1024.0} MB");
								continue;
							}
						case "shutdown":
							_count = 6;
							_timer = new Timer(ShutDownCallBack, null, 0, 60000);
							continue;
						case "clear":
							Console.Clear();
							continue;
						case "thoitrang":
							if (AvatarColectionMgr.ReLoad())
							{
								Console.WriteLine("Reloaded");
							}
							else
							{
								Console.WriteLine("Error");
							}
							continue;
						case "ball&reload":
							if (BallMgr.ReLoad())
							{
								Console.WriteLine("Ball info is Reload!");
							}
							else
							{
								Console.WriteLine("Ball info is Error!");
							}
							continue;
						case "drop&reload":
							if (DropMgr.ReLoad())
							{
								Console.WriteLine("Drop info is Reload!");
							}
							else
							{
								Console.WriteLine("Drop info is Error!");
							}
							continue;
						case "map&reload":
							if (MapMgr.ReLoadMap())
							{
								Console.WriteLine("Map info is Reload!");
							}
							else
							{
								Console.WriteLine("Map info is Error!");
							}
							continue;
						case "title&reload":
							if (NewTitleMgr.ReLoad())
								Console.WriteLine("Reload NewTitle Success!");
							else
								Console.WriteLine("Reload NewTitle Error - Please Check Again!");
							continue;
						case "mapserver&reload":
							if (MapMgr.ReLoadMapServer())
							{
								Console.WriteLine("mapserver info is Reload!");
							}
							else
							{
								Console.WriteLine("mapserver info is Error!");
							}
							continue;
						case "prop&reload":
							if (PropItemMgr.Reload())
							{
								Console.WriteLine("prop info is Reload!");
							}
							else
							{
								Console.WriteLine("prop info is Error!");
							}
							continue;
						case "item&reload":
							if (ItemMgr.ReLoad())
							{
								Console.WriteLine("item info is Reload!");
							}
							else
							{
								Console.WriteLine("item info is Error!");
							}
							continue;
						case "shop&reload":
							if (ShopMgr.ReLoad())
							{
								Console.WriteLine("shop info is Reload!");
							}
							else
							{
								Console.WriteLine("shop info is Error!");
							}
							continue;
						#region Reload By Hungg
						case "reloadActive":
							if (ActiveMgr.ReLoad())
							{
								Console.WriteLine("Reload ActiveMgr Suceess.");
							}
							else
							{
								Console.WriteLine("Reload ActiveMgr Failed.");
							}
							continue;
						case "hapdanA":
							if (GmActivityMgr.ReLoad(true))
							{
								Console.WriteLine("Reload With Rescan = True");
							}
							else
							{
								Console.WriteLine("Error");
							}
							continue;
						case "hapdanB":
							if (GmActivityMgr.ReLoad(false))
							{
								Console.WriteLine("Reload With Rescan = False");
							}
							else
							{
								Console.WriteLine("Error");
							}
							continue;
						case "petskill":
							if (PetMgr.ReLoad())
							{
								Console.WriteLine("PetMgr Reload Success!");
							}
							else
							{
								Console.WriteLine("PetMgr Reload Error!");
							}
							continue;
						case "mission":
							if (MissionInfoMgr.Reload())
							{
								Console.WriteLine("Mission Reload Sucess!");
							}
							else
							{
								Console.WriteLine("Mission Reload Error!");
							}
							continue;
						case "pve":
							if (PveInfoMgr.ReLoad())
							{
								Console.WriteLine("PVE Reload Sucess!");
							}
							else
							{
								Console.WriteLine("PVE Reload Error!");
							}
							continue;
						case "itembox":
							if (ItemBoxMgr.ReLoad())
							{
								Console.WriteLine("ItemBox Reload Success!");
							}
							else
							{
								Console.WriteLine("ItemBox Reload Error!");
							}
							continue;
						case "eventaward":
							if (EventAwardMgr.ReLoad())
							{
								Console.WriteLine("EventAward Reload Success!");
							}
							else
							{
								Console.WriteLine("EventAward Reload Error!");
							}
							continue;
						case "goldequip":
							if (GoldEquipMgr.ReLoad())
							{
								Console.WriteLine("GoldEquip Reload Success!");
							}
							else
							{
								Console.WriteLine("GoldEquip Reload Error!");
							}
							continue;
						case "strengthen":
							if (StrengthenMgr.ReLoad())
							{
								Console.WriteLine("Strengthen Reload Success!");
							}
							else
							{
								Console.WriteLine("Strengthen Reload Error!");
							}
							continue;
						#endregion
						case "quest&reload":
							if (QuestMgr.ReLoad())
							{
								Console.WriteLine("quest info is Reload!");
							}
							else
							{
								Console.WriteLine("quest info is Error!");
							}
							continue;
						case "npc&reload":
							if (NPCInfoMgr.ReLoad())
							{
								Console.WriteLine("npc info is Reload!");
							}
							else
							{
								Console.WriteLine("npc info is Error!");
							}
							continue;
						case "fusion&reload":
							if (FusionMgr.ReLoad())
							{
								FusionCombined.ListCombinedFusion();
								Console.WriteLine("fusion info is Reload!");
							}
							else
							{
								Console.WriteLine("fusion info is Error!");
							}
							continue;
						case "consortia&reload":
							if (ConsortiaMgr.ReLoad())
							{
								Console.WriteLine("consortiaMgr info is Reload!");
							}
							else
							{
								Console.WriteLine("consortiaMgr info is Error!");
							}
							continue;
						case "rate&reload":
							if (RateMgr.ReLoad())
							{
								Console.WriteLine("Rate Rate is Reload!");
							}
							else
							{
								Console.WriteLine("Rate Rate is Error!");
							}
							continue;
						case "fight&reload":
							if (FightRateMgr.ReLoad())
							{
								Console.WriteLine("FightRateMgr is Reload!");
							}
							else
							{
								Console.WriteLine("FightRateMgr is Error!");
							}
							continue;
						case "dailyaward&reload":
							if (AwardMgr.ReLoad())
							{
								Console.WriteLine("dailyaward is Reload!");
							}
							else
							{
								Console.WriteLine("dailyaward is Error!");
							}
							continue;
						case "dotbien":
							{
								if (SubActiveMgr.ReLoad())
									Console.WriteLine("Reload SubActive Success.");
								else
									Console.WriteLine("Reload SubActive Error.");
							}
							continue;
						case "language&reload":
							if (LanguageMgr.Reload(""))
							{
								Console.WriteLine("language is Reload!");
							}
							else
							{
								Console.WriteLine("language is Error!");
							}
							continue;
						case "strengthen&reload":
							if (StrengthenMgr.ReLoad())
							{
								Console.WriteLine("Strengthen Info is Reload!");
							}
							else
							{
								Console.WriteLine("Strengthen Info is Error!");
							}
							continue;
						case "itembox&reload":
							if (ItemBoxMgr.ReLoad())
							{
								Console.WriteLine("ItemBoxMgr is Reload!");
							}
							else
							{
								Console.WriteLine("ItemBoxMgr is Error!");
							}
							continue;
						case "ctask&reload":
							if (ConsortiaTaskMgr.Init())
							{
								Console.WriteLine("ConsortiaTaskMgr is Reload!");
							}
							else
							{
								Console.WriteLine("ConsortiaTaskMgr is Error!");
							}
							continue;
						case "pet&reload":
							if (PetMgr.Init())
							{
								Console.WriteLine("PetMgr is Reload!");
							}
							else
							{
								Console.WriteLine("PetMgr is Error!");
							}
							continue;
						case "cfg&reload":
							ConfigurationManager.RefreshSection("appSettings");
							Console.WriteLine("Configuration file is Reload!");
							continue;
						case "gp&reload":
							GameProperties.Refresh();
							Console.WriteLine("Game Properties is Reload!");
							continue;
						case "eventlive&reload":
							if (EventLiveMgr.ReLoad())
							{
								Console.WriteLine("EventLiveMgr is Reload!");
							}
							else
							{
								Console.WriteLine("EventLiveMgr is Error!");
							}
							continue;
						case "commands&reload":
							if (CommandsMgr.Init())
							{
								Console.WriteLine("CommandsMgr is Reload!");
							}
							else
							{
								Console.WriteLine("CommandsMgr is Error!");
							}
							continue;
						case "savemap":
							continue;
						case "capnhatlucchien":
							{
                                GmActivityMgr.ScanAction();
                                GmActivityMgr.DoAction();
                                Console.WriteLine($"[GM] Cap nhat luc chien thanh cong ");
                            }
                            continue;
						case "openHutGa":
							{
                                LittleGameWorldMgr.OpenLittleGame();
                            }
							continue;
                        case "closeHutGa":
                            {
                                LittleGameWorldMgr.CloseLittleGame();
                            }
                            continue;
                        case "closeWb":
                            {
                                Center.Server.WorldMgr.WorldBossRoomClose();
                                Center.Server.WorldMgr.WorldBossClose();
                                //Center.Server.CenterServer.SendRoomClose(0);
                                //Center.Server.SendUpdateRank(true);
                            }
                            continue;
                        case "openWb":
                            {
                                Center.Server.WorldMgr.SetupWorldBoss(0);
                                //Center.Server.WorldMgr.WorldBossClearRank();
                                //SendPrivateInfo();
                                //SendSystemNotice("Boss Cuồng long sẽ mở sau 1 phút nữa, chuẩn bị chiến đấu.");
                            }
                            continue;
                        case "test":
                            {
								if (LittleGameWorldMgr.IsOpen)
								{
									Console.ForegroundColor = ConsoleColor.Green;
									Console.Write("Hut ga da h0at d0ng");
									Console.ResetColor();
								}
								else
								{
									Console.ForegroundColor = ConsoleColor.Green;
									Console.Write("Hut ga chua h0at d0ng");
									Console.ResetColor();
								}
								continue;
                            }
						case "task":
                            {
								TaskMgr.Init();
								Console.ForegroundColor = ConsoleColor.Green;
								Console.Write("Little Game Has Reloaded");
								Console.ResetColor();
								continue;
                            }
                        case "resettopmoonlight":
                            GameServer.Instance.resettopoverride();
                            Console.WriteLine("da reset top ruong!");
                            continue;
                        case "reloadall":
                            {
                                ConfigurationManager.RefreshSection("appSettings");
                                Console.WriteLine("Dang tien hanh reload toan bo thong tin Server!");
                                GameProperties.Refresh();
                                Console.WriteLine("Game Properties is Reload!");
                                if (EventLiveMgr.ReLoad())
                                {
                                    Console.WriteLine("EventLiveMgr is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("EventLiveMgr is Error!");
                                }
                                if (NewTitleMgr.ReLoad())
                                {
                                    Console.WriteLine("NewTitleMgr is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("NewTitleMgr is Error!");
                                }
                                if (PetMgr.Init())
                                {
                                    Console.WriteLine("PetMgr is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("PetMgr is Error!");
                                }
                                if (ItemBoxMgr.ReLoad())
                                {
                                    Console.WriteLine("ItemBoxMgr is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("ItemBoxMgr is Error!");
                                }

                                if (LanguageMgr.Reload(""))
                                {
                                    Console.WriteLine("language is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("language is Error!");
                                }

                                if (FusionMgr.ReLoad())
                                {
                                    FusionCombined.ListCombinedFusion();
                                    Console.WriteLine("fusion info is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("fusion info is Error!");
                                }

                                if (NPCInfoMgr.ReLoad())
                                {
                                    Console.WriteLine("npc info is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("npc info is Error!");
                                }

                                if (DropMgr.ReLoad())
                                {
                                    Console.WriteLine("Drop info is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("Drop info is Error!");
                                }

                                if (ItemMgr.ReLoad())
                                {
                                    Console.WriteLine("item info is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("item info is Error!");
                                }

                                if (ShopMgr.ReLoad())
                                {
                                    Console.WriteLine("shop info is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("shop info is Error!");
                                }

                                if (MissionInfoMgr.Reload())
                                {
                                    Console.WriteLine("Mission Reload Sucess!");
                                }
                                else
                                {
                                    Console.WriteLine("Mission Reload Error!");
                                }

                                if (ItemBoxMgr.ReLoad())
                                {
                                    Console.WriteLine("ItemBox Reload Success!");
                                }
                                else
                                {
                                    Console.WriteLine("ItemBox Reload Error!");
                                }
                                if (EventAwardMgr.ReLoad())
                                {
                                    Console.WriteLine("EventAward Reload Success!");
                                }
                                else
                                {
                                    Console.WriteLine("EventAward Reload Error!");
                                }

                                if (QuestMgr.ReLoad())
                                {
                                    Console.WriteLine("quest info is Reload!");
                                }
                                else
                                {
                                    Console.WriteLine("quest info is Error!");
                                }

                                if (PveInfoMgr.ReLoad())
                                {
                                    Console.WriteLine("PVE Reload Sucess!");
                                }
                                else
                                {
                                    Console.WriteLine("PVE Reload Error!");
                                }
                                Console.WriteLine("");
                                Console.WriteLine("reload tat ca thong tin thanh cong!");
                                continue;
                            }
                    }
					if (line.Length <= 0)
					{
						continue;
					}
					if (line[0] == '/')
					{
						line = line.Remove(0, 1);
						line = line.Insert(0, "&");
					}
					try
					{
						if (!CommandMgr.HandleCommandNoPlvl(client, line))
						{
							Console.WriteLine("Unknown command: " + line);
						}
					}
					catch (Exception ex)
					{
						Console.WriteLine(ex.ToString());
					}
				end_IL_0054:;
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
			}
			if (GameServer.Instance != null)
			{
				GameServer.Instance.Stop();
			}
			LogManager.Shutdown();
		}

		private static void ShutDownCallBack(object state)
		{
			_count--;
			Console.WriteLine($"Server will shutdown after {_count} mins!");
			GameClient[] allClients = GameServer.Instance.GetAllClients();
			foreach (GameClient c in allClients)
			{
				if (c.Out != null)
				{
					c.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}{1}{2}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDown1"), _count, LanguageMgr.GetTranslation("Game.Service.actions.ShutDown2")));
				}
			}
			if (_count == 0)
			{
				_timer.Dispose();
				_timer = null;
				GameServer.Instance.Stop();
				Console.WriteLine("Server has stopped!");
			}
		}

		[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall)]
		private static extern int SetConsoleCtrlHandler(ConsoleCtrlDelegate HandlerRoutine, bool add);

		private static int ConsoleCtrHandler(ConsoleEvent e)
		{
			SetConsoleCtrlHandler(handler, add: false);
			if (GameServer.Instance != null)
			{
				GameServer.Instance.Stop();
			}
			return 0;
		}
	}
}
