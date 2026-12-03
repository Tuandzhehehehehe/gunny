using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Bussiness;
using Game.Server.GameObjects;
using Game.Server.Packets;

namespace Game.Server.Game.Server
{
	public class CheckCheatEngine
	{
		private const int WM_CLOSE = 16;

		private int numDay;

		[DllImport("user32.dll")]
		private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

		[DllImport("user32.dll")]
		private static extern int GetWindowTextLength(IntPtr hWnd);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

		public void CheckAndCloseCheatEngine()
		{
			GameClient[] allClients = GameServer.Instance.GetAllClients();
			GameClient[] array = allClients;
			foreach (GameClient client in array)
			{
				Process[] processes = Process.GetProcesses();
				Process[] array2 = processes;
				foreach (Process process in array2)
				{
					IntPtr mainWindowHandle = process.MainWindowHandle;
					if (!(mainWindowHandle != IntPtr.Zero))
					{
						continue;
					}
					int windowTextLength = GetWindowTextLength(mainWindowHandle);
					StringBuilder stringBuilder = new StringBuilder(windowTextLength + 1);
					GetWindowText(mainWindowHandle, stringBuilder, stringBuilder.Capacity);
					string text = stringBuilder.ToString();
					if (text.IndexOf("cheat", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Engine", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hack", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (process == null)
						{
							return;
						}
						process.Kill();
						BandAcc(client);
						SendMessage(mainWindowHandle, 16u, IntPtr.Zero, IntPtr.Zero);
					}
				}
			}
		}


		public void BandAcc(GameClient client)
		{
			string forbidReason = "Tài khoản bị khoá , sử dụng phần mềm CheatHack";
			DateTime now = DateTime.Now;
			StreamWriter streamWriter = new StreamWriter("logs/BandAccBatCheatEngine.txt", append: true);
			ManageBussiness manageBussiness = new ManageBussiness();
			GamePlayer player = client.Player;
			if (player != null && player.PlayerCharacter.CountBand == 0)
			{
				numDay = 1;
				client.Player.PlayerCharacter.CountBand++;
				streamWriter.WriteLine(string.Format($"[{now}] - Tài khoản : {client.Player.PlayerCharacter.UserName} đã bị khoá {numDay} ngày. Số lần bị Band là {client.Player.PlayerCharacter.CountBand} lần."));
				streamWriter.Close();
				client.Player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {numDay} ngày! \r Do sử dụng phần mềm thứ ba , can thiệp vào game!】<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>");
				manageBussiness.ForbidPlayerByUserID(client.Player.PlayerId, now.AddDays(numDay), isExist: false, forbidReason);
			}
			else
			{
				GamePlayer player2 = client.Player;
				if (player2 != null && player2.PlayerCharacter.CountBand == 1)
				{
					numDay = 3;
					client.Player.PlayerCharacter.CountBand++;
					streamWriter.WriteLine(string.Format($"[{now}] - Tài khoản : {client.Player.PlayerCharacter.UserName} đã bị khoá {numDay} ngày. Số lần bị Band là {client.Player.PlayerCharacter.CountBand} lần."));
					streamWriter.Close();
					client.Player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {numDay} ngày! \r Do sử dụng phần mềm thứ ba , can thiệp vào game!】<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>");
					manageBussiness.ForbidPlayerByUserID(client.Player.PlayerId, now.AddDays(numDay), isExist: false, forbidReason);
				}
				else
				{
					GamePlayer player3 = client.Player;
					if (player3 != null && player3.PlayerCharacter.CountBand == 2)
					{
						numDay = 7;
						client.Player.PlayerCharacter.CountBand++;
						streamWriter.WriteLine(string.Format($"[{now}] - Tài khoản : {client.Player.PlayerCharacter.UserName} đã bị khoá {numDay} ngày. Số lần bị Band là {client.Player.PlayerCharacter.CountBand} lần."));
						streamWriter.Close();
						client.Player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {numDay} ngày! \r Do sử dụng phần mềm thứ ba , can thiệp vào game!】<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>");
						manageBussiness.ForbidPlayerByUserID(client.Player.PlayerId, now.AddDays(numDay), isExist: false, forbidReason);
					}
					else
					{
						GamePlayer player4 = client.Player;
						if (player4 != null && player4.PlayerCharacter.CountBand == 3)
						{
							numDay = 30;
							client.Player.PlayerCharacter.CountBand++;
							streamWriter.WriteLine(string.Format($"[{now}] - Tài khoản : {client.Player.PlayerCharacter.UserName} đã bị khoá {numDay} ngày. Số lần bị Band là {client.Player.PlayerCharacter.CountBand} lần."));
							streamWriter.Close();
							client.Player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {numDay} ngày! \r Do sử dụng phần mềm thứ ba , can thiệp vào game!】<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>");
							manageBussiness.ForbidPlayerByUserID(client.Player.PlayerId, now.AddDays(numDay), isExist: false, forbidReason);
						}
						else
						{
							GamePlayer player5 = client.Player;
							if (player5 != null && player5.PlayerCharacter.CountBand >= 4)
							{
								numDay = 3650;
								client.Player.PlayerCharacter.CountBand++;
								streamWriter.WriteLine(string.Format($"[{now}] - Tài khoản : {client.Player.PlayerCharacter.UserName} đã bị khoá {numDay} ngày. Số lần bị Band là {client.Player.PlayerCharacter.CountBand} lần."));
								streamWriter.Close();
								client.Player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {numDay} ngày! \r Do sử dụng phần mềm thứ ba , can thiệp vào game!】<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>");
								manageBussiness.ForbidPlayerByUserID(client.Player.PlayerId, now.AddDays(numDay), isExist: false, forbidReason);
							}
						}
					}
				}
			}
			client.Disconnect();
		}
	}
}
