using InternetTechLab1.db;
using RestSharp;

namespace InternetTechLab1.commands;

public class ApiResponseCommand: BaseCommand, ICommand
{
    public ApiResponseCommand(IDBManager manager) : base(manager) {}
    
    public void Execute()
    {
        string endpoint = "https://v6.exchangerate-api.com/";

        //public static async Task<string?> GetRate(string a, string b)

        string a = "";
        string b = "";
        var client = new RestClient(endpoint);
        var request = new RestRequest($"/v6/63600ea6aefd4bb7855f4fd3/pair/{a}/{b}", Method.Get);
        var response = client.Execute(request);
        var content = response.Content;
    
    }
}