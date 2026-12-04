namespace TaskFlow.DTOs.ProductDto;

public class ProductCreateDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    public int Stock { get; set; }
    public string Brand { get; set; } = null!;
}
