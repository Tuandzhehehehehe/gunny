<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" %>
<%@ Import Namespace="System" %>
<%@ Import Namespace="System.Configuration" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="System.Security.Cryptography" %>
<%@ Import Namespace="System.Text" %>
<%@ Import Namespace="System.Web" %>
<%@ Import Namespace="Tank.Request" %>
<script runat="server">
    protected string StatusMessage = "";
    protected bool IsError = false;
    protected bool ShowGame = false;
    protected bool HasFlashClient = false;
    protected string LoggedUser = "";
    protected string SessionKey = "";
    protected string ServerInfoText = "Dang kiem tra...";
    protected bool ServerOnline = false;
    protected string FlashBaseUrl = "";
    protected string ConfigUrl = "";
    protected string LoadingSwfUrl = "";

    private static string Md5Hex(string input)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++) sb.Append(bytes[i].ToString("x2"));
            return sb.ToString();
        }
    }

    private string GetMemberConnStr()
    {
        string baseConn = ConfigurationManager.AppSettings["conString"];
        if (string.IsNullOrEmpty(baseConn))
            return @"Data Source=.\SQLEXPRESS;Initial Catalog=Db_Member;Persist Security Info=True;User ID=sa;Password=123123";
        SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(baseConn);
        sb.InitialCatalog = "Db_Member";
        return sb.ConnectionString;
    }

    private void CheckServerStatus()
    {
        try
        {
            string host = Request.Url.Host;
            string portPart = (Request.Url.Port != 80 && Request.Url.Port != 443) ? (":" + Request.Url.Port) : "";
            string scheme = Request.Url.Scheme;
            string reqRoot = scheme + "://" + host + portPart + "/request/";
            FlashBaseUrl = reqRoot + "flash/";
            ConfigUrl = FlashBaseUrl + "config.xml";
            LoadingSwfUrl = FlashBaseUrl + "Loading.swf";
            HasFlashClient = File.Exists(Server.MapPath("~/flash/Loading.swf"));

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.AppSettings["conString"]))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 ID, Name, IP, Port, State, Online FROM dbo.Server_List WHERE ID = 4", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        int st = Convert.ToInt32(r["State"]);
                        ServerOnline = (st == 2);
                        ServerInfoText = string.Format("S{0} - {1} ({2}:{3}) | Trang thai: {4} | Online: {5}",
                            r["ID"], r["Name"], r["IP"], r["Port"],
                            ServerOnline ? "ONLINE (San sang)" : ("State=" + st),
                            r["Online"]);
                    }
                    else
                    {
                        ServerInfoText = "Khong tim thay Server ID=4 trong Server_List.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ServerInfoText = "Loi kiem tra server: " + ex.Message;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckServerStatus();

        if (!IsPostBack) return;

        string action = (Request.Form["action"] ?? "").Trim().ToLower();
        string username = (Request.Form["username"] ?? "").Trim().ToLower();
        string password = (Request.Form["password"] ?? "").Trim();

        if (string.IsNullOrEmpty(username) || username.Length < 3 || username.Length > 30)
        {
            IsError = true;
            StatusMessage = "Ten tai khoan phai tu 3 den 30 ky tu (khong dau, khong khoang trang).";
            return;
        }
        if (string.IsNullOrEmpty(password) || password.Length < 3)
        {
            IsError = true;
            StatusMessage = "Mat khau phai tu 3 ky tu tro len.";
            return;
        }

        string passMd5 = Md5Hex(password);

        try
        {
            using (SqlConnection conn = new SqlConnection(GetMemberConnStr()))
            {
                conn.Open();
                if (action == "register")
                {
                    using (SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Mem_Account WHERE LOWER(Email) = @u", conn))
                    {
                        chk.Parameters.AddWithValue("@u", username);
                        int exists = Convert.ToInt32(chk.ExecuteScalar());
                        if (exists > 0)
                        {
                            IsError = true;
                            StatusMessage = "Tai khoan '" + HttpUtility.HtmlEncode(username) + "' da ton tai! Hay bam Dang nhap.";
                            return;
                        }
                    }
                    int unixNow = (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO dbo.Mem_Account (Email, Password, Fullname, Phone, Money, MoneyLock, TotalMoney, MoneyEvent, Point, CountLucky, VIPLevel, VIPExp, IsBan, IPCreate, AllowSocialLogin, TimeCreate, VerifiedEmail) " +
                        "VALUES (@u, @p, @u, '', 1000000, 0, 0, 0, 0, 0, 0, 0, 0, @ip, 0, @t, 1)", conn))
                    {
                        ins.Parameters.AddWithValue("@u", username);
                        ins.Parameters.AddWithValue("@p", passMd5);
                        ins.Parameters.AddWithValue("@ip", Request.UserHostAddress ?? "127.0.0.1");
                        ins.Parameters.AddWithValue("@t", unixNow);
                        ins.ExecuteNonQuery();
                    }
                    StatusMessage = "Dang ky thanh cong! Dang khoi tao phien dang nhap game...";
                }
                else
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 Password, ISNULL(IsBan, 0) FROM dbo.Mem_Account WHERE LOWER(Email) = @u", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                IsError = true;
                                StatusMessage = "Tai khoan chua ton tai. Hay chuyen sang nut Dang ky!";
                                return;
                            }
                            string dbPass = (r[0] == DBNull.Value ? "" : r[0].ToString()).Trim();
                            bool isBan = Convert.ToBoolean(r[1]);
                            if (isBan)
                            {
                                IsError = true;
                                StatusMessage = "Tai khoan nay dang bi khoa.";
                                return;
                            }
                            if (!string.Equals(dbPass, passMd5, StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(dbPass, password, StringComparison.Ordinal))
                            {
                                IsError = true;
                                StatusMessage = "Sai mat khau!";
                                return;
                            }
                        }
                    }
                }
            }

            // Cap token dang nhap vao Tank.Request.PlayerManager
            SessionKey = Md5Hex(username + "|" + Guid.NewGuid().ToString("N"));
            PlayerManager.Add(username, SessionKey);
            LoggedUser = username;
            ShowGame = true;
        }
        catch (Exception ex)
        {
            IsError = true;
            StatusMessage = "Loi xu ly tai khoan: " + ex.Message;
        }
    }
</script>
<!DOCTYPE html>
<html lang="vi">
<head>
  <meta charset="utf-8" />
  <title>Gunny Radmin Server - Portal</title>
  <style>
    * { box-sizing: border-box; font-family: 'Segoe UI', Arial, sans-serif; }
    body { margin: 0; background: #0f172a; color: #e2e8f0; min-height: 100vh; display: flex; flex-direction: column; align-items: center; justify-content: center; }
    .card { width: 460px; max-width: 94vw; background: #1e293b; border: 1px solid #334155; border-radius: 14px; padding: 28px; box-shadow: 0 20px 50px rgba(0,0,0,0.45); }
    h1 { margin: 0 0 8px; font-size: 24px; color: #38bdf8; text-align: center; }
    .badge { display: inline-block; padding: 4px 10px; border-radius: 999px; font-size: 12px; font-weight: 600; }
    .ok { background: #064e3b; color: #6ee7b7; border: 1px solid #10b981; }
    .warn { background: #78350f; color: #fde68a; border: 1px solid #f59e0b; }
    .err { background: #7f1d1d; color: #fecaca; border: 1px solid #ef4444; }
    .status-box { background: #0f172a; border: 1px solid #334155; border-radius: 8px; padding: 10px 12px; margin: 14px 0 18px; font-size: 13px; line-height: 1.5; }
    label { display: block; font-size: 13px; margin: 10px 0 4px; color: #cbd5e1; }
    input[type=text], input[type=password] { width: 100%; padding: 10px 12px; border-radius: 8px; border: 1px solid #475569; background: #0f172a; color: #f8fafc; font-size: 14px; }
    .row { display: flex; gap: 10px; margin-top: 18px; }
    button { flex: 1; padding: 11px; border: 0; border-radius: 8px; font-size: 14px; font-weight: 600; cursor: pointer; }
    .btn-login { background: #0284c7; color: #fff; }
    .btn-login:hover { background: #0369a1; }
    .btn-reg { background: #16a34a; color: #fff; }
    .btn-reg:hover { background: #15803d; }
    .msg { padding: 10px 12px; border-radius: 8px; margin-bottom: 14px; font-size: 13px; }
    .game-wrap { width: 1000px; max-width: 100vw; margin: 14px auto; text-align: center; }
    .topbar { display: flex; justify-content: space-between; align-items: center; background: #1e293b; padding: 10px 16px; border-radius: 10px; margin-bottom: 10px; border: 1px solid #334155; font-size: 13px; }
    .topbar a { color: #38bdf8; text-decoration: none; font-weight: 600; }
    code { background: #0f172a; padding: 2px 6px; border-radius: 4px; color: #7dd3fc; font-size: 12px; }
    .hint { font-size: 12px; color: #94a3b8; margin-top: 14px; line-height: 1.6; }
  </style>
</head>
<body>
<% if (!ShowGame) { %>
  <div class="card">
    <h1>GUNNY SERVER PORTAL</h1>
    <div style="text-align:center; margin-bottom:8px;">
      <span class="badge <%= ServerOnline ? "ok" : "warn" %>"><%= ServerOnline ? "SERVER ONLINE" : "SERVER DANG KHOI DONG" %></span>
      <span class="badge ok">PvP Rank AI Bot: ON</span>
      <span class="badge <%= HasFlashClient ? "ok" : "warn" %>">Flash Client: <%= HasFlashClient ? "SAN SANG" : "CHUA CO FILE .SWF" %></span>
    </div>
    <div class="status-box"><%= HttpUtility.HtmlEncode(ServerInfoText) %></div>

    <% if (!string.IsNullOrEmpty(StatusMessage)) { %>
      <div class="msg <%= IsError ? "err" : "ok" %>"><%= HttpUtility.HtmlEncode(StatusMessage) %></div>
    <% } %>

    <form method="post">
      <label for="username">Tai khoan</label>
      <input type="text" id="username" name="username" placeholder="Nhap ten tai khoan (vd: player1)" required value="<%= HttpUtility.HtmlEncode(Request.Form["username"] ?? "") %>" />
      <label for="password">Mat khau</label>
      <input type="password" id="password" name="password" placeholder="Nhap mat khau" required />
      <div class="row">
        <button class="btn-login" type="submit" name="action" value="login">Dang nhap &amp; Choi</button>
        <button class="btn-reg" type="submit" name="action" value="register">Dang ky moi</button>
      </div>
    </form>

    <div class="hint">
      <b>Huong dan cho ban be (Radmin VPN):</b><br/>
      1. Vao chung phong Radmin VPN voi chu phong.<br/>
      2. Mo trinh duyet ho tro Flash (360 / UC / FlashBrowser / Launcher) va truy cap:<br/>
      <code>http://26.22.47.170/request/play.aspx</code>
    </div>
  </div>
<% } else { %>
  <div class="game-wrap">
    <div class="topbar">
      <div>Tai khoan: <b><%= HttpUtility.HtmlEncode(LoggedUser) %></b> | <%= HttpUtility.HtmlEncode(ServerInfoText) %></div>
      <div><a href="play.aspx">Dang xuat / Doi tai khoan</a></div>
    </div>

    <% if (HasFlashClient) { %>
      <object classid="clsid:d27cdb6e-ae6d-11cf-96b8-444553540000" width="1000" height="600" id="GunnyGame">
        <param name="movie" value="<%= HttpUtility.HtmlAttributeEncode(LoadingSwfUrl) %>" />
        <param name="flashvars" value="user=<%= HttpUtility.UrlEncode(LoggedUser) %>&amp;key=<%= HttpUtility.UrlEncode(SessionKey) %>&amp;v=2612558&amp;rand=<%= DateTime.Now.Ticks %>&amp;config=<%= HttpUtility.UrlEncode(ConfigUrl) %>" />
        <param name="allowScriptAccess" value="always" />
        <param name="allowFullScreen" value="true" />
        <param name="wmode" value="direct" />
        <embed src="<%= HttpUtility.HtmlAttributeEncode(LoadingSwfUrl) %>"
               flashvars="user=<%= HttpUtility.UrlEncode(LoggedUser) %>&amp;key=<%= HttpUtility.UrlEncode(SessionKey) %>&amp;v=2612558&amp;rand=<%= DateTime.Now.Ticks %>&amp;config=<%= HttpUtility.UrlEncode(ConfigUrl) %>"
               width="1000" height="600"
               allowScriptAccess="always" allowFullScreen="true" wmode="direct"
               type="application/x-shockwave-flash" />
      </object>
    <% } else { %>
      <div class="card" style="width:680px; margin:20px auto; text-align:left;">
        <h1 style="text-align:left;">Dang nhap thanh cong - Chi thieu bo Flash (.swf)!</h1>
        <div class="msg ok">
          Tai khoan <b><%= HttpUtility.HtmlEncode(LoggedUser) %></b> da duoc cap Token dang nhap game hop le trong <code>Tank.Request.PlayerManager</code>!
        </div>
        <p style="font-size:14px; line-height:1.7;">
          Server &amp; Database da chay 100% binh thuong, nhung thu muc <code>D:\gunny\Tank.Request\flash\</code> hien chua co file <code>Loading.swf</code> va tai nguyen hinh anh (<code>image/</code>, <code>ui/</code>...).
        </p>
        <p style="font-size:14px; line-height:1.7;">
          <b>Cach de vao game ngay:</b><br/>
          1. Giai nen bo <b>Flash / Resource Gunny 3.8 - 4.5</b> vao thu muc: <code>D:\gunny\Tank.Request\flash\</code><br/>
          <i>(Luu y: khong ghi de file <code>config.xml</code> da cau hinh san, hoac sua <code>config.xml</code> tro ve <code>http://26.22.47.170/request/</code>)</i><br/>
          2. Bam F5 lai trang nay tren trinh duyet co Flash Player (hoac Launcher) la vao game ban luon!
        </p>
        <div class="status-box">
          <b>Link FlashVars san sang cho Adobe Flash Projector / Launcher:</b><br/>
          <code><%= HttpUtility.HtmlEncode(LoadingSwfUrl + "?user=" + HttpUtility.UrlEncode(LoggedUser) + "&key=" + HttpUtility.UrlEncode(SessionKey) + "&v=2612558&config=" + HttpUtility.UrlEncode(ConfigUrl)) %></code>
        </div>
      </div>
    <% } %>
  </div>
<% } %>
</body>
</html>
