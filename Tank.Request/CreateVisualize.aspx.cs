using Bussiness;
using log4net;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Tank.Request.Illegalcharacters;

namespace Tank.Request
{
    public partial class CreateVisualize : System.Web.UI.Page
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static FileSystem fileIllegal = new FileSystem(HttpContext.Current.Server.MapPath(IllegalCharacters), HttpContext.Current.Server.MapPath(IllegalDirectory), "*.txt");
        public virtual int ActiveGold => int.Parse(ConfigurationManager.AppSettings["DefaultGold"]);
        public virtual int ActiveMoney => int.Parse(ConfigurationManager.AppSettings["DefaultMoney"]);

        public static string IllegalCharacters
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings["IllegalCharacters"];
            }
        }

        public static string IllegalDirectory
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings["IllegalDirectory"];
            }
        }
        public static string GetLoginIP
        {
            get
            {
                return ConfigurationSettings.AppSettings["LoginIP"];
            }
        }

        public static bool ValidLoginIP(string ip)
        {
            string ips = GetLoginIP;
            if (string.IsNullOrEmpty(ips) || ips.Split('|').Contains(ip))
                return true;
            return false;
        }
        [Obsolete]
        protected void Page_Load(object sender, EventArgs e)
        {
            int result = -1;
            try
            {
                string user = HttpUtility.UrlDecode(Request["user"]);
                string nickName = HttpUtility.UrlDecode(Request["nickname"]).Trim().Replace(",", "");
                int sex = bool.Parse(HttpUtility.UrlDecode(Request["sex"])) ? 1 : 0;

                if (true)//(ValidLoginIP(Context.Request.UserHostAddress))
                {
                    if (nickName.Length <= 14)
                    {
                        if (!fileIllegal.checkIllegalChar(nickName))
                        {
                            if (!string.IsNullOrEmpty(nickName))
                            {
                                string[] styles = sex == 1 ? ConfigurationManager.AppSettings["BoyVisualizeItem"].Split(';') : ConfigurationManager.AppSettings["GrilVisualizeItem"].Split(';');
                                string armID = styles[0].Split(',')[0];
                                string hairID = styles[0].Split(',')[1];
                                string faceID = styles[0].Split(',')[2];
                                string ClothID = styles[0].Split(',')[3];
                                string HatID = styles[0].Split(',')[4];
                                string armColor = "";
                                string hairColor = "";
                                string faceColor = "";
                                string ClothColor = "";
                                string HatColor = "";

                                string message = "";
                                using (PlayerBussiness db = new PlayerBussiness())
                                {
                                    string style = armID + "," + hairID + "," + faceID + "," + ClothID + "," + HatID;
                                    PlayerInfo player = null;
                                    db.ActivePlayer(ref player, user, "", sex == 0 ? false : true, ActiveGold, ActiveMoney, Request.UserHostAddress, "");//add tk vo detail

                                    if (db.RegisterPlayer(user, "", nickName, style,
                                        style, armColor, hairColor, faceColor, ClothColor, HatColor, sex,
                                        ref message, int.Parse(ConfigurationManager.AppSettings["ValidDate"])))
                                    {
                                        result = 0;
                                    }
                                }
                            }
                            else
                            {
                                result = 5;
                            }
                        }
                        else
                        {
                            //chua tu cam
                            result = 19;
                        }
                    }
                    else
                    {
                        //qua 14 ky tu
                        result = 10;
                    }
                }
                else
                {
                    //invalid ip
                    result = 99;
                }
            }
            catch (Exception ex)
            {
                log.Error("CreateLogin:", ex);
            }
            Response.Write(result);
        }
    }
}