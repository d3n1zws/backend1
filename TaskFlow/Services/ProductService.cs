using TaskFlow.DTOs.ProductDto;
using TaskFlow.Models;

namespace TaskFlow.Services;

public class ProductService
{
    private List<Product> Products { get; set; }
    public ProductService()
    {
        Products = new List<Product>();
    }
    public void AddProduct(ProductCreateDto product)
    {
        if (product.Name == null || product.Brand == null)
            throw new ArgumentException("Product name, description, and brand cannot be null");
        if (product.Price < 0 || product.Stock < 0)
            throw new ArgumentException("Product price and stock cannot be negative");
        Products.Add(new Product
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Brand = product.Brand,
            CreatedAt = DateTime.Now,
            IsActive = true
        });
    }
    public void RemoveProduct(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ArgumentException("Product not found");
        Products.Remove(product);
    }
    public ProductResponseDto GetProductById(int id)
    {
        var Product =  Products.FirstOrDefault(p => p.Id == id);
        if (Product == null)
            throw new ArgumentException("Product not found");
        return new ProductResponseDto
        {
            Name = Product.Name,
            Description = Product.Description,
            Price = Product.Price,
            Stock = Product.Stock,
            Brand = Product.Brand,
            CreatedAt = Product.CreatedAt,
            UpdatedAt = Product.UpdatedAt,
            IsActive = Product.IsActive
        };
    }
    public List<ProductResponseDto> GetAllProducts()
    {
        return Products.Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public void UpdateProduct(int id, ProductUpdateDto updatedProduct)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ArgumentException("Product not found");
        var existingProduct = Products.FirstOrDefault(p => p.Name == updatedProduct.Name && p.Id != id);
        if (existingProduct != null)
            throw new ArgumentException("Product with the same name already exists");
        if (updatedProduct.Name == "" || updatedProduct.Brand == "")
            throw new ArgumentException("Product name and brand cannot be null");
        if (updatedProduct.Price < 0 || updatedProduct.Stock < 0)
            throw new ArgumentException("Product price and stock cannot be negative");

        product.Name = updatedProduct.Name;
        product.Description = updatedProduct.Description;
        product.Price = updatedProduct.Price;
        product.Stock = updatedProduct.Stock;
        product.Brand = updatedProduct.Brand;
        product.IsActive = updatedProduct.IsActive;
        product.UpdatedAt = DateTime.Now;
    }
    public void ToggleProductStatus(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ArgumentException("Product not found");
        product.IsActive = !product.IsActive;
        product.UpdatedAt = DateTime.Now;
    }
    public List<ProductResponseDto> GetActiveProducts()
    {
        return Products.Where(p => p.IsActive).Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> GetInactiveProducts()
    {
        return Products.Where(p => !p.IsActive).Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> GetProductsByBrand(string brand)
    {
        return Products.Where(p => p.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase)).Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> GetProductsByPriceRange(int minPrice, int maxPrice)
    {
        return Products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> GetProductsByStockAvailability(bool inStock)
    {
        return Products.Where(p => inStock ? p.Stock > 0 : p.Stock == 0).Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> GetProductsSortedByPrice(bool ascending = true)
    {
        var sortedProducts = ascending ? Products.OrderBy(p => p.Price) : Products.OrderByDescending(p => p.Price);
        return sortedProducts.Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> GetProductsSortedByStock(bool ascending = true)
    {
        var sortedProducts = ascending ? Products.OrderBy(p => p.Stock) : Products.OrderByDescending(p => p.Stock);
        return sortedProducts.Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public List<ProductResponseDto> SearchProductsByName(string name)
    {
        return Products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).Select(p => new ProductResponseDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Brand = p.Brand,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive
        }).ToList();
    }
    public void UpdateProductPrice(int id, int newPrice)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ArgumentException("Product not found");
        if (newPrice < 0)
            throw new ArgumentException("Product price cannot be negative");
        product.Price = newPrice;
        product.UpdatedAt = DateTime.Now;
    }
    public void UpdateProductStock(int id, int newStock)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new ArgumentException("Product not found");
        if (newStock < 0)
            throw new ArgumentException("Product stock cannot be negative");
        product.Stock = newStock;
        product.UpdatedAt = DateTime.Now;
    }

}

