using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Services
{
    // The Service Layer contains the "Business Logic".
    // It doesn't know *how* to save to the database (Repository does that), 
    // and it doesn't know *how* to talk to the internet (Controller does that).
    // It only knows the rules of the business (e.g., checking stock before ordering).
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IDrugRepository _drugRepository;
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepository;
        private readonly IPaymentService _paymentService;

        // Constructor Injection: We ask the system for the tools we need to do our job.
        public OrderService(IOrderRepository orderRepository, IDrugRepository drugRepository, IEmailService emailService, IUserRepository userRepository, IPaymentService paymentService)
        {
            _orderRepository = orderRepository;
            _drugRepository = drugRepository;
            _emailService = emailService;
            _userRepository = userRepository;
            _paymentService = paymentService;
        }

        public async Task<List<OrderDto>> GetAllOrders()
        {
            var orders = await _orderRepository.GetAll();
            return orders.Select(MapToDto).ToList();
        }

        public async Task<List<OrderDto>> GetDoctorOrders(int doctorId)
        {
            var orders = await _orderRepository.GetByDoctor(doctorId);
            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto> GetOrderById(int orderId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) throw new KeyNotFoundException("Order not found");
            return MapToDto(order);
        }

        public async Task<OrderDto> MarkPickedUp(int orderId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) throw new KeyNotFoundException("Order not found");

            if (order.Status != OrderStatus.Verified)
            {
                throw new ArgumentException("Only verified orders can be marked as picked up");
            }

            var updatedOrder = await _orderRepository.SetPickedUp(orderId);
            return MapToDto(updatedOrder);
        }

        public async Task<OrderDto> PlaceOrder(int doctorId, OrderRequestDto dto)
        {
            var order = new Order
            {
                DoctorId = doctorId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };

            decimal totalAmount = 0;
            var drugNamesList = new List<string>();

            foreach (var item in dto.Items)
            {
                // 1. Fetch the drug from the database
                var drug = await _drugRepository.GetById(item.DrugId);
                if (drug == null) throw new KeyNotFoundException($"Drug with ID {item.DrugId} not found");

                // 2. Business Rule: Do we have enough stock?
                if (drug.Quantity < item.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for Drug '{drug.Name}'. Requested: {item.Quantity}, Available: {drug.Quantity}");
                }

                // 3. Deduct stock and save immediately
                drug.Quantity -= item.Quantity;
                await _drugRepository.Update(drug);

                // 4. Create the line item for the receipt
                var orderItem = new OrderItem
                {
                    DrugId = item.DrugId,
                    Quantity = item.Quantity,
                    UnitPrice = drug.Price,          // Snapshot the price at time of purchase
                    SubTotal = drug.Price * item.Quantity // Calculate subtotal
                };
                
                
                totalAmount += orderItem.SubTotal;
                drugNamesList.Add(drug.Name);
                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = totalAmount;

            var createdOrder = await _orderRepository.Add(order);

            // Generate Razorpay Order
            string rzpOrderId = await _paymentService.CreateOrderAsync(totalAmount, createdOrder.OrderId.ToString());
            createdOrder.RazorpayOrderId = rzpOrderId;
            await _orderRepository.Update(createdOrder);

            // reload order to include references correctly (e.g. DrugNames)
            var fullOrder = await _orderRepository.GetById(createdOrder.OrderId);
            
            // Send Email Confirmation
            var doctor = await _userRepository.GetById(doctorId);
            if (doctor != null)
            {
                string drugNamesStr = string.Join(", ", drugNamesList);
                await _emailService.SendOrderConfirmationEmailAsync(doctor.Email, doctor.Name, createdOrder.OrderId, drugNamesStr, totalAmount);
            }

            return MapToDto(fullOrder!);
        }

        public async Task<OrderDto> VerifyOrder(int orderId, int adminId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) throw new KeyNotFoundException("Order not found");

            if (order.Status != OrderStatus.Pending)
            {
                throw new ArgumentException("Only pending orders can be verified");
            }

            var updatedOrder = await _orderRepository.SetVerified(orderId, adminId);
            return MapToDto(updatedOrder);
        }

        private OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                OrderId = order.OrderId,
                DoctorName = order.Doctor?.Name ?? "Unknown",
                OrderDate = order.OrderDate,
                Status = order.Status.ToString(),
                TotalAmount = order.TotalAmount,
                VerifiedBy = order.VerifiedBy,
                RazorpayOrderId = order.RazorpayOrderId,
                RazorpayPaymentId = order.RazorpayPaymentId,
                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    OrderItemId = oi.OrderItemId,
                    DrugName = oi.Drug?.Name ?? "Unknown",
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    SubTotal = oi.SubTotal
                }).ToList()
            };
        }
    }
}
