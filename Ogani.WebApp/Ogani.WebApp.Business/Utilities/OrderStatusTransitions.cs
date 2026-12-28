using Ogani.WebApp.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Utilities
{
    public class OrderStatusTransitions
    {
        private static readonly Dictionary<OrderStatus, OrderStatus[]> Map = new()
        {
            [OrderStatus.Pending] = new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
            [OrderStatus.Confirmed] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
            [OrderStatus.Shipped] = new[] { OrderStatus.Delivered }
        };

        public static IReadOnlyCollection<OrderStatus> GetNext(OrderStatus current)
            => Map.TryGetValue(current, out var next) ? next : [];

        public static bool CanChange(OrderStatus from, OrderStatus to)
            => GetNext(from).Contains(to);
    }
}
