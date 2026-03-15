// See https://aka.ms/new-console-template for more information

using InternetTechLab1.db;
using InternetTechLab1.menu;
using InternetTechLab1.router;
using INIParser;


IDBManager manager = new SqliteManager();
IRouter router = new MainRouter(manager);
IMenu menu = new MainMenu(router);
var iniFile = new IniFile("./config.ini");
string? apiKey = iniFile["API", "Key"];
Environment.SetEnvironmentVariable("API_KEY", apiKey);

while (true)
{
    menu.ShowAndHandle();
}