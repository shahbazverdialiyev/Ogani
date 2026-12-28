using Ogani.WebApp.DTOs.Client.OrderDTO;
using Ogani.WebApp.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DTOs.OrderDTO
{
    public class OrderDetailReadDTO
    {
        public string UserId { get; init; } = null!;
        public OrderDetailDTO Order { get; init; } = null!;
        public IReadOnlyCollection<OrderStatus> NextStatuses { get; init; } = [];
    }
}
