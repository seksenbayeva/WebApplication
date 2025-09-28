namespace WebApplication.Models.Domain;

public class Agency
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string LogoPath { get; set; } = "";

    public List<ServiceItem> Services { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<PricingPlan> PricingPlans { get; set; } = new();
}


