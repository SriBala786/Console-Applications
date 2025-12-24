
using log4net;
using log4net.Config;
using System.Diagnostics;
using static RemoteBrowser.Base.BaseClass;
using RemoteBrowser.Data;


class MainClass
{

    static void Main(string[] args)
    {

        XmlConfigurator.Configure();

        ILog logger = LogManager.GetLogger("Remote Debug Browser");

        string browser = LoadLastBrowser();

        consoleWriter($"Recent Debugged Browser : " + browser.ToUpper());

        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            browser = input.ToLower();
        }
        else
        {
            browser = browser.ToLower();
        }

       

        browserSetup(browser, logger);

        if (result == true)
        {

            SaveLastBrowser(browser);

            consoleWriter("Enter Port Number");

            string port = new string(Console.ReadLine());

            string arguments = $"--remote-debugging-port={port} --user-data-dir=\"C:\\Remote Browser Debug\\Browsers\\{browser.ToUpper()}\\Port {port}\"";

            executeCommand(arguments);

            logger.Info($"{browser.ToUpper()} Browser Opened on {port} successfully");

            Environment.Exit(0);


        }

    }
    

   
}