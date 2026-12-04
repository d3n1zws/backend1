namespace TaskFlow.DTOs.SaleDto
{
    public class SaleResponseDto
    {
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime SaleDate { get; set; }
        public string CustomerName { get; set; } = null!;
    }
}
