using Ogani.WebApp.Entities.Enums;
using Ogani.WebApp.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Entities
{
    public class Order:BaseEntity<int>
    {
        public string UserId { get; set; } = null!;
        public AppUser User { get; set; }=null!;

        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public string? Note { get; set; }

        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }
        public ICollection<OrderItem> Items { get; set; } = [];
    }
}
