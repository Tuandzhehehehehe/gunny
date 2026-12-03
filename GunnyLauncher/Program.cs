using System;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Windows.Forms;
using c__lib;

namespace GunnyLauncher
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    public class LoginForm : Form
    {
        private TextBox txtServer;
        private TextBox txtUser;
        private TextBox txtPass;
        private Label lblStatus;
        private Button btnLogin;
        private Button btnRegister;

        public LoginForm()
        {
            Text = "Gunny Radmin Launcher (PvP Rank AI Bot)";
            Size = new Size(440, 360);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.FromArgb(226, 232, 240);
            Font = new Font("Segoe UI", 9.5f);

            var lblTitle = new Label
            {
                Text = "GUNNY LAUNCHER",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 52
            };

            var lblServer = new Label { Text = "IP Server (Radmin VPN):", Left = 30, Top = 64, Width = 360 };
            txtServer = new TextBox
            {
                Text = "26.22.47.170",
                Left = 30, Top = 86, Width = 360,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblUser = new Label { Text = "Tai khoan:", Left = 30, Top = 122, Width = 360 };
            txtUser = new TextBox
            {
                Left = 30, Top = 144, Width = 360,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPass = new Label { Text = "Mat khau:", Left = 30, Top = 180, Width = 360 };
            txtPass = new TextBox
            {
                Left = 30, Top = 202, Width = 360,
                UseSystemPasswordChar = true,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnLogin = new Button
            {
                Text = "Dang nhap & Choi",
                Left = 30, Top = 246, Width = 175, Height = 38,
                BackColor = Color.FromArgb(2, 132, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => DoAuth("login");

            btnRegister = new Button
            {
                Text = "Dang ky moi",
                Left = 215, Top = 246, Width = 175, Height = 38,
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += (s, e) => DoAuth("register");

            lblStatus = new Label
            {
                Text = "San sang! Nhap tai khoan de vao server S4 - Ga Vip.",
                Left = 30, Top = 294, Width = 365, Height = 36,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5f)
            };

            AcceptButton = btnLogin;
            Controls.AddRange(new Control[] { lblTitle, lblServer, txtServer, lblUser, txtUser, lblPass, txtPass, btnLogin, btnRegister, lblStatus });
        }

        private void DoAuth(string action)
        {
            string serverIp = txtServer.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(serverIp) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                lblStatus.ForeColor = Color.FromArgb(248, 113, 113);
                lblStatus.Text = "Vui long nhap day du IP, tai khoan va mat khau!";
                return;
            }

            btnLogin.Enabled = false;
            btnRegister.Enabled = false;
            lblStatus.ForeColor = Color.FromArgb(250, 204, 21);
            lblStatus.Text = "Dang ket noi den " + serverIp + "...";
            Application.DoEvents();

            try
            {
                string authUrl = "http://" + serverIp + "/request/launcher_auth.ashx";
                using (var wc = new WebClient())
                {
                    wc.Encoding = Encoding.UTF8;
                    var post = new NameValueCollection
                    {
                        { "action", action },
                        { "user", user },
                        { "pass", pass }
                    };
                    byte[] respBytes = wc.UploadValues(authUrl, "POST", post);
                    string resp = Encoding.UTF8.GetString(respBytes).Trim();
                    string[] parts = resp.Split('|');
                    if (parts.Length >= 6 && parts[0] == "OK")
                    {
                        string loggedUser = parts[1];
                        string sessionKey = parts[2];
                        string loadingUrl = parts[3];
                        string configUrl = parts[4];
                        string version = parts[5];

                        lblStatus.ForeColor = Color.FromArgb(74, 222, 128);
                        lblStatus.Text = "Dang nhap thanh cong! Dang mo game...";

                        var gameForm = new GameForm(loggedUser, pass, sessionKey, loadingUrl, configUrl, version, serverIp);
                        gameForm.FormClosed += (s, e) =>
                        {
                            if (!IsDisposed)
                            {
                                Show();
                                btnLogin.Enabled = true;
                                btnRegister.Enabled = true;
                                lblStatus.ForeColor = Color.FromArgb(148, 163, 184);
                                lblStatus.Text = "Da dong cua so game. Ban co the dang nhap lai.";
                            }
                        };
                        Hide();
                        gameForm.Show();
                        return;
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.FromArgb(248, 113, 113);
                        lblStatus.Text = parts.Length >= 2 ? parts[1] : ("Phan hoi khong hop le: " + resp);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.FromArgb(248, 113, 113);
                lblStatus.Text = "Khong ket noi duoc server: " + ex.Message;
            }
            finally
            {
                if (Visible)
                {
                    btnLogin.Enabled = true;
                    btnRegister.Enabled = true;
                }
            }
        }
    }

    public class GameForm : Form
    {
        private c__control flashCtrl;
        private readonly string _user;
        private readonly string _pass;
        private string _key;
        private string _loadingUrl;
        private string _configUrl;
        private string _version;
        private readonly string _serverIp;

        public GameForm(string user, string pass, string key, string loadingUrl, string configUrl, string version, string serverIp)
        {
            _user = user;
            _pass = pass;
            _key = key;
            _loadingUrl = loadingUrl;
            _configUrl = configUrl;
            _version = version;
            _serverIp = serverIp;

            Text = string.Format("Gunny - {0} | Server {1} (PvP Rank AI Bot)", user, serverIp);
            ClientSize = new Size(1000, 636);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            MinimumSize = new Size(800, 520);

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            var lblInfo = new Label
            {
                Text = string.Format("Tai khoan: {0}  |  Server: {1}:9200  |  PvP Rank AI Bot: ON", user, serverIp),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                AutoSize = true,
                Left = 12,
                Top = 9
            };

            var btnReload = MakeBarBtn("Tai lai game", 670);
            btnReload.Click += (s, e) => ReloadWithFreshToken();

            var btnLow = MakeBarBtn("Thap", 775);
            btnLow.Width = 55;
            btnLow.Click += (s, e) => SetQuality("low");

            var btnMed = MakeBarBtn("Vua", 836);
            btnMed.Width = 55;
            btnMed.Click += (s, e) => SetQuality("medium");

            var btnHigh = MakeBarBtn("Cao", 897);
            btnHigh.Width = 55;
            btnHigh.Click += (s, e) => SetQuality("high");

            topBar.Controls.AddRange(new Control[] { lblInfo, btnReload, btnLow, btnMed, btnHigh });
            Controls.Add(topBar);

            Load += GameForm_Load;
            FormClosing += GameForm_FormClosing;
        }

        private Button MakeBarBtn(string text, int left)
        {
            var b = new Button
            {
                Text = text,
                Left = left,
                Top = 5,
                Width = 96,
                Height = 26,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            return b;
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureFlashLocalStorageAllowed(_serverIp);
                EnsureFlashLocalStorageAllowed("gunny.vcdn.vn");

                string ocxPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "winfl.ocx");
                if (!File.Exists(ocxPath))
                {
                    MessageBox.Show("Khong tim thay file winfl.ocx tai: " + ocxPath, "Loi Flash Runtime", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                using (var fs = File.OpenRead(ocxPath))
                {
                    var code = new AxCode(fs);
                    flashCtrl = new c__control(code)
                    {
                        Dock = DockStyle.Fill,
                        StandardMenu = false,
                        Name = "gunny_flash"
                    };
                }

                Controls.Add(flashCtrl);
                flashCtrl.BringToFront();
                flashCtrl.OnIsInputKey += (object s, Keys k, ref bool isInput) => { isInput = true; };
                flashCtrl.FlashProperty_AllowScriptAccess = "always";
                flashCtrl.FlashProperty_AllowFullscreen = true;
                flashCtrl.FlashProperty_WMode = "window";
                flashCtrl.FlashProperty_Quality2 = "high";
                LoadFlashMovie();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi khoi tao Flash Engine:\n" + ex.Message + "\n\n" + ex.ToString(), "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private static void WriteSolFile(string path, string solName, Action<BinaryWriter> writeProps)
        {
            using (var body = new MemoryStream())
            using (var bw = new BinaryWriter(body))
            {
                bw.Write(new byte[] { 0x54, 0x43, 0x53, 0x4F, 0x00, 0x04, 0x00, 0x00, 0x00, 0x00 });
                byte[] nameBytes = Encoding.UTF8.GetBytes(solName);
                bw.Write((byte)((nameBytes.Length >> 8) & 0xFF));
                bw.Write((byte)(nameBytes.Length & 0xFF));
                bw.Write(nameBytes);
                bw.Write(new byte[] { 0x00, 0x00, 0x00, 0x00 });
                writeProps(bw);
                bw.Flush();

                byte[] payload = body.ToArray();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                using (var fs = File.Create(path))
                {
                    fs.WriteByte(0x00);
                    fs.WriteByte(0xBF);
                    int len = payload.Length;
                    fs.WriteByte((byte)((len >> 24) & 0xFF));
                    fs.WriteByte((byte)((len >> 16) & 0xFF));
                    fs.WriteByte((byte)((len >> 8) & 0xFF));
                    fs.WriteByte((byte)(len & 0xFF));
                    fs.Write(payload, 0, payload.Length);
                }
            }
        }

        private static void WriteSolBool(BinaryWriter bw, string key, bool val)
        {
            byte[] kb = Encoding.UTF8.GetBytes(key);
            bw.Write((byte)((kb.Length >> 8) & 0xFF));
            bw.Write((byte)(kb.Length & 0xFF));
            bw.Write(kb);
            bw.Write((byte)0x01);
            bw.Write((byte)(val ? 0x01 : 0x00));
            bw.Write((byte)0x00);
        }

        private static void WriteSolNumber(BinaryWriter bw, string key, double val)
        {
            byte[] kb = Encoding.UTF8.GetBytes(key);
            bw.Write((byte)((kb.Length >> 8) & 0xFF));
            bw.Write((byte)(kb.Length & 0xFF));
            bw.Write(kb);
            bw.Write((byte)0x00);
            byte[] db = BitConverter.GetBytes(val);
            if (BitConverter.IsLittleEndian) Array.Reverse(db);
            bw.Write(db);
            bw.Write((byte)0x00);
        }

        private static void EnsureFlashLocalStorageAllowed(string domain)
        {
            try
            {
                if (string.IsNullOrEmpty(domain)) return;
                string hostOnly = domain.Split(':')[0].Trim();
                string sysDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    @"Macromedia\Flash Player\macromedia.com\support\flashplayer\sys");

                // Pre-approve unlimited local storage globally so the settings popup never blocks gameplay
                string globalSol = Path.Combine(sysDir, "settings.sol");
                WriteSolFile(globalSol, "settings", bw =>
                {
                    WriteSolNumber(bw, "defaultklimit", -1.0);
                    WriteSolBool(bw, "defaultalways", true);
                    WriteSolBool(bw, "allowThirdPartyLSOAccess", true);
                    WriteSolBool(bw, "crossdomainAllow", true);
                    WriteSolBool(bw, "crossdomainAlways", true);
                    WriteSolBool(bw, "safefullscreen", true);
                    WriteSolBool(bw, "autoUpdateDisabled", true);
                });

                // Pre-approve unlimited local storage specifically for the game server host
                string domainSol = Path.Combine(sysDir, "#" + hostOnly, "settings.sol");
                WriteSolFile(domainSol, hostOnly + "/settings", bw =>
                {
                    WriteSolBool(bw, "allow", true);
                    WriteSolBool(bw, "always", true);
                    WriteSolBool(bw, "allowsecure", true);
                    WriteSolBool(bw, "alwayssecure", true);
                    WriteSolNumber(bw, "klimit", -1.0);
                });
            }
            catch { }
        }

        private void ReloadWithFreshToken()
        {
            try
            {
                string authUrl = "http://" + _serverIp + "/request/launcher_auth.ashx";
                using (var wc = new WebClient())
                {
                    wc.Encoding = Encoding.UTF8;
                    var post = new NameValueCollection
                    {
                        { "action", "login" },
                        { "user", _user },
                        { "pass", _pass }
                    };
                    string resp = Encoding.UTF8.GetString(wc.UploadValues(authUrl, "POST", post)).Trim();
                    string[] parts = resp.Split('|');
                    if (parts.Length >= 6 && parts[0] == "OK")
                    {
                        _key = parts[2];
                        _loadingUrl = parts[3];
                        _configUrl = parts[4];
                        _version = parts[5];
                    }
                }
            }
            catch { }
            LoadFlashMovie();
        }

        private void LoadFlashMovie()
        {
            if (flashCtrl == null) return;
            string flashVars = string.Format(
                "user={0}&key={1}&v={2}&rand={3}&config={4}",
                HttpUtility.UrlEncode(_user),
                HttpUtility.UrlEncode(_key),
                HttpUtility.UrlEncode(_version),
                DateTime.Now.Ticks,
                HttpUtility.UrlEncode(_configUrl)
            );
            flashCtrl.FlashProperty_FlashVars = flashVars;
            flashCtrl.FlashProperty_Movie = _loadingUrl + "?" + flashVars;
            flashCtrl.FlashMethod_Play();
        }

        private void SetQuality(string q)
        {
            if (flashCtrl == null) return;
            flashCtrl.FlashProperty_Quality2 = q;
            flashCtrl.Refresh();
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (flashCtrl != null)
                {
                    flashCtrl.FlashMethod_Stop();
                    flashCtrl.Dispose();
                    flashCtrl = null;
                }
            }
            catch { }
        }
    }
}
