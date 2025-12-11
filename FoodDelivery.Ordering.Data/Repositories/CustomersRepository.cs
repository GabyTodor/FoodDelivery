using FoodDelivery.Ordering.Data.Models;
using FoodDelivery.Ordering.Domain.Repositories;
using FoodDelivery.Ordering.Domain.ValueTypes;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FoodDelivery.Ordering.Data.Repositories
{
    public class CustomersRepository : ICustomersRepository
    {
        private readonly OrderingContext _context;

        public CustomersRepository(OrderingContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerId>> GetExistingCustomersAsync(IEnumerable<string> customerCodes)
        {
            List<string> codesList = customerCodes.ToList();

            List<CustomerEntity> customers = await _context.Customers
                .Where(c => codesList.Contains(c.Code))
                .AsNoTracking()
                .ToListAsync();

            return customers
                .Select(c => new CustomerId(c.Code))
                .ToList();
        }
    }
}