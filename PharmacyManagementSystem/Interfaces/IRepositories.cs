using System.Collections.Generic; //Needed for:List<T>
using System.Threading.Tasks;
using PharmacyManagementSystem.Models;// give access to user,drug,supplier,order,salesRecord - that represents database table

namespace PharmacyManagementSystem.Interfaces
{   
    //Handles User table Operations
    public interface IUserRepository
    {
        Task<User?> FindByEmail(string email);
        Task<User?> GetById(int id);
        Task<User> Add(User user);
        Task<bool> Exists(string email);
        Task<User> Update(User user);
    }

    public interface IDrugRepository
    {
        Task<List<Drug>> GetAll();
        Task<Drug?> GetById(int id);
        Task<Drug> Add(Drug drug);
        Task<Drug> Update(Drug drug);
        Task<bool> Delete(int id);
    }

    public interface ISupplierRepository
    {
        Task<List<Supplier>> GetAll();
        Task<Supplier?> GetById(int id);
        Task<Supplier> Add(Supplier supplier);
        Task<Supplier> Update(Supplier supplier);
        Task<bool> Delete(int id);
    }
    //Handles order placed by doctors
    public interface IOrderRepository
    {
        Task<List<Order>> GetAll();
        Task<List<Order>> GetByDoctor(int doctorId);
        Task<Order?> GetById(int id);
        Task<Order> Add(Order order);
        Task<Order> UpdateStatus(int id, OrderStatus status);
        Task<Order> SetVerified(int id, int adminId);//stores which admin verified it
        Task<Order> SetPickedUp(int id);
        Task<Order> Update(Order order);
    }

    public interface ISalesRepository
    {
        Task<List<SaleRecord>> GetSales();
        Task<List<SaleRecord>> GetByDateRange(System.DateTime from, System.DateTime to);
    }
}
