using System;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;
using Bussiness;
using log4net;
using Road.Flash;
using SqlDataProvider.Data;

namespace Tank.Request;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class LoadPetStarExp : IHttpHandler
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
		bool value = false;
		string message = "Fail!";
		XElement result = new XElement("Result");
		int t = 0;
		try
		{
			using ProduceBussiness db = new ProduceBussiness();
			PetStarExpInfo[] infos = db.GetAllPetStarExp();
			t = infos.Length;
			PetStarExpInfo[] array = infos;
			foreach (PetStarExpInfo info in array)
			{
				result.Add(FlashUtils.Build_LoadPetStarExp(info));
			}
			value = true;
			message = "Success!";
		}
		catch (Exception ex)
		{
			log.Error("LoadPetStarExp is fail!", ex);
		}
		result.Add(new XAttribute("value", value));
		result.Add(new XAttribute("message", message));
		csFunction.CreateCompressXml(context, result, "LoadPetStarExp_Out", isCompress: false);
		return csFunction.CreateCompressXml(context, result, "LoadPetStarExp", isCompress: true);
	}
}
