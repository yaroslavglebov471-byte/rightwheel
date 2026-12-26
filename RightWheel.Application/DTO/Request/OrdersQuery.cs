using RightWheel.Domain.Models;

namespace RightWheel.Application.DTO.Request
{
    public class OrdersQuery : PagedQuery
    {
        public Status? Status { get; set; }

        public SortType SortType { get; set; } = SortType.SortDesc;
    }
}
