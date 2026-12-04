namespace TaskFlow.Models;

public class Product
{
    private static int _idCounter = 1;
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    public int Stock { get; set; }
    public string Brand { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public Product()
    {
        Id = _idCounter++;
    }
}
