using System.ComponentModel.DataAnnotations;
using ECommerce.Data;
using ECommerce.Extensions;
using ECommerce.Models.User;
using ECommerce.Requests;
using ECommerce.Responses;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public  class CustomerService(AppDbContext context)
    {
        private AppDbContext _context { get; set; } = context;

        public async Task<List<CustomerResponse>> GetAllCustomersAsync()
        {
            var customers = await _context.Customers.ToListAsync();
                if(!customers.Any())
                    throw new KeyNotFoundException("Customer list is empty!!");

            return CustomerResponse.FromModels(customers);
        }
        public async Task<CustomerResponse> GetCustomerAsync(Guid customerId)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c=>c.Id == customerId)
                ?? throw new KeyNotFoundException($"Customer with id: {customerId} is not found!!");

            return CustomerResponse.FromModel(customer);
        }
        public async Task<CustomerResponse> CreateCustomerAsync (CreateCustomerRequest request)
        {
            var existingEmail = await _context.Set<User>().AnyAsync(c=>c.Email==request.Email);
            if (existingEmail)
            throw new ValidationException("Customer already exists!!");
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                Email = request.Email ,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Address = request.Address,
                City = request.City,
                Phone = request.Phone
            };
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();


            return CustomerResponse.FromModel(customer);
        }
        public async Task UpdateCustomerAsync (UpdateCustomerRequest request ,Guid customerId)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c=>c.Id == customerId)
                ?? throw new KeyNotFoundException($"Customer with id: {customerId} is not found!!");
            
            customer.UpdateForm(request);
            await _context.SaveChangesAsync();

        }

        public async Task DeleteCustomerAsync(Guid customerId)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c=>c.Id == customerId)
                ?? throw new KeyNotFoundException($"Customer with id: {customerId} is not found!!");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}