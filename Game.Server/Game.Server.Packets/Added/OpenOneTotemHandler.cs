using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Server.GMActives;
using SqlDataProvider.Data;
using Game.Server.Managers;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace Game.Server.Packets.Client
{
    [PacketHandler(136, "场景用户离开")]
    public class OpenOneTotemHandler : IPacketHandler
    {
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            //client.Out.SendMessage(eMessageType.Normal, "Tính năng bị khóa!");
            //return 0;
            if (client.Player.PlayerCharacter.Grade < 1)
            {
                client.Out.SendMessage(eMessageType.Normal, LanguageMgr.GetTranslation("OpenOneTotemHandler.Msg1"));
                return 0;
            }

            if ((client.Player.PlayerCharacter.HasBagPassword && client.Player.PlayerCharacter.IsLocked))
            {
                client.Out.SendMessage(eMessageType.Normal, LanguageMgr.GetTranslation("Bag.Locked"));
                return 1;
            }

            int id = client.Player.PlayerCharacter.totemId + 1;
            if (id <= 10000)
            {
                id = 10001;
            }

            if (id > TotemMgr.MaxTotem())
            {
                client.Out.SendMessage(eMessageType.Normal, LanguageMgr.GetTranslation("OpenOneTotemHandler.Maxlevel"));
                client.Player.Out.SendPlayerRefreshTotem(client.Player.PlayerCharacter);
                return 1;
            }

            TotemInfo info = TotemMgr.FindTotemInfo(id);
            if (info == null)
            {
                client.Out.SendMessage(eMessageType.Normal,
                    LanguageMgr.GetTranslation("OpenOneTotemHandler.ErrorData"));
                client.Player.Out.SendPlayerRefreshTotem(client.Player.PlayerCharacter);
                return 1;
            }
            int TotemSign = client.Player.PropBag.GetItemCount(0, 30000);

            int needMoney = info.ConsumeExp;
            int needHonor = info.ConsumeHonor;
            int itemCount = client.Player.GetItemCount(201084);
            if (itemCount >= needMoney)
            {
                client.Player.RemoveTemplate(201084, needMoney);
            }
            else
            {
                client.Player.MoneyDirect(needMoney - itemCount, false);
            }

            if (client.Player.PlayerCharacter.myHonor >= needHonor)
            {
                client.Player.AddTotem(id);
                client.Player.RemovemyHonor(needHonor);
                client.Player.PropBag.RemoveTemplate(30000, TotemSign);
                client.Player.Out.SendPlayerRefreshTotem(client.Player.PlayerCharacter);
                client.Player.EquipBag.UpdatePlayerProperties();
                int nowlevel = (id - 10000) / 7;
                GmActivityMgr.OnTotemUp(client.Player, nowlevel);
            }
            else
            {
                client.Out.SendMessage(eMessageType.Normal, LanguageMgr.GetTranslation("Tinh Hoa Vinh Dự hoặc Xu không đủ"));
            }


            return 0;
        }
    }
}