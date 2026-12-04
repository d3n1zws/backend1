namespace TaskFlow.DTOs.CategoryDto
{
    public class CategoryCreateDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
