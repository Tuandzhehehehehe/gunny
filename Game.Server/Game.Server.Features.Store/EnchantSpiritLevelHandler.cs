using System.Collections.Generic;
using Game.Base.Packets;
using Game.Server.Packets.Client;
using SqlDataProvider.Data;

namespace Game.Server.Features.Store
{

	[PacketHandler(637, "Phụ ma - Đúc hồn")]
	public class EnchantSpiritLevelHandler : IPacketHandler
	{
		public class EnchantSpririt
		{
			public int ItemTempId1 = 11166;

			public int ItemTempId2 = 12214;

			public int Grades { get; set; }

			public int Data { get; set; }

			public int Param1 { get; set; }

			public int Param2 { get; set; }
		}

		public static Dictionary<int, EnchantSpririt> data = new Dictionary<int, EnchantSpririt>
	{
		{
			0,
			new EnchantSpririt
			{
				Grades = 0,
				Data = 0,
				Param1 = 0,
				Param2 = 0
			}
		},
		{
			1,
			new EnchantSpririt
			{
				Grades = 1,
				Data = 10,
				Param1 = 120,
				Param2 = 0
			}
		},
		{
			2,
			new EnchantSpririt
			{
				Grades = 2,
				Data = 20,
				Param1 = 200,
				Param2 = 0
			}
		},
		{
			3,
			new EnchantSpririt
			{
				Grades = 3,
				Data = 30,
				Param1 = 280,
				Param2 = 0
			}
		},
		{
			4,
			new EnchantSpririt
			{
				Grades = 4,
				Data = 40,
				Param1 = 360,
				Param2 = 0
			}
		},
		{
			5,
			new EnchantSpririt
			{
				Grades = 5,
				Data = 50,
				Param1 = 440,
				Param2 = 0
			}
		},
		{
			6,
			new EnchantSpririt
			{
				Grades = 6,
				Data = 70,
				Param1 = 530,
				Param2 = 75
			}
		},
		{
			7,
			new EnchantSpririt
			{
				Grades = 7,
				Data = 90,
				Param1 = 610,
				Param2 = 135
			}
		},
		{
			8,
			new EnchantSpririt
			{
				Grades = 8,
				Data = 110,
				Param1 = 690,
				Param2 = 210
			}
		},
		{
			9,
			new EnchantSpririt
			{
				Grades = 9,
				Data = 130,
				Param1 = 770,
				Param2 = 310
			}
		},
		{
			10,
			new EnchantSpririt
			{
				Grades = 10,
				Data = 150,
				Param1 = 850,
				Param2 = 445
			}
		},
		{
			11,
			new EnchantSpririt
			{
				Grades = 11,
				Data = 180,
				Param1 = 940,
				Param2 = 610
			}
		},
		{
			12,
			new EnchantSpririt
			{
				Grades = 12,
				Data = 210,
				Param1 = 1020,
				Param2 = 825
			}
		},
		{
			13,
			new EnchantSpririt
			{
				Grades = 13,
				Data = 240,
				Param1 = 1100,
				Param2 = 1090
			}
		},
		{
			14,
			new EnchantSpririt
			{
				Grades = 14,
				Data = 270,
				Param1 = 1180,
				Param2 = 1410
			}
		},
		{
			15,
			new EnchantSpririt
			{
				Grades = 15,
				Data = 300,
				Param1 = 1270,
				Param2 = 1795
			}
		},
		{
			16,
			new EnchantSpririt
			{
				Grades = 16,
				Data = 340,
				Param1 = 1350,
				Param2 = 2250
			}
		},
		{
			17,
			new EnchantSpririt
			{
				Grades = 17,
				Data = 380,
				Param1 = 1430,
				Param2 = 2780
			}
		},
		{
			18,
			new EnchantSpririt
			{
				Grades = 18,
				Data = 420,
				Param1 = 1510,
				Param2 = 3390
			}
		},
		{
			19,
			new EnchantSpririt
			{
				Grades = 19,
				Data = 460,
				Param1 = 1600,
				Param2 = 4095
			}
		},
		{
			20,
			new EnchantSpririt
			{
				Grades = 20,
				Data = 500,
				Param1 = 1680,
				Param2 = 4890
			}
		}
	};

		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			ItemInfo itemAt = client.Player.StoreBag.GetItemAt(1);
			if (itemAt.EnchantLevel == 0)
			{
				client.Player.SendMessage("Trang bị chưa phụ ma không thể đúc hồn");
				return 0;
			}
			if (itemAt.EnchantSpiritLevel >= 20)
			{
				client.Player.SendMessage("Đúc hồn đã đạt cấp tối đa");
				return 0;
			}
			EnchantSpririt enchantSpririt = data[itemAt.EnchantSpiritLevel + 1];
			int itemCount = client.Player.PropBag.GetItemCount(enchantSpririt.ItemTempId1);
			int itemCount2 = client.Player.PropBag.GetItemCount(enchantSpririt.ItemTempId2);
			if ((itemCount < enchantSpririt.Param1 || itemCount2 < enchantSpririt.Param2) && enchantSpririt.Param2 > 0)
			{
				client.Player.SendMessage("Không đủ nguyên liệu đúc hồn");
				return 0;
			}
			client.Player.PropBag.RemoveTemplate(enchantSpririt.ItemTempId1, enchantSpririt.Param1);
			if (enchantSpririt.Param2 > 0)
			{
				client.Player.PropBag.RemoveTemplate(enchantSpririt.ItemTempId2, enchantSpririt.Param2);
			}
			itemAt.EnchantSpiritLevel++;
			client.Player.StoreBag.UpdateItem(itemAt);
			client.Player.SendMessage("Đúc hồn thành công");
			return 0;
		}
	}
}
