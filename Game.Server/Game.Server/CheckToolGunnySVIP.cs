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
    public class CheckToolGunnySVIP
    {
        private const int WM_CLOSE = 0x0010; // Mã số của thông điệp WM_CLOSE

        private int numDay;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        public void CheckAndCloseToolGunnySVIP()
        {
            // Lấy tất cả các client từ game server
            GameClient[] allClients = GameServer.Instance.GetAllClients();
            foreach (GameClient client in allClients)
            {
                // Lấy danh sách tất cả các tiến trình đang chạy
                Process[] processes = Process.GetProcesses();
                foreach (Process process in processes)
                {
                    // Lấy handle của cửa sổ chính của tiến trình
                    IntPtr mainWindowHandle = process.MainWindowHandle;

                    // Nếu không có handle cửa sổ chính thì tiếp tục vòng lặp
                    if (mainWindowHandle == IntPtr.Zero)
                    {
                        continue;
                    }

                    // Lấy văn bản của cửa sổ chính
                    int windowTextLength = GetWindowTextLength(mainWindowHandle);
                    StringBuilder stringBuilder = new StringBuilder(windowTextLength + 1);
                    GetWindowText(mainWindowHandle, stringBuilder, stringBuilder.Capacity);
                    string text = stringBuilder.ToString();

                    // Kiểm tra nếu văn bản của cửa sổ chứa "ToolGunnySVIP" hoặc liên quan
                    if (text.IndexOf("ToolGunnySVIP", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("cheat", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("ToolGunny", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Tool", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Cấu hình Dame ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Cấu hình xóa rác", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Gỡ mã kích hoạt", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Tạo cấu hình mới", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Kiểu auto", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Cấu hình auto", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Hack", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        // Nếu có liên quan đến ToolGunnySVIP hoặc gian lận, thực hiện hành động
                        if (process != null)
                        {
                            try
                            {
                                process.Kill();
                                Console.WriteLine($"Terminated process: {process.ProcessName} (ID: {process.Id})");

                                // Thực hiện hành động với client bị phát hiện
                                BandAcc(client);

                                // Gửi thông điệp đóng cửa sổ
                                SendMessage(mainWindowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Failed to terminate process {process.ProcessName}: {ex.Message}");
                            }
                        }
                    }
                }
            }
        }

        public void BandAcc(GameClient client)
        {
            string forbidReason = "Tài khoản bị khoá vì sử dụng phần mềm gian lận.";
            DateTime now = DateTime.Now;
            using (StreamWriter streamWriter = new StreamWriter("logs/BandAccToolGunnySVIP.txt", append: true))
            {
                ManageBussiness manageBussiness = new ManageBussiness();
                GamePlayer player = client.Player;
                if (player != null)
                {
                    // Xác định số ngày khóa tài khoản dựa trên số lần bị cấm
                    int bandCount = player.PlayerCharacter.CountBand;
                    switch (bandCount)
                    {
                        case 0:
                            numDay = 1;
                            break;
                        case 1:
                            numDay = 3;
                            break;
                        case 2:
                            numDay = 7;
                            break;
                        case 3:
                            numDay = 30;
                            break;
                        default:
                            numDay = 3650;
                            break;
                    }

                    // Cập nhật số lần bị cấm và ghi vào file log
                    player.PlayerCharacter.CountBand++;
                    streamWriter.WriteLine($"[{now}] - Tài khoản: {player.PlayerCharacter.UserName} đã bị khóa {numDay} ngày. Số lần bị Band: {player.PlayerCharacter.CountBand}.");

                    // Gửi thông điệp cho người chơi
                    player.Out.SendMessage(eMessageType.ALERT, $"<FONT SIZE='17' FACE='Arial' COLOR='#FF0000'>【Tài khoản của bạn đã bị Khoá {numDay} ngày! \r Do sử dụng phần mềm gian lận!】</FONT>");

                    // Thực hiện cấm người chơi
                    manageBussiness.ForbidPlayerByUserID(player.PlayerId, now.AddDays(numDay), isExist: false, forbidReason);

                    // Ngắt kết nối người chơi
                    client.Disconnect();
                }
            }
        }
    }
}
