namespace WebApplication.Models.Domain;

public class PricingPlan
{
    public string Name { get; set; } = "";         // <– Name
    public decimal Price { get; set; }             // <– Price
    public List<string> Features { get; set; } = new(); // <– Features
}

