namespace TaskFlow.Models;

public class Sale
{
    private static int id = 0;
    public int Id { get; set; }
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime SaleDate { get; set; }
    public string CustomerName { get; set; } = null!;
    public Sale()
    {
        Id = id++;
        TotalPrice = UnitPrice * Quantity;
    }
}