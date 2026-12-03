using System.Collections.Generic;
using System.Linq;
using Game.Base.Packets;
using Game.Server.Packets.Client;
using SqlDataProvider.Data;

namespace Game.Server.Features.Store
{

	[PacketHandler(280, "Phụ ma")]
	public class EnchantHandler : IPacketHandler
	{
		public static Dictionary<int, int[]> data = new Dictionary<int, int[]>
	{
		{
			1,
			new int[5] { 1000, 15, 15, 15, 15 }
		},
		{
			2,
			new int[5] { 2100, 22, 22, 22, 22 }
		},
		{
			3,
			new int[5] { 3300, 30, 30, 30, 30 }
		},
		{
			4,
			new int[5] { 4600, 37, 37, 37, 37 }
		},
		{
			5,
			new int[5] { 6000, 45, 45, 45, 45 }
		},
		{
			6,
			new int[5] { 7500, 52, 52, 52, 52 }
		},
		{
			7,
			new int[5] { 9100, 60, 60, 60, 60 }
		},
		{
			8,
			new int[5] { 10800, 67, 67, 67, 67 }
		},
		{
			9,
			new int[5] { 12600, 75, 75, 75, 75 }
		},
		{
			10,
			new int[5] { 15100, 83, 83, 83, 83 }
		},
		{
			11,
			new int[5] { 17800, 92, 92, 92, 92 }
		},
		{
			12,
			new int[5] { 20700, 100, 100, 100, 100 }
		},
		{
			13,
			new int[5] { 23800, 109, 109, 109, 109 }
		},
		{
			14,
			new int[5] { 27100, 117, 117, 117, 117 }
		},
		{
			15,
			new int[5] { 30600, 126, 126, 126, 126 }
		},
		{
			16,
			new int[5] { 34300, 134, 134, 134, 134 }
		},
		{
			17,
			new int[5] { 38200, 143, 143, 143, 143 }
		},
		{
			18,
			new int[5] { 42300, 151, 151, 151, 151 }
		},
		{
			19,
			new int[5] { 46600, 160, 160, 160, 160 }
		},
		{
			20,
			new int[5] { 53600, 169, 169, 169, 169 }
		},
		{
			21,
			new int[5] { 60900, 179, 179, 179, 179 }
		},
		{
			22,
			new int[5] { 68500, 188, 188, 188, 188 }
		},
		{
			23,
			new int[5] { 76400, 198, 198, 198, 198 }
		},
		{
			24,
			new int[5] { 84600, 207, 207, 207, 207 }
		},
		{
			25,
			new int[5] { 93100, 217, 217, 217, 217 }
		},
		{
			26,
			new int[5] { 101900, 226, 226, 226, 226 }
		},
		{
			27,
			new int[5] { 111000, 236, 236, 236, 236 }
		},
		{
			28,
			new int[5] { 120400, 245, 245, 245, 245 }
		},
		{
			29,
			new int[5] { 130100, 255, 255, 255, 255 }
		},
		{
			30,
			new int[5] { 143100, 265, 265, 265, 265 }
		},
		{
			31,
			new int[5] { 156500, 276, 276, 276, 276 }
		},
		{
			32,
			new int[5] { 170300, 286, 286, 286, 286 }
		},
		{
			33,
			new int[5] { 184500, 297, 297, 297, 297 }
		},
		{
			34,
			new int[5] { 199100, 307, 307, 307, 307 }
		},
		{
			35,
			new int[5] { 214100, 318, 318, 318, 318 }
		},
		{
			36,
			new int[5] { 229500, 328, 328, 328, 328 }
		},
		{
			37,
			new int[5] { 245300, 339, 339, 339, 339 }
		},
		{
			38,
			new int[5] { 261500, 349, 349, 349, 349 }
		},
		{
			39,
			new int[5] { 278100, 360, 360, 360, 360 }
		},
		{
			40,
			new int[5] { 298100, 372, 372, 372, 372 }
		}
	};

		public int HandlePacket(GameClient client, GSPacketIn packet)
		{
			GSPacketIn gSPacketIn = new GSPacketIn(280, client.Player.PlayerCharacter.ID);
			bool flag = packet.ReadBoolean();
			bool flag2 = false;
			ItemInfo itemAt = client.Player.StoreBag.GetItemAt(0);
			ItemInfo equip = client.Player.StoreBag.GetItemAt(1);
			if (!new int[2] { 8, 9 }.Any((int x) => x == equip.Template.CategoryID))
			{
				client.Player.SendMessage("Chỉ có thể phụ ma trang sức");
				return 0;
			}
			if (equip.EnchantLevel >= 40)
			{
				client.Player.SendMessage("Phụ ma đã đạt cấp tối đa");
				return 0;
			}
			int num = itemAt.Template.Property2;
			int count = 1;
			if (flag)
			{
				num *= itemAt.Count;
				flag2 = CanNextLevel(num + equip.EnchantExp, equip.EnchantLevel + 1);
				if (flag2)
				{
					count = (data[equip.EnchantLevel + 1][0] - equip.EnchantExp) / itemAt.Template.Property2;
					equip.EnchantExp = data[equip.EnchantLevel + 1][0];
				}
				else
				{
					equip.EnchantExp += num;
					count = itemAt.Count;
				}
			}
			else
			{
				equip.EnchantExp += num;
				flag2 = CanNextLevel(equip.EnchantExp, equip.EnchantLevel + 1);
			}
			client.Player.StoreBag.RemoveCountFromStack(itemAt, count);
			if (flag2)
			{
				equip.EnchantLevel++;
			}
			if (!equip.IsBinds && !itemAt.IsBinds)
			{
				equip.IsBinds = false;
			}
			else
			{
				equip.IsBinds = true;
			}
			gSPacketIn.WriteInt(num);
			gSPacketIn.WriteBoolean(flag2);
			client.Player.SendTCP(gSPacketIn);
			client.Player.StoreBag.UpdateItem(equip);
			client.Player.SaveIntoDatabase();
			return 0;
		}

		private bool CanNextLevel(int exp, int level)
		{
			return exp >= data[level][0];
		}
	}
}