namespace Site.Data.Entities;

public class Image
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Url { get; set; }
    public required DateTimeOffset CreatedAt { get; set; } =  DateTimeOffset.UtcNow;
}