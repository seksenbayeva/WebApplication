namespace WebApplication.Models.Domain;

public class Project
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string ThumbnailPath { get; set; } = "";

    public bool IsFeatured { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

    // Теги
    public List<string> Tags { get; } = new();

    public void AddTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return;
        var t = tag.Trim().ToLowerInvariant();
        if (!Tags.Contains(t)) Tags.Add(t);
    }

    public bool HasTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return false;
        return Tags.Contains(tag.Trim().ToLowerInvariant());
    }

    public void RemoveTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return;
        Tags.Remove(tag.Trim().ToLowerInvariant());
    }
}
