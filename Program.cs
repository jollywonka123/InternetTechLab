// See https://aka.ms/new-console-template for more information

using InternetTechLab1.db;
using InternetTechLab1.menu;
using InternetTechLab1.router;

Console.WriteLine("Hello, World!");

IDBManager manager = new SqliteManager();
IRouter router = new MainRouter(manager);
IMenu menu = new MainMenu(router);

while (true)
{
    menu.ShowAndHandle();
}