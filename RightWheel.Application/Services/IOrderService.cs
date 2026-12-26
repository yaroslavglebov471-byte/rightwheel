using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Services
{
    public interface IOrderService
    {
        Task CancelOrderAsync(long id, CancellationToken ct);

        Task<int> CancelExpiredOrdersAsync(CancellationToken ct);

        Task<(List<OrderDTO> Items, int Total)> GetAllOrdersAsync(OrdersQuery query);

        Task<long> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct);

        Task ChangeOrderStatus(long id, CancellationToken ct, Status newStatus);
    }
}
