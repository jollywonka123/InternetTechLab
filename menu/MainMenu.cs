using InternetTechLab1.router;

namespace InternetTechLab1.menu;

public class MainMenu: IMenu
{
    private readonly IRouter _router;
    
    public MainMenu(IRouter router)
    {
        _router = router;
    }
    
    public void ShowAndHandle()
    {
        Console.Clear();
        
        Console.WriteLine("Welcome to Main menu!");
        Console.WriteLine("\n1. Show DB info");
        Console.WriteLine("2. Reset DB tables");
        Console.WriteLine("3. Make API response");
        Console.WriteLine("4. Scrap URL");
        Console.WriteLine("5. Show last API records");
        Console.WriteLine("6. Show last Scraping records");
        Console.WriteLine("\n0. Exit");
        
        Console.Write("> ");
        char c = Console.ReadKey().KeyChar;
        Console.WriteLine();
        
        //var input = Console.ReadLine();
        _router.Invoke(new string(c, 1));
        
    }
}