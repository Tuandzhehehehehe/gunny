using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading;
using Bussiness;
using Bussiness.Managers;
using Game.Server.GameObjects;
using log4net;
using SqlDataProvider.Data;

namespace Game.Server.Managers
{
    public class ActiveSystemMgr
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static Dictionary<int, ActiveSystemInfo> m_activeSystem = new Dictionary<int, ActiveSystemInfo>();
        private static Dictionary<int, ActivitySystemItemInfo> m_activySystemItem = new Dictionary<int, ActivitySystemItemInfo>();
        private static Random rand;
        private static bool m_sendOpenToClient;
        private static bool m_sendCloseToClient;
        private static int m_periodType;
        private static int m_reduceToemUpGrace;
        private static bool m_IsReset;
        private static bool m_IsSendAward;
        private static int m_boatCompleteExp;
        protected static Timer m_scanRank;
        protected static Timer m_statusScanTimer;
        protected static Timer m_lanternriddlesScanTimer;
        public static int ReduceToemUpGrace => m_reduceToemUpGrace;
        public static List<HappyRechargeReward> HappyRechargeRewards
        {
            get;
            set;
        }

        public static List<HappyRechargeTicketReward> HappyTicketRewards { get; set; }

        public static bool Init()
        {
            bool result;
            try
            {
                rand = new Random();
                m_sendOpenToClient = true;
                m_sendCloseToClient = true;
                using (ProduceBussiness pb = new ProduceBussiness())
                {
                    HappyTicketRewards = pb.GetRewardHappyTicket();
                    HappyRechargeRewards = pb.HappyRechargeReward();
                }
                result = true;
            }
            catch (Exception ex)
            {
                if (log.IsErrorEnabled)
                    log.Error("ActiveSystemMgr", ex);
                result = false;
            }
            return result;
        }

        public static void Setup()
        {
            try
            {
                m_periodType = 1;
                m_boatCompleteExp = 0;
                m_reduceToemUpGrace = 0;
                CommunalActiveInfo communalActiveInfo = CommunalActiveMgr.FindCommunalActive(1);
                if (communalActiveInfo != null)
                {
                    m_IsSendAward = communalActiveInfo.IsSendAward;
                    m_IsReset = communalActiveInfo.IsReset;
                }
                else
                {
                    m_IsSendAward = true;
                    m_IsReset = true;
                }
                CheckPeriod();
                BeginTimer();
            }
            catch (Exception exception)
            {
                if (log.IsErrorEnabled)
                {
                    log.Error("ActiveSystemMgr Setup", exception);
                }
            }
        }

        public static void CheckPeriod()
        {
        }

        public static void BeginTimer()
        {
            int num = 1800000;
            if (m_scanRank == null)
            {
                m_scanRank = new Timer(TimeCheck, null, num, num);
            }
            else
            {
                m_scanRank.Change(num, num);
            }
            int num2 = 60000;
            if (m_statusScanTimer == null)
            {
                m_statusScanTimer = new Timer(StatusScan, null, num2, num2);
            }
            else
            {
                m_statusScanTimer.Change(num2, num2);
            }
            int num3 = 60000;
            if (m_lanternriddlesScanTimer == null)
            {
                m_lanternriddlesScanTimer = new Timer(LanternriddlesScan, null, num3, num3);
            }
            else
            {
                m_lanternriddlesScanTimer.Change(num3, num3);
            }
        }
        protected static void LanternriddlesScan(object sender)
        {
        }
        protected static void StatusScan(object sender)
        {
            try
            {
                log.Info("Begin ActiveSystem CheckPeriod....");
                int tickCount = Environment.TickCount;
                ThreadPriority priority = Thread.CurrentThread.Priority;
                Thread.CurrentThread.Priority = ThreadPriority.Lowest;
                CheckPeriod();
                Thread.CurrentThread.Priority = priority;
                int num = Environment.TickCount - tickCount;
                log.Info("End ActiveSystem CheckPeriod....");
            }
            catch (Exception exception)
            {
                log.Error("StatusScan ", exception);
            }
        }
        protected static void TimeCheck(object sender)
        {
            try
            {
                log.Info("Begin ActiveSystem TimeCheck....");
                int tickCount = Environment.TickCount;
                ThreadPriority priority = Thread.CurrentThread.Priority;
                Thread.CurrentThread.Priority = ThreadPriority.Lowest;
                LoadSystermInfo();
                Thread.CurrentThread.Priority = priority;
                int num = Environment.TickCount - tickCount;
                log.Info("End ActiveSystem TimeCheck....");
            }
            catch (Exception exception)
            {
                log.Error("StatusScan ", exception);
            }
        }
        private static bool LoadSystermInfo()
        {
            try
            {
                m_activeSystem = new Dictionary<int, ActiveSystemInfo>();
                m_activySystemItem = new Dictionary<int, ActivitySystemItemInfo>();
                long num = 0L;
                using ProduceBussiness produceBussiness = new ProduceBussiness();
                ActiveSystemInfo[] allActiveSystemData = produceBussiness.GetAllActiveSystemData();
                foreach (ActiveSystemInfo activeSystemInfo in allActiveSystemData)
                {
                    if (!m_activeSystem.ContainsKey(activeSystemInfo.UserID))
                    {
                        num += activeSystemInfo.totalScore;
                        m_activeSystem.Add(activeSystemInfo.UserID, activeSystemInfo);
                    }
                }
                ActivitySystemItemInfo[] allActivitySystemItem = produceBussiness.GetAllActivitySystemItem();
                foreach (ActivitySystemItemInfo activitySystemItemInfo in allActivitySystemItem)
                {
                    if (!m_activySystemItem.ContainsKey(activitySystemItemInfo.ID))
                    {
                        m_activySystemItem.Add(activitySystemItemInfo.ID, activitySystemItemInfo);
                    }
                }
                if (num > int.MaxValue)
                {
                    num = 2147483647L;
                }
                UpdateBoatExpFromDB((int)num);
                return true;
            }
            catch (Exception exception)
            {
                if (log.IsErrorEnabled)
                {
                    log.Error("ActiveSystemMgr", exception);
                }
            }
            return false;
        }
        public static void UpdateBoatExpFromDB(int exp)
        {
            m_boatCompleteExp = 0;
            m_boatCompleteExp += exp;
        }


        public static List<ItemInfo> GetPyramidAward(int layer)
        {
            List<ItemInfo> infos = new List<ItemInfo>();
            List<ActivitySystemItemInfo> filtInfos = new List<ActivitySystemItemInfo>();
            List<ActivitySystemItemInfo> unFiltInfos = ActiveMgr.GetActivitySystemItemByLayer(layer);
            int dropItemCount = 1;
            int maxRound = ThreadSafeRandom.NextStatic(unFiltInfos.Select(s => s.Probability).Max());
            List<ActivitySystemItemInfo> roundInfos = unFiltInfos.Where(s => s.Probability >= maxRound).ToList();
            int maxItems = roundInfos.Count();
            if (maxItems > 0)
            {
                dropItemCount = dropItemCount > maxItems ? maxItems : dropItemCount;
                int[] randomArray = GetRandomUnrepeatArray(0, maxItems - 1, dropItemCount);
                foreach (int i in randomArray)
                {
                    ActivitySystemItemInfo item = roundInfos[i];
                    filtInfos.Add(item);
                }
            }

            foreach (ActivitySystemItemInfo info in filtInfos)
            {
                ItemInfo item = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(info.TemplateID), info.Count, (int)eItemAddType.Buy);
                item.TemplateID = info.TemplateID;
                item.IsBinds = info.IsBind;
                item.ValidDate = info.ValidDate;
                item.Count = info.Count;
                item.StrengthenLevel = info.StrengthLevel;
                item.AttackCompose = 0;
                item.DefendCompose = 0;
                item.AgilityCompose = 0;
                item.LuckCompose = 0;
                infos.Add(item);
            }

            return infos;
        }

        public static int[] GetRandomUnrepeatArray(int minValue, int maxValue, int count)
        {
            int j;
            int[] resultRound = new int[count];
            for (j = 0; j < count; j++)
            {
                int i = rand.Next(minValue, maxValue + 1);
                int num = 0;
                for (int k = 0; k < j; k++)
                {
                    if (resultRound[k] == i)
                    {
                        num = num + 1;
                    }
                }

                if (num == 0)
                {
                    resultRound[j] = i;
                }
                else
                {
                    j = j - 1;
                }
            }

            return resultRound;
        }
    }
}