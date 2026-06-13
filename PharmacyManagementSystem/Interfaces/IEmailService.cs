using System.Threading.Tasks;

namespace PharmacyManagementSystem.Interfaces
{
    public interface IEmailService
    {
        Task SendOrderConfirmationEmailAsync(string toEmail, string doctorName, 
        int orderId, string drugNames, decimal totalAmount);
    }
}
