using System;
using System.Collections;
using System.Configuration;
using System.Reflection;
using Bussiness.Protocol;
using Center.Server;
using Game.Base;
using Game.Service;
using log4net;

namespace Center.Service.actions
{
	public class ConsoleStart : IAction
	{
		private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		public string HelpStr => ConfigurationSettings.AppSettings["HelpStr"];

		public string Name => "--start";

		public string Syntax => "--start [-config=./config/serverconfig.xml]";

		public string Description => "Starts the DOL server in console mode";

		private static bool StartServer()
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
            Console.Title = "CENTER | DDTANK 3.8 | 2024";
			return CenterServer.Instance.Start();
		}

		public void OnAction(Hashtable parameters)
		{
			CenterServer.CreateInstance(new CenterServerConfig());
			StartServer();
			ConsoleClient client = new ConsoleClient();
			bool run = true;
			while (run)
			{
				try
				{
					//Console.Write("> ");
					string line = Console.ReadLine();
					if (line == null)
					{
						System.Threading.Thread.Sleep(5000);
						continue;
					}
					string[] para = line.Split('&');
					switch (para[0].ToLower())
					{
					case "exit":
						run = false;
						continue;
					case "notice":
						if (para.Length < 2)
						{
							Console.WriteLine("You need enter a valid parameter!");
						}
						else
						{
							CenterServer.Instance.SendSystemNotice(para[1]);
						}
						continue;
                        case "openworldboss":
							{
                                WorldMgr.SetupWorldBoss(0);
                                WorldMgr.WorldBossClearRank();
                                CenterServer.Instance.SendPrivateInfo();
                                CenterServer.Instance.SendSystemNotice("Boss Cuồng long sẽ mở sau 1 phút nữa, chuẩn bị chiến đấu.");
                            }
                        continue;
                        case "closeworldboss":
                            {
                                WorldMgr.WorldBossRoomClose();
                                WorldMgr.WorldBossClose();
                                CenterServer.Instance.SendRoomClose(0);
                                CenterServer.Instance.SendUpdateRank(true);
                            }
                            continue;
                        case "reload":
						if (para.Length < 2)
						{
							Console.WriteLine("You need enter a valid parameter!");
						}
						else
						{
							CenterServer.Instance.SendReload(para[1]);
						}
						continue;
					case "shutdown":
						CenterServer.Instance.SendShutdown();
						continue;
					case "help":
						Console.WriteLine(HelpStr);
						continue;
					case "AAS":
						if (para.Length < 2)
						{
							Console.WriteLine("You need enter TRUE or FALSE in parameter!");
						}
						else
						{
							CenterServer.Instance.SendAAS(bool.Parse(para[1]));
						}
						continue;
					case "reloadnotice":
						WorldMgr.LoadNotice("");
						Console.WriteLine("Notice reloaded!");
						continue;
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
					catch (Exception e)
					{
						Console.WriteLine(e.ToString());
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine("Error:" + ex.ToString());
				}
			}
			if (CenterServer.Instance != null)
			{
				CenterServer.Instance.Stop();
			}
		}

		public void Reload(eReloadType type)
		{
		}
	}
}
