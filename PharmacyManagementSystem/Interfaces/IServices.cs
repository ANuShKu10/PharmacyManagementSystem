using System.Collections.Generic;
using System.Threading.Tasks;
using PharmacyManagementSystem.DTOs;

namespace PharmacyManagementSystem.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto> Register(RegisterDto dto);
        Task<string> Login(LoginDto dto);
        Task<UserDto> GetProfile(int userId);
    }

    public interface IDrugService
    {
        Task<List<DrugDto>> GetAllDrugs();
        Task<DrugDto> GetDrugById(int id);
        Task<DrugDto> AddDrug(DrugRequestDto dto);
        Task<DrugDto> UpdateDrug(int id, DrugRequestDto dto);
        Task<bool> DeleteDrug(int id);
    }

    public interface ISupplierService
    {
        Task<List<SupplierDto>> GetAllSuppliers();
        Task<SupplierDto> GetSupplierById(int id);
        Task<SupplierDto> AddSupplier(SupplierRequestDto dto);
        Task<SupplierDto> UpdateSupplier(int id, SupplierRequestDto dto);
        Task<bool> DeleteSupplier(int id);
    }

    public interface IOrderService
    {
        Task<OrderDto> PlaceOrder(int doctorId, OrderRequestDto dto);
        Task<List<OrderDto>> GetAllOrders();
        Task<List<OrderDto>> GetDoctorOrders(int doctorId);
        Task<OrderDto> VerifyOrder(int orderId, int adminId);
        Task<OrderDto> MarkPickedUp(int orderId);
        Task<OrderDto> GetOrderById(int orderId);
    }

    public interface ISalesService
    {
        Task<List<SaleDto>> GetSalesReport();
        Task<List<SaleDto>> GetFilteredReport(System.DateTime from, System.DateTime to);
        Task<byte[]> GeneratePdfReport(); //PDF Generation
        Task<byte[]> GenerateFilteredPdfReport(System.DateTime from, System.DateTime to); //used byte cause This can be sent as file download in API
    }
}
