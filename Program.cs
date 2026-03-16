// See https://aka.ms/new-console-template for more information

using InternetTechLab1.db;
using InternetTechLab1.menu;
using InternetTechLab1.router;
using INIParser;
using InternetTechLab1.api;
using InternetTechLab1.scraper;


IDBManager manager = new SqliteManager();
IExApiManager apiManager = new RestExApiManager();
IScraper scraper = new AngleScraper();

IRouter router = new MainRouter(manager, apiManager, scraper);

IMenu menu = new MainMenu(router);

var iniFile = new IniFile("./config.ini");
string? apiKey = iniFile["API", "Key"];
Environment.SetEnvironmentVariable("API_KEY", apiKey);

while (true)
{
    menu.ShowAndHandle();
}