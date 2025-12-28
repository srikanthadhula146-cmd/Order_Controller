using Domain.Common;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        public string CustomerId { get; private set; } = string.Empty;
        public DateTime OrderDate { get; private set; }
        public string Status { get; private set; } = "Pending";
        public decimal TotalAmount { get; private set; }

        private readonly List<OrderDetail> _orderDetails = new();
        public IReadOnlyCollection<OrderDetail> OrderDetails => _orderDetails.AsReadOnly();

        private Order() { } // EF Core constructor

        public Order(string customerId, decimal totalAmount)
        {
            CustomerId = customerId;
            OrderDate = DateTime.UtcNow;
            TotalAmount = totalAmount;
        }

        public void AddOrderDetail(OrderDetail orderDetail)
        {
            _orderDetails.Add(orderDetail);
        }
    }
}
