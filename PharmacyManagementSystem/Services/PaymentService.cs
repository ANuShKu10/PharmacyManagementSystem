using Microsoft.Extensions.Configuration;
using PharmacyManagementSystem.Interfaces;
using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;

namespace PharmacyManagementSystem.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly string _keyId;
        private readonly string _keySecret;

        public PaymentService(IConfiguration configuration)
        {
            _keyId = configuration["Razorpay:KeyId"] ?? throw new ArgumentNullException("Razorpay:KeyId");
            _keySecret = configuration["Razorpay:KeySecret"] ?? throw new ArgumentNullException("Razorpay:KeySecret");
        }

        public Task<string> CreateOrderAsync(decimal amount, string receipt)
        {
            var client = new RazorpayClient(_keyId, _keySecret);
            
            // amount in Razorpay is typically in the smallest currency unit (e.g. paise)
            // Assuming amount is in INR, multiply by 100
            int amountInPaise = (int)(amount * 100);

            Dictionary<string, object> options = new Dictionary<string, object>
            {
                { "amount", amountInPaise },
                { "currency", "INR" },
                { "receipt", receipt },
                { "payment_capture", 1 } // Auto capture
            };

            try
            {
                Razorpay.Api.Order order = client.Order.Create(options);
                return Task.FromResult(order["id"].ToString());
            }
            catch (Exception ex)
            {
                // If the user hasn't added real keys yet, Razorpay will throw an authentication error.
                // We intercept it and provide a clean, helpful error message.
                throw new InvalidOperationException($"Razorpay API Error: {ex.Message}. Have you replaced the dummy keys in appsettings.json with real sandbox keys?");
            }
        }

        public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
        {
            string payload = orderId + "|" + paymentId;
            string generatedSignature = GenerateSHA256HMAC(payload, _keySecret);
            
            return generatedSignature == signature;
        }

        private string GenerateSHA256HMAC(string payload, string secret)
        {
            byte[] secretBytes = Encoding.UTF8.GetBytes(secret);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

            using (var hmac = new HMACSHA256(secretBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(payloadBytes);
                // Convert to lowercase hex
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
