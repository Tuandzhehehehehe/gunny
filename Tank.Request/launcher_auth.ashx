<%@ WebHandler Language="C#" Class="LauncherAuthHandler" %>
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Tank.Request;

public class LauncherAuthHandler : IHttpHandler
{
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

    private static string GetMemberConnStr()
    {
        string baseConn = ConfigurationManager.AppSettings["conString"];
        if (string.IsNullOrEmpty(baseConn))
            return @"Data Source=.\SQLEXPRESS;Initial Catalog=Db_Member;Persist Security Info=True;User ID=sa;Password=123123";
        SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder(baseConn);
        sb.InitialCatalog = "Db_Member";
        return sb.ConnectionString;
    }

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        string action = (context.Request["action"] ?? "login").Trim().ToLower();
        string username = (context.Request["user"] ?? "").Trim().ToLower();
        string password = (context.Request["pass"] ?? "").Trim();

        if (string.IsNullOrEmpty(username) || username.Length < 3 || username.Length > 30)
        {
            context.Response.Write("ERR|Ten tai khoan phai tu 3 den 30 ky tu.");
            return;
        }
        if (string.IsNullOrEmpty(password) || password.Length < 3)
        {
            context.Response.Write("ERR|Mat khau phai tu 3 ky tu tro len.");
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
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        {
                            context.Response.Write("ERR|Tai khoan da ton tai! Hay bam Dang nhap.");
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
                        ins.Parameters.AddWithValue("@ip", context.Request.UserHostAddress ?? "127.0.0.1");
                        ins.Parameters.AddWithValue("@t", unixNow);
                        ins.ExecuteNonQuery();
                    }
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
                                context.Response.Write("ERR|Tai khoan chua ton tai. Hay bam Dang ky moi!");
                                return;
                            }
                            string dbPass = (r[0] == DBNull.Value ? "" : r[0].ToString()).Trim();
                            if (Convert.ToBoolean(r[1]))
                            {
                                context.Response.Write("ERR|Tai khoan nay dang bi khoa.");
                                return;
                            }
                            if (!string.Equals(dbPass, passMd5, StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(dbPass, password, StringComparison.Ordinal))
                            {
                                context.Response.Write("ERR|Sai mat khau!");
                                return;
                            }
                        }
                    }
                }
            }

            string sessionKey = Md5Hex(username + "|" + Guid.NewGuid().ToString("N"));
            PlayerManager.Add(username, sessionKey);

            string host = context.Request.Url.Host;
            string portPart = (context.Request.Url.Port != 80 && context.Request.Url.Port != 443) ? (":" + context.Request.Url.Port) : "";
            string baseUrl = context.Request.Url.Scheme + "://" + host + portPart + "/request/flash/";
            string loadingUrl = baseUrl + "Loading.swf";
            string configUrl = baseUrl + "config.xml";

            context.Response.Write(string.Format("OK|{0}|{1}|{2}|{3}|2612558", username, sessionKey, loadingUrl, configUrl));
        }
        catch (Exception ex)
        {
            context.Response.Write("ERR|Loi server: " + ex.Message.Replace("\r", " ").Replace("\n", " "));
        }
    }

    public bool IsReusable { get { return false; } }
}
