

using System.Text.Json;

var json = File.ReadAllText("E:\\Console App\\RemoteDesktopConnection\\Config\\\\credentials.json");

var config = JsonSerializer.Deserialize<Config>(json);

string server = config.server;

string username = config.username;

string password = config.password;

string cmdKeyArgs = $"/c cmdkey /generic:TERMSRV/{server} /user:{username} /pass:{password}";

System.Diagnostics.Process.Start("cmd.exe", cmdKeyArgs);

System.Threading.Thread.Sleep(500);

string mstscArgs = $"/v:{server}";

System.Diagnostics.Process.Start("mstsc.exe", mstscArgs);

public class Config
{
    public string server { get; set; }
    public string username { get; set; }
    public string password { get; set; }
}