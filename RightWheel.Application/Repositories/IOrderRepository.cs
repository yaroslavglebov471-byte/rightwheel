using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Application.Сommon.Enums;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Repositories
{
    public interface IOrderRepository
    {
        Task<List<long>> GetExpiredOrderIdsAsync(DateTime now, IReadOnlyCollection<Status> statuses, CancellationToken ct);

        Task<CancelResult> TryCancelAsync(long id, IReadOnlyCollection<Status> cancellableStatuses, CancellationToken ct);

        Task<bool> ExistsByPartIdAsync(long id);

        Task<(List<OrderDTO> Items, int Total)> GetAllOrdersAsync(OrdersQuery query);

        Task<long?> TryCreateAsync(Order order, CancellationToken ct);

        Task<bool> TrySetStatusAsync(long id, Status newStatus, IReadOnlyCollection<Status> allowedFrom, CancellationToken ct);

        Task<bool> ExistsAsync(long id, CancellationToken ct);
    }
}
