using log4net;
using RemoteBrowser.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteBrowser.Base
{
    public class BaseClass


    {

        public static bool result = false;
        public static string? directory = null;
        public static string? command = null;

        private static string lastBrowserFile = "C:\\Remote Browser Debug\\App Data\\lastBrowser.txt";


        public static void consoleWriter(string message) => Console.WriteLine(message);

        public static void browserSetup(string browser, ILog logger)
        {
            if (browser == "edge")
            {

                directory = BrowserData.getEdge();
                command = $"ms{browser}.exe";
                result = true;
            }
            else if (browser == "chrome")
            {

                directory = BrowserData.getChrome();
                command = $"{browser}.exe";
                result = true;
            }
            else
            {

                logger.Error($"{browser.ToUpper()} Browse Name Misspelled. Kindly Provide 'Edge' (or) 'Chrome'");

            }
        }


        public static void SaveLastBrowser(string browser)
        {
            File.WriteAllText(lastBrowserFile, browser);
        }


        public static string LoadLastBrowser()
        {
            if (File.Exists(lastBrowserFile))
            {

                return File.ReadAllText(lastBrowserFile).Trim();
            }
            return "chrome";
        }

        public static void executeCommand(string arguments)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "cmd.exe";
            startInfo.WorkingDirectory = @directory;
            startInfo.Arguments = $"/C {command} {arguments}";
            startInfo.Verb = "runas";

            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;

            new Process();

            Process.Start(startInfo);
        }















    }
}
