namespace TaskFlow.DTOs.CategoryDto
{
    public class CategoryUpdateDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
