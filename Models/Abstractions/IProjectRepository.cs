using WebApplication.Models.Domain;

namespace WebApplication.Models.Abstractions;

public interface IProjectRepository
{
    IEnumerable<Project> GetFeatured(int take = 6);
    IEnumerable<Project> Search(string? query, string? category, string? tag);
    Project? GetById(Guid id);
    void Add(Project project);
    void Update(Project project);
    void Delete(Guid id);
}

