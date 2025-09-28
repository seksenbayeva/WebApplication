using WebApplication.Models.Abstractions;
using WebApplication.Models.Domain;

namespace WebApplication.Models.Infrastructure;

public class InMemoryServiceCatalog : IServiceCatalog
{
    private readonly List<ServiceItem> _items = new()
{
    new() { Id = 1, Name = "Brand Strategy", Description = "Positioning, tone, brand system" },
    new() { Id = 2, Name = "Web Design", Description = "UX/UI for marketing sites", Plan = "Basic" },
    new() { Id = 3, Name = "Optimization", Description = "Content & CRO updates", Plan = "Pro" },
    new() { Id = 4, Name = "Custom Dev", Description = "Complex builds on request", Plan = "Enterprise" }
};


    public IEnumerable<ServiceItem> ListAll() => _items;

    public ServiceItem? Get(int id) => _items.FirstOrDefault(x => x.Id == id);

    public void Add(ServiceItem service) => _items.Add(service);

    public void Update(ServiceItem service)
    {
        var i = _items.FindIndex(x => x.Id == service.Id);
        if (i >= 0) _items[i] = service;
    }

    public void Remove(int id) => _items.RemoveAll(x => x.Id == id);
}

