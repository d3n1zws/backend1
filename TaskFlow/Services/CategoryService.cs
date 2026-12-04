using TaskFlow.DTOs.CategoryDto;
using TaskFlow.Models;

namespace TaskFlow.Services;

public class CategoryService
{
    private List<Category> Categories { get; set; }
    public CategoryService()
    {
        Categories = new List<Category>();
    }
    public void AddCategory(CategoryCreateDto category)
    {
        var existingCategory = Categories.FirstOrDefault(c => c.Name == category.Name);
        if (existingCategory != null)
            throw new ArgumentException("Category with the same name already exists");)
        if (category.Name != "")
            throw new ArgumentException("Category name cannot be empty");
        Categories.Add(new Category
        {
            Name = category.Name,
            Description = category.Description
        });
    }
    public void RemoveCategory(int id)
    {
        var category = Categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            throw new ArgumentException("Category not found");
        Categories.Remove(category);
    }
    public CategoryResponseDto GetCategoryById(int id)
    {
        var category = Categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            throw new ArgumentException("Category not found");
        return new CategoryResponseDto
        {
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt,
            IsActive = category.IsActive
        };
    }
    public List<CategoryResponseDto> GetAllCategories()
    {
        return Categories.Select(c => new CategoryResponseDto
        {
            Name = c.Name,
            Description = c.Description,
            CreatedAt = c.CreatedAt,
            IsActive = c.IsActive
        }).ToList();
    }
    public void UpdateCategory(int id, CategoryUpdateDto updatedCategory)
    {
        var category = Categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            throw new ArgumentException("Category not found");
        var existingCategory = Categories.FirstOrDefault(c => c.Name == updatedCategory.Name && c.Id != id);
        if (existingCategory != null)
            throw new ArgumentException("Category with the same name already exists");
        if (updatedCategory.Name == "")
            throw new ArgumentException("Category name cannot be empty");
        category.Name = updatedCategory.Name;
        category.Description = updatedCategory.Description;
        category.IsActive = updatedCategory.IsActive;
    }
    public List<CategoryResponseDto> SearchCategoriesByName(string name)
    {
        var matchingCategories = Categories.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        return matchingCategories.Select(c => new CategoryResponseDto
        {
            Name = c.Name,
            Description = c.Description,
            CreatedAt = c.CreatedAt,
            IsActive = c.IsActive
        }).ToList();
    }
    public void ToggleCategoryStatus(int id)
    {
        var category = Categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            throw new ArgumentException("Category not found");
        category.IsActive = !category.IsActive;
    }
}
