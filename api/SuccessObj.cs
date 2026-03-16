using System.Text.Json.Serialization;

namespace InternetTechLab1.api;

public class SuccessObj: BaseRateObj
{
    
    [JsonPropertyName("time_last_update_unix")]
    public required int Timestamp { get; set; }
    
    [JsonPropertyName("base_code")]
    public required string BaseCode {get; set;}
    
    [JsonPropertyName("conversion_rate")]
    public required double ConversionRate {get; set;}
    
    [JsonPropertyName("target_code")]
    public required string TargetCode {get; set;}
}