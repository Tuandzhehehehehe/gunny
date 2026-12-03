using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Bussiness;
using Game.Server.GameObjects;
using Game.Server.Packets;

namespace Game.Server.Game.Server
{
    public class CheckClickerMan
    {
        private const int WM_CLOSE = 16;

        private static readonly string[] ClickerManKeywords = { "clickerman", "ClickerMan", "Clicker" };

        [DllImport("user32.dll")]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        [DllImport("user32.dll")]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        public void CheckAndCloseClickerMan()
        {
            GameClient[] allClients = GameServer.Instance.GetAllClients();
            foreach (GameClient client in allClients)
            {
                foreach (Process process in Process.GetProcesses())
                {
                    if (process.MainWindowHandle != IntPtr.Zero)
                    {
                        string windowText = GetWindowText(process.MainWindowHandle);
                        if (ClickerManKeywords.Any(keyword => windowText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0))
                        {
                            process.Kill();
                            BandAcc(client);
                            SendMessage(process.MainWindowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                        }
                    }
                }
            }
        }

        private string GetWindowText(IntPtr hWnd)
        {
            int length = GetWindowTextLength(hWnd);
            if (length > 0)
            {
                StringBuilder sb = new StringBuilder(length + 1);
                GetWindowText(hWnd, sb, sb.Capacity);
                return sb.ToString();
            }
            return string.Empty;
        }

        public void BandAcc(GameClient client)
        {
            string forbidReason = "Tài khoản bị khoá vì sử dụng phần mềm ClickerMan";
            DateTime now = DateTime.Now;
            ManageBussiness manageBussiness = new ManageBussiness();
            GamePlayer player = client.Player;

            if (player == null) return;

            int banDuration;
            if (player.PlayerCharacter.CountBand == 0) banDuration = 1;
            else if (player.PlayerCharacter.CountBand == 1) banDuration = 3;
            else if (player.PlayerCharacter.CountBand == 2) banDuration = 7;
            else if (player.PlayerCharacter.CountBand >= 3) banDuration = 30;
            else return;  // Nếu số lần cấm chưa đạt điều kiện, không thực hiện gì cả.

            player.PlayerCharacter.CountBand++;
            client.Player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {banDuration} ngày! \r Do sử dụng phần mềm thứ ba, can thiệp vào game!】<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>");

            using (StreamWriter streamWriter = new StreamWriter("logs/BandAccBatClickerMan.txt", append: true))
            {
                streamWriter.WriteLine($"[{now}] - Tài khoản : {player.PlayerCharacter.UserName} đã bị khoá {banDuration} ngày. Số lần bị Band là {player.PlayerCharacter.CountBand} lần.");
            }

            manageBussiness.ForbidPlayerByUserID(player.PlayerId, now.AddDays(banDuration), isExist: false, forbidReason);
            client.Disconnect();
        }
    }
}
