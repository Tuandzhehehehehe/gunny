using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Threading;
using System.Windows.Forms;
using Bussiness;
using Game.Base.Packets;
using Game.Server;
using Game.Server.Game.Server;
using Game.Server.GameObjects;
using Game.Server.Managers;
using Game.Server.Packets;

namespace Game.Service
{
    public class HelperForm : Form
    {
        private static HelperForm form;

        private int? remainingTime = null;

        private static bool IsSecondsEnabled;

        private static int _minutes;

        private static int _seconds;

        private static int userid;

        private static string username;

        private CheckCheatEngine checkCheatEngine = new CheckCheatEngine();

        private CheckClickerMan CheckClickerMan = new CheckClickerMan();
        private CheckToolGunnySVIP CheckToolGunnySVIP = new CheckToolGunnySVIP();

        private IContainer components = null;

        public TextBox textBox_load;

        private System.Windows.Forms.Timer mainWorker;

        private System.Windows.Forms.Timer countdownTimer;

        private static System.Threading.Timer _timer;

        private Button btn_AddValuePlayer;

        private Button restart;

        private GroupBox groupBox1;

        private GroupBox groupBox2;

        private GroupBox GroupBox_InfoPlayer;

        private GroupBox groupBox4;

        private Label label3;

        private Label label4;

        private Label label5;

        private Label label7;

        private Label label8;

        private GroupBox groupBox5;

        private TextBox textBox_LeKim;

        private TextBox textBox_FightPower;

        private TextBox textBox_OnlineTime;

        private TextBox textBox_CharmGP;

        private TextBox textBox_GP;

        private TextBox textBox_Level;

        private TextBox textBox_Money;

        private TextBox textBox_Gold;

        private TextBox textBox_HuanChuong;

        private Label label9;

        private TextBox textBox_VipLevel;

        private TextBox textBox_VipExp;

        private GroupBox groupBox6;

        private TextBox textBox_CoinWeb;

        private GroupBox groupBox3;

        private GroupBox groupBox8;

        private Button btn_KickPlayer;

        private Label labelCheckOnline;

        private GroupBox groupBox7;

        private ListBox ListPlayers;

        private Button button2;

        private Button button3;

        private Button button4;

        private TextBox Notice;

        private Button button5;

        private Button button6;

        private Button button7;

        private Button button8;

        private Button button9;

        private Button btn_ChotTop;

        private Label label13;

        private ToolTip Tips;

        public TextBox time;

        private TabControl tabControl_Server;

        private TabPage tabPage1;

        private TabPage tabPage2;

        private Button button10;

        private Button btn_BandChat;

        private TabPage tabPage3;

        private Button btn_shutdown;

        private ComboBox comboBoxValue;

        private Button btn_AddValueAllPlayer;

        private Button button11;

        private GroupBox groupBox9;

        private TextBox textBox1;

        private Button button12;

        private Button button13;

        private GroupBox groupBox_0;

        public TextBox textBox2;

        private Button button14;

        private Button button15;

        private Button button16;

        private Button button17;

        private Button button18;

        private Button button19;

        private GroupBox groupBox_1;

        private GroupBox groupBox_2;

        private FlowLayoutPanel flowLayoutPanel1;

        private Label label12;

        private TextBox textBox_UserName;

        private Panel panel1;

        private Panel panel4;

        private Panel panel3;

        private Panel panel28;

        private Panel panel29;

        private Panel panel30;

        private Label label22;

        private Panel panel2;

        private Panel panel5;

        private Panel panel6;

        private Label label14;

        private TextBox textBox4;

        private TextBox textBox6;

        private Panel panel7;

        private Panel panel8;

        private TextBox textBox5;

        private Panel panel9;

        private Label label15;

        private Panel panel10;

        private Panel panel11;

        private TextBox textBox7;

        private Panel panel12;

        private Label label16;

        private Panel panel13;

        private Panel panel14;

        private TextBox textBox8;

        private Panel panel15;

        private Label label17;

        private Panel panel16;

        private Panel panel17;

        private TextBox textBox9;

        private Panel panel18;

        private Label label18;

        private Panel panel19;

        private Panel panel20;

        private TextBox textBox_0;

        private Panel panel21;

        private Label label19;

        private Panel panel22;

        private Panel panel23;

        private TextBox textBox_1;

        private Panel panel24;

        private Label label20;

        private Panel panel25;

        private Panel panel26;

        private TextBox textBox_2;

        private Panel panel27;

        private Label label21;

        private Panel panel31;

        private Panel panel32;

        private TextBox textBox_3;

        private Panel panel33;

        private Label label23;

        private Panel panel34;

        private Panel panel35;

        private TextBox textBox_4;

        private Panel panel36;

        private Label label24;

        private Panel panel37;

        private Panel panel38;

        private TextBox textBox_5;

        private Panel panel39;

        private Label label25;

        private Panel panel40;

        private Panel panel41;

        private TextBox textBox_6;

        private Panel panel42;

        private Label label26;

        private Panel panel43;

        private Panel panel44;

        private TextBox textBox_7;

        private Panel panel45;

        private Label label27;

        private Panel panel46;

        private Panel panel47;

        private TextBox textBox_8;

        private Panel panel48;

        private Label label28;

        private Panel panel49;

        private Panel panel50;

        private TextBox textBox_9;

        private Panel panel51;

        private Label label29;

        private Panel panel52;

        private Panel panel53;

        private TextBox textBox_10;

        private Panel panel54;

        private Label label30;

        private Panel panel55;

        private Panel panel56;

        private TextBox textBox_11;

        private Panel panel57;

        private Label label31;

        private Panel panel58;

        private Panel panel59;

        private TextBox textBox_12;

        private Panel panel60;

        private Label label32;

        private Panel panel61;

        private Panel panel62;

        private TextBox textBox_13;

        private Panel panel63;

        private Label label33;

        private Panel panel64;

        private Panel panel65;

        private TextBox textBox_14;

        private Panel panel66;

        private Label label34;

        private Panel panel67;

        private Panel panel68;

        private TextBox textBox_15;

        private Panel panel69;

        private Label label35;

        private Button button20;

        private Panel panel70;

        private Panel panel71;

        private TextBox textBox_16;

        private Panel panel72;

        private Label label36;

        private Panel panel73;

        private Panel panel74;

        private TextBox textBox_17;

        private Panel panel75;

        private Label label37;

        private Panel panel76;

        private Panel panel77;

        private TextBox textBox_18;

        private Panel panel78;

        private Label label38;

        private Panel panel79;

        private Panel panel80;

        private Panel panel81;

        private Label label39;

        private Panel panel82;

        private Panel panel83;

        private Panel panel84;

        private Label label40;

        private Panel panel85;

        private Panel panel86;

        private Panel panel87;

        private Label label41;

        private Panel panel88;

        private Panel panel89;

        private Panel panel90;

        private Label label42;

        private Panel panel91;

        private Panel panel92;

        private TextBox textBox_19;

        private Panel panel93;

        private Label label43;

        private Panel panel94;

        private Panel panel95;

        private TextBox textBox_20;

        private Panel panel96;

        private Label label44;

        private Panel panel97;

        private Panel panel98;

        private TextBox textBox_21;

        private Panel panel99;

        private Label label45;

        private Panel panel100;

        private Panel panel101;

        private TextBox textBox_22;

        private Panel panel102;

        private Label label46;

        private Button button21;

        private Button button23;

        private Button button24;

        private Button button25;

        private Button button26;

        private Button button27;

        private Button button28;

        private Button button29;

        private Button button30;

        private Button button31;

        private Button button32;

        private Button button33;

        private Button button34;

        private Button button35;

        private Button button36;

        private Button button37;

        private Button button38;

        private Button button39;

        private Button button40;

        private Button button41;

        private Button button42;

        private Button button43;

        private Button button45;

        private Button button46;

        private Button button47;

        private Button button52;

        private Button button53;

        private Button button54;

        private Button button55;

        private CheckBox checkBox1;

        private CheckBox checkBox2;

        private CheckBox checkBox3;
        private Label label6;
        private Label label;
        private Label label2;
        private Button button1;
        private CheckBox checkBox4;

        public HelperForm()
        {
            try
            {
                InitializeComponent();
                base.StartPosition = FormStartPosition.CenterScreen;
                base.FormBorderStyle = FormBorderStyle.FixedDialog;
                form = this;
                Tips.SetToolTip(btn_ChotTop, "TOP [Lực Chiến | Online | TOP Nạp \r | TOP Tiêu Xu | Cấp Nhân Vật | Hấp Dẫn]");
                Tips.SetToolTip(btn_AddValuePlayer, "Add giá trị tự chọn cho 1 người chơi");
                Tips.SetToolTip(btn_AddValueAllPlayer, "Add giá trị tự chọn cho <TOÀN BỘ> người chơi");
                Tips.SetToolTip(comboBoxValue, "Chọn 1 hình thức để Add giá trị");
                foreach (object value in Enum.GetValues(typeof(eTypeValue)))
                {
                    comboBoxValue.Items.Add(value);
                }
            }
            catch (Exception ex)
            {
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void Check_ListOnline(object sender, EventArgs e)
        {
            try
            {
                if (GameServer.KeepRunning)
                {
                    int num = WorldMgr.GetAllPlayers().Length;
                    labelCheckOnline.Text = $"Online {num} ";
                    ListPlayers.Items.Clear();
                    checkCheatEngine.CheckAndCloseCheatEngine();
                    CheckClickerMan.CheckAndCloseClickerMan();
                    CheckToolGunnySVIP.CheckAndCloseToolGunnySVIP();
                    GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
                    for (int i = 0; i < allPlayers.Length; i++)
                    {
                        ListPlayers.Items.Add(allPlayers[i].PlayerCharacter.NickName);
                    }
                }
            }
            catch (Exception ex)
            {
                textBox_load.ForeColor = Color.Red;
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + "Check_ListOnline : " + ex.ToString();
                textBox_load.SelectionStart = textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void BuildAllRequestPhongCaoThu()
        {
            try
            {
                using (PlayerBussiness playerBussiness = new PlayerBussiness())
                {
                    playerBussiness.UpdateReputeByFightPower();
                }
                string address = ConfigurationManager.AppSettings["request"] + "/CelebList/CreateAllCeleb.ashx";
                try
                {
                    string text = new WebClient().DownloadString(address);
                    Console.WriteLine(text);
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + text;
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    string text2 = "Build Request Phong Cao Thu Fail.";
                    Console.WriteLine(text2);
                    Console.ResetColor();
                    TextBox textBox2 = textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + text2;
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
            }
            catch (Exception ex)
            {
                TextBox textBox3 = textBox_load;
                textBox3.Text = textBox3.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void shutdown_Click(object sender, EventArgs e)
        {
            try
            {
                textBox_load.Clear();
                if (int.TryParse(time.Text, out _minutes))
                {
                    GameClient[] array = GameServer.Instance?.GetAllClients();
                    GameClient[] array2 = array;
                    if (_timer == null)
                    {
                        form.Text = "DDT Helper Dev By Hung          -------SẮP TẮT-------";
                        restart.Enabled = false;
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + string.Format("Bảo trì sau : {0} {1}", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"));
                        _timer = new System.Threading.Timer(ShutDownCallBack, null, 60000, 60000);
                        btn_shutdown.Text = "Hủy bỏ";
                        GameClient[] array3 = array2;
                        GameClient[] array4 = array3;
                        foreach (GameClient gameClient in array4)
                        {
                            if (gameClient.Out != null)
                            {
                                gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDown", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"))));
                            }
                        }
                        return;
                    }
                    _timer.Dispose();
                    _timer = null;
                    form.Text = "DDT Helper Dev By Hung          -------HOẠT ĐỘNG-------";
                    restart.Enabled = true;
                    TextBox textBox2 = textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + "Hủy Shutdown";
                    btn_shutdown.Text = "Hủy Shutdown";
                    GameClient[] array5 = array2;
                    GameClient[] array6 = array5;
                    foreach (GameClient gameClient2 in array6)
                    {
                        if (gameClient2.Out != null && (_minutes <= 10 || (_minutes > 10 && _minutes <= 20 && _minutes % 2 == 0) || (_minutes > 20 && _minutes % 3 == 0)))
                        {
                            gameClient2.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDown", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"))));
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Mời nhập số phút");
                }
            }
            catch (Exception ex)
            {
                TextBox textBox3 = textBox_load;
                textBox3.Text = textBox3.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private static void ShutDownCallBack(object state)
        {
            try
            {
                if (IsSecondsEnabled)
                {
                    ShutDownCallBackSeconds(state);
                    return;
                }
                _minutes--;
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox2 = form.textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + string.Format("Máy chủ sẽ tắt sau : {0} {1}!", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"));
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
                if (_minutes == 1)
                {
                    _timer.Change(0, 1000);
                    _seconds = 60;
                    IsSecondsEnabled = true;
                }
                Console.WriteLine(string.Format("Máy chủ sẽ tắt sau {0} {1}!", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút")));
                GameClient[] allClients = GameServer.Instance.GetAllClients();
                GameClient[] array = allClients;
                GameClient[] array2 = array;
                foreach (GameClient gameClient in array2)
                {
                    if (gameClient.Out != null && (_minutes <= 10 || (_minutes > 10 && _minutes <= 20 && _minutes % 2 == 0) || (_minutes > 20 && _minutes % 3 == 0)))
                    {
                        gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDown", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"))));
                    }
                }
                if (_minutes <= 0)
                {
                    _timer.Dispose();
                    _timer = null;
                    GameServer.Instance.Stop();
                    Console.WriteLine("Server has stopped!");
                }
            }
            catch (Exception ex2)
            {
                Exception ex3 = ex2;
                Exception ex = ex3;
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox = form.textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
            }
        }

        private static void ShutDownCallBackSeconds(object state)
        {
            try
            {
                _seconds--;
                Console.WriteLine(string.Format("Máy chủ sẽ tắt sau {0} {1}!", _seconds, GetDeclension(_seconds, "giây", "giây", "giây")));
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox3 = form.textBox_load;
                    textBox3.Text = textBox3.Text + Environment.NewLine + string.Format("Bảo trì sau: {0} {1}", _seconds, GetDeclension(_seconds, "giây", "giây", "giây"));
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
                GameClient[] allClients = GameServer.Instance.GetAllClients();
                GameClient[] array = allClients;
                GameClient[] array2 = array;
                foreach (GameClient gameClient in array2)
                {
                    if (gameClient.Out != null)
                    {
                        if (_seconds <= 30 && _seconds > 0)
                        {
                            string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDownSeconds", _seconds, GetDeclension(_minutes, "giây", "giây", "giây")));
                            gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDownSeconds", _seconds, GetDeclension(_minutes, "giây", "giây", "giây"))));
                        }
                        if (_seconds <= 0)
                        {
                            Console.WriteLine("Save DataPlayer [{0}]...", gameClient?.Player?.PlayerCharacter?.NickName);
                            gameClient?.Player.Quit();
                            gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.ShutDowned")));
                        }
                    }
                }
                if (_seconds <= 0)
                {
                    form.Invoke((MethodInvoker)delegate
                    {
                        TextBox textBox2 = form.textBox_load;
                        textBox2.Text = textBox2.Text + Environment.NewLine + "Server has stopped!";
                        form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        form.textBox_load.ScrollToCaret();
                        form.AutoScroll = true;
                    });
                    _timer.Dispose();
                    _timer = null;
                    GameServer.Instance.Stop();
                    Console.WriteLine("Server has stopped!");
                }
            }
            catch (Exception ex2)
            {
                Exception ex3 = ex2;
                Exception ex = ex3;
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox = form.textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
            }
        }

        public static string GetDeclension(int number, string nominativ, string genetiv, string plural)
        {
            try
            {
                number %= 100;
                if (number >= 11 && number <= 19)
                {
                    return plural;
                }
                int num = number % 10;
                int num2 = num;
                int num3 = num2;
                if (num3 != 1)
                {
                    if (num3 - 2 > 2)
                    {
                        return plural;
                    }
                    return genetiv;
                }
                return nominativ;
            }
            catch (Exception ex2)
            {
                Exception ex3 = ex2;
                Exception ex = ex3;
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox = form.textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
                return null;
            }
        }

        private void restart_Click(object sender, EventArgs e)
        {
            try
            {
                textBox_load.Clear();
                if (int.TryParse(time.Text, out _minutes))
                {
                    GameClient[] allClients = GameServer.Instance.GetAllClients();
                    GameClient[] array = allClients;
                    if (_timer == null)
                    {
                        form.Text = "DDT Helper Dev By Hung          -------Restart-------";
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + string.Format("Máy chủ sẽ khởi động lại sau : {0} {1}", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"));
                        _timer = new System.Threading.Timer(RestartCallBack, null, 5000, 5000);
                        restart.Text = "HỦY BỎ";
                        btn_AddValuePlayer.Enabled = false;
                        GameClient[] array2 = array;
                        GameClient[] array3 = array2;
                        foreach (GameClient gameClient in array3)
                        {
                            if (gameClient.Out != null)
                            {
                                gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.Restart", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"))));
                            }
                        }
                        return;
                    }
                    _timer.Dispose();
                    _timer = null;
                    form.Text = "DDT Helper Dev By Hung          -------HOẠT ĐỘNG-------";
                    TextBox textBox2 = textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + "Hủy Restart";
                    btn_AddValuePlayer.Enabled = true;
                    GameClient[] array4 = array;
                    GameClient[] array5 = array4;
                    foreach (GameClient gameClient2 in array5)
                    {
                        if (gameClient2.Out != null && (_minutes <= 10 || (_minutes > 10 && _minutes <= 20 && _minutes % 2 == 0) || (_minutes > 20 && _minutes % 3 == 0)))
                        {
                            gameClient2.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.RestartBreak", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"))));
                        }
                    }
                    restart.Text = "RESTART";
                }
                else
                {
                    MessageBox.Show("Mời nhập số phút");
                }
            }
            catch (Exception ex)
            {
                TextBox textBox3 = textBox_load;
                textBox3.Text = textBox3.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private static void RestartCallBack(object state)
        {
            try
            {
                if (IsSecondsEnabled)
                {
                    RestartCallBackSeconds(state);
                    return;
                }
                _minutes--;
                if (_minutes == 1)
                {
                    _timer.Change(0, 1000);
                    _seconds = 60;
                    IsSecondsEnabled = true;
                }
                Console.WriteLine(string.Format("Máy chủ sẽ khởi động lại sau {0} {1}!", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút")));
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox2 = form.textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + string.Format("Máy chủ sẽ khởi động lại sau : {0} {1}", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"));
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
                GameClient[] allClients = GameServer.Instance.GetAllClients();
                GameClient[] array = allClients;
                GameClient[] array2 = array;
                foreach (GameClient gameClient in array2)
                {
                    if (gameClient.Out != null && (_minutes <= 10 || (_minutes > 10 && _minutes <= 20 && _minutes % 2 == 0) || (_minutes > 20 && _minutes % 3 == 0)))
                    {
                        gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.Restart", _minutes, GetDeclension(_minutes, "một phút", "phút", "phút"))));
                    }
                }
                if (_minutes <= 0)
                {
                    _timer.Dispose();
                    _timer = null;
                    GameServer.Instance.Stop();
                    Console.WriteLine("Server has stopped!");
                    Application.Restart();
                }
            }
            catch (Exception ex2)
            {
                Exception ex3 = ex2;
                Exception ex = ex3;
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox = form.textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
            }
        }

        private static void RestartCallBackSeconds(object state)
        {
            try
            {
                _seconds--;
                Console.WriteLine(string.Format("Máy chủ sẽ khởi động lại sau{0} {1}!", _seconds, GetDeclension(_seconds, "", "giây", "giây")));
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox2 = form.textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + string.Format("Máy chủ sẽ khởi động lại sau : {0} {1}", _seconds, GetDeclension(_seconds, "", "giây", "giây"));
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
                GameClient[] allClients = GameServer.Instance.GetAllClients();
                GameClient[] array = allClients;
                GameClient[] array2 = array;
                foreach (GameClient gameClient in array2)
                {
                    if (gameClient.Out != null)
                    {
                        if (_seconds <= 30 && _seconds > 0)
                        {
                            gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.RestartSeconds", _seconds, GetDeclension(_minutes, "", "giây", "giây"))));
                        }
                        if (_seconds == 0)
                        {
                            Console.WriteLine("Save DataPlayer [{0}]...", gameClient?.Player?.PlayerCharacter?.NickName);
                            gameClient.Player.Quit();
                            gameClient.Out.SendMessage(eMessageType.GM_NOTICE, string.Format("{0}", LanguageMgr.GetTranslation("Game.Service.actions.Restarted")));
                        }
                    }
                }
                if (_seconds <= 0)
                {
                    _timer.Dispose();
                    _timer = null;
                    GameServer.Instance.Stop();
                    Console.WriteLine("Server has stopped!");
                    Application.Restart();
                }
            }
            catch (Exception ex2)
            {
                Exception ex3 = ex2;
                Exception ex = ex3;
                form.Invoke((MethodInvoker)delegate
                {
                    TextBox textBox = form.textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                    form.textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    form.textBox_load.ScrollToCaret();
                    form.AutoScroll = true;
                });
            }
        }

        private void ListPlayers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ListBox listBox = (ListBox)sender;
                GamePlayer clientByPlayerNickName = WorldMgr.GetClientByPlayerNickName(listBox.SelectedItem?.ToString());
                if (clientByPlayerNickName == null)
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Click vào người chơi để xem thông tin";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    return;
                }
                int num = 0;
                using (PlayerBussiness playerBussiness = new PlayerBussiness())
                {
                    num = playerBussiness.Info_PlayerWeb(clientByPlayerNickName.PlayerCharacter.UserName);
                }
                GroupBox_InfoPlayer.Text = "Info Player :" + $"{clientByPlayerNickName.PlayerCharacter.NickName}/{clientByPlayerNickName.PlayerCharacter.UserName}/{clientByPlayerNickName.PlayerId}";
                textBox_Gold.Text = clientByPlayerNickName.PlayerCharacter.Gold.ToString();
                textBox_Money.Text = clientByPlayerNickName.PlayerCharacter.Money.ToString();
                textBox_Level.Text = clientByPlayerNickName.PlayerCharacter.Grade.ToString();
                textBox_GP.Text = clientByPlayerNickName.PlayerCharacter.GP.ToString();
                textBox_CharmGP.Text = clientByPlayerNickName.PlayerCharacter.charmGP.ToString();
                textBox_OnlineTime.Text = clientByPlayerNickName.PlayerCharacter.OnlineTime.ToString();
                textBox_FightPower.Text = clientByPlayerNickName.PlayerCharacter.FightPower.ToString();
                textBox_LeKim.Text = clientByPlayerNickName.PlayerCharacter.GiftToken.ToString();
                textBox_HuanChuong.Text = clientByPlayerNickName.PlayerCharacter.medal.ToString();
                textBox_VipLevel.Text = clientByPlayerNickName.PlayerCharacter.VIPLevel.ToString();
                textBox_VipExp.Text = clientByPlayerNickName.PlayerCharacter.VIPExp.ToString();
                textBox_CoinWeb.Text = num.ToString();
                userid = clientByPlayerNickName.PlayerId;
                username = clientByPlayerNickName.PlayerCharacter.UserName;
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void KickAllPlayer(object sender, EventArgs e)
        {
            try
            {
                GameClient[] allClients = GameServer.Instance.GetAllClients();
                GameClient[] array = allClients;
                GameClient[] array2 = array;
                foreach (GameClient gameClient in array2)
                {
                    if (gameClient.Out != null)
                    {
                        gameClient.Out.SendMessage(eMessageType.ALERT, "Bạn đã bị mất kết nối!");
                    }
                    Console.WriteLine("Kick nguoi choi [" + gameClient?.Player?.PlayerCharacter?.UserName + "] thanh cong!");
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Kick nguoi choi [" + gameClient?.Player?.PlayerCharacter?.UserName + "] thanh cong!";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    gameClient.Disconnect();
                }
                Console.WriteLine("Da Kick Toan Bo Nguoi Choi Thanh Cong!");
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + "Da Kick Toan Bo Nguoi Choi Thanh Cong!";
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch (Exception ex)
            {
                TextBox textBox3 = textBox_load;
                textBox3.Text = textBox3.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void BandPlayer(object sender, EventArgs e)
        {
            try
            {
                int num = 99999;
                DateTime now = DateTime.Now;
                GamePlayer gamePlayer = null;
                string text = null;
                bool flag = false;
                using (InputUserName inputUserName = new InputUserName())
                {
                    if (inputUserName.ShowDialog() != DialogResult.OK)
                    {
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Hãy nhập Username người chơi rồi Band Vĩnh Viễn.";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                        return;
                    }
                    text = inputUserName.Username;
                    gamePlayer = WorldMgr.GetClientByPlayerUserName(text);
                    flag = true;
                }
                try
                {
                    if (flag)
                    {
                        using (ManageBussiness manageBussiness = new ManageBussiness())
                        {
                            gamePlayer?.SendMessage(eMessageType.ALERT, "Tài khoản của bạn đã bị khoá Vĩnh Viễn!");
                            gamePlayer?.SendMessage(eMessageType.GM_NOTICE, "Tài khoản của bạn đã bị khoá Vĩnh Viễn!");
                            gamePlayer?.SendMessage(eMessageType.GM_NOTICE, "Tài khoản của bạn đã bị khoá Vĩnh Viễn!");
                            manageBussiness.ForbidPlayerByUserName(text, now.AddDays(num), isExist: false);
                        }
                        TextBox textBox2 = textBox_load;
                        textBox2.Text = textBox2.Text + Environment.NewLine + "Đã Band vĩnh viễn Tài Khoản [" + text + "].";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                    }
                }
                catch (Exception ex)
                {
                    TextBox textBox3 = textBox_load;
                    textBox3.Text = textBox3.Text + Environment.NewLine + "BandPlayer :" + ex.ToString();
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    Console.WriteLine("BandPlayer :" + ex.ToString());
                }
            }
            catch (Exception ex2)
            {
                TextBox textBox4 = textBox_load;
                textBox4.Text = textBox4.Text + Environment.NewLine + ex2.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void UnBandPlayer(object sender, EventArgs e)
        {
            try
            {
                DateTime now = DateTime.Now;
                string text = null;
                bool flag = false;
                using (InputUserName inputUserName = new InputUserName())
                {
                    if (inputUserName.ShowDialog() != DialogResult.OK)
                    {
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Hãy nhập Username người chơi rồi mở khoá.";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                        return;
                    }
                    text = inputUserName.Username;
                    WorldMgr.GetClientByPlayerUserName(text);
                    flag = true;
                }
                try
                {
                    if (flag)
                    {
                        using (ManageBussiness manageBussiness = new ManageBussiness())
                        {
                            manageBussiness.ForbidPlayerByUserName(text, now, isExist: true);
                        }
                        TextBox textBox2 = textBox_load;
                        textBox2.Text = textBox2.Text + Environment.NewLine + "Đã mở khoá Tài Khoản [" + text + "].";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                    }
                }
                catch (Exception ex)
                {
                    TextBox textBox3 = textBox_load;
                    textBox3.Text = textBox3.Text + Environment.NewLine + "UnBandPlayer :" + ex.ToString();
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    Console.WriteLine("UnBandPlayer :" + ex.ToString());
                }
            }
            catch (Exception ex2)
            {
                TextBox textBox4 = textBox_load;
                textBox4.Text = textBox4.Text + Environment.NewLine + ex2.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void KickPlayer(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialogResult = MessageBox.Show("Bạn chắc chắn muốn Kick nhân vật này  ?!", "Cảnh Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
                DialogResult dialogResult2 = dialogResult;
                if (dialogResult2 != DialogResult.Yes)
                {
                    return;
                }
                GamePlayer playerById = WorldMgr.GetPlayerById(userid);
                if (playerById == null)
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Click vào người chơi rồi Kick";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    return;
                }
                try
                {
                    playerById.Disconnect();
                    TextBox textBox2 = textBox_load;
                    textBox2.Text = textBox2.Text + Environment.NewLine + "Đã Kick [" + playerById.PlayerCharacter.UserName + "].";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
                catch (Exception ex)
                {
                    TextBox textBox3 = textBox_load;
                    textBox3.Text = textBox3.Text + Environment.NewLine + "KickPlayer :" + ex.ToString();
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    Console.WriteLine("KickPlayer :" + ex.ToString());
                }
            }
            catch (Exception ex2)
            {
                TextBox textBox4 = textBox_load;
                textBox4.Text = textBox4.Text + Environment.NewLine + ex2.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void ChatRed(object sender, EventArgs e)
        {
            try
            {
                GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
                GamePlayer[] array = allPlayers;
                foreach (GamePlayer gamePlayer in array)
                {
                    GSPacketIn gSPacketIn = new GSPacketIn(10);
                    gSPacketIn.WriteInt(0);
                    gSPacketIn.WriteString(Notice.Text);
                    gamePlayer.SendTCP(gSPacketIn);
                }
                Console.WriteLine("Thong bao : " + Notice.Text);
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + Notice.Text;
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void ChatAlert(object sender, EventArgs e)
        {
            try
            {
                GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
                GamePlayer[] array = allPlayers;
                foreach (GamePlayer gamePlayer in array)
                {
                    gamePlayer.Out.SendMessage(eMessageType.ALERT, Notice.Text);
                }
                Console.WriteLine("Thong bao : " + Notice.Text);
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + Notice.Text;
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void ChatGM(object sender, EventArgs e)
        {
            try
            {
                GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
                GamePlayer[] array = allPlayers;
                foreach (GamePlayer gamePlayer in array)
                {
                    gamePlayer.Out.SendMessage(eMessageType.GM_NOTICE, Notice.Text);
                }
                Console.WriteLine("Thong bao : " + Notice.Text);
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + Notice.Text;
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void ChatHide(object sender, EventArgs e)
        {
            try
            {
                GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
                GamePlayer[] array = allPlayers;
                foreach (GamePlayer gamePlayer in array)
                {
                    gamePlayer.SendHideMessage(Notice.Text);
                }
                Console.WriteLine("Thong bao : " + Notice.Text);
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + Notice.Text;
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void BuildAllRequest()
        {
            string address = ConfigurationManager.AppSettings["request"] + "/CreateAllXml.ashx";
            try
            {
                string text = new WebClient().DownloadString(address);
                Console.WriteLine(text);
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + text;
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch
            {
                string text2 = "Build Request Fail.";
                MessageBox.Show(text2);
                Console.WriteLine(text2);
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + text2;
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void BuildAllRequest(object sender, EventArgs e)
        {
            try
            {
                BuildAllRequest();
                BuildAllRequestPhongCaoThu();
            }
            catch (Exception ex)
            {
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void ReloadAll(object sender, EventArgs e)
        {
            try
            {
                ServerManagment.AllReload();
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + "Reload tất cả thành công!";
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void ChotTop(object sender, EventArgs e)
        {
            try
            {
                if (!remainingTime.HasValue)
                {
                    remainingTime = Convert.ToInt32(time.Text) * 60;
                    countdownTimer.Start();
                    btn_ChotTop.Text = "Hủy";
                    btn_AddValuePlayer.Enabled = false;
                    restart.Enabled = false;
                }
                else
                {
                    remainingTime = null;
                    btn_AddValuePlayer.Enabled = true;
                    restart.Enabled = true;
                    countdownTimer.Dispose();
                    btn_ChotTop.Text = "Chốt All Top";
                }
            }
            catch (Exception ex)
            {
                TextBox textBox = textBox_load;
                textBox.Text = textBox.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void countdownTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                remainingTime--;
                if (remainingTime.HasValue)
                {
                    int value = remainingTime.Value;
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Bảo trì chốt TOP sau : " + TimeSpan.FromSeconds(value).ToString("mm\\:ss");
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    if (remainingTime <= 0)
                    {
                        countdownTimer.Stop();
                        Update_TOP update_TOP = new Update_TOP();
                        //	update_TOP.StartTraoQuaChotTop();
                    }
                    Tips.SetToolTip(btn_ChotTop, "HUỶ CHỐT TOP [Lực Chiến | Online | TOP Nạp \r | TOP Tiêu Xu | Cấp Nhân Vật | Hấp Dẫn]");
                }
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void BandChat(object sender, EventArgs e)
        {
            try
            {
                GamePlayer gamePlayer = null;
                using InputUserName inputUserName = new InputUserName();
                if (inputUserName.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                string text = inputUserName.Username;
                gamePlayer = WorldMgr.GetClientByPlayerUserName(text);
                if (gamePlayer != null)
                {
                    if (gamePlayer.PlayerCharacter.KhoaChat == 0)
                    {
                        gamePlayer.Disconnect();
                        gamePlayer.PlayerCharacter.KhoaChat = 1;
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Band Chat tài khoản [" + gamePlayer.PlayerCharacter.UserName + "] thành công!";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                    }
                    else
                    {
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Tài khoản [" + gamePlayer.PlayerCharacter.UserName + "] đã bị khoá Chat trước đó!";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                    }
                    return;
                }
                using PlayerBussiness playerBussiness = new PlayerBussiness();
                int? num = playerBussiness.Find_KhoaChat_ByUserName(text);
                int? num2 = num;
                if ((num2.GetValueOrDefault() == 0) & num2.HasValue)
                {
                    playerBussiness.BandChat(text, 1);
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Band Chat tài khoản [" + text + "] thành công!";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
                else if (!num.HasValue)
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Tài khoản [" + text + "] không tìm thấy!";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
                else
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Tài khoản [" + text + "] đã bị khoá Chat trước đó!";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void UnlockChat(object sender, EventArgs e)
        {
            try
            {
                GamePlayer gamePlayer = null;
                using InputUserName inputUserName = new InputUserName();
                if (inputUserName.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                string text = inputUserName.Username;
                gamePlayer = WorldMgr.GetClientByPlayerUserName(text);
                if (gamePlayer != null)
                {
                    if (gamePlayer.PlayerCharacter.KhoaChat == 1)
                    {
                        gamePlayer.Disconnect();
                        gamePlayer.PlayerCharacter.KhoaChat = 0;
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Mở Chat tài khoản [" + gamePlayer.PlayerCharacter.UserName + "] thành công!";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                    }
                    else
                    {
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Tài khoản [" + gamePlayer.PlayerCharacter.UserName + "] chưa bị Khoá Chat.";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                    }
                    return;
                }
                using PlayerBussiness playerBussiness = new PlayerBussiness();
                int? num = playerBussiness.Find_KhoaChat_ByUserName(text);
                if (num == 1)
                {
                    playerBussiness.BandChat(text, 0);
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Mở Chat tài khoản [" + text + "] thành công!";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
                else if (!num.HasValue)
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Tài khoản [" + text + "] không tìm thấy!";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
                else
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Tài khoản [" + text + "] chưa bị Khoá Chat.";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                }
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void AddValuePlayer(object sender, EventArgs e)
        {
            try
            {
                object selectedItem = comboBoxValue.SelectedItem;
                GamePlayer gamePlayer = null;
                string userName = null;
                using (InputUserName inputUserName = new InputUserName())
                {
                    if (selectedItem == null || inputUserName.ShowDialog() != DialogResult.OK)
                    {
                        TextBox textBox = textBox_load;
                        textBox.Text = textBox.Text + Environment.NewLine + "Hãy chọn 1 loại giá trị để Add.";
                        textBox_load.SelectionStart = form.textBox_load.Text.Length;
                        textBox_load.ScrollToCaret();
                        AutoScroll = true;
                        return;
                    }
                    userName = inputUserName.Username;
                    gamePlayer = WorldMgr.GetClientByPlayerUserName(userName);
                }
                using InputValue inputValue = new InputValue();
                if (inputValue.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                int values = inputValue.values;
                if (gamePlayer != null)
                {
                    object obj = selectedItem;
                    object obj2 = obj;
                    if (obj2 is eTypeValue)
                    {
                        switch ((eTypeValue)obj2)
                        {
                            case eTypeValue.MONEY:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Xu");
                                break;
                            case eTypeValue.GOLD:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Vàng");
                                break;
                            case eTypeValue.COIN:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Coin");
                                break;
                            case eTypeValue.LEKIM:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Lễ Kim");
                                break;
                            case eTypeValue.HUANCHUONG:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Huân Chương");
                                break;
                            case eTypeValue.VIPLEVEL:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Level VIP");
                                break;
                            case eTypeValue.LEVEL:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Level");
                                break;
                            case eTypeValue.TAO:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Tạo");
                                break;
                            case eTypeValue.VATTO:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Vật tổ");
                                break;
                            case eTypeValue.TIENHOA:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Tiến hóa Pet");
                                break;
                            case eTypeValue.MANHHOA:
                                AddValue(gamePlayer, values, (eTypeValue)selectedItem, "Manh hóa Pet");
                                break;
                            case (eTypeValue)4:
                            case (eTypeValue)8:
                                break;
                        }
                    }
                }
                else
                {
                    if (gamePlayer != null)
                    {
                        return;
                    }
                    object obj3 = selectedItem;
                    object obj4 = obj3;
                    if (obj4 is eTypeValue)
                    {
                        switch ((eTypeValue)obj4)
                        {
                            case eTypeValue.MONEY:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Xu");
                                break;
                            case eTypeValue.GOLD:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Vàng");
                                break;
                            case eTypeValue.COIN:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Coin");
                                break;
                            case eTypeValue.LEKIM:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Lễ Kim");
                                break;
                            case eTypeValue.HUANCHUONG:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Huân Chương");
                                break;
                            case eTypeValue.VIPLEVEL:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Level VIP");
                                break;
                            case eTypeValue.LEVEL:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Level");
                                break;
                            case eTypeValue.TAO:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Tạo");
                                break;
                            case eTypeValue.VATTO:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Vật tổ");
                                break;
                            case eTypeValue.TIENHOA:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Tiến hóa Pet");
                                break;
                            case eTypeValue.MANHHOA:
                                AddValue(userName, values, (eTypeValue)selectedItem, "Tiến hóa Pet");
                                break;
                            case (eTypeValue)4:
                            case (eTypeValue)8:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        public int AddValue(GamePlayer playerByUserName, int value, eTypeValue etype, string nameValue)
        {
            try
            {
                string userName = playerByUserName.PlayerCharacter.UserName;
                int? num = playerByUserName.PlayerId;
                switch (etype)
                {
                    case eTypeValue.MONEY:
                        {
                            int money = playerByUserName.PlayerCharacter.Money;
                            if (value > 0 && money >= 0 && money < int.MaxValue)
                            {
                                playerByUserName.AddMoney1(value, nameValue);
                                TextBox textBox18 = textBox_load;
                                textBox18.Text = textBox18.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            if (money < 0)
                            {
                                int money2 = playerByUserName.PlayerCharacter.Money;
                                int num4 = money2 * -1 + value;
                                playerByUserName.AddMoney1(num4, nameValue);
                                TextBox textBox19 = textBox_load;
                                textBox19.Text = textBox19.Text + Environment.NewLine + $"Fix Âm {nameValue} thành công và Add {num4} {nameValue}  tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            if (money >= int.MaxValue)
                            {
                                TextBox textBox20 = textBox_load;
                                textBox20.Text = textBox20.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            TextBox textBox21 = textBox_load;
                            textBox21.Text = textBox21.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.GOLD:
                        {
                            int gold = playerByUserName.PlayerCharacter.Gold;
                            if (value > 0 && gold >= 0 && gold < int.MaxValue)
                            {
                                playerByUserName.AddGold(value);
                                TextBox textBox15 = textBox_load;
                                textBox15.Text = textBox15.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            if (gold >= int.MaxValue)
                            {
                                TextBox textBox16 = textBox_load;
                                textBox16.Text = textBox16.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            TextBox textBox17 = textBox_load;
                            textBox17.Text = textBox17.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.COIN:
                        {
                            int num2 = 0;
                            using PlayerBussiness playerBussiness2 = new PlayerBussiness();
                            num2 = playerBussiness2.Info_PlayerWeb(userName);
                            if (value > 0 && num2 >= 0 && num2 < int.MaxValue)
                            {
                                playerBussiness2.UpdateCoinWebShop(userName, value);
                                TextBox textBox7 = textBox_load;
                                textBox7.Text = textBox7.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            if (num2 >= int.MaxValue)
                            {
                                TextBox textBox8 = textBox_load;
                                textBox8.Text = textBox8.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            TextBox textBox9 = textBox_load;
                            textBox9.Text = textBox9.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.LEKIM:
                        {
                            int giftToken = playerByUserName.PlayerCharacter.GiftToken;
                            if (value > 0 && giftToken >= 0 && giftToken < int.MaxValue)
                            {
                                playerByUserName.AddGiftToken(value);
                                TextBox textBox10 = textBox_load;
                                textBox10.Text = textBox10.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            if (giftToken >= int.MaxValue)
                            {
                                TextBox textBox11 = textBox_load;
                                textBox11.Text = textBox11.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            TextBox textBox12 = textBox_load;
                            textBox12.Text = textBox12.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.HUANCHUONG:
                        {
                            int medal = playerByUserName.PlayerCharacter.medal;
                            if (value > 0 && medal >= 0 && medal < int.MaxValue)
                            {
                                playerByUserName.AddMedal(value);
                                TextBox textBox4 = textBox_load;
                                textBox4.Text = textBox4.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            if (medal >= int.MaxValue)
                            {
                                TextBox textBox5 = textBox_load;
                                textBox5.Text = textBox5.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            TextBox textBox6 = textBox_load;
                            textBox6.Text = textBox6.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.VIPLEVEL:
                        {
                            List<string> list = new List<string>();
                            _ = playerByUserName.PlayerCharacter.VIPLevel;
                            string[] array = GameProperties.VIPExpForEachLv.Split('|');
                            int vIPMaxLevel = GameProperties.VIPMaxLevel;
                            for (int i = 0; i < array.Length; i++)
                            {
                                list.Add(i + "|" + array[i]);
                            }
                            using PlayerBussiness playerBussiness3 = new PlayerBussiness();
                            if (value <= vIPMaxLevel)
                            {
                                playerByUserName.Disconnect();
                                string text = list[value - 1];
                                string value2 = text.Substring(text.IndexOf('|') + 1);
                                int num3 = Convert.ToInt32(value2);
                                playerBussiness3.Update_LevelVIPForUser(num, value, num3);
                                TextBox textBox13 = textBox_load;
                                textBox13.Text = textBox13.Text + Environment.NewLine + $"Add {value} {nameValue} , {num3} Exp thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox14 = textBox_load;
                            textBox14.Text = textBox14.Text + Environment.NewLine + "Cấp vip đạt tối đa";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.TIENHOA:
                        {
                            int evolutionGrade = playerByUserName.PlayerCharacter.evolutionGrade;
                            int? evolutionExp = 0;
                            using (ProduceBussiness produceBussiness = new ProduceBussiness())
                            {
                                evolutionExp = produceBussiness.Find_evolutionGrade_Level(value);
                            }
                            if (!evolutionExp.HasValue)
                            {
                                TextBox textBox = textBox_load;
                                textBox.Text = textBox.Text + Environment.NewLine + "Không tìm thấy Exp tương ứng của Level này.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            using PlayerBussiness playerBussiness = new PlayerBussiness();
                            if (value > 0 && evolutionGrade <= 70)
                            {
                                playerByUserName.Disconnect();
                                playerBussiness.Update_evolutionGrade(userName, value, evolutionExp);
                                TextBox textBox2 = textBox_load;
                                textBox2.Text = textBox2.Text + Environment.NewLine + $"Tăng cấp {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox3 = textBox_load;
                            textBox3.Text = textBox3.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.MANHHOA:
                        {

                            int? weaponLevel = 0;
                            int? clothesLevel = 0;
                            int? hatLevel = 0;
                            using PlayerBussiness playerBussiness = new PlayerBussiness();
                            if (value > 0 && weaponLevel <= 70)
                            {
                                playerByUserName.Disconnect();
                                playerBussiness.Update_eatpet_level(username, weaponLevel, clothesLevel, hatLevel);
                                TextBox textBox2 = textBox_load;
                                textBox2.Text = textBox2.Text + Environment.NewLine + $"Tăng cấp {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox3 = textBox_load;
                            textBox3.Text = textBox3.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.LEVEL:
                        {
                            int grade = playerByUserName.PlayerCharacter.Grade;
                            int? expGrade = 0;
                            using (ProduceBussiness produceBussiness = new ProduceBussiness())
                            {
                                expGrade = produceBussiness.Find_Exp_Level(value);
                            }
                            if (!expGrade.HasValue)
                            {
                                TextBox textBox = textBox_load;
                                textBox.Text = textBox.Text + Environment.NewLine + "Không tìm thấy Exp tương ứng của Level này.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            using PlayerBussiness playerBussiness = new PlayerBussiness();
                            if (value > 0 && grade < 70)
                            {
                                playerByUserName.Disconnect();
                                playerBussiness.Update_GradeForUser(userName, value, expGrade);
                                TextBox textBox2 = textBox_load;
                                textBox2.Text = textBox2.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox3 = textBox_load;
                            textBox3.Text = textBox3.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.VATTO:
                        {
                            int totemId = playerByUserName.PlayerCharacter.totemId;
                            using PlayerBussiness playerBussiness = new PlayerBussiness();
                            if (value > 0 && totemId >= 0 && totemId < int.MaxValue)
                            {
                                playerByUserName.Disconnect();
                                playerBussiness.AddtotemId(userName, value);
                                TextBox textBox4 = textBox_load;
                                textBox4.Text = textBox4.Text + Environment.NewLine + $"Set {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox3 = textBox_load;
                            textBox3.Text = textBox3.Text + Environment.NewLine + "Set không thành công. Vui lòng kiểm tra lại";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.TAO:
                        {
                            int suitexp = playerByUserName.PlayerCharacter.fineSuitExp;
                            using PlayerBussiness playerBussiness = new PlayerBussiness();
                            if (value > 0 && suitexp >= 0 && suitexp < int.MaxValue)
                            {
                                playerByUserName.Disconnect();
                                playerBussiness.AddFineSuitExp_Tao(userName, value);
                                TextBox textBox4 = textBox_load;
                                textBox4.Text = textBox4.Text + Environment.NewLine + $"Set {value} {nameValue} thành công tới tài khoản {userName}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox3 = textBox_load;
                            textBox3.Text = textBox3.Text + Environment.NewLine + "Set không thành công. Vui lòng kiểm tra lại";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                }
                return value;
            }
            catch (Exception ex)
            {
                TextBox textBox22 = textBox_load;
                textBox22.Text = textBox22.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
                return 0;
            }
        }

        public int AddValue(string username, int value, eTypeValue etype, string nameValue)
        {
            try
            {
                switch (etype)
                {
                    case eTypeValue.MONEY:
                        {
                            int? num10 = null;
                            using (PlayerBussiness playerBussiness8 = new PlayerBussiness())
                            {
                                num10 = playerBussiness8.Find_Money_ByUserName(username);
                                if (value <= 0)
                                {
                                    goto IL_0109;
                                }
                                int? num2 = num10;
                                int num3 = 0;
                                if (!(num2 >= 0))
                                {
                                    goto IL_0109;
                                }
                                num2 = num10;
                                num3 = int.MaxValue;
                                if (!(num2 < int.MaxValue))
                                {
                                    goto IL_0109;
                                }
                                playerBussiness8.AddMoney_ByUserName(username, value);
                                TextBox textBox18 = textBox_load;
                                textBox18.Text = textBox18.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                goto end_IL_0047;
                            IL_0109:
                                num2 = num10;
                                num3 = 0;
                                if (num2 < 0)
                                {
                                    int? num11 = num10 * -1 + value;
                                    playerBussiness8.AddMoney_ByUserName(username, num11);
                                    TextBox textBox19 = textBox_load;
                                    textBox19.Text = textBox19.Text + Environment.NewLine + $"Fix Âm {nameValue} thành công và Add {num11} {nameValue}  tới tài khoản {username}.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    break;
                                }
                                num2 = num10;
                                num3 = int.MaxValue;
                                if (num2 >= int.MaxValue)
                                {
                                    TextBox textBox20 = textBox_load;
                                    textBox20.Text = textBox20.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    return 0;
                                }
                                TextBox textBox21 = textBox_load;
                                textBox21.Text = textBox21.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            end_IL_0047:;
                            }
                            break;
                        }
                    case eTypeValue.GOLD:
                        {
                            using (PlayerBussiness playerBussiness7 = new PlayerBussiness())
                            {
                                int? num9 = playerBussiness7.Find_Gold_ByUserName(username);
                                if (value <= 0)
                                {
                                    goto IL_03ac;
                                }
                                int? num2 = num9;
                                int num3 = 0;
                                if (!(num2 >= 0))
                                {
                                    goto IL_03ac;
                                }
                                num2 = num9;
                                num3 = int.MaxValue;
                                if (!(num2 < int.MaxValue))
                                {
                                    goto IL_03ac;
                                }
                                playerBussiness7.AddGold_ByUserName(username, value);
                                TextBox textBox15 = textBox_load;
                                textBox15.Text = textBox15.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                goto end_IL_02e7;
                            IL_03ac:
                                num2 = num9;
                                num3 = int.MaxValue;
                                if (num2 >= int.MaxValue)
                                {
                                    TextBox textBox16 = textBox_load;
                                    textBox16.Text = textBox16.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    return 0;
                                }
                                TextBox textBox17 = textBox_load;
                                textBox17.Text = textBox17.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            end_IL_02e7:;
                            }
                            break;
                        }
                    case eTypeValue.COIN:
                        {
                            int num8 = 0;
                            using (PlayerBussiness playerBussiness5 = new PlayerBussiness())
                            {
                                num8 = playerBussiness5.Info_PlayerWeb(username);
                            }
                            if (value > 0 && num8 >= 0 && num8 < int.MaxValue)
                            {
                                using (PlayerBussiness playerBussiness6 = new PlayerBussiness())
                                {
                                    playerBussiness6.UpdateCoinWebShop(username, value);
                                    TextBox textBox12 = textBox_load;
                                    textBox12.Text = textBox12.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                }
                                break;
                            }
                            if (num8 >= int.MaxValue)
                            {
                                TextBox textBox13 = textBox_load;
                                textBox13.Text = textBox13.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            }
                            TextBox textBox14 = textBox_load;
                            textBox14.Text = textBox14.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.LEKIM:
                        {
                            using (PlayerBussiness playerBussiness4 = new PlayerBussiness())
                            {
                                int? num7 = playerBussiness4.Find_Gilftoken_ByUserName(username);
                                if (value <= 0)
                                {
                                    goto IL_06d8;
                                }
                                int? num2 = num7;
                                int num3 = 0;
                                if (!(num2 >= 0))
                                {
                                    goto IL_06d8;
                                }
                                num2 = num7;
                                num3 = int.MaxValue;
                                if (!(num2 < int.MaxValue))
                                {
                                    goto IL_06d8;
                                }
                                playerBussiness4.AddGilftoken_ByUserName(username, value);
                                TextBox textBox9 = textBox_load;
                                textBox9.Text = textBox9.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                goto end_IL_0613;
                            IL_06d8:
                                num2 = num7;
                                num3 = int.MaxValue;
                                if (num2 >= int.MaxValue)
                                {
                                    TextBox textBox10 = textBox_load;
                                    textBox10.Text = textBox10.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    return 0;
                                }
                                TextBox textBox11 = textBox_load;
                                textBox11.Text = textBox11.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            end_IL_0613:;
                            }
                            break;
                        }
                    case eTypeValue.HUANCHUONG:
                        {
                            int? num6 = null;
                            using (PlayerBussiness playerBussiness3 = new PlayerBussiness())
                            {
                                num6 = playerBussiness3.Find_Medal_ByUserName(username);
                                if (value <= 0)
                                {
                                    goto IL_088f;
                                }
                                int? num2 = num6;
                                int num3 = 0;
                                if (!(num2 >= 0))
                                {
                                    goto IL_088f;
                                }
                                num2 = num6;
                                num3 = int.MaxValue;
                                if (!(num2 < int.MaxValue))
                                {
                                    goto IL_088f;
                                }
                                playerBussiness3.AddMedal_ByUserName(username, value);
                                TextBox textBox6 = textBox_load;
                                textBox6.Text = textBox6.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                goto end_IL_07cd;
                            IL_088f:
                                num2 = num6;
                                num3 = int.MaxValue;
                                if (num2 >= int.MaxValue)
                                {
                                    playerBussiness3.AddMedal_ByUserName(username, int.MaxValue);
                                    TextBox textBox7 = textBox_load;
                                    textBox7.Text = textBox7.Text + Environment.NewLine + nameValue + " đã đạt giới hạn 2 tỷ 1. Không thể Add thêm.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    return 0;
                                }
                                TextBox textBox8 = textBox_load;
                                textBox8.Text = textBox8.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            end_IL_07cd:;
                            }
                            break;
                        }
                    case eTypeValue.VIPLEVEL:
                        {
                            using PlayerBussiness playerBussiness2 = new PlayerBussiness();
                            List<string> list = new List<string>();
                            int? num4 = playerBussiness2.Find_UserId_ByUserName(username);
                            playerBussiness2.Find_VIPLEVEL_ByUserName(num4);
                            string[] array = GameProperties.VIPExpForEachLv.Split('|');
                            int vIPMaxLevel = GameProperties.VIPMaxLevel;
                            for (int i = 0; i < array.Length; i++)
                            {
                                list.Add(i + "|" + array[i]);
                            }
                            if (value <= vIPMaxLevel)
                            {
                                string text = list[value - 1];
                                string value2 = text.Substring(text.IndexOf('|') + 1);
                                int num5 = Convert.ToInt32(value2);
                                playerBussiness2.Update_LevelVIPForUser(num4, value, num5);
                                TextBox textBox4 = textBox_load;
                                textBox4.Text = textBox4.Text + Environment.NewLine + $"Add {value} {nameValue} , {num5} Exp thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                break;
                            }
                            TextBox textBox5 = textBox_load;
                            textBox5.Text = textBox5.Text + Environment.NewLine + "Cấp vip đạt tối đa";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.LEVEL:
                        {
                            using (PlayerBussiness playerBussiness = new PlayerBussiness())
                            {
                                int? num = playerBussiness.Find_Grade_ByUserName(username);
                                int? expGrade = 0;
                                using (ProduceBussiness produceBussiness = new ProduceBussiness())
                                {
                                    expGrade = produceBussiness.Find_Exp_Level(value);
                                }
                                if (!expGrade.HasValue)
                                {
                                    TextBox textBox = textBox_load;
                                    textBox.Text = textBox.Text + Environment.NewLine + "Không tìm thấy Exp tương ứng của Level này.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    return 0;
                                }
                                if (value <= 0)
                                {
                                    goto IL_0c4c;
                                }
                                int? num2 = num;
                                int num3 = 70;
                                if (!(num2 < 70))
                                {
                                    goto IL_0c4c;
                                }
                                playerBussiness.Update_GradeForUser(username, value, expGrade);
                                TextBox textBox2 = textBox_load;
                                textBox2.Text = textBox2.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                goto end_IL_0b25;
                            IL_0c4c:
                                TextBox textBox3 = textBox_load;
                                textBox3.Text = textBox3.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            end_IL_0b25:;
                            }
                            break;
                        }
                    case eTypeValue.TIENHOA:
                        {
                            using (PlayerBussiness playerBussiness = new PlayerBussiness())
                            {
                                int? num = playerBussiness.Find_evolutionGrade_ByUserName(username);
                                int? evolutionExp = 0;
                                using (ProduceBussiness produceBussiness = new ProduceBussiness())
                                {
                                    evolutionExp = produceBussiness.Find_evolutionGrade_Level(value);
                                }
                                if (evolutionExp.HasValue)
                                {
                                    TextBox textBox = textBox_load;
                                    textBox.Text = textBox.Text + Environment.NewLine + "Không tìm thấy Exp tương ứng của Level này.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                    return 0;
                                }
                                if (value <= 0)
                                {
                                    goto IL_0c5c;
                                }
                                int? num2 = num;
                                int num3 = 70;
                                if (!(num2 < 70))
                                {
                                    goto IL_0c5c;
                                }
                                playerBussiness.Update_evolutionGrade(username, value, evolutionExp);
                                TextBox textBox2 = textBox_load;
                                textBox2.Text = textBox2.Text + Environment.NewLine + $"Add {value} {nameValue} thành công tới tài khoản {username}.";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                goto end_IL_0b55;
                            IL_0c5c:
                                TextBox textBox3 = textBox_load;
                                textBox3.Text = textBox3.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                textBox_load.ScrollToCaret();
                                AutoScroll = true;
                                return 0;
                            end_IL_0b55:;
                            }
                            break;
                        }
                    case eTypeValue.TAO:
                        {
                            int FINESUITEXP = 0;
                            if (value > 0 && FINESUITEXP >= 0 && FINESUITEXP < int.MaxValue)
                            {

                                using (PlayerBussiness playerBussiness6 = new PlayerBussiness())
                                {
                                    playerBussiness6.AddFineSuitExp_Tao(username, value);
                                    TextBox textBox12 = textBox_load;
                                    textBox12.Text = textBox12.Text + Environment.NewLine + $"Set Full {nameValue} thành công tới tài khoản {username}.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                }
                                break;
                            }
                            TextBox textBox14 = textBox_load;
                            textBox14.Text = textBox14.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.MANHHOA:
                        {
                            int EatPet = 0;
                            if (value > 0 && EatPet >= 0 && EatPet < int.MaxValue)
                            {

                                using (PlayerBussiness playerBussiness6 = new PlayerBussiness())
                                {
                                    playerBussiness6.Addeatpet_Level_ByUserName(username, value);
                                    TextBox textBox12 = textBox_load;
                                    textBox12.Text = textBox12.Text + Environment.NewLine + $"Set Full {nameValue} thành công tới tài khoản {username}.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                }
                                break;
                            }
                            TextBox textBox14 = textBox_load;
                            textBox14.Text = textBox14.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                    case eTypeValue.VATTO:
                        {
                            int totemId = 0;
                            if (value > 0 && totemId >= 0 && totemId < int.MaxValue)
                            {

                                using (PlayerBussiness playerBussiness6 = new PlayerBussiness())
                                {
                                    playerBussiness6.AddtotemId(username, value);
                                    TextBox textBox12 = textBox_load;
                                    textBox12.Text = textBox12.Text + Environment.NewLine + $"Set Full {nameValue} thành công tới tài khoản {username}.";
                                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                                    textBox_load.ScrollToCaret();
                                    AutoScroll = true;
                                }
                                break;
                            }
                            TextBox textBox14 = textBox_load;
                            textBox14.Text = textBox14.Text + Environment.NewLine + "Không đủ điều kiện để cộng";
                            textBox_load.SelectionStart = form.textBox_load.Text.Length;
                            textBox_load.ScrollToCaret();
                            AutoScroll = true;
                            return 0;
                        }
                }
                return value;
            }
            catch (Exception ex)
            {
                TextBox textBox22 = textBox_load;
                textBox22.Text = textBox22.Text + Environment.NewLine + ex.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
                return 0;
            }
        }

        private void AddValueAllPlayer(object sender, EventArgs e)
        {
            try
            {
                object selectedItem = comboBoxValue.SelectedItem;
                if (selectedItem == null)
                {
                    TextBox textBox = textBox_load;
                    textBox.Text = textBox.Text + Environment.NewLine + "Hãy chọn 1 loại giá trị để Add.";
                    textBox_load.SelectionStart = form.textBox_load.Text.Length;
                    textBox_load.ScrollToCaret();
                    AutoScroll = true;
                    return;
                }
                using InputValue inputValue = new InputValue();
                if (inputValue.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                int values = inputValue.values;
                List<string> list = null;
                using (PlayerBussiness playerBussiness = new PlayerBussiness())
                {
                    list = playerBussiness.UserName_GetAllPlayer();
                }
                GameClient[] allClients = GameServer.Instance.GetAllClients();
                foreach (GameClient gameClient in allClients)
                {
                    try
                    {
                        using PlayerBussiness playerBussiness2 = new PlayerBussiness();
                        Console.WriteLine("Kick tai khoan " + gameClient.Player.PlayerCharacter.UserName + " -- OK");
                        playerBussiness2.loggame(gameClient.Player.PlayerCharacter.ID, "");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
                for (int j = 0; j < list.Count; j++)
                {
                    object obj = selectedItem;
                    object obj2 = obj;
                    if (obj2 is eTypeValue)
                    {
                        switch ((eTypeValue)obj2)
                        {
                            case eTypeValue.MONEY:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Xu");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Xu. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.GOLD:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Vàng");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Vàng. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.COIN:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Coin");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Coin. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.LEKIM:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Lễ Kim");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Lễ Kim. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.HUANCHUONG:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Huân Chương");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Huân Chương. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.VIPLEVEL:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Level VIP");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Level VIP. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.LEVEL:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Level");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Level. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.TAO:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Tạo");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Level Tạo. Toi UserName [{list[j]}]");
                                break;
                            case eTypeValue.MANHHOA:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Tạo");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Level Manh hóa. Toi UserName [{list[j]}]");
                                break;

                            case eTypeValue.TIENHOA:
                                AddValue(list[j], values, (eTypeValue)selectedItem, "Tạo");
                                Console.WriteLine($"STT {j} - Add thanh cong {values} Level Tiến hóa. Toi UserName [{list[j]}]");
                                break;
                        }
                    }
                    int num = Console.CursorTop - Console.WindowHeight;
                    if (num > 100)
                    {
                        Console.Clear();
                        textBox_load.Clear();
                    }
                }
            }
            catch (Exception ex2)
            {
                TextBox textBox2 = textBox_load;
                textBox2.Text = textBox2.Text + Environment.NewLine + ex2.ToString();
                textBox_load.SelectionStart = form.textBox_load.Text.Length;
                textBox_load.ScrollToCaret();
                AutoScroll = true;
            }
        }

        private void groupBox12_Enter(object sender, EventArgs e)
        {
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.SuppressKeyPress = true;
                base.DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            List<CheckBox> list = FindCheckBoxes(flowLayoutPanel1);
            foreach (CheckBox item in list)
            {
                if (item.Checked)
                {
                    item.Text = "YES";
                }
                else
                {
                    item.Text = "NO";
                }
            }
        }

        private static List<CheckBox> FindCheckBoxes(Control parentControl)
        {
            List<CheckBox> list = new List<CheckBox>();
            foreach (Control control in parentControl.Controls)
            {
                if (control is CheckBox item)
                {
                    list.Add(item);
                }
                else if (control.Controls.Count > 0)
                {
                    List<CheckBox> collection = FindCheckBoxes(control);
                    list.AddRange(collection);
                }
            }
            return list;
        }

        private void HelperForm_Load(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainWorker = new System.Windows.Forms.Timer(this.components);
            this.countdownTimer = new System.Windows.Forms.Timer(this.components);
            this.textBox_load = new System.Windows.Forms.TextBox();
            this.btn_AddValuePlayer = new System.Windows.Forms.Button();
            this.restart = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.btn_AddValueAllPlayer = new System.Windows.Forms.Button();
            this.comboBoxValue = new System.Windows.Forms.ComboBox();
            this.button10 = new System.Windows.Forms.Button();
            this.btn_BandChat = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btn_KickPlayer = new System.Windows.Forms.Button();
            this.labelCheckOnline = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.ListPlayers = new System.Windows.Forms.ListBox();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.GroupBox_InfoPlayer = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.textBox_CoinWeb = new System.Windows.Forms.TextBox();
            this.textBox_VipExp = new System.Windows.Forms.TextBox();
            this.textBox_VipLevel = new System.Windows.Forms.TextBox();
            this.textBox_HuanChuong = new System.Windows.Forms.TextBox();
            this.textBox_LeKim = new System.Windows.Forms.TextBox();
            this.textBox_FightPower = new System.Windows.Forms.TextBox();
            this.textBox_OnlineTime = new System.Windows.Forms.TextBox();
            this.textBox_CharmGP = new System.Windows.Forms.TextBox();
            this.textBox_GP = new System.Windows.Forms.TextBox();
            this.textBox_Level = new System.Windows.Forms.TextBox();
            this.textBox_Money = new System.Windows.Forms.TextBox();
            this.textBox_Gold = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.Notice = new System.Windows.Forms.TextBox();
            this.button11 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btn_shutdown = new System.Windows.Forms.Button();
            this.time = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.btn_ChotTop = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.Tips = new System.Windows.Forms.ToolTip(this.components);
            this.tabControl_Server = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox_1 = new System.Windows.Forms.GroupBox();
            this.button20 = new System.Windows.Forms.Button();
            this.groupBox_2 = new System.Windows.Forms.GroupBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.textBox_UserName = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.panel28 = new System.Windows.Forms.Panel();
            this.panel29 = new System.Windows.Forms.Panel();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button21 = new System.Windows.Forms.Button();
            this.panel30 = new System.Windows.Forms.Panel();
            this.label22 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.button23 = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.button24 = new System.Windows.Forms.Button();
            this.panel9 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.button25 = new System.Windows.Forms.Button();
            this.panel12 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.button26 = new System.Windows.Forms.Button();
            this.panel15 = new System.Windows.Forms.Panel();
            this.label17 = new System.Windows.Forms.Label();
            this.panel16 = new System.Windows.Forms.Panel();
            this.panel17 = new System.Windows.Forms.Panel();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.button27 = new System.Windows.Forms.Button();
            this.panel18 = new System.Windows.Forms.Panel();
            this.label18 = new System.Windows.Forms.Label();
            this.panel19 = new System.Windows.Forms.Panel();
            this.panel20 = new System.Windows.Forms.Panel();
            this.textBox_0 = new System.Windows.Forms.TextBox();
            this.button28 = new System.Windows.Forms.Button();
            this.panel21 = new System.Windows.Forms.Panel();
            this.label19 = new System.Windows.Forms.Label();
            this.panel22 = new System.Windows.Forms.Panel();
            this.panel23 = new System.Windows.Forms.Panel();
            this.textBox_1 = new System.Windows.Forms.TextBox();
            this.button29 = new System.Windows.Forms.Button();
            this.panel24 = new System.Windows.Forms.Panel();
            this.label20 = new System.Windows.Forms.Label();
            this.panel25 = new System.Windows.Forms.Panel();
            this.panel26 = new System.Windows.Forms.Panel();
            this.textBox_2 = new System.Windows.Forms.TextBox();
            this.button30 = new System.Windows.Forms.Button();
            this.panel27 = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.panel31 = new System.Windows.Forms.Panel();
            this.panel32 = new System.Windows.Forms.Panel();
            this.textBox_3 = new System.Windows.Forms.TextBox();
            this.button31 = new System.Windows.Forms.Button();
            this.panel33 = new System.Windows.Forms.Panel();
            this.label23 = new System.Windows.Forms.Label();
            this.panel34 = new System.Windows.Forms.Panel();
            this.panel35 = new System.Windows.Forms.Panel();
            this.textBox_4 = new System.Windows.Forms.TextBox();
            this.button32 = new System.Windows.Forms.Button();
            this.panel36 = new System.Windows.Forms.Panel();
            this.label24 = new System.Windows.Forms.Label();
            this.panel37 = new System.Windows.Forms.Panel();
            this.panel38 = new System.Windows.Forms.Panel();
            this.textBox_5 = new System.Windows.Forms.TextBox();
            this.button33 = new System.Windows.Forms.Button();
            this.panel39 = new System.Windows.Forms.Panel();
            this.label25 = new System.Windows.Forms.Label();
            this.panel40 = new System.Windows.Forms.Panel();
            this.panel41 = new System.Windows.Forms.Panel();
            this.textBox_6 = new System.Windows.Forms.TextBox();
            this.button34 = new System.Windows.Forms.Button();
            this.panel42 = new System.Windows.Forms.Panel();
            this.label26 = new System.Windows.Forms.Label();
            this.panel43 = new System.Windows.Forms.Panel();
            this.panel44 = new System.Windows.Forms.Panel();
            this.textBox_7 = new System.Windows.Forms.TextBox();
            this.button35 = new System.Windows.Forms.Button();
            this.panel45 = new System.Windows.Forms.Panel();
            this.label27 = new System.Windows.Forms.Label();
            this.panel46 = new System.Windows.Forms.Panel();
            this.panel47 = new System.Windows.Forms.Panel();
            this.textBox_8 = new System.Windows.Forms.TextBox();
            this.button36 = new System.Windows.Forms.Button();
            this.panel48 = new System.Windows.Forms.Panel();
            this.label28 = new System.Windows.Forms.Label();
            this.panel49 = new System.Windows.Forms.Panel();
            this.panel50 = new System.Windows.Forms.Panel();
            this.textBox_9 = new System.Windows.Forms.TextBox();
            this.button37 = new System.Windows.Forms.Button();
            this.panel51 = new System.Windows.Forms.Panel();
            this.label29 = new System.Windows.Forms.Label();
            this.panel52 = new System.Windows.Forms.Panel();
            this.panel53 = new System.Windows.Forms.Panel();
            this.textBox_10 = new System.Windows.Forms.TextBox();
            this.button38 = new System.Windows.Forms.Button();
            this.panel54 = new System.Windows.Forms.Panel();
            this.label30 = new System.Windows.Forms.Label();
            this.panel55 = new System.Windows.Forms.Panel();
            this.panel56 = new System.Windows.Forms.Panel();
            this.textBox_11 = new System.Windows.Forms.TextBox();
            this.button39 = new System.Windows.Forms.Button();
            this.panel57 = new System.Windows.Forms.Panel();
            this.label31 = new System.Windows.Forms.Label();
            this.panel58 = new System.Windows.Forms.Panel();
            this.panel59 = new System.Windows.Forms.Panel();
            this.textBox_12 = new System.Windows.Forms.TextBox();
            this.button40 = new System.Windows.Forms.Button();
            this.panel60 = new System.Windows.Forms.Panel();
            this.label32 = new System.Windows.Forms.Label();
            this.panel61 = new System.Windows.Forms.Panel();
            this.panel62 = new System.Windows.Forms.Panel();
            this.textBox_13 = new System.Windows.Forms.TextBox();
            this.button41 = new System.Windows.Forms.Button();
            this.panel63 = new System.Windows.Forms.Panel();
            this.label33 = new System.Windows.Forms.Label();
            this.panel64 = new System.Windows.Forms.Panel();
            this.panel65 = new System.Windows.Forms.Panel();
            this.textBox_14 = new System.Windows.Forms.TextBox();
            this.button42 = new System.Windows.Forms.Button();
            this.panel66 = new System.Windows.Forms.Panel();
            this.label34 = new System.Windows.Forms.Label();
            this.panel67 = new System.Windows.Forms.Panel();
            this.panel68 = new System.Windows.Forms.Panel();
            this.textBox_15 = new System.Windows.Forms.TextBox();
            this.button43 = new System.Windows.Forms.Button();
            this.panel69 = new System.Windows.Forms.Panel();
            this.label35 = new System.Windows.Forms.Label();
            this.panel70 = new System.Windows.Forms.Panel();
            this.panel71 = new System.Windows.Forms.Panel();
            this.textBox_16 = new System.Windows.Forms.TextBox();
            this.button45 = new System.Windows.Forms.Button();
            this.panel72 = new System.Windows.Forms.Panel();
            this.label36 = new System.Windows.Forms.Label();
            this.panel73 = new System.Windows.Forms.Panel();
            this.panel74 = new System.Windows.Forms.Panel();
            this.textBox_17 = new System.Windows.Forms.TextBox();
            this.button46 = new System.Windows.Forms.Button();
            this.panel75 = new System.Windows.Forms.Panel();
            this.label37 = new System.Windows.Forms.Label();
            this.panel76 = new System.Windows.Forms.Panel();
            this.panel77 = new System.Windows.Forms.Panel();
            this.textBox_18 = new System.Windows.Forms.TextBox();
            this.button47 = new System.Windows.Forms.Button();
            this.panel78 = new System.Windows.Forms.Panel();
            this.label38 = new System.Windows.Forms.Label();
            this.panel79 = new System.Windows.Forms.Panel();
            this.panel80 = new System.Windows.Forms.Panel();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.panel81 = new System.Windows.Forms.Panel();
            this.label39 = new System.Windows.Forms.Label();
            this.panel82 = new System.Windows.Forms.Panel();
            this.panel83 = new System.Windows.Forms.Panel();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.panel84 = new System.Windows.Forms.Panel();
            this.label40 = new System.Windows.Forms.Label();
            this.panel85 = new System.Windows.Forms.Panel();
            this.panel86 = new System.Windows.Forms.Panel();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.panel87 = new System.Windows.Forms.Panel();
            this.label41 = new System.Windows.Forms.Label();
            this.panel88 = new System.Windows.Forms.Panel();
            this.panel89 = new System.Windows.Forms.Panel();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.panel90 = new System.Windows.Forms.Panel();
            this.label42 = new System.Windows.Forms.Label();
            this.panel91 = new System.Windows.Forms.Panel();
            this.panel92 = new System.Windows.Forms.Panel();
            this.textBox_19 = new System.Windows.Forms.TextBox();
            this.button52 = new System.Windows.Forms.Button();
            this.panel93 = new System.Windows.Forms.Panel();
            this.label43 = new System.Windows.Forms.Label();
            this.panel94 = new System.Windows.Forms.Panel();
            this.panel95 = new System.Windows.Forms.Panel();
            this.textBox_20 = new System.Windows.Forms.TextBox();
            this.button53 = new System.Windows.Forms.Button();
            this.panel96 = new System.Windows.Forms.Panel();
            this.label44 = new System.Windows.Forms.Label();
            this.panel97 = new System.Windows.Forms.Panel();
            this.panel98 = new System.Windows.Forms.Panel();
            this.textBox_21 = new System.Windows.Forms.TextBox();
            this.button54 = new System.Windows.Forms.Button();
            this.panel99 = new System.Windows.Forms.Panel();
            this.label45 = new System.Windows.Forms.Label();
            this.panel100 = new System.Windows.Forms.Panel();
            this.panel101 = new System.Windows.Forms.Panel();
            this.textBox_22 = new System.Windows.Forms.TextBox();
            this.button55 = new System.Windows.Forms.Button();
            this.panel102 = new System.Windows.Forms.Panel();
            this.label46 = new System.Windows.Forms.Label();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.groupBox_0 = new System.Windows.Forms.GroupBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox1.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.GroupBox_InfoPlayer.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tabControl_Server.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox_1.SuspendLayout();
            this.groupBox_2.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel28.SuspendLayout();
            this.panel29.SuspendLayout();
            this.panel30.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel13.SuspendLayout();
            this.panel14.SuspendLayout();
            this.panel15.SuspendLayout();
            this.panel16.SuspendLayout();
            this.panel17.SuspendLayout();
            this.panel18.SuspendLayout();
            this.panel19.SuspendLayout();
            this.panel20.SuspendLayout();
            this.panel21.SuspendLayout();
            this.panel22.SuspendLayout();
            this.panel23.SuspendLayout();
            this.panel24.SuspendLayout();
            this.panel25.SuspendLayout();
            this.panel26.SuspendLayout();
            this.panel27.SuspendLayout();
            this.panel31.SuspendLayout();
            this.panel32.SuspendLayout();
            this.panel33.SuspendLayout();
            this.panel34.SuspendLayout();
            this.panel35.SuspendLayout();
            this.panel36.SuspendLayout();
            this.panel37.SuspendLayout();
            this.panel38.SuspendLayout();
            this.panel39.SuspendLayout();
            this.panel40.SuspendLayout();
            this.panel41.SuspendLayout();
            this.panel42.SuspendLayout();
            this.panel43.SuspendLayout();
            this.panel44.SuspendLayout();
            this.panel45.SuspendLayout();
            this.panel46.SuspendLayout();
            this.panel47.SuspendLayout();
            this.panel48.SuspendLayout();
            this.panel49.SuspendLayout();
            this.panel50.SuspendLayout();
            this.panel51.SuspendLayout();
            this.panel52.SuspendLayout();
            this.panel53.SuspendLayout();
            this.panel54.SuspendLayout();
            this.panel55.SuspendLayout();
            this.panel56.SuspendLayout();
            this.panel57.SuspendLayout();
            this.panel58.SuspendLayout();
            this.panel59.SuspendLayout();
            this.panel60.SuspendLayout();
            this.panel61.SuspendLayout();
            this.panel62.SuspendLayout();
            this.panel63.SuspendLayout();
            this.panel64.SuspendLayout();
            this.panel65.SuspendLayout();
            this.panel66.SuspendLayout();
            this.panel67.SuspendLayout();
            this.panel68.SuspendLayout();
            this.panel69.SuspendLayout();
            this.panel70.SuspendLayout();
            this.panel71.SuspendLayout();
            this.panel72.SuspendLayout();
            this.panel73.SuspendLayout();
            this.panel74.SuspendLayout();
            this.panel75.SuspendLayout();
            this.panel76.SuspendLayout();
            this.panel77.SuspendLayout();
            this.panel78.SuspendLayout();
            this.panel79.SuspendLayout();
            this.panel80.SuspendLayout();
            this.panel81.SuspendLayout();
            this.panel82.SuspendLayout();
            this.panel83.SuspendLayout();
            this.panel84.SuspendLayout();
            this.panel85.SuspendLayout();
            this.panel86.SuspendLayout();
            this.panel87.SuspendLayout();
            this.panel88.SuspendLayout();
            this.panel89.SuspendLayout();
            this.panel90.SuspendLayout();
            this.panel91.SuspendLayout();
            this.panel92.SuspendLayout();
            this.panel93.SuspendLayout();
            this.panel94.SuspendLayout();
            this.panel95.SuspendLayout();
            this.panel96.SuspendLayout();
            this.panel97.SuspendLayout();
            this.panel98.SuspendLayout();
            this.panel99.SuspendLayout();
            this.panel100.SuspendLayout();
            this.panel101.SuspendLayout();
            this.panel102.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox_0.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainWorker
            // 
            this.mainWorker.Enabled = true;
            this.mainWorker.Interval = 10000;
            this.mainWorker.Tick += new System.EventHandler(this.Check_ListOnline);
            // 
            // countdownTimer
            // 
            this.countdownTimer.Enabled = true;
            this.countdownTimer.Interval = 1000;
            this.countdownTimer.Tick += new System.EventHandler(this.countdownTimer_Tick);
            // 
            // textBox_load
            // 
            this.textBox_load.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBox_load.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_load.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_load.ForeColor = System.Drawing.SystemColors.Info;
            this.textBox_load.Location = new System.Drawing.Point(3, 24);
            this.textBox_load.Multiline = true;
            this.textBox_load.Name = "textBox_load";
            this.textBox_load.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_load.Size = new System.Drawing.Size(664, 198);
            this.textBox_load.TabIndex = 3;
            // 
            // btn_AddValuePlayer
            // 
            this.btn_AddValuePlayer.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_AddValuePlayer.ForeColor = System.Drawing.Color.Black;
            this.btn_AddValuePlayer.Location = new System.Drawing.Point(3, 245);
            this.btn_AddValuePlayer.Name = "btn_AddValuePlayer";
            this.btn_AddValuePlayer.Size = new System.Drawing.Size(38, 30);
            this.btn_AddValuePlayer.TabIndex = 5;
            this.btn_AddValuePlayer.Text = "+";
            this.btn_AddValuePlayer.UseVisualStyleBackColor = true;
            this.btn_AddValuePlayer.Click += new System.EventHandler(this.AddValuePlayer);
            // 
            // restart
            // 
            this.restart.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.restart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.restart.Location = new System.Drawing.Point(959, 202);
            this.restart.Name = "restart";
            this.restart.Size = new System.Drawing.Size(115, 44);
            this.restart.TabIndex = 5;
            this.restart.Text = "Restart";
            this.restart.UseVisualStyleBackColor = true;
            this.restart.Click += new System.EventHandler(this.restart_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox8);
            this.groupBox1.Controls.Add(this.groupBox7);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(332, 421);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "State - Player";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.btn_AddValueAllPlayer);
            this.groupBox8.Controls.Add(this.comboBoxValue);
            this.groupBox8.Controls.Add(this.btn_AddValuePlayer);
            this.groupBox8.Controls.Add(this.button10);
            this.groupBox8.Controls.Add(this.btn_BandChat);
            this.groupBox8.Controls.Add(this.button2);
            this.groupBox8.Controls.Add(this.btn_KickPlayer);
            this.groupBox8.Controls.Add(this.labelCheckOnline);
            this.groupBox8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox8.ForeColor = System.Drawing.Color.Red;
            this.groupBox8.Location = new System.Drawing.Point(3, 24);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(176, 394);
            this.groupBox8.TabIndex = 3;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Controls";
            // 
            // btn_AddValueAllPlayer
            // 
            this.btn_AddValueAllPlayer.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_AddValueAllPlayer.ForeColor = System.Drawing.Color.Black;
            this.btn_AddValueAllPlayer.Location = new System.Drawing.Point(44, 245);
            this.btn_AddValueAllPlayer.Name = "btn_AddValueAllPlayer";
            this.btn_AddValueAllPlayer.Size = new System.Drawing.Size(38, 30);
            this.btn_AddValueAllPlayer.TabIndex = 5;
            this.btn_AddValueAllPlayer.Text = "++";
            this.btn_AddValueAllPlayer.UseVisualStyleBackColor = true;
            this.btn_AddValueAllPlayer.Click += new System.EventHandler(this.AddValueAllPlayer);
            // 
            // comboBoxValue
            // 
            this.comboBoxValue.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.comboBoxValue.FormattingEnabled = true;
            this.comboBoxValue.Location = new System.Drawing.Point(88, 245);
            this.comboBoxValue.Name = "comboBoxValue";
            this.comboBoxValue.Size = new System.Drawing.Size(82, 30);
            this.comboBoxValue.TabIndex = 6;
            // 
            // button10
            // 
            this.button10.Dock = System.Windows.Forms.DockStyle.Top;
            this.button10.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button10.ForeColor = System.Drawing.Color.Black;
            this.button10.Location = new System.Drawing.Point(3, 201);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(170, 44);
            this.button10.TabIndex = 5;
            this.button10.Text = "Mở Chat";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.UnlockChat);
            // 
            // btn_BandChat
            // 
            this.btn_BandChat.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_BandChat.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_BandChat.ForeColor = System.Drawing.Color.Black;
            this.btn_BandChat.Location = new System.Drawing.Point(3, 157);
            this.btn_BandChat.Name = "btn_BandChat";
            this.btn_BandChat.Size = new System.Drawing.Size(170, 44);
            this.btn_BandChat.TabIndex = 5;
            this.btn_BandChat.Text = "Khoá Chat";
            this.btn_BandChat.UseVisualStyleBackColor = true;
            this.btn_BandChat.Click += new System.EventHandler(this.BandChat);
            // 
            // button2
            // 
            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(3, 113);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(170, 44);
            this.button2.TabIndex = 5;
            this.button2.Text = "KickPlayer";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.KickPlayer);
            // 
            // btn_KickPlayer
            // 
            this.btn_KickPlayer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_KickPlayer.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_KickPlayer.ForeColor = System.Drawing.Color.Black;
            this.btn_KickPlayer.Location = new System.Drawing.Point(3, 69);
            this.btn_KickPlayer.Name = "btn_KickPlayer";
            this.btn_KickPlayer.Size = new System.Drawing.Size(170, 44);
            this.btn_KickPlayer.TabIndex = 5;
            this.btn_KickPlayer.Text = "KickAllPlayer";
            this.btn_KickPlayer.UseVisualStyleBackColor = true;
            this.btn_KickPlayer.Click += new System.EventHandler(this.KickAllPlayer);
            // 
            // labelCheckOnline
            // 
            this.labelCheckOnline.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelCheckOnline.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.labelCheckOnline.ForeColor = System.Drawing.Color.Black;
            this.labelCheckOnline.Location = new System.Drawing.Point(3, 24);
            this.labelCheckOnline.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCheckOnline.Name = "labelCheckOnline";
            this.labelCheckOnline.Size = new System.Drawing.Size(170, 45);
            this.labelCheckOnline.TabIndex = 2;
            this.labelCheckOnline.Text = "Online : 0";
            this.labelCheckOnline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.ListPlayers);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox7.ForeColor = System.Drawing.Color.Red;
            this.groupBox7.Location = new System.Drawing.Point(179, 24);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(150, 394);
            this.groupBox7.TabIndex = 3;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "List Player";
            // 
            // ListPlayers
            // 
            this.ListPlayers.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ListPlayers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ListPlayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListPlayers.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.ListPlayers.FormattingEnabled = true;
            this.ListPlayers.HorizontalScrollbar = true;
            this.ListPlayers.ItemHeight = 22;
            this.ListPlayers.Items.AddRange(new object[] {
            "PlayerTest1",
            "PlayerTest2"});
            this.ListPlayers.Location = new System.Drawing.Point(3, 24);
            this.ListPlayers.Name = "ListPlayers";
            this.ListPlayers.Size = new System.Drawing.Size(144, 367);
            this.ListPlayers.TabIndex = 0;
            this.ListPlayers.SelectedIndexChanged += new System.EventHandler(this.ListPlayers_SelectedIndexChanged);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(676, 202);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(133, 44);
            this.button3.TabIndex = 5;
            this.button3.Text = "Cấm vĩnh viễn";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.BandPlayer);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBox_load);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(3, 24);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(670, 225);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Logs";
            // 
            // GroupBox_InfoPlayer
            // 
            this.GroupBox_InfoPlayer.Controls.Add(this.groupBox5);
            this.GroupBox_InfoPlayer.Controls.Add(this.groupBox4);
            this.GroupBox_InfoPlayer.Dock = System.Windows.Forms.DockStyle.Left;
            this.GroupBox_InfoPlayer.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.GroupBox_InfoPlayer.ForeColor = System.Drawing.Color.Blue;
            this.GroupBox_InfoPlayer.Location = new System.Drawing.Point(335, 3);
            this.GroupBox_InfoPlayer.Name = "GroupBox_InfoPlayer";
            this.GroupBox_InfoPlayer.Size = new System.Drawing.Size(427, 421);
            this.GroupBox_InfoPlayer.TabIndex = 7;
            this.GroupBox_InfoPlayer.TabStop = false;
            this.GroupBox_InfoPlayer.Text = "Info Player";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.textBox_CoinWeb);
            this.groupBox5.Controls.Add(this.textBox_VipExp);
            this.groupBox5.Controls.Add(this.textBox_VipLevel);
            this.groupBox5.Controls.Add(this.textBox_HuanChuong);
            this.groupBox5.Controls.Add(this.textBox_LeKim);
            this.groupBox5.Controls.Add(this.textBox_FightPower);
            this.groupBox5.Controls.Add(this.textBox_OnlineTime);
            this.groupBox5.Controls.Add(this.textBox_CharmGP);
            this.groupBox5.Controls.Add(this.textBox_GP);
            this.groupBox5.Controls.Add(this.textBox_Level);
            this.groupBox5.Controls.Add(this.textBox_Money);
            this.groupBox5.Controls.Add(this.textBox_Gold);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox5.ForeColor = System.Drawing.Color.Red;
            this.groupBox5.Location = new System.Drawing.Point(145, 24);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(279, 394);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Info Value";
            // 
            // textBox_CoinWeb
            // 
            this.textBox_CoinWeb.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_CoinWeb.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_CoinWeb.Location = new System.Drawing.Point(3, 354);
            this.textBox_CoinWeb.Multiline = true;
            this.textBox_CoinWeb.Name = "textBox_CoinWeb";
            this.textBox_CoinWeb.Size = new System.Drawing.Size(273, 30);
            this.textBox_CoinWeb.TabIndex = 6;
            this.textBox_CoinWeb.Text = "0";
            // 
            // textBox_VipExp
            // 
            this.textBox_VipExp.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_VipExp.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_VipExp.Location = new System.Drawing.Point(3, 324);
            this.textBox_VipExp.Multiline = true;
            this.textBox_VipExp.Name = "textBox_VipExp";
            this.textBox_VipExp.Size = new System.Drawing.Size(273, 30);
            this.textBox_VipExp.TabIndex = 6;
            this.textBox_VipExp.Text = "0";
            // 
            // textBox_VipLevel
            // 
            this.textBox_VipLevel.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_VipLevel.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_VipLevel.Location = new System.Drawing.Point(3, 294);
            this.textBox_VipLevel.Multiline = true;
            this.textBox_VipLevel.Name = "textBox_VipLevel";
            this.textBox_VipLevel.Size = new System.Drawing.Size(273, 30);
            this.textBox_VipLevel.TabIndex = 6;
            this.textBox_VipLevel.Text = "0";
            // 
            // textBox_HuanChuong
            // 
            this.textBox_HuanChuong.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_HuanChuong.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_HuanChuong.Location = new System.Drawing.Point(3, 264);
            this.textBox_HuanChuong.Multiline = true;
            this.textBox_HuanChuong.Name = "textBox_HuanChuong";
            this.textBox_HuanChuong.Size = new System.Drawing.Size(273, 30);
            this.textBox_HuanChuong.TabIndex = 6;
            this.textBox_HuanChuong.Text = "0";
            // 
            // textBox_LeKim
            // 
            this.textBox_LeKim.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_LeKim.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_LeKim.Location = new System.Drawing.Point(3, 234);
            this.textBox_LeKim.Multiline = true;
            this.textBox_LeKim.Name = "textBox_LeKim";
            this.textBox_LeKim.Size = new System.Drawing.Size(273, 30);
            this.textBox_LeKim.TabIndex = 6;
            this.textBox_LeKim.Text = "0";
            // 
            // textBox_FightPower
            // 
            this.textBox_FightPower.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_FightPower.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_FightPower.Location = new System.Drawing.Point(3, 204);
            this.textBox_FightPower.Multiline = true;
            this.textBox_FightPower.Name = "textBox_FightPower";
            this.textBox_FightPower.Size = new System.Drawing.Size(273, 30);
            this.textBox_FightPower.TabIndex = 6;
            this.textBox_FightPower.Text = "0";
            // 
            // textBox_OnlineTime
            // 
            this.textBox_OnlineTime.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_OnlineTime.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_OnlineTime.Location = new System.Drawing.Point(3, 174);
            this.textBox_OnlineTime.Multiline = true;
            this.textBox_OnlineTime.Name = "textBox_OnlineTime";
            this.textBox_OnlineTime.Size = new System.Drawing.Size(273, 30);
            this.textBox_OnlineTime.TabIndex = 6;
            this.textBox_OnlineTime.Text = "0";
            // 
            // textBox_CharmGP
            // 
            this.textBox_CharmGP.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_CharmGP.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_CharmGP.Location = new System.Drawing.Point(3, 144);
            this.textBox_CharmGP.Multiline = true;
            this.textBox_CharmGP.Name = "textBox_CharmGP";
            this.textBox_CharmGP.Size = new System.Drawing.Size(273, 30);
            this.textBox_CharmGP.TabIndex = 6;
            this.textBox_CharmGP.Text = "0";
            // 
            // textBox_GP
            // 
            this.textBox_GP.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_GP.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_GP.Location = new System.Drawing.Point(3, 114);
            this.textBox_GP.Multiline = true;
            this.textBox_GP.Name = "textBox_GP";
            this.textBox_GP.Size = new System.Drawing.Size(273, 30);
            this.textBox_GP.TabIndex = 6;
            this.textBox_GP.Text = "0";
            // 
            // textBox_Level
            // 
            this.textBox_Level.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Level.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_Level.Location = new System.Drawing.Point(3, 84);
            this.textBox_Level.Multiline = true;
            this.textBox_Level.Name = "textBox_Level";
            this.textBox_Level.Size = new System.Drawing.Size(273, 30);
            this.textBox_Level.TabIndex = 6;
            this.textBox_Level.Text = "0";
            // 
            // textBox_Money
            // 
            this.textBox_Money.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Money.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_Money.Location = new System.Drawing.Point(3, 54);
            this.textBox_Money.Multiline = true;
            this.textBox_Money.Name = "textBox_Money";
            this.textBox_Money.Size = new System.Drawing.Size(273, 30);
            this.textBox_Money.TabIndex = 6;
            this.textBox_Money.Text = "0";
            // 
            // textBox_Gold
            // 
            this.textBox_Gold.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox_Gold.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox_Gold.Location = new System.Drawing.Point(3, 24);
            this.textBox_Gold.Multiline = true;
            this.textBox_Gold.Name = "textBox_Gold";
            this.textBox_Gold.Size = new System.Drawing.Size(273, 30);
            this.textBox_Gold.TabIndex = 6;
            this.textBox_Gold.Text = "0";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox4.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox4.ForeColor = System.Drawing.Color.Red;
            this.groupBox4.Location = new System.Drawing.Point(3, 24);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(142, 394);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Info Name";
            // 
            // label6
            // 
            this.label6.CausesValidation = false;
            this.label6.Dock = System.Windows.Forms.DockStyle.Top;
            this.label6.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(3, 264);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 30);
            this.label6.TabIndex = 2;
            this.label6.Text = "Coin Web :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label
            // 
            this.label.CausesValidation = false;
            this.label.Dock = System.Windows.Forms.DockStyle.Top;
            this.label.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label.ForeColor = System.Drawing.Color.Black;
            this.label.Location = new System.Drawing.Point(3, 234);
            this.label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(136, 30);
            this.label.TabIndex = 2;
            this.label.Text = "Huân Chương :";
            this.label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AllowDrop = true;
            this.label9.CausesValidation = false;
            this.label9.Dock = System.Windows.Forms.DockStyle.Top;
            this.label9.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(3, 204);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 30);
            this.label9.TabIndex = 3;
            this.label9.Text = "Lễ kim :";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Top;
            this.label8.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(3, 174);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(136, 30);
            this.label8.TabIndex = 3;
            this.label8.Text = "Lực chiến :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Top;
            this.label7.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(3, 144);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 30);
            this.label7.TabIndex = 2;
            this.label7.Text = "OnlineTime :";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(3, 114);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "Điểm hấp dẫn :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.CausesValidation = false;
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(3, 84);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 30);
            this.label5.TabIndex = 2;
            this.label5.Text = "Kinh nghiệm :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.CausesValidation = false;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(3, 54);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 30);
            this.label4.TabIndex = 2;
            this.label4.Text = "Cấp :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.CausesValidation = false;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(3, 24);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 30);
            this.label3.TabIndex = 2;
            this.label3.Text = "Vàng :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.Notice);
            this.groupBox6.Controls.Add(this.button11);
            this.groupBox6.Controls.Add(this.button3);
            this.groupBox6.Controls.Add(this.groupBox2);
            this.groupBox6.Controls.Add(this.button7);
            this.groupBox6.Controls.Add(this.button6);
            this.groupBox6.Controls.Add(this.button5);
            this.groupBox6.Controls.Add(this.button4);
            this.groupBox6.Controls.Add(this.btn_shutdown);
            this.groupBox6.Controls.Add(this.restart);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox6.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox6.ForeColor = System.Drawing.Color.Blue;
            this.groupBox6.Location = new System.Drawing.Point(3, 424);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(1195, 252);
            this.groupBox6.TabIndex = 7;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "State - Server";
            // 
            // Notice
            // 
            this.Notice.Dock = System.Windows.Forms.DockStyle.Top;
            this.Notice.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.Notice.Location = new System.Drawing.Point(673, 24);
            this.Notice.Multiline = true;
            this.Notice.Name = "Notice";
            this.Notice.Size = new System.Drawing.Size(519, 53);
            this.Notice.TabIndex = 6;
            this.Notice.Text = "Nhập thông báo";
            // 
            // button11
            // 
            this.button11.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button11.ForeColor = System.Drawing.Color.Black;
            this.button11.Location = new System.Drawing.Point(815, 202);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(133, 44);
            this.button11.TabIndex = 5;
            this.button11.Text = "Mở khoá TK";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.UnBandPlayer);
            // 
            // button7
            // 
            this.button7.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button7.ForeColor = System.Drawing.Color.Black;
            this.button7.Location = new System.Drawing.Point(1000, 83);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(103, 44);
            this.button7.TabIndex = 5;
            this.button7.Text = "ChatHide";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.ChatHide);
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button6.ForeColor = System.Drawing.Color.Black;
            this.button6.Location = new System.Drawing.Point(891, 83);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(103, 44);
            this.button6.TabIndex = 5;
            this.button6.Text = "ChatGM";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.ChatGM);
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button5.ForeColor = System.Drawing.Color.Black;
            this.button5.Location = new System.Drawing.Point(782, 83);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(103, 44);
            this.button5.TabIndex = 5;
            this.button5.Text = "ChatAlert";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.ChatAlert);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(673, 83);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(103, 44);
            this.button4.TabIndex = 5;
            this.button4.Text = "ChatRed";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.ChatRed);
            // 
            // btn_shutdown
            // 
            this.btn_shutdown.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_shutdown.ForeColor = System.Drawing.Color.Red;
            this.btn_shutdown.Location = new System.Drawing.Point(1077, 202);
            this.btn_shutdown.Name = "btn_shutdown";
            this.btn_shutdown.Size = new System.Drawing.Size(115, 44);
            this.btn_shutdown.TabIndex = 5;
            this.btn_shutdown.Text = "Shutdown";
            this.btn_shutdown.UseVisualStyleBackColor = true;
            this.btn_shutdown.Click += new System.EventHandler(this.shutdown_Click);
            // 
            // time
            // 
            this.time.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.time.Location = new System.Drawing.Point(383, -3);
            this.time.Multiline = true;
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(35, 30);
            this.time.TabIndex = 6;
            this.time.Text = "5";
            this.time.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.btn_ChotTop);
            this.groupBox3.Controls.Add(this.button9);
            this.groupBox3.Controls.Add(this.time);
            this.groupBox3.Controls.Add(this.button8);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox3.ForeColor = System.Drawing.Color.Blue;
            this.groupBox3.Location = new System.Drawing.Point(762, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(436, 421);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Reload Server";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(6, 77);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 44);
            this.button1.TabIndex = 9;
            this.button1.Text = "HelperTool";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(305, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(58, 22);
            this.label13.TabIndex = 8;
            this.label13.Text = "Phút :";
            // 
            // btn_ChotTop
            // 
            this.btn_ChotTop.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_ChotTop.ForeColor = System.Drawing.Color.Black;
            this.btn_ChotTop.Location = new System.Drawing.Point(286, 27);
            this.btn_ChotTop.Name = "btn_ChotTop";
            this.btn_ChotTop.Size = new System.Drawing.Size(132, 44);
            this.btn_ChotTop.TabIndex = 5;
            this.btn_ChotTop.Text = "Chốt All Top";
            this.btn_ChotTop.UseVisualStyleBackColor = true;
            this.btn_ChotTop.Click += new System.EventHandler(this.ChotTop);
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button9.ForeColor = System.Drawing.Color.Black;
            this.button9.Location = new System.Drawing.Point(176, 27);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(104, 44);
            this.button9.TabIndex = 5;
            this.button9.Text = "ReloadAll";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.ReloadAll);
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button8.ForeColor = System.Drawing.Color.Black;
            this.button8.Location = new System.Drawing.Point(6, 27);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(164, 44);
            this.button8.TabIndex = 5;
            this.button8.Text = "Build All Request";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.BuildAllRequest);
            // 
            // tabControl_Server
            // 
            this.tabControl_Server.Controls.Add(this.tabPage1);
            this.tabControl_Server.Controls.Add(this.tabPage2);
            this.tabControl_Server.Controls.Add(this.tabPage3);
            this.tabControl_Server.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Server.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl_Server.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Server.Name = "tabControl_Server";
            this.tabControl_Server.SelectedIndex = 0;
            this.tabControl_Server.Size = new System.Drawing.Size(1209, 710);
            this.tabControl_Server.TabIndex = 8;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.GroupBox_InfoPlayer);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.groupBox6);
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage1.Size = new System.Drawing.Size(1201, 679);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Server-Player";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox_1);
            this.tabPage2.Controls.Add(this.groupBox9);
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage2.Size = new System.Drawing.Size(1201, 679);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ADMIN TOOL";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox_1
            // 
            this.groupBox_1.Controls.Add(this.button20);
            this.groupBox_1.Controls.Add(this.groupBox_2);
            this.groupBox_1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox_1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox_1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox_1.Location = new System.Drawing.Point(3, 3);
            this.groupBox_1.Name = "groupBox_1";
            this.groupBox_1.Size = new System.Drawing.Size(559, 421);
            this.groupBox_1.TabIndex = 9;
            this.groupBox_1.TabStop = false;
            this.groupBox_1.Text = "ADMIN SETTINGS";
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(321, 0);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(75, 34);
            this.button20.TabIndex = 3;
            this.button20.Text = "SET";
            this.button20.UseVisualStyleBackColor = true;
            // 
            // groupBox_2
            // 
            this.groupBox_2.Controls.Add(this.flowLayoutPanel1);
            this.groupBox_2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_2.ForeColor = System.Drawing.Color.Red;
            this.groupBox_2.Location = new System.Drawing.Point(3, 24);
            this.groupBox_2.Name = "groupBox_2";
            this.groupBox_2.Size = new System.Drawing.Size(553, 394);
            this.groupBox_2.TabIndex = 3;
            this.groupBox_2.TabStop = false;
            this.groupBox_2.Text = "Set Full";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.panel1);
            this.flowLayoutPanel1.Controls.Add(this.panel28);
            this.flowLayoutPanel1.Controls.Add(this.panel2);
            this.flowLayoutPanel1.Controls.Add(this.panel7);
            this.flowLayoutPanel1.Controls.Add(this.panel10);
            this.flowLayoutPanel1.Controls.Add(this.panel13);
            this.flowLayoutPanel1.Controls.Add(this.panel16);
            this.flowLayoutPanel1.Controls.Add(this.panel19);
            this.flowLayoutPanel1.Controls.Add(this.panel22);
            this.flowLayoutPanel1.Controls.Add(this.panel25);
            this.flowLayoutPanel1.Controls.Add(this.panel31);
            this.flowLayoutPanel1.Controls.Add(this.panel34);
            this.flowLayoutPanel1.Controls.Add(this.panel37);
            this.flowLayoutPanel1.Controls.Add(this.panel40);
            this.flowLayoutPanel1.Controls.Add(this.panel43);
            this.flowLayoutPanel1.Controls.Add(this.panel46);
            this.flowLayoutPanel1.Controls.Add(this.panel49);
            this.flowLayoutPanel1.Controls.Add(this.panel52);
            this.flowLayoutPanel1.Controls.Add(this.panel55);
            this.flowLayoutPanel1.Controls.Add(this.panel58);
            this.flowLayoutPanel1.Controls.Add(this.panel61);
            this.flowLayoutPanel1.Controls.Add(this.panel64);
            this.flowLayoutPanel1.Controls.Add(this.panel67);
            this.flowLayoutPanel1.Controls.Add(this.panel70);
            this.flowLayoutPanel1.Controls.Add(this.panel73);
            this.flowLayoutPanel1.Controls.Add(this.panel76);
            this.flowLayoutPanel1.Controls.Add(this.panel79);
            this.flowLayoutPanel1.Controls.Add(this.panel82);
            this.flowLayoutPanel1.Controls.Add(this.panel85);
            this.flowLayoutPanel1.Controls.Add(this.panel88);
            this.flowLayoutPanel1.Controls.Add(this.panel91);
            this.flowLayoutPanel1.Controls.Add(this.panel94);
            this.flowLayoutPanel1.Controls.Add(this.panel97);
            this.flowLayoutPanel1.Controls.Add(this.panel100);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 24);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(547, 367);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(386, 35);
            this.panel1.TabIndex = 11;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.textBox_UserName);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(139, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(247, 35);
            this.panel4.TabIndex = 11;
            // 
            // textBox_UserName
            // 
            this.textBox_UserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_UserName.Location = new System.Drawing.Point(0, 0);
            this.textBox_UserName.Name = "textBox_UserName";
            this.textBox_UserName.Size = new System.Drawing.Size(247, 28);
            this.textBox_UserName.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label12);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(139, 35);
            this.panel3.TabIndex = 11;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(0, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(107, 22);
            this.label12.TabIndex = 10;
            this.label12.Text = "UserName :";
            // 
            // panel28
            // 
            this.panel28.AutoScroll = true;
            this.panel28.Controls.Add(this.panel29);
            this.panel28.Controls.Add(this.panel30);
            this.panel28.Location = new System.Drawing.Point(3, 44);
            this.panel28.Name = "panel28";
            this.panel28.Size = new System.Drawing.Size(485, 35);
            this.panel28.TabIndex = 11;
            // 
            // panel29
            // 
            this.panel29.Controls.Add(this.textBox4);
            this.panel29.Controls.Add(this.button21);
            this.panel29.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel29.Location = new System.Drawing.Point(306, 0);
            this.panel29.Name = "panel29";
            this.panel29.Size = new System.Drawing.Size(179, 35);
            this.panel29.TabIndex = 11;
            // 
            // textBox4
            // 
            this.textBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox4.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox4.Location = new System.Drawing.Point(0, 0);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(104, 34);
            this.textBox4.TabIndex = 0;
            this.textBox4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button21
            // 
            this.button21.AutoSize = true;
            this.button21.Dock = System.Windows.Forms.DockStyle.Right;
            this.button21.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button21.Location = new System.Drawing.Point(104, 0);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(75, 35);
            this.button21.TabIndex = 10;
            this.button21.Text = "MAX";
            this.button21.UseVisualStyleBackColor = true;
            // 
            // panel30
            // 
            this.panel30.Controls.Add(this.label22);
            this.panel30.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel30.Location = new System.Drawing.Point(0, 0);
            this.panel30.Name = "panel30";
            this.panel30.Size = new System.Drawing.Size(306, 35);
            this.panel30.TabIndex = 11;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label22.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label22.ForeColor = System.Drawing.Color.Black;
            this.label22.Location = new System.Drawing.Point(0, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(135, 22);
            this.label22.TabIndex = 10;
            this.label22.Text = "Set Cấp Vũ Khí";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Location = new System.Drawing.Point(3, 85);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(485, 35);
            this.panel2.TabIndex = 11;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.textBox6);
            this.panel5.Controls.Add(this.button23);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(306, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(179, 35);
            this.panel5.TabIndex = 11;
            // 
            // textBox6
            // 
            this.textBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox6.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox6.Location = new System.Drawing.Point(0, 0);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(104, 34);
            this.textBox6.TabIndex = 0;
            this.textBox6.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button23
            // 
            this.button23.AutoSize = true;
            this.button23.Dock = System.Windows.Forms.DockStyle.Right;
            this.button23.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button23.Location = new System.Drawing.Point(104, 0);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(75, 35);
            this.button23.TabIndex = 10;
            this.button23.Text = "MAX";
            this.button23.UseVisualStyleBackColor = true;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.label14);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(306, 35);
            this.panel6.TabIndex = 11;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(171, 22);
            this.label14.TabIndex = 10;
            this.label14.Text = "Set Cấp Vũ Khí Phụ";
            // 
            // panel7
            // 
            this.panel7.AutoScroll = true;
            this.panel7.Controls.Add(this.panel8);
            this.panel7.Controls.Add(this.panel9);
            this.panel7.Location = new System.Drawing.Point(3, 126);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(485, 35);
            this.panel7.TabIndex = 11;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.textBox5);
            this.panel8.Controls.Add(this.button24);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(306, 0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(179, 35);
            this.panel8.TabIndex = 11;
            // 
            // textBox5
            // 
            this.textBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox5.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox5.Location = new System.Drawing.Point(0, 0);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(104, 34);
            this.textBox5.TabIndex = 0;
            this.textBox5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button24
            // 
            this.button24.AutoSize = true;
            this.button24.Dock = System.Windows.Forms.DockStyle.Right;
            this.button24.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button24.Location = new System.Drawing.Point(104, 0);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(75, 35);
            this.button24.TabIndex = 10;
            this.button24.Text = "MAX";
            this.button24.UseVisualStyleBackColor = true;
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.label15);
            this.panel9.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel9.Location = new System.Drawing.Point(0, 0);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(306, 35);
            this.panel9.TabIndex = 11;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(0, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(102, 22);
            this.label15.TabIndex = 10;
            this.label15.Text = "Set Cấp Áo";
            // 
            // panel10
            // 
            this.panel10.AutoScroll = true;
            this.panel10.Controls.Add(this.panel11);
            this.panel10.Controls.Add(this.panel12);
            this.panel10.Location = new System.Drawing.Point(3, 167);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(485, 35);
            this.panel10.TabIndex = 11;
            // 
            // panel11
            // 
            this.panel11.Controls.Add(this.textBox7);
            this.panel11.Controls.Add(this.button25);
            this.panel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel11.Location = new System.Drawing.Point(306, 0);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(179, 35);
            this.panel11.TabIndex = 11;
            // 
            // textBox7
            // 
            this.textBox7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox7.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox7.Location = new System.Drawing.Point(0, 0);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(104, 34);
            this.textBox7.TabIndex = 0;
            this.textBox7.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox7.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button25
            // 
            this.button25.AutoSize = true;
            this.button25.Dock = System.Windows.Forms.DockStyle.Right;
            this.button25.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button25.Location = new System.Drawing.Point(104, 0);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(75, 35);
            this.button25.TabIndex = 10;
            this.button25.Text = "MAX";
            this.button25.UseVisualStyleBackColor = true;
            // 
            // panel12
            // 
            this.panel12.Controls.Add(this.label16);
            this.panel12.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel12.Location = new System.Drawing.Point(0, 0);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(306, 35);
            this.panel12.TabIndex = 11;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(0, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(113, 22);
            this.label16.TabIndex = 10;
            this.label16.Text = "Set Cấp Nón";
            // 
            // panel13
            // 
            this.panel13.AutoScroll = true;
            this.panel13.Controls.Add(this.panel14);
            this.panel13.Controls.Add(this.panel15);
            this.panel13.Location = new System.Drawing.Point(3, 208);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(485, 35);
            this.panel13.TabIndex = 11;
            // 
            // panel14
            // 
            this.panel14.Controls.Add(this.textBox8);
            this.panel14.Controls.Add(this.button26);
            this.panel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel14.Location = new System.Drawing.Point(306, 0);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(179, 35);
            this.panel14.TabIndex = 11;
            // 
            // textBox8
            // 
            this.textBox8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox8.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox8.Location = new System.Drawing.Point(0, 0);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(104, 34);
            this.textBox8.TabIndex = 0;
            this.textBox8.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox8.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button26
            // 
            this.button26.AutoSize = true;
            this.button26.Dock = System.Windows.Forms.DockStyle.Right;
            this.button26.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button26.Location = new System.Drawing.Point(104, 0);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(75, 35);
            this.button26.TabIndex = 10;
            this.button26.Text = "MAX";
            this.button26.UseVisualStyleBackColor = true;
            // 
            // panel15
            // 
            this.panel15.Controls.Add(this.label17);
            this.panel15.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel15.Location = new System.Drawing.Point(0, 0);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(306, 35);
            this.panel15.TabIndex = 11;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Location = new System.Drawing.Point(0, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(171, 22);
            this.label17.TabIndex = 10;
            this.label17.Text = "Set Chiến Hồn Kính";
            // 
            // panel16
            // 
            this.panel16.AutoScroll = true;
            this.panel16.Controls.Add(this.panel17);
            this.panel16.Controls.Add(this.panel18);
            this.panel16.Location = new System.Drawing.Point(3, 249);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(485, 35);
            this.panel16.TabIndex = 11;
            // 
            // panel17
            // 
            this.panel17.Controls.Add(this.textBox9);
            this.panel17.Controls.Add(this.button27);
            this.panel17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel17.Location = new System.Drawing.Point(306, 0);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(179, 35);
            this.panel17.TabIndex = 11;
            // 
            // textBox9
            // 
            this.textBox9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox9.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox9.Location = new System.Drawing.Point(0, 0);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(104, 34);
            this.textBox9.TabIndex = 0;
            this.textBox9.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox9.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button27
            // 
            this.button27.AutoSize = true;
            this.button27.Dock = System.Windows.Forms.DockStyle.Right;
            this.button27.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button27.Location = new System.Drawing.Point(104, 0);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(75, 35);
            this.button27.TabIndex = 10;
            this.button27.Text = "MAX";
            this.button27.UseVisualStyleBackColor = true;
            // 
            // panel18
            // 
            this.panel18.Controls.Add(this.label18);
            this.panel18.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel18.Location = new System.Drawing.Point(0, 0);
            this.panel18.Name = "panel18";
            this.panel18.Size = new System.Drawing.Size(306, 35);
            this.panel18.TabIndex = 11;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.Color.Black;
            this.label18.Location = new System.Drawing.Point(0, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(164, 22);
            this.label18.TabIndex = 10;
            this.label18.Text = "Set Chiến Hồn Tóc";
            // 
            // panel19
            // 
            this.panel19.AutoScroll = true;
            this.panel19.Controls.Add(this.panel20);
            this.panel19.Controls.Add(this.panel21);
            this.panel19.Location = new System.Drawing.Point(3, 290);
            this.panel19.Name = "panel19";
            this.panel19.Size = new System.Drawing.Size(485, 35);
            this.panel19.TabIndex = 11;
            // 
            // panel20
            // 
            this.panel20.Controls.Add(this.textBox_0);
            this.panel20.Controls.Add(this.button28);
            this.panel20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel20.Location = new System.Drawing.Point(306, 0);
            this.panel20.Name = "panel20";
            this.panel20.Size = new System.Drawing.Size(179, 35);
            this.panel20.TabIndex = 11;
            // 
            // textBox_0
            // 
            this.textBox_0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_0.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_0.Location = new System.Drawing.Point(0, 0);
            this.textBox_0.Name = "textBox_0";
            this.textBox_0.Size = new System.Drawing.Size(104, 34);
            this.textBox_0.TabIndex = 0;
            this.textBox_0.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox_0.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button28
            // 
            this.button28.AutoSize = true;
            this.button28.Dock = System.Windows.Forms.DockStyle.Right;
            this.button28.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button28.Location = new System.Drawing.Point(104, 0);
            this.button28.Name = "button28";
            this.button28.Size = new System.Drawing.Size(75, 35);
            this.button28.TabIndex = 10;
            this.button28.Text = "MAX";
            this.button28.UseVisualStyleBackColor = true;
            // 
            // panel21
            // 
            this.panel21.Controls.Add(this.label19);
            this.panel21.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel21.Location = new System.Drawing.Point(0, 0);
            this.panel21.Name = "panel21";
            this.panel21.Size = new System.Drawing.Size(306, 35);
            this.panel21.TabIndex = 11;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label19.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(0, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(164, 22);
            this.label19.TabIndex = 10;
            this.label19.Text = "Set Chiến Hồn Mắt";
            // 
            // panel22
            // 
            this.panel22.AutoScroll = true;
            this.panel22.Controls.Add(this.panel23);
            this.panel22.Controls.Add(this.panel24);
            this.panel22.Location = new System.Drawing.Point(3, 331);
            this.panel22.Name = "panel22";
            this.panel22.Size = new System.Drawing.Size(485, 35);
            this.panel22.TabIndex = 11;
            // 
            // panel23
            // 
            this.panel23.Controls.Add(this.textBox_1);
            this.panel23.Controls.Add(this.button29);
            this.panel23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel23.Location = new System.Drawing.Point(306, 0);
            this.panel23.Name = "panel23";
            this.panel23.Size = new System.Drawing.Size(179, 35);
            this.panel23.TabIndex = 11;
            // 
            // textBox_1
            // 
            this.textBox_1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_1.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_1.Location = new System.Drawing.Point(0, 0);
            this.textBox_1.Name = "textBox_1";
            this.textBox_1.Size = new System.Drawing.Size(104, 34);
            this.textBox_1.TabIndex = 0;
            this.textBox_1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);
            this.textBox_1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // button29
            // 
            this.button29.AutoSize = true;
            this.button29.Dock = System.Windows.Forms.DockStyle.Right;
            this.button29.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button29.Location = new System.Drawing.Point(104, 0);
            this.button29.Name = "button29";
            this.button29.Size = new System.Drawing.Size(75, 35);
            this.button29.TabIndex = 10;
            this.button29.Text = "MAX";
            this.button29.UseVisualStyleBackColor = true;
            // 
            // panel24
            // 
            this.panel24.Controls.Add(this.label20);
            this.panel24.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel24.Location = new System.Drawing.Point(0, 0);
            this.panel24.Name = "panel24";
            this.panel24.Size = new System.Drawing.Size(306, 35);
            this.panel24.TabIndex = 11;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label20.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.Location = new System.Drawing.Point(0, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(164, 22);
            this.label20.TabIndex = 10;
            this.label20.Text = "Set Chiến Hồn Mặt";
            // 
            // panel25
            // 
            this.panel25.AutoScroll = true;
            this.panel25.Controls.Add(this.panel26);
            this.panel25.Controls.Add(this.panel27);
            this.panel25.Location = new System.Drawing.Point(3, 372);
            this.panel25.Name = "panel25";
            this.panel25.Size = new System.Drawing.Size(485, 35);
            this.panel25.TabIndex = 12;
            // 
            // panel26
            // 
            this.panel26.Controls.Add(this.textBox_2);
            this.panel26.Controls.Add(this.button30);
            this.panel26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel26.Location = new System.Drawing.Point(306, 0);
            this.panel26.Name = "panel26";
            this.panel26.Size = new System.Drawing.Size(179, 35);
            this.panel26.TabIndex = 11;
            // 
            // textBox_2
            // 
            this.textBox_2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_2.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_2.Location = new System.Drawing.Point(0, 0);
            this.textBox_2.Name = "textBox_2";
            this.textBox_2.Size = new System.Drawing.Size(104, 34);
            this.textBox_2.TabIndex = 0;
            // 
            // button30
            // 
            this.button30.AutoSize = true;
            this.button30.Dock = System.Windows.Forms.DockStyle.Right;
            this.button30.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button30.Location = new System.Drawing.Point(104, 0);
            this.button30.Name = "button30";
            this.button30.Size = new System.Drawing.Size(75, 35);
            this.button30.TabIndex = 10;
            this.button30.Text = "MAX";
            this.button30.UseVisualStyleBackColor = true;
            // 
            // panel27
            // 
            this.panel27.Controls.Add(this.label21);
            this.panel27.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel27.Location = new System.Drawing.Point(0, 0);
            this.panel27.Name = "panel27";
            this.panel27.Size = new System.Drawing.Size(306, 35);
            this.panel27.TabIndex = 11;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label21.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.Location = new System.Drawing.Point(0, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(161, 22);
            this.label21.TabIndex = 10;
            this.label21.Text = "Set Chiến Hồn Set";
            // 
            // panel31
            // 
            this.panel31.AutoScroll = true;
            this.panel31.Controls.Add(this.panel32);
            this.panel31.Controls.Add(this.panel33);
            this.panel31.Location = new System.Drawing.Point(3, 413);
            this.panel31.Name = "panel31";
            this.panel31.Size = new System.Drawing.Size(485, 35);
            this.panel31.TabIndex = 13;
            // 
            // panel32
            // 
            this.panel32.Controls.Add(this.textBox_3);
            this.panel32.Controls.Add(this.button31);
            this.panel32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel32.Location = new System.Drawing.Point(306, 0);
            this.panel32.Name = "panel32";
            this.panel32.Size = new System.Drawing.Size(179, 35);
            this.panel32.TabIndex = 11;
            // 
            // textBox_3
            // 
            this.textBox_3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_3.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_3.Location = new System.Drawing.Point(0, 0);
            this.textBox_3.Name = "textBox_3";
            this.textBox_3.Size = new System.Drawing.Size(104, 34);
            this.textBox_3.TabIndex = 0;
            // 
            // button31
            // 
            this.button31.AutoSize = true;
            this.button31.Dock = System.Windows.Forms.DockStyle.Right;
            this.button31.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button31.Location = new System.Drawing.Point(104, 0);
            this.button31.Name = "button31";
            this.button31.Size = new System.Drawing.Size(75, 35);
            this.button31.TabIndex = 10;
            this.button31.Text = "MAX";
            this.button31.UseVisualStyleBackColor = true;
            // 
            // panel33
            // 
            this.panel33.Controls.Add(this.label23);
            this.panel33.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel33.Location = new System.Drawing.Point(0, 0);
            this.panel33.Name = "panel33";
            this.panel33.Size = new System.Drawing.Size(306, 35);
            this.panel33.TabIndex = 11;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label23.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.Black;
            this.label23.Location = new System.Drawing.Point(0, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(175, 22);
            this.label23.TabIndex = 10;
            this.label23.Text = "Set Chiến Hồn Cánh";
            // 
            // panel34
            // 
            this.panel34.AutoScroll = true;
            this.panel34.Controls.Add(this.panel35);
            this.panel34.Controls.Add(this.panel36);
            this.panel34.Location = new System.Drawing.Point(3, 454);
            this.panel34.Name = "panel34";
            this.panel34.Size = new System.Drawing.Size(485, 35);
            this.panel34.TabIndex = 14;
            // 
            // panel35
            // 
            this.panel35.Controls.Add(this.textBox_4);
            this.panel35.Controls.Add(this.button32);
            this.panel35.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel35.Location = new System.Drawing.Point(306, 0);
            this.panel35.Name = "panel35";
            this.panel35.Size = new System.Drawing.Size(179, 35);
            this.panel35.TabIndex = 11;
            // 
            // textBox_4
            // 
            this.textBox_4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_4.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_4.Location = new System.Drawing.Point(0, 0);
            this.textBox_4.Name = "textBox_4";
            this.textBox_4.Size = new System.Drawing.Size(104, 34);
            this.textBox_4.TabIndex = 0;
            // 
            // button32
            // 
            this.button32.AutoSize = true;
            this.button32.Dock = System.Windows.Forms.DockStyle.Right;
            this.button32.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button32.Location = new System.Drawing.Point(104, 0);
            this.button32.Name = "button32";
            this.button32.Size = new System.Drawing.Size(75, 35);
            this.button32.TabIndex = 10;
            this.button32.Text = "MAX";
            this.button32.UseVisualStyleBackColor = true;
            // 
            // panel36
            // 
            this.panel36.Controls.Add(this.label24);
            this.panel36.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel36.Location = new System.Drawing.Point(0, 0);
            this.panel36.Name = "panel36";
            this.panel36.Size = new System.Drawing.Size(306, 35);
            this.panel36.TabIndex = 11;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label24.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label24.ForeColor = System.Drawing.Color.Black;
            this.label24.Location = new System.Drawing.Point(0, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(180, 22);
            this.label24.TabIndex = 10;
            this.label24.Text = "Set Tăng Sao Vũ Khí";
            // 
            // panel37
            // 
            this.panel37.AutoScroll = true;
            this.panel37.Controls.Add(this.panel38);
            this.panel37.Controls.Add(this.panel39);
            this.panel37.Location = new System.Drawing.Point(3, 495);
            this.panel37.Name = "panel37";
            this.panel37.Size = new System.Drawing.Size(485, 35);
            this.panel37.TabIndex = 15;
            // 
            // panel38
            // 
            this.panel38.Controls.Add(this.textBox_5);
            this.panel38.Controls.Add(this.button33);
            this.panel38.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel38.Location = new System.Drawing.Point(306, 0);
            this.panel38.Name = "panel38";
            this.panel38.Size = new System.Drawing.Size(179, 35);
            this.panel38.TabIndex = 11;
            // 
            // textBox_5
            // 
            this.textBox_5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_5.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_5.Location = new System.Drawing.Point(0, 0);
            this.textBox_5.Name = "textBox_5";
            this.textBox_5.Size = new System.Drawing.Size(104, 34);
            this.textBox_5.TabIndex = 0;
            // 
            // button33
            // 
            this.button33.AutoSize = true;
            this.button33.Dock = System.Windows.Forms.DockStyle.Right;
            this.button33.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button33.Location = new System.Drawing.Point(104, 0);
            this.button33.Name = "button33";
            this.button33.Size = new System.Drawing.Size(75, 35);
            this.button33.TabIndex = 10;
            this.button33.Text = "MAX";
            this.button33.UseVisualStyleBackColor = true;
            // 
            // panel39
            // 
            this.panel39.Controls.Add(this.label25);
            this.panel39.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel39.Location = new System.Drawing.Point(0, 0);
            this.panel39.Name = "panel39";
            this.panel39.Size = new System.Drawing.Size(306, 35);
            this.panel39.TabIndex = 11;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label25.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.Black;
            this.label25.Location = new System.Drawing.Point(0, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(147, 22);
            this.label25.TabIndex = 10;
            this.label25.Text = "Set Tăng Sao Áo";
            // 
            // panel40
            // 
            this.panel40.AutoScroll = true;
            this.panel40.Controls.Add(this.panel41);
            this.panel40.Controls.Add(this.panel42);
            this.panel40.Location = new System.Drawing.Point(3, 536);
            this.panel40.Name = "panel40";
            this.panel40.Size = new System.Drawing.Size(485, 35);
            this.panel40.TabIndex = 16;
            // 
            // panel41
            // 
            this.panel41.Controls.Add(this.textBox_6);
            this.panel41.Controls.Add(this.button34);
            this.panel41.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel41.Location = new System.Drawing.Point(306, 0);
            this.panel41.Name = "panel41";
            this.panel41.Size = new System.Drawing.Size(179, 35);
            this.panel41.TabIndex = 11;
            // 
            // textBox_6
            // 
            this.textBox_6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_6.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_6.Location = new System.Drawing.Point(0, 0);
            this.textBox_6.Name = "textBox_6";
            this.textBox_6.Size = new System.Drawing.Size(104, 34);
            this.textBox_6.TabIndex = 0;
            // 
            // button34
            // 
            this.button34.AutoSize = true;
            this.button34.Dock = System.Windows.Forms.DockStyle.Right;
            this.button34.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button34.Location = new System.Drawing.Point(104, 0);
            this.button34.Name = "button34";
            this.button34.Size = new System.Drawing.Size(75, 35);
            this.button34.TabIndex = 10;
            this.button34.Text = "MAX";
            this.button34.UseVisualStyleBackColor = true;
            // 
            // panel42
            // 
            this.panel42.Controls.Add(this.label26);
            this.panel42.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel42.Location = new System.Drawing.Point(0, 0);
            this.panel42.Name = "panel42";
            this.panel42.Size = new System.Drawing.Size(306, 35);
            this.panel42.TabIndex = 11;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label26.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.Black;
            this.label26.Location = new System.Drawing.Point(0, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(158, 22);
            this.label26.TabIndex = 10;
            this.label26.Text = "Set Tăng Sao Nón";
            // 
            // panel43
            // 
            this.panel43.AutoScroll = true;
            this.panel43.Controls.Add(this.panel44);
            this.panel43.Controls.Add(this.panel45);
            this.panel43.Location = new System.Drawing.Point(3, 577);
            this.panel43.Name = "panel43";
            this.panel43.Size = new System.Drawing.Size(485, 35);
            this.panel43.TabIndex = 17;
            // 
            // panel44
            // 
            this.panel44.Controls.Add(this.textBox_7);
            this.panel44.Controls.Add(this.button35);
            this.panel44.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel44.Location = new System.Drawing.Point(306, 0);
            this.panel44.Name = "panel44";
            this.panel44.Size = new System.Drawing.Size(179, 35);
            this.panel44.TabIndex = 11;
            // 
            // textBox_7
            // 
            this.textBox_7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_7.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_7.Location = new System.Drawing.Point(0, 0);
            this.textBox_7.Name = "textBox_7";
            this.textBox_7.Size = new System.Drawing.Size(104, 34);
            this.textBox_7.TabIndex = 0;
            // 
            // button35
            // 
            this.button35.AutoSize = true;
            this.button35.Dock = System.Windows.Forms.DockStyle.Right;
            this.button35.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button35.Location = new System.Drawing.Point(104, 0);
            this.button35.Name = "button35";
            this.button35.Size = new System.Drawing.Size(75, 35);
            this.button35.TabIndex = 10;
            this.button35.Text = "MAX";
            this.button35.UseVisualStyleBackColor = true;
            // 
            // panel45
            // 
            this.panel45.Controls.Add(this.label27);
            this.panel45.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel45.Location = new System.Drawing.Point(0, 0);
            this.panel45.Name = "panel45";
            this.panel45.Size = new System.Drawing.Size(306, 35);
            this.panel45.TabIndex = 11;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label27.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.Black;
            this.label27.Location = new System.Drawing.Point(0, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(240, 22);
            this.label27.TabIndex = 10;
            this.label27.Text = "Set Khắc Hợp Thành Vũ Khí";
            // 
            // panel46
            // 
            this.panel46.AutoScroll = true;
            this.panel46.Controls.Add(this.panel47);
            this.panel46.Controls.Add(this.panel48);
            this.panel46.Location = new System.Drawing.Point(3, 618);
            this.panel46.Name = "panel46";
            this.panel46.Size = new System.Drawing.Size(485, 35);
            this.panel46.TabIndex = 18;
            // 
            // panel47
            // 
            this.panel47.Controls.Add(this.textBox_8);
            this.panel47.Controls.Add(this.button36);
            this.panel47.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel47.Location = new System.Drawing.Point(306, 0);
            this.panel47.Name = "panel47";
            this.panel47.Size = new System.Drawing.Size(179, 35);
            this.panel47.TabIndex = 11;
            // 
            // textBox_8
            // 
            this.textBox_8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_8.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_8.Location = new System.Drawing.Point(0, 0);
            this.textBox_8.Name = "textBox_8";
            this.textBox_8.Size = new System.Drawing.Size(104, 34);
            this.textBox_8.TabIndex = 0;
            // 
            // button36
            // 
            this.button36.AutoSize = true;
            this.button36.Dock = System.Windows.Forms.DockStyle.Right;
            this.button36.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button36.Location = new System.Drawing.Point(104, 0);
            this.button36.Name = "button36";
            this.button36.Size = new System.Drawing.Size(75, 35);
            this.button36.TabIndex = 10;
            this.button36.Text = "MAX";
            this.button36.UseVisualStyleBackColor = true;
            // 
            // panel48
            // 
            this.panel48.Controls.Add(this.label28);
            this.panel48.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel48.Location = new System.Drawing.Point(0, 0);
            this.panel48.Name = "panel48";
            this.panel48.Size = new System.Drawing.Size(306, 35);
            this.panel48.TabIndex = 11;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label28.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label28.ForeColor = System.Drawing.Color.Black;
            this.label28.Location = new System.Drawing.Point(0, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(207, 22);
            this.label28.TabIndex = 10;
            this.label28.Text = "Set Khắc Hợp Thành Áo";
            // 
            // panel49
            // 
            this.panel49.AutoScroll = true;
            this.panel49.Controls.Add(this.panel50);
            this.panel49.Controls.Add(this.panel51);
            this.panel49.Location = new System.Drawing.Point(3, 659);
            this.panel49.Name = "panel49";
            this.panel49.Size = new System.Drawing.Size(485, 35);
            this.panel49.TabIndex = 19;
            // 
            // panel50
            // 
            this.panel50.Controls.Add(this.textBox_9);
            this.panel50.Controls.Add(this.button37);
            this.panel50.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel50.Location = new System.Drawing.Point(306, 0);
            this.panel50.Name = "panel50";
            this.panel50.Size = new System.Drawing.Size(179, 35);
            this.panel50.TabIndex = 11;
            // 
            // textBox_9
            // 
            this.textBox_9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_9.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_9.Location = new System.Drawing.Point(0, 0);
            this.textBox_9.Name = "textBox_9";
            this.textBox_9.Size = new System.Drawing.Size(104, 34);
            this.textBox_9.TabIndex = 0;
            // 
            // button37
            // 
            this.button37.AutoSize = true;
            this.button37.Dock = System.Windows.Forms.DockStyle.Right;
            this.button37.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button37.Location = new System.Drawing.Point(104, 0);
            this.button37.Name = "button37";
            this.button37.Size = new System.Drawing.Size(75, 35);
            this.button37.TabIndex = 10;
            this.button37.Text = "MAX";
            this.button37.UseVisualStyleBackColor = true;
            // 
            // panel51
            // 
            this.panel51.Controls.Add(this.label29);
            this.panel51.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel51.Location = new System.Drawing.Point(0, 0);
            this.panel51.Name = "panel51";
            this.panel51.Size = new System.Drawing.Size(306, 35);
            this.panel51.TabIndex = 11;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label29.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label29.ForeColor = System.Drawing.Color.Black;
            this.label29.Location = new System.Drawing.Point(0, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(218, 22);
            this.label29.TabIndex = 10;
            this.label29.Text = "Set Khắc Hợp Thành Nón";
            // 
            // panel52
            // 
            this.panel52.AutoScroll = true;
            this.panel52.Controls.Add(this.panel53);
            this.panel52.Controls.Add(this.panel54);
            this.panel52.Location = new System.Drawing.Point(3, 700);
            this.panel52.Name = "panel52";
            this.panel52.Size = new System.Drawing.Size(485, 35);
            this.panel52.TabIndex = 20;
            // 
            // panel53
            // 
            this.panel53.Controls.Add(this.textBox_10);
            this.panel53.Controls.Add(this.button38);
            this.panel53.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel53.Location = new System.Drawing.Point(306, 0);
            this.panel53.Name = "panel53";
            this.panel53.Size = new System.Drawing.Size(179, 35);
            this.panel53.TabIndex = 11;
            // 
            // textBox_10
            // 
            this.textBox_10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_10.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_10.Location = new System.Drawing.Point(0, 0);
            this.textBox_10.Name = "textBox_10";
            this.textBox_10.Size = new System.Drawing.Size(104, 34);
            this.textBox_10.TabIndex = 0;
            // 
            // button38
            // 
            this.button38.AutoSize = true;
            this.button38.Dock = System.Windows.Forms.DockStyle.Right;
            this.button38.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button38.Location = new System.Drawing.Point(104, 0);
            this.button38.Name = "button38";
            this.button38.Size = new System.Drawing.Size(75, 35);
            this.button38.TabIndex = 10;
            this.button38.Text = "MAX";
            this.button38.UseVisualStyleBackColor = true;
            // 
            // panel54
            // 
            this.panel54.Controls.Add(this.label30);
            this.panel54.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel54.Location = new System.Drawing.Point(0, 0);
            this.panel54.Name = "panel54";
            this.panel54.Size = new System.Drawing.Size(306, 35);
            this.panel54.TabIndex = 11;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label30.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label30.ForeColor = System.Drawing.Color.Black;
            this.label30.Location = new System.Drawing.Point(0, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(223, 22);
            this.label30.TabIndex = 10;
            this.label30.Text = "Set Khắc Hợp Thành Kính";
            // 
            // panel55
            // 
            this.panel55.AutoScroll = true;
            this.panel55.Controls.Add(this.panel56);
            this.panel55.Controls.Add(this.panel57);
            this.panel55.Location = new System.Drawing.Point(3, 741);
            this.panel55.Name = "panel55";
            this.panel55.Size = new System.Drawing.Size(485, 35);
            this.panel55.TabIndex = 21;
            // 
            // panel56
            // 
            this.panel56.Controls.Add(this.textBox_11);
            this.panel56.Controls.Add(this.button39);
            this.panel56.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel56.Location = new System.Drawing.Point(306, 0);
            this.panel56.Name = "panel56";
            this.panel56.Size = new System.Drawing.Size(179, 35);
            this.panel56.TabIndex = 11;
            // 
            // textBox_11
            // 
            this.textBox_11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_11.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_11.Location = new System.Drawing.Point(0, 0);
            this.textBox_11.Name = "textBox_11";
            this.textBox_11.Size = new System.Drawing.Size(104, 34);
            this.textBox_11.TabIndex = 0;
            // 
            // button39
            // 
            this.button39.AutoSize = true;
            this.button39.Dock = System.Windows.Forms.DockStyle.Right;
            this.button39.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button39.Location = new System.Drawing.Point(104, 0);
            this.button39.Name = "button39";
            this.button39.Size = new System.Drawing.Size(75, 35);
            this.button39.TabIndex = 10;
            this.button39.Text = "MAX";
            this.button39.UseVisualStyleBackColor = true;
            // 
            // panel57
            // 
            this.panel57.Controls.Add(this.label31);
            this.panel57.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel57.Location = new System.Drawing.Point(0, 0);
            this.panel57.Name = "panel57";
            this.panel57.Size = new System.Drawing.Size(306, 35);
            this.panel57.TabIndex = 11;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label31.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label31.ForeColor = System.Drawing.Color.Black;
            this.label31.Location = new System.Drawing.Point(0, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(243, 22);
            this.label31.TabIndex = 10;
            this.label31.Text = "Set Khắc Hợp Thành Nhẫn 1";
            // 
            // panel58
            // 
            this.panel58.AutoScroll = true;
            this.panel58.Controls.Add(this.panel59);
            this.panel58.Controls.Add(this.panel60);
            this.panel58.Location = new System.Drawing.Point(3, 782);
            this.panel58.Name = "panel58";
            this.panel58.Size = new System.Drawing.Size(485, 35);
            this.panel58.TabIndex = 22;
            // 
            // panel59
            // 
            this.panel59.Controls.Add(this.textBox_12);
            this.panel59.Controls.Add(this.button40);
            this.panel59.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel59.Location = new System.Drawing.Point(306, 0);
            this.panel59.Name = "panel59";
            this.panel59.Size = new System.Drawing.Size(179, 35);
            this.panel59.TabIndex = 11;
            // 
            // textBox_12
            // 
            this.textBox_12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_12.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_12.Location = new System.Drawing.Point(0, 0);
            this.textBox_12.Name = "textBox_12";
            this.textBox_12.Size = new System.Drawing.Size(104, 34);
            this.textBox_12.TabIndex = 0;
            // 
            // button40
            // 
            this.button40.AutoSize = true;
            this.button40.Dock = System.Windows.Forms.DockStyle.Right;
            this.button40.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button40.Location = new System.Drawing.Point(104, 0);
            this.button40.Name = "button40";
            this.button40.Size = new System.Drawing.Size(75, 35);
            this.button40.TabIndex = 10;
            this.button40.Text = "MAX";
            this.button40.UseVisualStyleBackColor = true;
            // 
            // panel60
            // 
            this.panel60.Controls.Add(this.label32);
            this.panel60.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel60.Location = new System.Drawing.Point(0, 0);
            this.panel60.Name = "panel60";
            this.panel60.Size = new System.Drawing.Size(306, 35);
            this.panel60.TabIndex = 11;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label32.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label32.ForeColor = System.Drawing.Color.Black;
            this.label32.Location = new System.Drawing.Point(0, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(243, 22);
            this.label32.TabIndex = 10;
            this.label32.Text = "Set Khắc Hợp Thành Nhẫn 2";
            // 
            // panel61
            // 
            this.panel61.AutoScroll = true;
            this.panel61.Controls.Add(this.panel62);
            this.panel61.Controls.Add(this.panel63);
            this.panel61.Location = new System.Drawing.Point(3, 823);
            this.panel61.Name = "panel61";
            this.panel61.Size = new System.Drawing.Size(485, 35);
            this.panel61.TabIndex = 23;
            // 
            // panel62
            // 
            this.panel62.Controls.Add(this.textBox_13);
            this.panel62.Controls.Add(this.button41);
            this.panel62.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel62.Location = new System.Drawing.Point(306, 0);
            this.panel62.Name = "panel62";
            this.panel62.Size = new System.Drawing.Size(179, 35);
            this.panel62.TabIndex = 11;
            // 
            // textBox_13
            // 
            this.textBox_13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_13.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_13.Location = new System.Drawing.Point(0, 0);
            this.textBox_13.Name = "textBox_13";
            this.textBox_13.Size = new System.Drawing.Size(104, 34);
            this.textBox_13.TabIndex = 0;
            // 
            // button41
            // 
            this.button41.AutoSize = true;
            this.button41.Dock = System.Windows.Forms.DockStyle.Right;
            this.button41.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button41.Location = new System.Drawing.Point(104, 0);
            this.button41.Name = "button41";
            this.button41.Size = new System.Drawing.Size(75, 35);
            this.button41.TabIndex = 10;
            this.button41.Text = "MAX";
            this.button41.UseVisualStyleBackColor = true;
            // 
            // panel63
            // 
            this.panel63.Controls.Add(this.label33);
            this.panel63.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel63.Location = new System.Drawing.Point(0, 0);
            this.panel63.Name = "panel63";
            this.panel63.Size = new System.Drawing.Size(306, 35);
            this.panel63.TabIndex = 11;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label33.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label33.ForeColor = System.Drawing.Color.Black;
            this.label33.Location = new System.Drawing.Point(0, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(276, 22);
            this.label33.TabIndex = 10;
            this.label33.Text = "Set Khắc Hợp Thành Vòng Tay 1";
            // 
            // panel64
            // 
            this.panel64.AutoScroll = true;
            this.panel64.Controls.Add(this.panel65);
            this.panel64.Controls.Add(this.panel66);
            this.panel64.Location = new System.Drawing.Point(3, 864);
            this.panel64.Name = "panel64";
            this.panel64.Size = new System.Drawing.Size(485, 35);
            this.panel64.TabIndex = 24;
            // 
            // panel65
            // 
            this.panel65.Controls.Add(this.textBox_14);
            this.panel65.Controls.Add(this.button42);
            this.panel65.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel65.Location = new System.Drawing.Point(306, 0);
            this.panel65.Name = "panel65";
            this.panel65.Size = new System.Drawing.Size(179, 35);
            this.panel65.TabIndex = 11;
            // 
            // textBox_14
            // 
            this.textBox_14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_14.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_14.Location = new System.Drawing.Point(0, 0);
            this.textBox_14.Name = "textBox_14";
            this.textBox_14.Size = new System.Drawing.Size(104, 34);
            this.textBox_14.TabIndex = 0;
            // 
            // button42
            // 
            this.button42.AutoSize = true;
            this.button42.Dock = System.Windows.Forms.DockStyle.Right;
            this.button42.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button42.Location = new System.Drawing.Point(104, 0);
            this.button42.Name = "button42";
            this.button42.Size = new System.Drawing.Size(75, 35);
            this.button42.TabIndex = 10;
            this.button42.Text = "MAX";
            this.button42.UseVisualStyleBackColor = true;
            // 
            // panel66
            // 
            this.panel66.Controls.Add(this.label34);
            this.panel66.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel66.Location = new System.Drawing.Point(0, 0);
            this.panel66.Name = "panel66";
            this.panel66.Size = new System.Drawing.Size(306, 35);
            this.panel66.TabIndex = 11;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label34.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.Location = new System.Drawing.Point(0, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(276, 22);
            this.label34.TabIndex = 10;
            this.label34.Text = "Set Khắc Hợp Thành Vòng Tay 2";
            // 
            // panel67
            // 
            this.panel67.AutoScroll = true;
            this.panel67.Controls.Add(this.panel68);
            this.panel67.Controls.Add(this.panel69);
            this.panel67.Location = new System.Drawing.Point(3, 905);
            this.panel67.Name = "panel67";
            this.panel67.Size = new System.Drawing.Size(485, 35);
            this.panel67.TabIndex = 25;
            // 
            // panel68
            // 
            this.panel68.Controls.Add(this.textBox_15);
            this.panel68.Controls.Add(this.button43);
            this.panel68.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel68.Location = new System.Drawing.Point(306, 0);
            this.panel68.Name = "panel68";
            this.panel68.Size = new System.Drawing.Size(179, 35);
            this.panel68.TabIndex = 11;
            // 
            // textBox_15
            // 
            this.textBox_15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_15.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_15.Location = new System.Drawing.Point(0, 0);
            this.textBox_15.Name = "textBox_15";
            this.textBox_15.Size = new System.Drawing.Size(104, 34);
            this.textBox_15.TabIndex = 0;
            // 
            // button43
            // 
            this.button43.AutoSize = true;
            this.button43.Dock = System.Windows.Forms.DockStyle.Right;
            this.button43.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button43.Location = new System.Drawing.Point(104, 0);
            this.button43.Name = "button43";
            this.button43.Size = new System.Drawing.Size(75, 35);
            this.button43.TabIndex = 10;
            this.button43.Text = "MAX";
            this.button43.UseVisualStyleBackColor = true;
            // 
            // panel69
            // 
            this.panel69.Controls.Add(this.label35);
            this.panel69.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel69.Location = new System.Drawing.Point(0, 0);
            this.panel69.Name = "panel69";
            this.panel69.Size = new System.Drawing.Size(306, 35);
            this.panel69.TabIndex = 11;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label35.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label35.ForeColor = System.Drawing.Color.Black;
            this.label35.Location = new System.Drawing.Point(0, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(297, 22);
            this.label35.TabIndex = 10;
            this.label35.Text = "Set Khắc Hợp Thành Vật Định Tình";
            // 
            // panel70
            // 
            this.panel70.AutoScroll = true;
            this.panel70.Controls.Add(this.panel71);
            this.panel70.Controls.Add(this.panel72);
            this.panel70.Location = new System.Drawing.Point(3, 946);
            this.panel70.Name = "panel70";
            this.panel70.Size = new System.Drawing.Size(485, 35);
            this.panel70.TabIndex = 26;
            // 
            // panel71
            // 
            this.panel71.Controls.Add(this.textBox_16);
            this.panel71.Controls.Add(this.button45);
            this.panel71.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel71.Location = new System.Drawing.Point(306, 0);
            this.panel71.Name = "panel71";
            this.panel71.Size = new System.Drawing.Size(179, 35);
            this.panel71.TabIndex = 11;
            // 
            // textBox_16
            // 
            this.textBox_16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_16.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_16.Location = new System.Drawing.Point(0, 0);
            this.textBox_16.Name = "textBox_16";
            this.textBox_16.Size = new System.Drawing.Size(104, 34);
            this.textBox_16.TabIndex = 0;
            // 
            // button45
            // 
            this.button45.AutoSize = true;
            this.button45.Dock = System.Windows.Forms.DockStyle.Right;
            this.button45.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button45.Location = new System.Drawing.Point(104, 0);
            this.button45.Name = "button45";
            this.button45.Size = new System.Drawing.Size(75, 35);
            this.button45.TabIndex = 10;
            this.button45.Text = "MAX";
            this.button45.UseVisualStyleBackColor = true;
            // 
            // panel72
            // 
            this.panel72.Controls.Add(this.label36);
            this.panel72.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel72.Location = new System.Drawing.Point(0, 0);
            this.panel72.Name = "panel72";
            this.panel72.Size = new System.Drawing.Size(306, 35);
            this.panel72.TabIndex = 11;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label36.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.Location = new System.Drawing.Point(0, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(123, 22);
            this.label36.TabIndex = 10;
            this.label36.Text = "Set Lỗ Vũ Khí";
            // 
            // panel73
            // 
            this.panel73.AutoScroll = true;
            this.panel73.Controls.Add(this.panel74);
            this.panel73.Controls.Add(this.panel75);
            this.panel73.Location = new System.Drawing.Point(3, 987);
            this.panel73.Name = "panel73";
            this.panel73.Size = new System.Drawing.Size(485, 35);
            this.panel73.TabIndex = 27;
            // 
            // panel74
            // 
            this.panel74.Controls.Add(this.textBox_17);
            this.panel74.Controls.Add(this.button46);
            this.panel74.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel74.Location = new System.Drawing.Point(306, 0);
            this.panel74.Name = "panel74";
            this.panel74.Size = new System.Drawing.Size(179, 35);
            this.panel74.TabIndex = 11;
            // 
            // textBox_17
            // 
            this.textBox_17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_17.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_17.Location = new System.Drawing.Point(0, 0);
            this.textBox_17.Name = "textBox_17";
            this.textBox_17.Size = new System.Drawing.Size(104, 34);
            this.textBox_17.TabIndex = 0;
            // 
            // button46
            // 
            this.button46.AutoSize = true;
            this.button46.Dock = System.Windows.Forms.DockStyle.Right;
            this.button46.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button46.Location = new System.Drawing.Point(104, 0);
            this.button46.Name = "button46";
            this.button46.Size = new System.Drawing.Size(75, 35);
            this.button46.TabIndex = 10;
            this.button46.Text = "MAX";
            this.button46.UseVisualStyleBackColor = true;
            // 
            // panel75
            // 
            this.panel75.Controls.Add(this.label37);
            this.panel75.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel75.Location = new System.Drawing.Point(0, 0);
            this.panel75.Name = "panel75";
            this.panel75.Size = new System.Drawing.Size(306, 35);
            this.panel75.TabIndex = 11;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label37.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label37.ForeColor = System.Drawing.Color.Black;
            this.label37.Location = new System.Drawing.Point(0, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(90, 22);
            this.label37.TabIndex = 10;
            this.label37.Text = "Set Lỗ Áo";
            // 
            // panel76
            // 
            this.panel76.AutoScroll = true;
            this.panel76.Controls.Add(this.panel77);
            this.panel76.Controls.Add(this.panel78);
            this.panel76.Location = new System.Drawing.Point(3, 1028);
            this.panel76.Name = "panel76";
            this.panel76.Size = new System.Drawing.Size(485, 35);
            this.panel76.TabIndex = 28;
            // 
            // panel77
            // 
            this.panel77.Controls.Add(this.textBox_18);
            this.panel77.Controls.Add(this.button47);
            this.panel77.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel77.Location = new System.Drawing.Point(306, 0);
            this.panel77.Name = "panel77";
            this.panel77.Size = new System.Drawing.Size(179, 35);
            this.panel77.TabIndex = 11;
            // 
            // textBox_18
            // 
            this.textBox_18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_18.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_18.Location = new System.Drawing.Point(0, 0);
            this.textBox_18.Name = "textBox_18";
            this.textBox_18.Size = new System.Drawing.Size(104, 34);
            this.textBox_18.TabIndex = 0;
            // 
            // button47
            // 
            this.button47.AutoSize = true;
            this.button47.Dock = System.Windows.Forms.DockStyle.Right;
            this.button47.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button47.Location = new System.Drawing.Point(104, 0);
            this.button47.Name = "button47";
            this.button47.Size = new System.Drawing.Size(75, 35);
            this.button47.TabIndex = 10;
            this.button47.Text = "MAX";
            this.button47.UseVisualStyleBackColor = true;
            // 
            // panel78
            // 
            this.panel78.Controls.Add(this.label38);
            this.panel78.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel78.Location = new System.Drawing.Point(0, 0);
            this.panel78.Name = "panel78";
            this.panel78.Size = new System.Drawing.Size(306, 35);
            this.panel78.TabIndex = 11;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label38.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.Location = new System.Drawing.Point(0, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(101, 22);
            this.label38.TabIndex = 10;
            this.label38.Text = "Set Lỗ Nón";
            // 
            // panel79
            // 
            this.panel79.AutoScroll = true;
            this.panel79.Controls.Add(this.panel80);
            this.panel79.Controls.Add(this.panel81);
            this.panel79.Location = new System.Drawing.Point(3, 1069);
            this.panel79.Name = "panel79";
            this.panel79.Size = new System.Drawing.Size(485, 35);
            this.panel79.TabIndex = 29;
            // 
            // panel80
            // 
            this.panel80.Controls.Add(this.checkBox1);
            this.panel80.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel80.Location = new System.Drawing.Point(306, 0);
            this.panel80.Name = "panel80";
            this.panel80.Size = new System.Drawing.Size(179, 35);
            this.panel80.TabIndex = 11;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox1.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.checkBox1.Location = new System.Drawing.Point(0, 0);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(179, 35);
            this.checkBox1.TabIndex = 0;
            this.checkBox1.Text = "NO";
            this.checkBox1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Click += new System.EventHandler(this.checkBox_CheckedChanged);
            // 
            // panel81
            // 
            this.panel81.Controls.Add(this.label39);
            this.panel81.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel81.Location = new System.Drawing.Point(0, 0);
            this.panel81.Name = "panel81";
            this.panel81.Size = new System.Drawing.Size(306, 35);
            this.panel81.TabIndex = 11;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label39.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label39.ForeColor = System.Drawing.Color.Black;
            this.label39.Location = new System.Drawing.Point(0, 0);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(216, 22);
            this.label39.TabIndex = 10;
            this.label39.Text = "Set Thẻ Chính Bạch Kim ";
            // 
            // panel82
            // 
            this.panel82.AutoScroll = true;
            this.panel82.Controls.Add(this.panel83);
            this.panel82.Controls.Add(this.panel84);
            this.panel82.Location = new System.Drawing.Point(3, 1110);
            this.panel82.Name = "panel82";
            this.panel82.Size = new System.Drawing.Size(485, 35);
            this.panel82.TabIndex = 30;
            // 
            // panel83
            // 
            this.panel83.Controls.Add(this.checkBox2);
            this.panel83.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel83.Location = new System.Drawing.Point(306, 0);
            this.panel83.Name = "panel83";
            this.panel83.Size = new System.Drawing.Size(179, 35);
            this.panel83.TabIndex = 11;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox2.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.checkBox2.Location = new System.Drawing.Point(0, 0);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(179, 35);
            this.checkBox2.TabIndex = 0;
            this.checkBox2.Text = "NO";
            this.checkBox2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.Click += new System.EventHandler(this.checkBox_CheckedChanged);
            // 
            // panel84
            // 
            this.panel84.Controls.Add(this.label40);
            this.panel84.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel84.Location = new System.Drawing.Point(0, 0);
            this.panel84.Name = "panel84";
            this.panel84.Size = new System.Drawing.Size(306, 35);
            this.panel84.TabIndex = 11;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label40.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label40.ForeColor = System.Drawing.Color.Black;
            this.label40.Location = new System.Drawing.Point(0, 0);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(173, 22);
            this.label40.TabIndex = 10;
            this.label40.Text = "Set Thẻ Chính Vàng";
            // 
            // panel85
            // 
            this.panel85.AutoScroll = true;
            this.panel85.Controls.Add(this.panel86);
            this.panel85.Controls.Add(this.panel87);
            this.panel85.Location = new System.Drawing.Point(3, 1151);
            this.panel85.Name = "panel85";
            this.panel85.Size = new System.Drawing.Size(485, 35);
            this.panel85.TabIndex = 31;
            // 
            // panel86
            // 
            this.panel86.Controls.Add(this.checkBox3);
            this.panel86.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel86.Location = new System.Drawing.Point(306, 0);
            this.panel86.Name = "panel86";
            this.panel86.Size = new System.Drawing.Size(179, 35);
            this.panel86.TabIndex = 11;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox3.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.checkBox3.Location = new System.Drawing.Point(0, 0);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(179, 35);
            this.checkBox3.TabIndex = 0;
            this.checkBox3.Text = "NO";
            this.checkBox3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.Click += new System.EventHandler(this.checkBox_CheckedChanged);
            // 
            // panel87
            // 
            this.panel87.Controls.Add(this.label41);
            this.panel87.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel87.Location = new System.Drawing.Point(0, 0);
            this.panel87.Name = "panel87";
            this.panel87.Size = new System.Drawing.Size(306, 35);
            this.panel87.TabIndex = 11;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label41.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label41.ForeColor = System.Drawing.Color.Black;
            this.label41.Location = new System.Drawing.Point(0, 0);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(195, 22);
            this.label41.TabIndex = 10;
            this.label41.Text = "Set Thẻ Phụ Bạch Kim";
            // 
            // panel88
            // 
            this.panel88.AutoScroll = true;
            this.panel88.Controls.Add(this.panel89);
            this.panel88.Controls.Add(this.panel90);
            this.panel88.Location = new System.Drawing.Point(3, 1192);
            this.panel88.Name = "panel88";
            this.panel88.Size = new System.Drawing.Size(485, 35);
            this.panel88.TabIndex = 32;
            // 
            // panel89
            // 
            this.panel89.Controls.Add(this.checkBox4);
            this.panel89.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel89.Location = new System.Drawing.Point(306, 0);
            this.panel89.Name = "panel89";
            this.panel89.Size = new System.Drawing.Size(179, 35);
            this.panel89.TabIndex = 11;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox4.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.checkBox4.Location = new System.Drawing.Point(0, 0);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(179, 35);
            this.checkBox4.TabIndex = 0;
            this.checkBox4.Text = "NO";
            this.checkBox4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.Click += new System.EventHandler(this.checkBox_CheckedChanged);
            // 
            // panel90
            // 
            this.panel90.Controls.Add(this.label42);
            this.panel90.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel90.Location = new System.Drawing.Point(0, 0);
            this.panel90.Name = "panel90";
            this.panel90.Size = new System.Drawing.Size(306, 35);
            this.panel90.TabIndex = 11;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label42.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label42.ForeColor = System.Drawing.Color.Black;
            this.label42.Location = new System.Drawing.Point(0, 0);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(157, 22);
            this.label42.TabIndex = 10;
            this.label42.Text = "Set Thẻ Phụ Vàng";
            // 
            // panel91
            // 
            this.panel91.AutoScroll = true;
            this.panel91.Controls.Add(this.panel92);
            this.panel91.Controls.Add(this.panel93);
            this.panel91.Location = new System.Drawing.Point(3, 1233);
            this.panel91.Name = "panel91";
            this.panel91.Size = new System.Drawing.Size(485, 35);
            this.panel91.TabIndex = 33;
            // 
            // panel92
            // 
            this.panel92.Controls.Add(this.textBox_19);
            this.panel92.Controls.Add(this.button52);
            this.panel92.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel92.Location = new System.Drawing.Point(306, 0);
            this.panel92.Name = "panel92";
            this.panel92.Size = new System.Drawing.Size(179, 35);
            this.panel92.TabIndex = 11;
            // 
            // textBox_19
            // 
            this.textBox_19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_19.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_19.Location = new System.Drawing.Point(0, 0);
            this.textBox_19.Name = "textBox_19";
            this.textBox_19.Size = new System.Drawing.Size(104, 34);
            this.textBox_19.TabIndex = 0;
            // 
            // button52
            // 
            this.button52.AutoSize = true;
            this.button52.Dock = System.Windows.Forms.DockStyle.Right;
            this.button52.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button52.Location = new System.Drawing.Point(104, 0);
            this.button52.Name = "button52";
            this.button52.Size = new System.Drawing.Size(75, 35);
            this.button52.TabIndex = 10;
            this.button52.Text = "MAX";
            this.button52.UseVisualStyleBackColor = true;
            // 
            // panel93
            // 
            this.panel93.Controls.Add(this.label43);
            this.panel93.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel93.Location = new System.Drawing.Point(0, 0);
            this.panel93.Name = "panel93";
            this.panel93.Size = new System.Drawing.Size(306, 35);
            this.panel93.TabIndex = 11;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label43.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label43.ForeColor = System.Drawing.Color.Black;
            this.label43.Location = new System.Drawing.Point(0, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(175, 22);
            this.label43.TabIndex = 10;
            this.label43.Text = "Set Level Thẻ Chính";
            // 
            // panel94
            // 
            this.panel94.AutoScroll = true;
            this.panel94.Controls.Add(this.panel95);
            this.panel94.Controls.Add(this.panel96);
            this.panel94.Location = new System.Drawing.Point(3, 1274);
            this.panel94.Name = "panel94";
            this.panel94.Size = new System.Drawing.Size(485, 35);
            this.panel94.TabIndex = 34;
            // 
            // panel95
            // 
            this.panel95.Controls.Add(this.textBox_20);
            this.panel95.Controls.Add(this.button53);
            this.panel95.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel95.Location = new System.Drawing.Point(306, 0);
            this.panel95.Name = "panel95";
            this.panel95.Size = new System.Drawing.Size(179, 35);
            this.panel95.TabIndex = 11;
            // 
            // textBox_20
            // 
            this.textBox_20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_20.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_20.Location = new System.Drawing.Point(0, 0);
            this.textBox_20.Name = "textBox_20";
            this.textBox_20.Size = new System.Drawing.Size(104, 34);
            this.textBox_20.TabIndex = 0;
            // 
            // button53
            // 
            this.button53.AutoSize = true;
            this.button53.Dock = System.Windows.Forms.DockStyle.Right;
            this.button53.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button53.Location = new System.Drawing.Point(104, 0);
            this.button53.Name = "button53";
            this.button53.Size = new System.Drawing.Size(75, 35);
            this.button53.TabIndex = 10;
            this.button53.Text = "MAX";
            this.button53.UseVisualStyleBackColor = true;
            // 
            // panel96
            // 
            this.panel96.Controls.Add(this.label44);
            this.panel96.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel96.Location = new System.Drawing.Point(0, 0);
            this.panel96.Name = "panel96";
            this.panel96.Size = new System.Drawing.Size(306, 35);
            this.panel96.TabIndex = 11;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label44.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label44.ForeColor = System.Drawing.Color.Black;
            this.label44.Location = new System.Drawing.Point(0, 0);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(159, 22);
            this.label44.TabIndex = 10;
            this.label44.Text = "Set Level Thẻ Phụ";
            // 
            // panel97
            // 
            this.panel97.AutoScroll = true;
            this.panel97.Controls.Add(this.panel98);
            this.panel97.Controls.Add(this.panel99);
            this.panel97.Location = new System.Drawing.Point(3, 1315);
            this.panel97.Name = "panel97";
            this.panel97.Size = new System.Drawing.Size(485, 35);
            this.panel97.TabIndex = 35;
            // 
            // panel98
            // 
            this.panel98.Controls.Add(this.textBox_21);
            this.panel98.Controls.Add(this.button54);
            this.panel98.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel98.Location = new System.Drawing.Point(306, 0);
            this.panel98.Name = "panel98";
            this.panel98.Size = new System.Drawing.Size(179, 35);
            this.panel98.TabIndex = 11;
            // 
            // textBox_21
            // 
            this.textBox_21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_21.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_21.Location = new System.Drawing.Point(0, 0);
            this.textBox_21.Name = "textBox_21";
            this.textBox_21.Size = new System.Drawing.Size(104, 34);
            this.textBox_21.TabIndex = 0;
            // 
            // button54
            // 
            this.button54.AutoSize = true;
            this.button54.Dock = System.Windows.Forms.DockStyle.Right;
            this.button54.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button54.Location = new System.Drawing.Point(104, 0);
            this.button54.Name = "button54";
            this.button54.Size = new System.Drawing.Size(75, 35);
            this.button54.TabIndex = 10;
            this.button54.Text = "MAX";
            this.button54.UseVisualStyleBackColor = true;
            // 
            // panel99
            // 
            this.panel99.Controls.Add(this.label45);
            this.panel99.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel99.Location = new System.Drawing.Point(0, 0);
            this.panel99.Name = "panel99";
            this.panel99.Size = new System.Drawing.Size(306, 35);
            this.panel99.TabIndex = 11;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label45.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label45.ForeColor = System.Drawing.Color.Black;
            this.label45.Location = new System.Drawing.Point(0, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(208, 22);
            this.label45.TabIndex = 10;
            this.label45.Text = "Set Điểm Tẩy Thẻ Chính";
            // 
            // panel100
            // 
            this.panel100.AutoScroll = true;
            this.panel100.Controls.Add(this.panel101);
            this.panel100.Controls.Add(this.panel102);
            this.panel100.Location = new System.Drawing.Point(3, 1356);
            this.panel100.Name = "panel100";
            this.panel100.Size = new System.Drawing.Size(485, 35);
            this.panel100.TabIndex = 36;
            // 
            // panel101
            // 
            this.panel101.Controls.Add(this.textBox_22);
            this.panel101.Controls.Add(this.button55);
            this.panel101.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel101.Location = new System.Drawing.Point(306, 0);
            this.panel101.Name = "panel101";
            this.panel101.Size = new System.Drawing.Size(179, 35);
            this.panel101.TabIndex = 11;
            // 
            // textBox_22
            // 
            this.textBox_22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_22.Font = new System.Drawing.Font("Arial Black", 14F, System.Drawing.FontStyle.Bold);
            this.textBox_22.Location = new System.Drawing.Point(0, 0);
            this.textBox_22.Name = "textBox_22";
            this.textBox_22.Size = new System.Drawing.Size(104, 34);
            this.textBox_22.TabIndex = 0;
            // 
            // button55
            // 
            this.button55.AutoSize = true;
            this.button55.Dock = System.Windows.Forms.DockStyle.Right;
            this.button55.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button55.Location = new System.Drawing.Point(104, 0);
            this.button55.Name = "button55";
            this.button55.Size = new System.Drawing.Size(75, 35);
            this.button55.TabIndex = 10;
            this.button55.Text = "MAX";
            this.button55.UseVisualStyleBackColor = true;
            // 
            // panel102
            // 
            this.panel102.Controls.Add(this.label46);
            this.panel102.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel102.Location = new System.Drawing.Point(0, 0);
            this.panel102.Name = "panel102";
            this.panel102.Size = new System.Drawing.Size(306, 35);
            this.panel102.TabIndex = 11;
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label46.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.label46.ForeColor = System.Drawing.Color.Black;
            this.label46.Location = new System.Drawing.Point(0, 0);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(192, 22);
            this.label46.TabIndex = 10;
            this.label46.Text = "Set Điểm Tẩy Thẻ Phụ";
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.textBox1);
            this.groupBox9.Controls.Add(this.button12);
            this.groupBox9.Controls.Add(this.button13);
            this.groupBox9.Controls.Add(this.groupBox_0);
            this.groupBox9.Controls.Add(this.button14);
            this.groupBox9.Controls.Add(this.button15);
            this.groupBox9.Controls.Add(this.button16);
            this.groupBox9.Controls.Add(this.button17);
            this.groupBox9.Controls.Add(this.button18);
            this.groupBox9.Controls.Add(this.button19);
            this.groupBox9.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox9.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox9.ForeColor = System.Drawing.Color.Blue;
            this.groupBox9.Location = new System.Drawing.Point(3, 424);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(1195, 252);
            this.groupBox9.TabIndex = 8;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "State - Server";
            // 
            // textBox1
            // 
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.textBox1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox1.Location = new System.Drawing.Point(673, 24);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(519, 53);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "Nhập thông báo";
            // 
            // button12
            // 
            this.button12.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button12.ForeColor = System.Drawing.Color.Black;
            this.button12.Location = new System.Drawing.Point(815, 202);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(133, 44);
            this.button12.TabIndex = 5;
            this.button12.Text = "Mở khoá TK";
            this.button12.UseVisualStyleBackColor = true;
            // 
            // button13
            // 
            this.button13.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button13.ForeColor = System.Drawing.Color.Black;
            this.button13.Location = new System.Drawing.Point(676, 202);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(133, 44);
            this.button13.TabIndex = 5;
            this.button13.Text = "Cấm vĩnh viễn";
            this.button13.UseVisualStyleBackColor = true;
            // 
            // groupBox_0
            // 
            this.groupBox_0.Controls.Add(this.textBox2);
            this.groupBox_0.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox_0.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.groupBox_0.ForeColor = System.Drawing.Color.Black;
            this.groupBox_0.Location = new System.Drawing.Point(3, 24);
            this.groupBox_0.Name = "groupBox_0";
            this.groupBox_0.Size = new System.Drawing.Size(670, 225);
            this.groupBox_0.TabIndex = 7;
            this.groupBox_0.TabStop = false;
            this.groupBox_0.Text = "Logs";
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.textBox2.ForeColor = System.Drawing.SystemColors.Info;
            this.textBox2.Location = new System.Drawing.Point(3, 24);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox2.Size = new System.Drawing.Size(664, 198);
            this.textBox2.TabIndex = 3;
            // 
            // button14
            // 
            this.button14.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button14.ForeColor = System.Drawing.Color.Black;
            this.button14.Location = new System.Drawing.Point(1000, 83);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(103, 44);
            this.button14.TabIndex = 5;
            this.button14.Text = "ChatHide";
            this.button14.UseVisualStyleBackColor = true;
            // 
            // button15
            // 
            this.button15.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button15.ForeColor = System.Drawing.Color.Black;
            this.button15.Location = new System.Drawing.Point(891, 83);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(103, 44);
            this.button15.TabIndex = 5;
            this.button15.Text = "ChatGM";
            this.button15.UseVisualStyleBackColor = true;
            // 
            // button16
            // 
            this.button16.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button16.ForeColor = System.Drawing.Color.Black;
            this.button16.Location = new System.Drawing.Point(782, 83);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(103, 44);
            this.button16.TabIndex = 5;
            this.button16.Text = "ChatAlert";
            this.button16.UseVisualStyleBackColor = true;
            // 
            // button17
            // 
            this.button17.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button17.ForeColor = System.Drawing.Color.Black;
            this.button17.Location = new System.Drawing.Point(673, 83);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(103, 44);
            this.button17.TabIndex = 5;
            this.button17.Text = "ChatRed";
            this.button17.UseVisualStyleBackColor = true;
            // 
            // button18
            // 
            this.button18.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button18.ForeColor = System.Drawing.Color.Red;
            this.button18.Location = new System.Drawing.Point(1077, 202);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(115, 44);
            this.button18.TabIndex = 5;
            this.button18.Text = "Shutdown";
            this.button18.UseVisualStyleBackColor = true;
            // 
            // button19
            // 
            this.button19.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.button19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button19.Location = new System.Drawing.Point(959, 202);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(115, 44);
            this.button19.TabIndex = 5;
            this.button19.Text = "Restart";
            this.button19.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 27);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage3.Size = new System.Drawing.Size(1201, 679);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "RIP Resource";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // HelperForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1209, 710);
            this.Controls.Add(this.tabControl_Server);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "HelperForm";
            this.Text = "DDT Helper Gunny";
            this.Load += new System.EventHandler(this.HelperForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.GroupBox_InfoPlayer.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabControl_Server.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox_1.ResumeLayout(false);
            this.groupBox_2.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel28.ResumeLayout(false);
            this.panel29.ResumeLayout(false);
            this.panel29.PerformLayout();
            this.panel30.ResumeLayout(false);
            this.panel30.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel13.ResumeLayout(false);
            this.panel14.ResumeLayout(false);
            this.panel14.PerformLayout();
            this.panel15.ResumeLayout(false);
            this.panel15.PerformLayout();
            this.panel16.ResumeLayout(false);
            this.panel17.ResumeLayout(false);
            this.panel17.PerformLayout();
            this.panel18.ResumeLayout(false);
            this.panel18.PerformLayout();
            this.panel19.ResumeLayout(false);
            this.panel20.ResumeLayout(false);
            this.panel20.PerformLayout();
            this.panel21.ResumeLayout(false);
            this.panel21.PerformLayout();
            this.panel22.ResumeLayout(false);
            this.panel23.ResumeLayout(false);
            this.panel23.PerformLayout();
            this.panel24.ResumeLayout(false);
            this.panel24.PerformLayout();
            this.panel25.ResumeLayout(false);
            this.panel26.ResumeLayout(false);
            this.panel26.PerformLayout();
            this.panel27.ResumeLayout(false);
            this.panel27.PerformLayout();
            this.panel31.ResumeLayout(false);
            this.panel32.ResumeLayout(false);
            this.panel32.PerformLayout();
            this.panel33.ResumeLayout(false);
            this.panel33.PerformLayout();
            this.panel34.ResumeLayout(false);
            this.panel35.ResumeLayout(false);
            this.panel35.PerformLayout();
            this.panel36.ResumeLayout(false);
            this.panel36.PerformLayout();
            this.panel37.ResumeLayout(false);
            this.panel38.ResumeLayout(false);
            this.panel38.PerformLayout();
            this.panel39.ResumeLayout(false);
            this.panel39.PerformLayout();
            this.panel40.ResumeLayout(false);
            this.panel41.ResumeLayout(false);
            this.panel41.PerformLayout();
            this.panel42.ResumeLayout(false);
            this.panel42.PerformLayout();
            this.panel43.ResumeLayout(false);
            this.panel44.ResumeLayout(false);
            this.panel44.PerformLayout();
            this.panel45.ResumeLayout(false);
            this.panel45.PerformLayout();
            this.panel46.ResumeLayout(false);
            this.panel47.ResumeLayout(false);
            this.panel47.PerformLayout();
            this.panel48.ResumeLayout(false);
            this.panel48.PerformLayout();
            this.panel49.ResumeLayout(false);
            this.panel50.ResumeLayout(false);
            this.panel50.PerformLayout();
            this.panel51.ResumeLayout(false);
            this.panel51.PerformLayout();
            this.panel52.ResumeLayout(false);
            this.panel53.ResumeLayout(false);
            this.panel53.PerformLayout();
            this.panel54.ResumeLayout(false);
            this.panel54.PerformLayout();
            this.panel55.ResumeLayout(false);
            this.panel56.ResumeLayout(false);
            this.panel56.PerformLayout();
            this.panel57.ResumeLayout(false);
            this.panel57.PerformLayout();
            this.panel58.ResumeLayout(false);
            this.panel59.ResumeLayout(false);
            this.panel59.PerformLayout();
            this.panel60.ResumeLayout(false);
            this.panel60.PerformLayout();
            this.panel61.ResumeLayout(false);
            this.panel62.ResumeLayout(false);
            this.panel62.PerformLayout();
            this.panel63.ResumeLayout(false);
            this.panel63.PerformLayout();
            this.panel64.ResumeLayout(false);
            this.panel65.ResumeLayout(false);
            this.panel65.PerformLayout();
            this.panel66.ResumeLayout(false);
            this.panel66.PerformLayout();
            this.panel67.ResumeLayout(false);
            this.panel68.ResumeLayout(false);
            this.panel68.PerformLayout();
            this.panel69.ResumeLayout(false);
            this.panel69.PerformLayout();
            this.panel70.ResumeLayout(false);
            this.panel71.ResumeLayout(false);
            this.panel71.PerformLayout();
            this.panel72.ResumeLayout(false);
            this.panel72.PerformLayout();
            this.panel73.ResumeLayout(false);
            this.panel74.ResumeLayout(false);
            this.panel74.PerformLayout();
            this.panel75.ResumeLayout(false);
            this.panel75.PerformLayout();
            this.panel76.ResumeLayout(false);
            this.panel77.ResumeLayout(false);
            this.panel77.PerformLayout();
            this.panel78.ResumeLayout(false);
            this.panel78.PerformLayout();
            this.panel79.ResumeLayout(false);
            this.panel80.ResumeLayout(false);
            this.panel80.PerformLayout();
            this.panel81.ResumeLayout(false);
            this.panel81.PerformLayout();
            this.panel82.ResumeLayout(false);
            this.panel83.ResumeLayout(false);
            this.panel83.PerformLayout();
            this.panel84.ResumeLayout(false);
            this.panel84.PerformLayout();
            this.panel85.ResumeLayout(false);
            this.panel86.ResumeLayout(false);
            this.panel86.PerformLayout();
            this.panel87.ResumeLayout(false);
            this.panel87.PerformLayout();
            this.panel88.ResumeLayout(false);
            this.panel89.ResumeLayout(false);
            this.panel89.PerformLayout();
            this.panel90.ResumeLayout(false);
            this.panel90.PerformLayout();
            this.panel91.ResumeLayout(false);
            this.panel92.ResumeLayout(false);
            this.panel92.PerformLayout();
            this.panel93.ResumeLayout(false);
            this.panel93.PerformLayout();
            this.panel94.ResumeLayout(false);
            this.panel95.ResumeLayout(false);
            this.panel95.PerformLayout();
            this.panel96.ResumeLayout(false);
            this.panel96.PerformLayout();
            this.panel97.ResumeLayout(false);
            this.panel98.ResumeLayout(false);
            this.panel98.PerformLayout();
            this.panel99.ResumeLayout(false);
            this.panel99.PerformLayout();
            this.panel100.ResumeLayout(false);
            this.panel101.ResumeLayout(false);
            this.panel101.PerformLayout();
            this.panel102.ResumeLayout(false);
            this.panel102.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.groupBox_0.ResumeLayout(false);
            this.groupBox_0.PerformLayout();
            this.ResumeLayout(false);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start(ConfigurationManager.AppSettings["HelperTool"]);
            Console.WriteLine("Da bat Tool Helper");
        }
    }
}

