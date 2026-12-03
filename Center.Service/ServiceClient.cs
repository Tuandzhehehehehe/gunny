using System;
using System.IO;
using System.Net;

namespace Game.Service.actions
{
    class ServiceClient
    {
        public string MachineName()
        {
            return Environment.MachineName;
        }
        public string MachineUserName()
        {
            return Environment.UserName;
        }
        public int MachineProcess()
        {
            return Environment.ProcessorCount;
        }
        public string MachineSystem()
        {
            return Environment.OSVersion.ToString();
        }
        public string MachineAddress()
        {
            string dados;
            try
            {
                string url = "http://checkip.dyndns.org";
                WebRequest req = WebRequest.Create(url);
                WebResponse resp = req.GetResponse();
                using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
                {
                    string response = sr.ReadToEnd().Trim();
                    string[] a = response.Split(':');
                    string a2 = a[1].Substring(1);
                    string[] a3 = a2.Split('<');
                    string a4 = a3[0];
                    dados = a4;
                }
            }
            catch
            {
                dados = "Nada encontrado.";
            }
            return dados;
        }
        public void openConnect()
        {
            Console.WriteLine("+- Computador " + this.MachineName());
            Console.WriteLine("+- Endereço: " + this.MachineAddress());
            Console.WriteLine("+- Usuário" + this.MachineUserName());
            Console.WriteLine("+- Sistema" + this.MachineSystem());
        }
    }
}