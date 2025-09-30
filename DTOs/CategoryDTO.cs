namespace E_Commerce.DTOs
{
    public class GetCategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class Create_UpdateCategoryDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}