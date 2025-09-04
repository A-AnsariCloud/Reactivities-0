using System;

namespace Domain;

public class Activiti
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Title { get; set; }
    public DateTime Date { get; set; }
    public required string Discrption { get; set; }
    public  required string Category { get; set; }
    public bool IsCancled { get; set; }
    //Location 
    public required string City { get; set; }
    public required string Venue { get; set; }
    public double Letuitude { get; set; }
    public double Longtitude { get; set; }

}
