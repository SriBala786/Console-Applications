using System.Diagnostics;


internal class Program
{
    public static void Main(string[] args)
    {

        string directory = "C:\\Program Files (x86)\\Windows Application Driver";

        string command = "WinAppDriver.exe";

        ProcessStartInfo startInfo = new ProcessStartInfo();

        startInfo.FileName = "cmd.exe";

        startInfo.WorkingDirectory = @directory;

        startInfo.Arguments = $"/C {command}";

        startInfo.Verb = "runas";

        startInfo.CreateNoWindow = false;

        startInfo.UseShellExecute = false;

        Process process = new Process();

        Process.Start(startInfo);

        Console.WriteLine("WinAppDriver Executed Successfully !! Run Desktop Laucher");
    }
}