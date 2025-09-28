using WebApplication.Models.Abstractions;
using WebApplication.Models.Domain;

namespace WebApplication.Models.Infrastructure;

public class AgencyService : IAgencyService
{
    public Agency GetAgency()
    {
        return new Agency
        {
            Name = "My Startup",
            Description = "Мы делаем X, Y, Z.",
            LogoPath = "/images/logo.png",

            Services = new List<ServiceItem>
            {
                new ServiceItem { Title = "Веб-разработка", Description = "Создание сайтов" },
                new ServiceItem { Title = "Дизайн",         Description = "UI/UX дизайн" }
            },

            Projects = new List<Project>
            {
                new Project { Title = "Проект A", Category = "Web",    ThumbnailPath = "/images/work-201.webp" },
                new Project { Title = "Проект B", Category = "Design", ThumbnailPath = "/images/work-202.webp" }
            },

            PricingPlans = new List<PricingPlan>
            {
                new PricingPlan { Name = "Базовый",  Price = 100m, Features = new(){ "1 проект", "Поддержка" } },
                new PricingPlan { Name = "Премиум",  Price = 300m, Features = new(){ "Безлимит", "Приоритетная поддержка" } }
            }
        };
    }
}
