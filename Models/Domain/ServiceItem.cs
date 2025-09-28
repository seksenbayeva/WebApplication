namespace WebApplication.Models.Domain;

public class ServiceItem
{
    public int Id { get; set; }

    // Базовое имя услуги
    public string Name { get; set; } = "";

    // Алиас для совместимости со старым кодом (используется в сидировании)
    public string Title
    {
        get => Name;
        set => Name = value;
    }

    public string Description { get; set; } = "";

    // Опционально, если используешь тарифы в сидировании
    public string? Plan { get; set; }
}



