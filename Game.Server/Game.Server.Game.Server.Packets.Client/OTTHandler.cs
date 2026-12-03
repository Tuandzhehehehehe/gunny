using System;
using System.Collections.Generic;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Server.GameObjects;
using Game.Server.Managers;
using Game.Server.Packets;
using Game.Server.Packets.Client;
using SqlDataProvider.Data;

namespace Game.Server.Game.Server.Packets.Client
{

	[PacketHandler(445, "Oẳn tù tì")]
	public class OTTHandler : IPacketHandler
	{
		public enum OTT
		{
			BAO,
			BUA,
			KEO
		}

		public enum RESULT
		{
			LOSE = -1,
			DRAW,
			WIN
		}

		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			int num = packet.ReadByte();
			GSPacketIn gSPacketIn = new GSPacketIn(445, client.Player.PlayerCharacter.ID);
			gSPacketIn.WriteByte((byte)num);
			int num2 = packet.ReadInt();
			int playerId = client.Player.PlayerId;
			if (playerId == num2)
			{
				return 0;
			}
            GamePlayer playerById = WorldMgr.GetPlayerById(num2);
			if (playerById == null)
			{
				client.Player.IsPlayingOTT = false;
				GSPacketIn gSPacketIn2 = new GSPacketIn(445, client.Player.PlayerCharacter.ID);
				gSPacketIn2.WriteByte(6);
				gSPacketIn2.WriteString("Đối thủ đã rời mạng");
				client.Player.Out.SendTCP(gSPacketIn2);
				return 0;
			}
			switch (num)
			{
				case 0:
					{
						if (playerById.IsPlayingOTT)
						{
							client.Player.SendMessage("Đối phương đang chơi với người khác");
							return 0;
						}
						if (client.Player.IsPlayingOTT)
						{
							client.Player.SendMessage("Bạn đang trong trận");
							return 0;
						}
						gSPacketIn.WriteInt(playerId);
						gSPacketIn.WriteInt(num2);
						bool flag2 = packet.ReadBoolean();
						gSPacketIn.WriteBoolean(flag2);
						if (!flag2)
						{
							gSPacketIn.WriteString("Đối thủ đã từ chối lời mời");
						}
						client.Player.Out.SendTCP(gSPacketIn);
						client.Player.IsPlayingOTT = flag2;
						playerById.IsPlayingOTT = flag2;
						break;
					}
				case 1:
					{
						bool flag = packet.ReadBoolean();
						gSPacketIn.WriteBoolean(flag);
						if (flag)
						{
							gSPacketIn.WriteInt(packet.ReadInt());
							playerById.Out.SendTCP(gSPacketIn);
							return 0;
						}
						int num4 = packet.ReadInt();
						int place = packet.ReadInt();
						ItemInfo itemInfo3 = null;
						switch (num4)
						{
							case 0:
								itemInfo3 = client.Player.GetItemAt(eBageType.EquipBag, place);
								break;
							case 1:
								itemInfo3 = client.Player.GetItemAt(eBageType.PropBag, place);
								break;
							case 21:
								itemInfo3 = client.Player.GetItemAt(eBageType.BeadBag, place);
								break;
						}
						if (itemInfo3 != null)
						{
							gSPacketIn.WriteInt(itemInfo3.StrengthenLevel);
							gSPacketIn.WriteInt(itemInfo3.AgilityCompose);
							gSPacketIn.WriteInt(itemInfo3.AttackCompose);
							gSPacketIn.WriteInt(itemInfo3.BagType);
							gSPacketIn.WriteInt(itemInfo3.Hole2);
							gSPacketIn.WriteInt(0);
							gSPacketIn.WriteInt(itemInfo3.Hole1);
							gSPacketIn.WriteString(itemInfo3.Color);
							gSPacketIn.WriteInt(itemInfo3.Count);
							gSPacketIn.WriteInt(itemInfo3.DefendCompose);
							gSPacketIn.WriteString(itemInfo3.goldBeginTime.ToString());
							gSPacketIn.WriteInt(itemInfo3.goldValidDate);
							gSPacketIn.WriteBoolean(itemInfo3.IsBinds);
							gSPacketIn.WriteBoolean(itemInfo3.IsGold);
							gSPacketIn.WriteBoolean(itemInfo3.IsJudge);
							gSPacketIn.WriteInt(itemInfo3.ItemID);
							gSPacketIn.WriteInt(itemInfo3.LuckCompose);
							gSPacketIn.WriteInt(itemInfo3.Place);
							gSPacketIn.WriteInt(itemInfo3.Template.TemplateID);
							gSPacketIn.WriteInt(itemInfo3.ValidDate);
						}
						break;
					}
				case 2:
					gSPacketIn.WriteBoolean(packet.ReadBoolean());
					break;
				case 3:
					{
						byte val2 = packet.ReadByte();
						gSPacketIn.WriteByte(val2);
						break;
					}
				case 4:
					gSPacketIn.WriteString("Đối thủ đã hủy thi đấu");
					client.Player.IsPlayingOTT = false;
					playerById.IsPlayingOTT = false;
					break;
				case 5:
					{
						int val3 = packet.ReadInt();
						gSPacketIn.WriteInt(val3);
						break;
					}
				case 6:
					{
						int myChoice = packet.ReadInt();
						int enemyChoice = packet.ReadInt();
						int num3 = CheckWinner(myChoice, enemyChoice);
						List<ItemInfo> list = new List<ItemInfo>();
						for (int i = 0; i < 5; i++)
						{
							if (!packet.ReadBoolean())
							{
								continue;
							}
							ItemTemplateInfo goods = ItemMgr.FindItemTemplate(packet.ReadInt());
							ItemInfo itemInfo = ItemInfo.CreateFromTemplate(goods, 1, 102);
							itemInfo.ValidDate = packet.ReadInt();
							itemInfo.StrengthenLevel = packet.ReadInt();
							itemInfo.IsBinds = packet.ReadBoolean();
							itemInfo.AttackCompose = packet.ReadInt();
							itemInfo.DefendCompose = packet.ReadInt();
							itemInfo.AgilityCompose = packet.ReadInt();
							itemInfo.LuckCompose = packet.ReadInt();
							itemInfo.Count = packet.ReadInt();
							int itemID = packet.ReadInt();
							if (num3 == 1)
							{
								ItemInfo itemByItemID = playerById.GetItemByItemID(itemID);
								if (itemByItemID != null)
								{
									playerById.RemoveItem(itemByItemID);
									list.Add(itemInfo);
								}
							}
						}
						List<ItemInfo> list2 = new List<ItemInfo>();
						for (int j = 0; j < 5; j++)
						{
							if (!packet.ReadBoolean())
							{
								continue;
							}
							int itemID2 = packet.ReadInt();
							if (num3 == -1)
							{
								ItemInfo itemByItemID2 = client.Player.GetItemByItemID(itemID2);
								if (itemByItemID2 != null)
								{
									ItemTemplateInfo goods2 = ItemMgr.FindItemTemplate(itemByItemID2.TemplateID);
									ItemInfo itemInfo2 = ItemInfo.CreateFromTemplate(goods2, 1, 102);
									itemInfo2.ValidDate = itemByItemID2.ValidDate;
									itemInfo2.StrengthenLevel = itemByItemID2.StrengthenLevel;
									itemInfo2.IsBinds = itemByItemID2.IsBinds;
									itemInfo2.AttackCompose = itemByItemID2.AttackCompose;
									itemInfo2.DefendCompose = itemByItemID2.DefendCompose;
									itemInfo2.AgilityCompose = itemByItemID2.AgilityCompose;
									itemInfo2.LuckCompose = itemByItemID2.LuckCompose;
									itemInfo2.Count = itemByItemID2.Count;
									list2.Add(itemInfo2);
									client.Player.RemoveItem(itemByItemID2);
								}
							}
						}
						GSPacketIn gSPacketIn3 = new GSPacketIn(445, client.Player.PlayerCharacter.ID);
						gSPacketIn3.WriteByte(6);
						gSPacketIn3.WriteString("Oẳn tù tì kết thúc");
						try
						{
							client.Player.IsPlayingOTT = false;
							playerById.IsPlayingOTT = false;
							int val = 0;
							switch (num3)
							{
								case -1:
									val = client.Player.PlayerCharacter.ID;
									break;
								case 1:
									val = num2;
									break;
							}
							gSPacketIn3.WriteInt(val);
							client.Player.Out.SendTCP(gSPacketIn3);
							playerById.Out.SendTCP(gSPacketIn3);
							switch (num3)
							{
								case 0:
									client.Player.SendMessage("Kết quả hòa, 2 bên đều không thiệt hại");
									playerById.SendMessage("Kết quả hòa, 2 bên đều không thiệt hại");
									return 0;
								case -1:
									playerById.SendMessage("Kết quả thắng, bạn đã nhận được toàn bộ vật phẩm cược");
									playerById.SendItemsToMail(list2, "Thắng oẳn tù tì", "Thắng oẳn tù tì", eMailType.BuyItem);
									client.Player.SendMessage("Kết quả thua, bạn đã mất vật phẩm cược");
									return 0;
								case 1:
									client.Player.SendItemsToMail(list, "Thắng oẳn tù tì", "Thắng oẳn tù tì", eMailType.BuyItem);
									client.Player.SendMessage("Kết quả thắng, bạn đã nhận được toàn bộ vật phẩm cược");
									playerById.SendMessage("Kết quả thua, bạn đã mất vật phẩm cược");
									return 0;
								default:
									return 0;
							}
						}
						catch (Exception)
						{
							client.Player.IsPlayingOTT = false;
							playerById.IsPlayingOTT = false;
						}
						return 0;
					}
				default:
					return 0;
			}
			try
			{
				playerById.Out.SendTCP(gSPacketIn);
			}
			catch
			{
				GSPacketIn gSPacketIn4 = new GSPacketIn(445, client.Player.PlayerCharacter.ID);
				gSPacketIn4.WriteByte(6);
				gSPacketIn4.WriteString("Đối thủ đã rời mạng");
				client.Player.Out.SendTCP(gSPacketIn4);
				client.Player.IsPlayingOTT = false;
			}
			return 0;
		}

		private static int CheckWinner(int myChoice, int enemyChoice)
		{
			if (myChoice == enemyChoice)
			{
				return 0;
			}
			if (myChoice == 0)
			{
				switch (enemyChoice)
				{
					case 1:
						return 1;
					case 2:
						return -1;
				}
			}
			if (myChoice == 1)
			{
				switch (enemyChoice)
				{
					case 2:
						return 1;
					case 0:
						return -1;
				}
			}
			if (myChoice == 2)
			{
				switch (enemyChoice)
				{
					case 0:
						return 1;
					case 1:
						return -1;
				}
			}
			return 0;
		}
	}
}
