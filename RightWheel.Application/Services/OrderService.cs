using Microsoft.Extensions.Logging;
using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Application.Repositories;
using RightWheel.Application.Сommon.Enums;
using RightWheel.Application.Сommon.Exceptions;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Services
{
    public class OrderService : IOrderService
    {
        private static readonly Status[] CancellableStatuses = { Status.Pending, Status.Confirmed };

        private readonly IOrderRepository _orderRepository;

        private readonly IPartRepository _partRepository;

        private readonly ILogger<OrderService> _logger;


        public OrderService(IOrderRepository orders, ILogger<OrderService> logger, IPartRepository partRepository)
        {
            _orderRepository = orders;
            _logger = logger;
            _partRepository = partRepository;
        }

        public async Task CancelOrderAsync(long id, CancellationToken ct = default)
        {
            var cancelResult = await _orderRepository.TryCancelAsync(id, CancellableStatuses, ct);
            if (cancelResult == CancelResult.NotFound) throw NotFoundException.Order(id);
            if (cancelResult == CancelResult.NotCancellable) throw ConflictException.CancelCancelledOrCompletedOrder(id);
        }

        public async Task<int> CancelExpiredOrdersAsync(CancellationToken ct)
        {
            var ids = await _orderRepository.GetExpiredOrderIdsAsync(DateTime.UtcNow, CancellableStatuses, ct);

            var cancelled = 0;
            
            foreach(var id in ids)
            {
                try
                {
                    if (await _orderRepository.TryCancelAsync(id, CancellableStatuses, ct) == CancelResult.Cancelled) cancelled++;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Не удалось отменить просроченную заявку {OrderId}", id);
                }
            }
            return cancelled;
        }

        public async Task<(List<OrderDTO> Items, int Total)> GetAllOrdersAsync(OrdersQuery query)
        {
            var (items, total) = await _orderRepository.GetAllOrdersAsync(query);
            return (items, total);
        }

        public async Task<long> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct)
        {
            var requested = request.Items
                .GroupBy(oi => oi.PartId)
                .ToDictionary(g => g.Key, g => g.Sum(oi => oi.PartQuantity));
            var parts = await _partRepository.GetPriceInfoByIdsAsync(requested.Keys, ct);
            if (parts.Count != requested.Count) throw ValidationException.UnknownParts();
            var items = new List<OrderItem>();
            foreach (var item in requested)
            {
                items.Add(new OrderItem
                {
                    PartId = item.Key,
                    PartQuantity = item.Value,
                    PriceAtOrder = parts[item.Key].Price
                });
            }
            var now = DateTime.UtcNow;
            var order = new Order
            {
                ClientName = request.ClientName,
                ClientPhoneNumber = request.ClientPhoneNumber,
                OrderCreateTime = now,
                OrderEndTime = now.AddDays(3),
                Items = items,
                Status = Status.Pending,
                VIN = request.VIN
            };
            var id = await _orderRepository.TryCreateAsync(order, ct);
            if (id != null) throw ConflictException.QuantityOrderItemMoreThanRemain(parts[id.Value].Name);
            return order.Id;
        }

        public async Task ChangeOrderStatus(long id, CancellationToken ct, Status newStatus)
        {
            if (!Enum.IsDefined(newStatus)) throw ValidationException.NotexistentStatus();
            if (newStatus == Status.Canceled)
            {
                await CancelOrderAsync(id, ct);
                return;
            }

            var changed = await _orderRepository.TrySetStatusAsync(id, newStatus, CancellableStatuses, ct);
            if (!changed)
            {
                if (!await _orderRepository.ExistsAsync(id, ct)) throw NotFoundException.Order(id);
                throw ConflictException.SetStatuOfCancelledOrCompletedOrder(id);
            }
        }
    }
}
