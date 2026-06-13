using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Services
{
    public class DrugService : IDrugService
    {
        private readonly IDrugRepository _drugRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IOrderRepository _orderRepository;

        public DrugService(IDrugRepository drugRepository, ISupplierRepository supplierRepository, IOrderRepository orderRepository)
        {
            _drugRepository = drugRepository;
            _supplierRepository = supplierRepository;
            _orderRepository = orderRepository;
        }

        public async Task<DrugDto> AddDrug(DrugRequestDto dto)
        {
            var supplier = await _supplierRepository.GetById(dto.SupplierId);
            if (supplier == null) throw new KeyNotFoundException("Supplier not found");

            var drug = new Drug
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Quantity = dto.Quantity,
                ExpiryDate = dto.ExpiryDate,
                SupplierId = dto.SupplierId
            };

            await _drugRepository.Add(drug);
            return MapToDto(drug);
        }

        public async Task<bool> DeleteDrug(int id)
        {
            // Ensure drug is not part of a pending order
            var allOrders = await _orderRepository.GetAll();
            bool isPartOftPendingOrder = allOrders.Any(o => o.Status == OrderStatus.Pending && o.OrderItems.Any(oi => oi.DrugId == id));
            
            if (isPartOftPendingOrder)
            {
                throw new InvalidOperationException("Cannot delete drug because it is part of a pending order");
            }

            return await _drugRepository.Delete(id);
        }

        public async Task<List<DrugDto>> GetAllDrugs()
        {
            var drugs = await _drugRepository.GetAll();
            return drugs.Select(MapToDto).ToList();
        }

        public async Task<DrugDto> GetDrugById(int id)
        {
            var drug = await _drugRepository.GetById(id);
            if (drug == null) throw new KeyNotFoundException("Drug not found");
            return MapToDto(drug);
        }

        public async Task<DrugDto> UpdateDrug(int id, DrugRequestDto dto)
        {
            var drug = await _drugRepository.GetById(id);
            if (drug == null) throw new KeyNotFoundException("Drug not found");

            var supplier = await _supplierRepository.GetById(dto.SupplierId);
            if (supplier == null) throw new KeyNotFoundException("Supplier not found");

            drug.Name = dto.Name;
            drug.Description = dto.Description;
            drug.Price = dto.Price;
            drug.Quantity = dto.Quantity;
            drug.ExpiryDate = dto.ExpiryDate;
            drug.SupplierId = dto.SupplierId;

            await _drugRepository.Update(drug);
            return MapToDto(drug);
        }

        private DrugDto MapToDto(Drug drug)
        {
            return new DrugDto
            {
                DrugId = drug.DrugId,
                Name = drug.Name,
                Description = drug.Description,
                Price = drug.Price,
                Quantity = drug.Quantity,
                ExpiryDate = drug.ExpiryDate,
                SupplierName = drug.Supplier?.Name ?? string.Empty
            };
        }
    }
}
