using System;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;
using Bussiness;
using log4net;
using Road.Flash;
using SqlDataProvider.Data;

namespace Tank.Request

{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class CreateTSMoonLight : IHttpHandler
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
            //IL_001a: Unknown result type (might be due to invalid IL or missing references)
            //IL_0020: Expected O, but got Unknown
            bool flag = false;
            string value = "Fail";
            XElement xElement = new XElement("Result");
            try
            {
                ProduceBussiness val = new ProduceBussiness();
                try
                {
                    MoonLightBoxAwardInfo[] allMoonLightAward = val.GetAllMoonLightAward();
                    MoonLightBoxAwardInfo[] array = allMoonLightAward;
                    foreach (MoonLightBoxAwardInfo val2 in array)
                    {
                        xElement.Add(FlashUtils.CreateMoonLightInfo(val2));
                    }
                }
                finally
                {
                    ((IDisposable)val)?.Dispose();
                }
                flag = true;
                value = "Success!";
            }
            catch (Exception ex)
            {
                log.Error((object)"TSPairBoxTemplate", ex);
            }
            xElement.Add(new XAttribute("value", flag));
            xElement.Add(new XAttribute("message", value));
            return csFunction.CreateCompressXml(context, xElement, "TS_MoonlightBoxTemplate", isCompress: true);
        }
    }
}
