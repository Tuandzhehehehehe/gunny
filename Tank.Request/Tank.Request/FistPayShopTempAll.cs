using System;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;
using Bussiness;
using log4net;
using Road.Flash;
using SqlDataProvider.Data;
using SqlDataProvider.Model;

namespace Tank.Request;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class FistPayShopTempAll : IHttpHandler
{
	private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		if (csFunction.ValidAdminIP(context.Request.UserHostAddress))
		{
			context.Response.Write(Bulid(context));
		}
		else
		{
			context.Response.Write("IP is not valid!");
		}
	}

	public static string Bulid(HttpContext context)
	{
		bool flag = false;
		string str = "Fail!";
		XElement result = new XElement("Result");
		try
		{
			using ProduceBussiness produceBussiness = new ProduceBussiness();
			FistPayShopTemp[] allGoods_FistPayShopTemp = produceBussiness.GetAllGoods_FistPayShopTemp();
			foreach (FistPayShopTemp allGood in allGoods_FistPayShopTemp)
			{
				result.Add(FlashUtils.CreateFistPayShopTemp_ItemInfo(allGood));
			}
			FistPayShopAward[] all_FistPayShopAward = produceBussiness.GetAll_FistPayShopAward();
			FistPayShopAward[] array2 = all_FistPayShopAward;
			foreach (FistPayShopAward item in array2)
			{
				result.Add(FlashUtils.CreateItemFistPayShopAward(item));
			}
			flag = true;
			str = "Success!";
		}
		catch (Exception ex2)
		{
			log.Error("FistPayShopTempAll", ex2);
		}
		result.Add(new XAttribute("value", flag));
		result.Add(new XAttribute("message", str));
		csFunction.CreateCompressXml(context, result, "ts_firstpayshoptemp_out", isCompress: false);
		string IP = "";
		string fileName = "ts_firstpayshoptemp";
		string sourceFilePath = context.Server.MapPath("~/" + fileName + ".xml");
		string targetFolderPath = "";
		try
		{
			using ServiceBussiness sv = new ServiceBussiness();
			ServerInfo[] serverList = sv.GetServerList();
			ServerInfo[] array3 = serverList;
			foreach (ServerInfo server in array3)
			{
				IP = server.IP;
			}
		}
		catch (Exception)
		{
		}
		csFunction.CreateCompressXml(context, result, "ts_firstpayshoptemp_out", isCompress: false);
		return csFunction.CreateCompressXml(context, result, "ts_firstpayshoptemp", isCompress: true);
	}
}
