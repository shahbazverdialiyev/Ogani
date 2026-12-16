using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DataAccess.UnitOfWork;
using Ogani.WebApp.DTOs.Client.OrderDTO;
using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Services
{
    public class OrderManager : IOrderService
    {
        private readonly IUoW _uow;
        private readonly IBasketService _basketService;
        private readonly IValidator<CheckoutDTO> _validator;

        public OrderManager(IUoW uow, IBasketService basketService, IValidator<CheckoutDTO> validator)
        {
            _uow = uow;
            _basketService = basketService;
            _validator = validator;
        }

        public async Task<IReadOnlyCollection<OrderListItemDTO>> GetUserOrdersAsync(string userId)
        {
            var orders = await _uow.OrderRepository.GetUserOrdersQuery(userId)
                .Select(o => new OrderListItemDTO
                {
                    Id = o.Id,
                    FullName = o.FullName,
                    CreatedDate = o.CreatedDate,
                    ItemCount = o.Items.Count,
                    OrderStatus = o.OrderStatus,
                    TotalAmount = o.TotalAmount
                }).ToListAsync();

            return orders;
        }

        public async Task<OrderDetailDTO> GetOrderDetailsAsync(string userId, int orderId)
        {
            var order = await _uow.OrderRepository.GetUserOrdersQuery(userId)
                .Where(o => o.Id == orderId)
                .Select(o => new OrderDetailDTO
                {
                    Id = o.Id,
                    FullName = o.FullName,
                    CreatedDate = o.CreatedDate,
                    ItemCount = o.Items.Count,
                    OrderStatus = o.OrderStatus,
                    TotalAmount = o.TotalAmount,
                    Phone = o.Phone,
                    Email = o.Email,
                    Country = o.Country,
                    Address = o.Address,
                    ZipCode = o.ZipCode,
                    Note = o.Note,
                    Items = o.Items.Select(i => new OrderItemDTO
                    {
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList()
                }).FirstOrDefaultAsync() ??
                throw new NotFoundException(nameof(Order), orderId);

            return order;
        }

        public async Task<int> CheckoutAsync(string userId, CheckoutDTO checkoutDTO)
        {
            var validationResult = await _validator.ValidateAsync(checkoutDTO);
            if (!validationResult.IsValid)
                throw new BusinessValidationException(validationResult.Errors);

            var orderId = await _uow.ExecuteInTransactionAsync(async () =>
            {
                var basket = await _basketService.GetBasketAsync(userId);

                if (basket.Items.Count == 0)
                    throw new BusinessException("Basket is empty.");

                if (!basket.CanCheckout)
                    throw new BusinessException("Basket cannot be checked out.");

                var order = new Order
                {
                    UserId = userId,
                    FullName = $"{checkoutDTO.FirstName} {checkoutDTO.LastName}",
                    Phone = checkoutDTO.Phone,
                    Email = checkoutDTO.Email,
                    Country = checkoutDTO.Country,
                    Address = checkoutDTO.Address,
                    ZipCode = checkoutDTO.ZipCode,
                    Note = checkoutDTO.Note,

                    Items = basket.Items.Select(bi => new OrderItem
                    {
                        ProductId = bi.Id,
                        ProductName = bi.Name,
                        Quantity = bi.Quantity,
                        UnitPrice = Math.Round(bi.DiscountedPrice, 2)
                    }).ToList()
                };
                order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);

                foreach (var item in basket.Items)
                {
                    if (!await _uow.ProductRepository.TryDecreaseStockAsync(item.Id, item.Quantity))
                        throw new BusinessException($"\"{item.Name}\" is no longer available in the requested quantity. Please review your basket.");
                }

                await _uow.OrderRepository.AddAsync(order);
                await _basketService.ClearBasketAsync(userId);
                await _uow.SaveChangesAsync();

                return order.Id;
            });

            return orderId;
        }
    }
}
