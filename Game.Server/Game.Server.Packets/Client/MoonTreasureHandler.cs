using System;
using System.Collections.Generic;
using System.Linq;
using Bussiness;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Server.Managers;
using SqlDataProvider.Data;

namespace Game.Server.Packets.Client

{
    [PacketHandler(743, "Quoc")]
    public class MoonLightTreasureHandler : IPacketHandler
    {
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            int num = packet.ReadByte();
            Console.WriteLine("type:{0}", num);
            GSPacketIn gSPacketIn = new GSPacketIn(743);
            switch (num)
            {
                case 1:
                    client.Player.Out.SendOpenMoonLight(client.Player, 1);
                    break;
                case 2:
                    client.Player.Out.SendMoonLightPlayerInfo(client.Player);
                    break;
                case 3:
                    {
                        if (DateTime.Now < Convert.ToDateTime(GameProperties.MoonLightBoxOpenTime) || DateTime.Now >= Convert.ToDateTime(GameProperties.MoonLightBoxEndTime))
                        {
                            client.Player.SendMessage("Sự kiện hộp ánh trăng đã kết thúc!");
                            return 0;
                        }
                        int num9 = packet.ReadInt();
                        if (client.Player.Actives.Info.KeyCount - num9 < 0)
                        {
                            client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, "Bạn không đủ Chìa khóa");
                            return 0;
                        }
                        client.Player.Actives.Info.KeyCount -= num9;
                        client.Player.Actives.Info.OpenCount += num9;
                        client.Player.Actives.Info.MoonScore += num9;
                        gSPacketIn.WriteByte(3);
                        gSPacketIn.WriteInt(client.Player.Actives.Info.OpenCount);
                        gSPacketIn.WriteInt(client.Player.Actives.Info.KeyCount);
                        gSPacketIn.WriteInt(num9);
                        Dictionary<int, int> dictionary = new Dictionary<int, int>();
                        for (int j = 0; j < num9; j++)
                        {
                            List<MoonLightBoxAwardInfo> list3 = new List<MoonLightBoxAwardInfo>();
                            if (AwardMgr.CreateMoonLightItem(list3, client.Player.Actives.Info.OpenCount))
                            {
                                if (list3.Count <= 0)
                                {
                                    continue;
                                }
                                MoonLightBoxAwardInfo moonLightBoxAwardInfo = list3[0];
                                if (moonLightBoxAwardInfo.ItemId == -6100)
                                {
                                    client.Player.Actives.Info.ChipCount += moonLightBoxAwardInfo.Number;
                                }
                                else
                                {
                                    if (client.Player.Actives.GetMoonBoxItemByID(moonLightBoxAwardInfo.ItemId) != null)
                                    {
                                        client.Player.Actives.AddMoonBoxItemCountByID(moonLightBoxAwardInfo.ItemId, moonLightBoxAwardInfo.Number);
                                    }
                                    else
                                    {
                                        UserMoonLightBoxInfo userMoonLightBoxInfo = client.Player.Actives.CreateMoonBoxItem(moonLightBoxAwardInfo.ItemId, moonLightBoxAwardInfo.Number);
                                        if (userMoonLightBoxInfo != null)
                                        {
                                            client.Player.Actives.AddMoonBoxToBag(userMoonLightBoxInfo);
                                        }
                                    }
                                }
                                if (dictionary.ContainsKey(moonLightBoxAwardInfo.ItemId))
                                {
                                    dictionary[moonLightBoxAwardInfo.ItemId] += moonLightBoxAwardInfo.Number;
                                }
                                else
                                {
                                    dictionary.Add(moonLightBoxAwardInfo.ItemId, moonLightBoxAwardInfo.Number);
                                }
                                if (moonLightBoxAwardInfo.IsTips == 1)
                                {
                                    ItemTemplateInfo goods = ItemMgr.FindItemTemplate(moonLightBoxAwardInfo.ItemId);
                                    ItemInfo itemInfo3 = ItemInfo.CreateFromTemplate(goods, moonLightBoxAwardInfo.Number, 103);
                                    itemInfo3.IsTips = true;
                                    client.Player.SendItemNotice(itemInfo3, null, 2, 1);
                                }
                                continue;
                            }
                            return 0;
                        }
                        gSPacketIn.WriteInt(dictionary.Count);
                        foreach (KeyValuePair<int, int> item in dictionary)
                        {
                            gSPacketIn.WriteInt(item.Key);
                            gSPacketIn.WriteInt(item.Value);
                        }
                        client.Player.SendTCP(gSPacketIn);
                        break;
                    }

                case 4: //this.sendMoonlightBuyKey(client, packet); break;
                    {
                        bool flag = packet.ReadBoolean();
                        int num11 = packet.ReadInt();
                        int num12 = packet.ReadInt();
                        if (DateTime.Now < Convert.ToDateTime(GameProperties.MoonLightBoxOpenTime) || DateTime.Now >= Convert.ToDateTime(GameProperties.MoonLightBoxEndTime))
                        {
                            client.Player.SendMessage("Sự kiện hộp ánh trăng đã kết thúc!");
                            return 0;
                        }
                        int num13 = 200;
                        for (int num14 = 0; num14 < GameProperties.MoonlightBoxPrice.Split('|').Length; num14++)
                        {
                            if (num11 == Convert.ToInt32(GameProperties.MoonlightBoxPrice.Split('|')[num14].Split(',')[0]))
                            {
                                num13 = Convert.ToInt32(GameProperties.MoonlightBoxPrice.Split('|')[num14].Split(',')[1]);
                            }
                        }
                        if (flag)
                        {
                            if (client.Player.Actives.Info.LimitCount > 0)
                            {
                                if (client.Player.Actives.Info.LimitCount >= num11 * num12)
                                {
                                    if (client.Player.RemoveMoney(num13 * num12) > 0)
                                    {
                                        client.Player.Actives.Info.KeyCount += num11 * num12;
                                        client.Player.Actives.Info.LimitCount -= num11 * num12;
                                        client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, "Mua thành công bằng xu khóa nhưng đã chuyển thành xu");
                                    }
                                    else
                                    {
                                    }
                                }
                                else
                                {
                                    client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, "Bạn không đủ xu để mua");
                                }
                            }
                            else
                            {
                                client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, "Bạn không đủ xu để mua");
                            }
                        }
                        else if (client.Player.RemoveMoney(num13 * num12) > 0)
                        {
                            client.Player.Actives.Info.KeyCount += num11 * num12;
                            client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, "Mua thành công");
                        }
                        else
                        {
                            client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, "Bạn không đủ xu để mua");
                        }
                        gSPacketIn.WriteByte(4);
                        gSPacketIn.WriteInt(client.Player.Actives.Info.KeyCount);
                        gSPacketIn.WriteInt(0);
                        client.Player.SendTCP(gSPacketIn);
                        break;
                    }
                case 5:
                    {
                        int num6 = packet.ReadInt();
                        if (DateTime.Now < Convert.ToDateTime(GameProperties.MoonLightBoxOpenTime) || DateTime.Now >= Convert.ToDateTime(GameProperties.MoonLightBoxEndTime))
                        {
                            client.Player.SendMessage("Sự kiện hộp ánh trăng đã kết thúc!");
                            return 0;
                        }
                        string moonlightBoxRewardsTemplate = GameProperties.MoonlightBoxRewardsTemplate;
                        if (client.Player.Actives.Info.OpenCount < num6)
                        {
                            client.Player.SendMessage("Chưa đủ điều kiện!");
                            return 0;
                        }
                        if (moonlightBoxRewardsTemplate == null)
                        {
                            client.Player.SendMessage("Đã có lỗi xảy ra!");
                            return 0;
                        }
                        if (moonlightBoxRewardsTemplate.Split('|').Length == 0)
                        {
                            client.Player.SendMessage(LanguageMgr.GetTranslation("Lỗi game, báo lại cho Admin nhé!"));
                            return 0;
                        }
                        for (int num7 = 0; num7 < moonlightBoxRewardsTemplate.Split('|').Length; num7++)
                        {
                            if (Convert.ToInt32(moonlightBoxRewardsTemplate.Split('|')[num7].Split(',')[0]) == num6)
                            {
                                ActiveSystemInfo info = client.Player.Actives.Info;
                                info.RewardState = info.RewardState + "," + Convert.ToInt32(moonlightBoxRewardsTemplate.Split('|')[num7].Split(',')[0]);
                                List<ItemInfo> list2 = new List<ItemInfo>();
                                ItemInfo itemInfo2 = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(Convert.ToInt32(moonlightBoxRewardsTemplate.Split('|')[num7].Split(',')[1])), Convert.ToInt32(moonlightBoxRewardsTemplate.Split('|')[num7].Split(',')[3]), 103);
                                itemInfo2.IsBinds = true;
                                itemInfo2.RemoveType = 120;
                                list2.Add(itemInfo2);
                                if (list2.Count > 0 && client.Player.SendItemsToMail(list2, "Quà tích lũy Rương Ánh Trăng", "Quà Rương Ánh Trăng", eMailType.OpenUpArk))
                                {
                                    //client.Player.Out.SendMessage(eMessageType.GM_NOTICE, "Nhận quà thành công, đã gửi quà về thư");
                                    client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                                }
                            }
                        }
                        //client.Player.SendMessage(LanguageMgr.GetTranslation("MoonLightTreasureHandler.GetAwardSucess"));
                        client.Player.Out.SendMessage(eMessageType.GM_NOTICE, "Nhận quà thành công, đã gửi quà về thư");
                        string rewardState = client.Player.Actives.Info.RewardState;
                        gSPacketIn.WriteByte(5);
                        gSPacketIn.WriteInt((rewardState != null) ? rewardState.Split(',').Length : 0);
                        for (int num8 = 0; num8 < rewardState.Split(',').Length; num8++)
                        {
                            gSPacketIn.WriteInt(Convert.ToInt32(rewardState.Split(',')[num8]));
                        }
                        client.Player.SendTCP(gSPacketIn);
                        break;
                    }
                case 6:
                    {
                        gSPacketIn.WriteByte(6);
                        List<ActiveSystemInfo> list4 = WorldMgr.m_moonRank.Values.ToList();
                        gSPacketIn.WriteInt(list4.Count);
                        int num10 = 1;
                        int val = 1;
                        foreach (ActiveSystemInfo item2 in list4)
                        {
                            gSPacketIn.WriteInt(num10);
                            gSPacketIn.WriteInt(item2.MoonScore);
                            gSPacketIn.WriteString(item2.NickName);
                            gSPacketIn.WriteString("DDTankGunny");
                            using (PlayerBussiness playerBussiness = new PlayerBussiness())
                            {
                                PlayerInfo userSingleByUserID = playerBussiness.GetUserSingleByUserID(item2.UserID);
                                if (userSingleByUserID != null)
                                {
                                    gSPacketIn.WriteString(userSingleByUserID.Style);
                                    gSPacketIn.WriteBoolean(userSingleByUserID.Sex);
                                }
                            }
                            if (client.Player.PlayerCharacter.ID == item2.UserID)
                            {
                                val = num10;
                            }
                            num10++;
                        }
                        gSPacketIn.WriteInt(client.Player.Actives.Info.MoonScore);
                        gSPacketIn.WriteInt(val);
                        client.Player.SendTCP(gSPacketIn);
                        break;
                    }
                case 7:
                    {
                        int num2 = packet.ReadInt();
                        int num3 = packet.ReadInt();
                        List<ItemInfo> list = new List<ItemInfo>();
                        string text = "";
                        int chip = 0;
                        if (DateTime.Now < Convert.ToDateTime(GameProperties.MoonLightBoxOpenTime) || DateTime.Now >= Convert.ToDateTime(GameProperties.MoonLightBoxEndTime))
                        {
                            client.Player.SendMessage("Sự kiện hộp ánh trăng đã kết thúc!");
                            return 0;
                        }
                        for (int i = 0; i < num3; i++)
                        {
                            int num4 = packet.ReadInt();
                            int num5 = packet.ReadInt();
                            MoonLightBoxAwardInfo moonLightAwardByID = AwardMgr.GetMoonLightAwardByID(num4);
                            if (moonLightAwardByID != null)
                            {
                                client.Player.Actives.RemoveMoonBoxItemCountByID(num4, num5);
                                ItemInfo itemInfo = null;
                                if (num2 == 1)
                                {
                                    itemInfo = ItemInfo.CreateFromTemplate(ItemMgr.FindItemTemplate(num4), num5, 103);
                                }
                                else
                                {
                                    client.Player.Actives.Info.ChipCount += num5 * moonLightAwardByID.ConvertNum;
                                    text = "Tải chế thành công";
                                }
                                if (itemInfo != null)
                                {
                                    list.Add(itemInfo);
                                }
                                continue;
                            }
                            client.Player.SendMessage("Lỗi game, báo cho admin nhe!");
                            return 0;
                        }

                        if (list.Count > 0 && client.Player.SendItemsToMail(list, "Rương Ánh Trăng", "Phần thưởng từ Rương Ánh Trăng", eMailType.OpenUpArk))
                        {
                            client.Player.Out.SendMailResponse(client.Player.PlayerCharacter.ID, eMailRespose.Receiver);
                        }
                        if (chip > 0 )
                        {
                            client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, $"Tái chế thành công, bạn nhận được {chip} đá ánh trăng");
                        }
                        if (chip == 0)
                        {
                            client.Out.SendMessage(eMessageType.BIGBUGLE_NOTICE, $"Lấy đồ thành công, hãy kiểm tra hòm thư nhé");
                        }
                        client.Player.Out.SendMoonLightBagInfo(client.Player);
                        break;
                    }
                case 8:
                    client.Player.Out.SendMoonLightBagInfo(client.Player);
                    break;
            }
            return 1;
        }

    }


    }
