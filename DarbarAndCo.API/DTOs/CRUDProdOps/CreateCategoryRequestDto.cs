namespace DarbarAndCo.API.DTOs.CRUDProdOps
{
    public class CreateCategoryRequestDto
    {
        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid? ParentCategoryId { get; set; }
    }
}
