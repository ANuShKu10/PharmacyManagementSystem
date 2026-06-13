using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _supplierRepository;

        public SupplierService(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public async Task<SupplierDto> AddSupplier(SupplierRequestDto dto)
        {
            var supplier = new Supplier
            {
                Name = dto.Name,
                ContactPerson = dto.ContactPerson,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };

            await _supplierRepository.Add(supplier);
            return MapToDto(supplier);
        }

        public async Task<bool> DeleteSupplier(int id)
        {
            var supplier = await _supplierRepository.GetById(id);
            if (supplier == null) return false;

            if (supplier.Drugs.Any())
            {
                throw new InvalidOperationException("Cannot delete supplier because it has active drugs linked");
            }

            return await _supplierRepository.Delete(id);
        }

        public async Task<List<SupplierDto>> GetAllSuppliers()
        {
            var suppliers = await _supplierRepository.GetAll();
            return suppliers.Select(MapToDto).ToList();
        }

        public async Task<SupplierDto> GetSupplierById(int id)
        {
            var supplier = await _supplierRepository.GetById(id);
            if (supplier == null) throw new KeyNotFoundException("Supplier not found");
            return MapToDto(supplier);
        }

        public async Task<SupplierDto> UpdateSupplier(int id, SupplierRequestDto dto)
        {
            var supplier = await _supplierRepository.GetById(id);
            if (supplier == null) throw new KeyNotFoundException("Supplier not found");

            supplier.Name = dto.Name;
            supplier.ContactPerson = dto.ContactPerson;
            supplier.Email = dto.Email;
            supplier.Phone = dto.Phone;
            supplier.Address = dto.Address;

            await _supplierRepository.Update(supplier);
            return MapToDto(supplier);
        }

        private SupplierDto MapToDto(Supplier supplier)
        {
            return new SupplierDto
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                ContactPerson = supplier.ContactPerson,
                Email = supplier.Email,
                Phone = supplier.Phone,
                Address = supplier.Address,
                DrugCount = supplier.Drugs?.Count ?? 0
            };
        }
    }
}
