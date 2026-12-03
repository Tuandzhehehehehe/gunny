using Bussiness;
using Bussiness.Managers;
using System;
using System.Net;
using System.Configuration;
using Game.Server.GameObjects;
using SqlDataProvider.Data;
using System.Collections.Generic;

namespace Game.Server
{
    public class Update_TOP
    {
        private bool open_firt;

        private bool baotring;

        private bool isupdatesub;

        private bool isuptop;

       // private Timer _baotritop;

        private int _baotritop_count = 5;

        private string req = ConfigurationManager.AppSettings["request"] + "CelebList/CreateAllCeleb.ashx";

        private string lucchien = ConfigurationManager.AppSettings["request"] + "CelebList/CelebByDayFightPowerList.ashx";

        private string lvngay = ConfigurationManager.AppSettings["request"] + "CelebList/CelebByDayGPList.ashx";

        private string lvtuan = ConfigurationManager.AppSettings["request"] + "CelebList/CelebByWeekGPList.ashx";

        private string lvtong = ConfigurationManager.AppSettings["request"] + "CelebList/CelebByGpList.ashx";

        private string winngay = ConfigurationManager.AppSettings["request"] + "CelebList/celebbydaygiftgp.ashx";

        private string wintuan = ConfigurationManager.AppSettings["request"] + "CelebList/celebbyweekgiftgp.ashx";

        private string wintong = ConfigurationManager.AppSettings["request"] + "CelebList/celebbygiftgplist.ashx";

        private string mecung = ConfigurationManager.AppSettings["request"] + "CelebList/warriorfamranklist.ashx";

        private string xuat = "Chua co cap nhat!";

        private List<Top_Win> topwin;

        private List<Top_Lucchien_Load> toplucchien;

        private List<Top_Online_Load> toponline;

        private List<Top_CapNhanVat_Load> topLevel;

        private List<Top_HapDan_Load> topHapDan;
        
       // private string req = ConfigurationManager.AppSettings["request"] + "CelebList/CreateAllCeleb.ashx";

       /* private void uptop()
        {
            try
            {
                WebClient webClient = new WebClient();
                webClient.DownloadString(req);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("TU DONG UPDATE PHONG CAO THU THANH CONG!");
                Console.ResetColor();
            }
            catch
            {
                Console.WriteLine("ERROR");
            }
        }
       */
        public void UpdateCeleb()
        {
            if (DateTime.Now.Minute > 5)
                isuptop = false;
            if (DateTime.Now.Minute <= 5 && !isuptop)
            {
                this.uptop();
                isuptop = true;
            }

        }
        
          /*  public void updateUserAll()
            {
                GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
                foreach (GamePlayer gamePlayer in allPlayers)
                {
                    gamePlayer.SaveIntoDatabase();
                }
                xuat = "Update All Player ";
                xuatthongbao();
            }
          */

            private void uptop()
            {
                using PlayerBussiness playerBussiness = new PlayerBussiness();
                try
                {
                    playerBussiness.Update_TOP_ST();
                    playerBussiness.Update_TOP_Win();
                    WebClient webClient = new WebClient();
                    webClient.DownloadString(lucchien);
                    webClient.DownloadString(lvngay);
                    webClient.DownloadString(lvtuan);
                    webClient.DownloadString(lvtong);
                    xuat = "Cap Nhat Top Thanh Cong";
                    xuatthongbao();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("uptop:" + ex.ToString());
                    Console.ResetColor();
                }
            }


            public void updatesub()
            {
                if (DateTime.Now.Minute >= 15 && DateTime.Now.Minute <= 20 && DateTime.Now.Hour % 5 == 0 && !isupdatesub)
                {
                    try
                    {
                        isupdatesub = true;
                        using (new ProduceBussiness())
                        {
                            isupdatesub = true;
                            xuat = "Update Sub Thanh Cong!";
                            xuatthongbao();
                        }
                    }
                    catch
                    {
                    }
                }
                if (DateTime.Now.Minute > 40)
                {
                    isupdatesub = false;
                }
            }

             public void updatetop()
            {
                if (DateTime.Now.Minute > 5)
                {
                    isuptop = false;
                }
                if (DateTime.Now.Minute <= 5 && !isuptop)
                {
                    try
                    {
                        uptop();
                        isuptop = true;
                    }
                    catch
                    {
                    }
                }
            }
            
            public void up_firt()
            {
                if (open_firt)
                {
                    return;
                }
                open_firt = true;
                try
                {
                    uptop();
                    isuptop = true;
                    isupdatesub = true;
                    using (new ProduceBussiness())
                    {
                        isupdatesub = true;
                        xuat = "Update Sub và TOP Thanh Cong!";
                        xuatthongbao();
                    }
                }
                catch
                {
                }
            }
            
            private void xuatthongbao()
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(xuat);
                    Console.ResetColor();
                    xuat = "Chua co cap nhat!";
                }
                catch
                {
                }
            }
        }
    }
