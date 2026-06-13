using System;
using System.Threading.Tasks;
using PharmacyManagementSystem.Interfaces;

namespace PharmacyManagementSystem.Services
{
    public class EmailService : IEmailService
    {
        public Task SendOrderConfirmationEmailAsync(string toEmail, string doctorName, int orderId, string drugNames, decimal totalAmount)
        {
            // Simulate sending an email by logging to the console
            Console.WriteLine("\n=======================================================");
            Console.WriteLine($"[SIMULATED EMAIL SENT TO: {toEmail}]");
            Console.WriteLine("=======================================================");
            Console.WriteLine($"Subject: Order {orderId} Confirmation");
            Console.WriteLine("\nDear " + doctorName + ",\n");
            Console.WriteLine($"Your order {orderId} for {drugNames} has been successfully initiated.");
            Console.WriteLine($"Total amount to be paid is ${totalAmount:F2}\n");
            Console.WriteLine("Thank you,");
            Console.WriteLine("Pharmacy Manager.");
            Console.WriteLine("=======================================================\n");

            // Complete the task
            return Task.CompletedTask;
        }
    }
}
