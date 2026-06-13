using System.Threading.Tasks;

namespace PharmacyManagementSystem.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreateOrderAsync(decimal amount, string receipt);
        bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
    }
}
