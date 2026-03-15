using System.ComponentModel.DataAnnotations;

namespace InternetTechLab1.db;

public class ScrapEntity
{
    public int Id { get; set; }
    
    [MaxLength(100)]
    public string? Title { get; set; }
    
    [MaxLength(100)]
    public string? H1 { get; set; }
    
    [MaxLength(500)]
    public string? PText { get; set; }
    
    [MaxLength(200)]
    public string? FirstLink { get; set; }
}