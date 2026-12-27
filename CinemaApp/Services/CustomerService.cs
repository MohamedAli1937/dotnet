using CinemaApp.Models;
using CinemaApp.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<List<MembershipType>> GetMembershipsAsync();
    Task CreateAsync(Customer customer);
    Task<int> EnsureForUserAsync(ApplicationUser user);
}

public class CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> types,
    UserManager<ApplicationUser> users) : ICustomerService
{
    public Task<List<Customer>> GetAllAsync() =>
        customers.Query().AsNoTracking().Include(c => c.MembershipType).OrderBy(c => c.Name).ToListAsync();
    public Task<List<MembershipType>> GetMembershipsAsync() => types.GetAllAsync();

    public async Task CreateAsync(Customer customer)
    {
        await customers.AddAsync(customer);
        await customers.SaveChangesAsync();
    }

    // Création paresseuse : appelée à l'inscription, puis de nouveau avant une location
    public async Task<int> EnsureForUserAsync(ApplicationUser user)
    {
        if (user.CustomerId is int id) return id;
        var customer = new Customer { Name = user.Email!, Email = user.Email, MembershipTypeId = 1 };
        await CreateAsync(customer);
        user.CustomerId = customer.Id;
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded) throw new InvalidOperationException("Association client impossible.");
        return customer.Id;
    }
}
