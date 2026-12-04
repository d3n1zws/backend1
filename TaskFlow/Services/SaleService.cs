using TaskFlow.DTOs.SaleDto;
using TaskFlow.Models;

namespace TaskFlow.Services;

public class SaleService
{
    private static List<Sale> Sales;
    public SaleService()
    {
        Sales = new List<Sale>();
    }
    public void AddSale(SaleCreateDto sale)
    {
        if (sale.Quantity <= 0)
        {
            throw new Exception("Quantity must be greater than 0");
        }
        if (sale.UnitPrice <= 0)
        {
            throw new Exception("UnitPrice must be greater than 0");
        }
        if (string.IsNullOrEmpty(sale.CustomerName))
        {
            throw new Exception("CustomerName cannot be empty");
        }
        Sales.Add(new Sale
        {
            ProductName = sale.ProductName,
            Quantity = sale.Quantity,
            UnitPrice = sale.UnitPrice,
            SaleDate = DateTime.UtcNow,
            CustomerName = sale.CustomerName
        });
    }
    public List<SaleResponseDto> GetSales()
    {
        return Sales.Select(s => new SaleResponseDto
        {
            ProductName = s.ProductName,
            Quantity = s.Quantity,
            UnitPrice = s.UnitPrice,
            TotalPrice = s.Quantity * s.UnitPrice,
            SaleDate = s.SaleDate,
            CustomerName = s.CustomerName
        }).ToList();
    }
    public SaleResponseDto GetSaleById(int id)
    {
        var sale = Sales.FirstOrDefault(s => s.Id == id);
        if (sale == null)
        {
            throw new Exception("Sale not found");
        }
        return new SaleResponseDto
        {
            ProductName = sale.ProductName,
            Quantity = sale.Quantity,
            UnitPrice = sale.UnitPrice,
            TotalPrice = sale.Quantity * sale.UnitPrice,
            SaleDate = sale.SaleDate,
            CustomerName = sale.CustomerName
        };
    }
    public void DeleteSale(int id)
    {
        var sale = Sales.FirstOrDefault(s => s.Id == id);
        if (sale == null)
        {
            throw new Exception("Sale not found");
        }
        Sales.Remove(sale);
    }
    public void UpdateSale(int id, SaleCreateDto sale)
    {
        var existingSale = Sales.FirstOrDefault(s => s.Id == id);
        if (existingSale == null)
        {
            throw new Exception("Sale not found");
        }
        if (sale.Quantity <= 0)
        {
            throw new Exception("Quantity must be greater than 0");
        }
        if (sale.UnitPrice <= 0)
        {
            throw new Exception("UnitPrice must be greater than 0");
        }
        if (string.IsNullOrEmpty(sale.CustomerName))
        {
            throw new Exception("CustomerName cannot be empty");
        }
        existingSale.ProductName = sale.ProductName;
        existingSale.Quantity = sale.Quantity;
        existingSale.UnitPrice = sale.UnitPrice;
        existingSale.SaleDate = DateTime.UtcNow;
        existingSale.CustomerName = sale.CustomerName;
    }
}

//Satışları tarixə görə filter etmək.
//Satışları qiymətə görə sıralamaq.
//Tamamlanmış satışları göstərmək.
//Ləğv edilmiş satışları göstərmək.
//Müştəri adına görə axtarış etmək.

//Quantity 0-dan böyük olmalıdır.
//UnitPrice 0-dan böyük olmalıdır.
//TotalPrice avtomatik hesablanmalıdır.
//CustomerName boş ola bilməz.
//Ləğv edilmiş satış yenidən tamamlanmış hesab edilməməlidir.


//Qeyd: Satış yaradılarkən məhsulun adı və qiyməti istifadəçi tərəfindən daxil ediləcək. Məhsul ilə satış arasında əlaqə yaradılmayacaq.


