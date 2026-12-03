using System;
using Bussiness;

namespace Game.Server.Game.Server
{
	public class ResetEventActive
	{
		public static void resetEventActive()
		{
			using PlayerBussiness playerBussiness = new PlayerBussiness();
			if (playerBussiness.SP_ResetEventActive())
			{
				Console.WriteLine("Finish Reset Event : Charge_Money");
				Console.WriteLine("Finish Reset Event : Ybx_88_GMActive");
				Console.WriteLine("Finish Reset Event : FistPayShopUserBuyItemData");
				Console.WriteLine("Finish Reset Event : FistPayShopUserGetRewardData");
			}
		}
	}
}
