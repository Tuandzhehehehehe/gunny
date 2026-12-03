using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Game.Service.actions;

namespace Game.Service;

public class Program
{
    private static ArrayList _actions = new ArrayList();

    private static void OpenFormInThread()
    {
        Application.Run(new HelperForm());
    }

    [MTAThread]
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(defaultValue: false);
        Thread thread = new Thread(OpenFormInThread);
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        AppDomain.CurrentDomain.SetupInformation.PrivateBinPath = "." + Path.DirectorySeparatorChar + "lib";
        Thread.CurrentThread.Name = "MAIN";
        RegisterActions();
        if (args.Length == 0)
        {
            args = new string[1] { "--start" };
        }
        string actionName;
        Hashtable parameters;
        try
        {
            ParseParameters(args, out actionName, out parameters);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        IAction action = GetAction(actionName);
        if (action != null)
        {
            action.OnAction(parameters);
        }
        else
        {
            ShowSyntax();
        }
    }

    private static void RegisterActions()
    {
        RegisterAction(new ServiceRun());
        RegisterAction(new ConsoleStart());
        RegisterAction(new ServiceInstall());
        RegisterAction(new ServiceUninstall());
        RegisterAction(new ServiceStart());
        RegisterAction(new ServiceStop());
    }

    private static void RegisterAction(IAction action)
    {
        if (action == null)
        {
            throw new ArgumentException("Action can't be bull", "actioni");
        }
        _actions.Add(action);
    }

    public static void ShowSyntax()
    {
        Console.WriteLine("Syntax: RoadServer.exe {action} [param1=value1] [param2=value2] ...");
        Console.WriteLine("Possible actions:");
        foreach (object action2 in _actions)
        {
            IAction action = (IAction)action2;
            if (action.Syntax != null && action.Description != null)
            {
                Console.WriteLine($"{action.Syntax,-20}\t{action.Description}");
            }
        }
    }

    private static IAction GetAction(string name)
    {
        foreach (object action2 in _actions)
        {
            IAction action = (IAction)action2;
            if (action.Name.Equals(name))
            {
                return action;
            }
        }
        return null;
    }

    private static void ParseParameters(string[] args, out string actionName, out Hashtable parameters)
    {
        parameters = new Hashtable();
        actionName = null;
        if (!args[0].StartsWith("--"))
        {
            throw new ArgumentException("First argument must be the action");
        }
        actionName = args[0];
        if (args.Length == 1)
        {
            return;
        }
        int num = 1;
        while (true)
        {
            if (num >= args.Length)
            {
                return;
            }
            string text = args[num];
            if (text.StartsWith("--"))
            {
                break;
            }
            if (text.StartsWith("-"))
            {
                int num2 = text.IndexOf('=');
                if (num2 == -1)
                {
                    parameters.Add(text, "");
                }
                else
                {
                    string key = text.Substring(0, num2);
                    string value = "";
                    if (num2 + 1 < text.Length)
                    {
                        value = text.Substring(num2 + 1);
                    }
                    parameters.Add(key, value);
                }
            }
            num++;
        }
        throw new ArgumentException("At least two actions given and only one action allowed!");
    }
}
