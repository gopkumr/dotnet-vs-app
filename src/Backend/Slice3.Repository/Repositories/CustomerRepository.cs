using Microsoft.EntityFrameworkCore;
using Slice3.Repository.Data;
using Slice3.Repository.Domain;

namespace Slice3.Repository.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly Slice3DbContext _context;

    public CustomerRepository(Slice3DbContext context)
    {
        _context = context;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _context.Customers.ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers.FindAsync(id);
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }
}
