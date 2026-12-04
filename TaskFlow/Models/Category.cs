using TaskFlow.Enums;

namespace TaskFlow.Models;

public class Category
{
    private static int _idCounter = 1;
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public Category()
    {
        Id = _idCounter++;
    }
}
