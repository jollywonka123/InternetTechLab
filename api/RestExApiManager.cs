using InternetTechLab1.api.errors;
using RestSharp;
using System.Text.Json;

namespace InternetTechLab1.api;

public class RestExApiManager : IExApiManager
{
    public BaseRateObj GetRate(string a, string b)
    {
        string endpoint = "https://v6.exchangerate-api.com/";
        string? apiKey = Environment.GetEnvironmentVariable("API_KEY");
        if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            throw new ApiKeyError();

        var client = new RestClient(endpoint);
        var request = new RestRequest($"/v6/{apiKey}/pair/{a}/{b}");
        var response = client.Execute(request);

        if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
        {
            BaseRateObj? successObj = JsonSerializer.Deserialize<SuccessObj>(response.Content);
            if (successObj == null) throw new DeserializingError();
            return successObj;
        }
        else if (!string.IsNullOrEmpty(response.Content))
        {
            BaseRateObj? errorObj = JsonSerializer.Deserialize<ErrorObj>(response.Content);
            if (errorObj == null) throw new DeserializingError();
            return errorObj;
        }
        else throw new InvalidResponseError();
    }
}