using System.ComponentModel.DataAnnotations;

namespace RightWheel.Application.DTO.Request
{
    public abstract class PagedQuery
    {
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(20, 300)]
        public int PageSize { get; set; } = 100;
    }
}
