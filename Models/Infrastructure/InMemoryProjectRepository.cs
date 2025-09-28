using WebApplication.Models.Abstractions;
using WebApplication.Models.Domain;

namespace WebApplication.Models.Infrastructure;

public class InMemoryProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects = new();

    public InMemoryProjectRepository()
    {
        // seed под твой шаблон
        _projects.Add(new Project { Title = "Marco Pierre", Category = "Work", ThumbnailPath = "/images/work-20single.webp", IsFeatured = true });
        _projects.Add(new Project { Title = "Case Study Lucident", Category = "Case Study", ThumbnailPath = "/images/case-20study.webp", IsFeatured = true });
        _projects.Add(new Project { Title = "Home 02", Category = "Landing", ThumbnailPath = "/images/home-202.webp" });
        _projects.Add(new Project { Title = "Services", Category = "CMS", ThumbnailPath = "/images/services.webp" });
        _projects.ForEach(p => p.AddTag("web"));
    }

    public IEnumerable<Project> GetFeatured(int take = 6) =>
        _projects.Where(p => p.IsFeatured).OrderByDescending(p => p.PublishedAt).Take(take);

    public IEnumerable<Project> Search(string? query, string? category, string? tag)
    {
        IEnumerable<Project> q = _projects;

        if (!string.IsNullOrWhiteSpace(query))
        {
            var s = query.Trim().ToLowerInvariant();
            q = q.Where(p => p.Title.ToLower().Contains(s) || p.Category.ToLower().Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(category))
        {
            var c = category.Trim().ToLowerInvariant();
            q = q.Where(p => p.Category.ToLower() == c);
        }
        if (!string.IsNullOrWhiteSpace(tag))
        {
            q = q.Where(p => p.HasTag(tag));
        }

        return q.OrderByDescending(p => p.PublishedAt);
    }

    public Project? GetById(Guid id) => _projects.FirstOrDefault(p => p.Id == id);

    public void Add(Project project) => _projects.Add(project);

    public void Update(Project project)
    {
        var i = _projects.FindIndex(p => p.Id == project.Id);
        if (i >= 0) _projects[i] = project;
    }

    public void Delete(Guid id) => _projects.RemoveAll(p => p.Id == id);
}

