using RightWheel.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace RightWheel.Application.DTO.Request
{
    public class PartRequest
    {
        [RegularExpression(@"^\d+([.,]\d{1,2})?$", ErrorMessage = "Максимум 2 знака после запятой")]
        public decimal Price { get; set; }

        public List<long> CategoryIds { get; set; }

        public List<long> CarIds { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public List<PartImage> Images { get; set; } = new List<PartImage>();

        public Position? Position { get; set; }
    }
}
