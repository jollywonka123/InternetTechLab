using System.ComponentModel.DataAnnotations;

namespace InternetTechLab1.db;

public class ExRateEntity
{
    public int Id { get; set; }
    
    [MaxLength(3)]
    public required string BaseCode { get; set; }
    
    [MaxLength(3)]
    public required string ConversationCode { get; set; }
    
    public required double Rate { get; set; }
    public required int Timestamp { get; set; }
}