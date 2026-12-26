namespace RightWheel.Application.DTO.Response
{
    public class CategoryDTO
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public long? ParentCategoryId { get; set; }
    }
}
