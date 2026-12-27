using RightWheel.Domain.Models;

namespace RightWheel.Application.DTO.Response
{
    public class PartDTO
    {
        public long Id { get; set; }

        public decimal Price { get; set; }

        public List<CategoryDTO> Categories { get; set; }

        public List<CarDTO> Cars { get; set; }

        public string Name { get; set; }

        public int Quantity { get; set; }

        public string? Description { get; set; }

        public List<ImageDTO> Images { get; set; }

        public Position? Position { get; set; }
    }
}
