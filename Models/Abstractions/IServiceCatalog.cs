using WebApplication.Models.Domain;

namespace WebApplication.Models.Abstractions;

public interface IServiceCatalog
{
    IEnumerable<ServiceItem> ListAll();
    ServiceItem? Get(int id);
    void Add(ServiceItem service);
    void Update(ServiceItem service);
    void Remove(int id);
}

