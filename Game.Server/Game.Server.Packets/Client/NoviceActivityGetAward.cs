using System;
using System.Collections.Generic;
using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Server.GameObjects;
using Game.Server.Managers;
using SqlDataProvider.Data;

namespace Game.Server.Packets.Client
{
    [PacketHandler(258, "Novice Activity")]
    public class NoviceActivityGetAward : IPacketHandler
    {
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            int num = packet.ReadInt();
            int num2 = packet.ReadInt();
            if (DateTime.Compare(client.Player.LastOpenCard.AddSeconds(1.5), DateTime.Now) > 0)
            {
                return 0;
            }
            bool isPlus = false;
            string translateId = "Nhâ\u0323n qua\u0300 tư\u0300 sư\u0323 kiê\u0323n tha\u0300nh công!";
            ProduceBussiness produceBussiness = new ProduceBussiness();
            EventRewardProcessInfo eventProcess = client.Player.Extra.GetEventProcess(num);
           // if (eventProcess.AwardRev == null)
           // {
           //     eventProcess.AwardRev = new List<string>();
         //   }
            List<ItemInfo> list = new List<ItemInfo>();
            int num3 = ((num2 == 1) ? 1 : (eventProcess.AwardGot * 2 + 1));
            switch (num3)
            {
                case 3:
                    num2 = 2;
                    break;
                case 1:
                    num2 = 1;
                    break;
                case 15:
                    num2 = 4;
                    break;
                case 7:
                    num2 = 3;
                    break;
                case 63:
                    num2 = 6;
                    break;
                case 31:
                    num2 = 5;
                    break;
                case 511:
                    num2 = 9;
                    break;
                case 255:
                    num2 = 8;
                    break;
                case 127:
                    num2 = 7;
                    break;
            }
           // if (eventProcess.AwardRev.Contains("|" + num2 + "|"))
            //{
            //    return 0;
           // }
          //  eventProcess.AwardRev.Add("|" + num2 + "|");
            EventRewardInfo[] eventRewardInfoByType = produceBussiness.GetEventRewardInfoByType(num, num2);
            EventRewardGoodsInfo[] eventRewardGoodsByType = produceBussiness.GetEventRewardGoodsByType(num, num2);
            EventRewardGoodsInfo[] array = eventRewardGoodsByType;
            EventRewardGoodsInfo[] array2 = array;
            foreach (EventRewardGoodsInfo eventRewardGoodsInfo in array2)
            {
                ItemInfo itemInfo = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(eventRewardGoodsInfo.TemplateId), 1, 104);
                itemInfo.StrengthenLevel = eventRewardGoodsInfo.StrengthLevel;
                itemInfo.AttackCompose = eventRewardGoodsInfo.AttackCompose;
                itemInfo.DefendCompose = eventRewardGoodsInfo.DefendCompose;
                itemInfo.AgilityCompose = eventRewardGoodsInfo.AgilityCompose;
                itemInfo.LuckCompose = eventRewardGoodsInfo.LuckCompose;
                itemInfo.IsBinds = eventRewardGoodsInfo.IsBind;
                itemInfo.Count = eventRewardGoodsInfo.Count;
                itemInfo.ValidDate = eventRewardGoodsInfo.ValidDate;
                list.Add(itemInfo);
            }
            string noviceActivityName = client.Player.Extra.GetNoviceActivityName((NoviceActiveType)num);
            EventRewardInfo[] array3 = eventRewardInfoByType;
            EventRewardInfo[] array4 = array3;
            EventRewardInfo[] array5 = array4;
            foreach (EventRewardInfo eventRewardInfo in array5)
            {
                if (num3 != 999)
                {
                    client.Player.Extra.UpdateEventCondition(num, eventRewardInfo.Condition, isPlus, num3);
                    client.Player.SendItemsToMail(list, "Đây la\u0300 thư gư\u0309i tư\u0323 đô\u0323ng tư\u0300 qua\u0300 mơ\u0309 server! vui lo\u0300ng không reply.", LanguageMgr.GetTranslation("Tại Event >> Quà Phúc Lợi"), eMailType.Manage);
                }
            }
            SendSystemNotice("Chúc mừng [" + client.Player.PlayerCharacter.NickName + "] vừa nhận thưởng <" + noviceActivityName + "> tại >> Event >> Phúc Lợi.");
            client.Player.Out.SendMessage(eMessageType.GM_NOTICE, LanguageMgr.GetTranslation(translateId));
            client.Player.LastOpenCard = DateTime.Now;
            return 1;
        }

        public static void SendSystemNotice(string msg)
        {
            GSPacketIn gSPacketIn = new GSPacketIn(10);
            gSPacketIn.WriteInt(0);
            gSPacketIn.WriteString(msg);
            GamePlayer[] allPlayers = WorldMgr.GetAllPlayers();
            GamePlayer[] array = allPlayers;
            foreach (GamePlayer gamePlayer in array)
            {
                gamePlayer.Out.SendTCP(gSPacketIn);
            }
        }
    }
}