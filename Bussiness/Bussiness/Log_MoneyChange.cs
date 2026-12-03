using System;

namespace Bussiness;

public class Log_MoneyChange
{
	public int ID { get; set; }

	public int UserID { get; set; }

	public int FistMoney { get; set; }

	public int Money { get; set; }

	public int LastMoney { get; set; }

	public string Note { get; set; }

	public string ItemName { get; set; }

	public int ChangeType { get; set; }

	public DateTime CreateTime { get; set; }
}
