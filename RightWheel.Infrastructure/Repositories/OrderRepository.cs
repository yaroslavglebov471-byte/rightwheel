using Microsoft.EntityFrameworkCore;
using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Application.Repositories;
using RightWheel.Application.Сommon.Enums;
using RightWheel.Domain.Models;

namespace RightWheel.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;

        public OrderRepository(AppDbContext db) {
            _db = db;
        }

        public async Task<List<long>> GetExpiredOrderIdsAsync(DateTime now, IReadOnlyCollection<Status> statuses, CancellationToken ct)
        {
            var ids = await _db.Orders
                .Where(o => statuses.Contains(o.Status) && (o.OrderEndTime < now))
                .Select(o => o.Id)
                .ToListAsync(ct);
            return ids;
        }

        public async Task<CancelResult> TryCancelAsync(long id, IReadOnlyCollection<Status> cancellableStatuses, CancellationToken ct)
        {
            var order = await _db.Orders
                .AsNoTracking()
                .Where(o => o.Id == id)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(ct);
            if (order is null) return CancelResult.NotFound;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            var affected = await _db.Orders
                     .Where(o => o.Id == id && cancellableStatuses.Contains(o.Status))
                     .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, Status.Canceled), ct);
            if (affected == 0)
            {
                await tx.RollbackAsync();
                return CancelResult.NotCancellable;
            }
            foreach (var item in order.Items)
            {
                await _db.Parts
                    .Where(p => p.Id == item.PartId)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Quantity, p => p.Quantity + item.PartQuantity), ct);
            }
            await tx.CommitAsync(ct);
            return CancelResult.Cancelled;
        }

        public Task<bool> ExistsByPartIdAsync(long partId) => _db.OrderItems.AnyAsync(oi => oi.PartId == partId);

        public async Task<(List<OrderDTO> Items, int Total)> GetAllOrdersAsync(OrdersQuery ordersQuery)
        {
            var query = _db.Orders
                .AsNoTracking();
            if (ordersQuery.Status.HasValue)
            {
                query = query.Where(o => o.Status == ordersQuery.Status);
            }

            var total = await query.CountAsync();

            if (ordersQuery.SortType == SortType.SortDesc)
            {
                query = query.OrderByDescending(o => o.OrderEndTime).ThenBy(o => o.Id);
            }
            else query = query.OrderBy(o => o.OrderEndTime).ThenBy(o => o.Id);

            var items = await query
                .Skip((ordersQuery.Page - 1) * ordersQuery.PageSize)
                .Take(ordersQuery.PageSize)
                .Select(o => new OrderDTO
                {
                    Id = o.Id,
                    ClientName = o.ClientName,
                    ClientPhoneNumber = o.ClientPhoneNumber,
                    Status = o.Status,
                    OrderItems = o.Items
                        .Select(oi => new OrderItemDTO
                        {
                            Name = oi.Part.Name,
                            PartQuantity = oi.PartQuantity,
                            PriceAtOrder = oi.PriceAtOrder
                        })
                        .ToList(),
                    OrderCreateTime = o.OrderCreateTime,
                    OrderEndTime = o.OrderEndTime,
                    VIN = o.VIN
                })
                .ToListAsync();
            return (items, total);
        }

        public async Task<long?> TryCreateAsync(Order order, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            foreach (var item in order.Items.OrderBy(i => i.PartId))
            {
                var affected = await _db.Parts
                    .Where(p => p.Id == item.PartId && p.Quantity >= item.PartQuantity)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Quantity, p => p.Quantity - item.PartQuantity), ct);
                if (affected == 0) return item.PartId;
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return null;
        }

        public async Task<bool> TrySetStatusAsync(long id, Status newStatus, IReadOnlyCollection<Status> allowedFrom, CancellationToken ct)
        {
            var affected = await _db.Orders
                .Where(o => o.Id == id && allowedFrom.Contains(o.Status))
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, newStatus), ct);
            return affected > 0;
        }

        public Task<bool> ExistsAsync(long id, CancellationToken ct) =>
            _db.Orders.AnyAsync(o => o.Id == id, ct);
    }
}
