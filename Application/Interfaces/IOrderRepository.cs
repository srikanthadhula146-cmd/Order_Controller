using Domain.Entities;

namespace Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByCustomerIdAsync(string customerId);
        Task AddAsync(Order order);
        void Update(Order order);
        void Delete(Order order);
    }
}
